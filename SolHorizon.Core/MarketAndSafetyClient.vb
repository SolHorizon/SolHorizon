Imports System.Globalization
Imports System.Net.Http
Imports System.Text.Json

Public Class RugCheckReportData
    Public Property HttpStatus As Integer = 200
    Public Property IsSuccess As Boolean = False
    Public Property Symbol As String = ""
    Public Property Name As String = ""
    Public Property DetectedUtc As DateTimeOffset = DateTimeOffset.MinValue
    Public Property TotalMarketLiquidity As Decimal = 0D
    Public Property TotalHolders As Integer = 0
    Public Property Top10Pct As Double = 0.0
    Public Property HasTopHolders As Boolean = False
    Public Property Risks As New List(Of String)()
    Public Property MintAuthority As String = ""
    Public Property FreezeAuthority As String = ""
    Public Property CreatorPct As Double = 0.0
    Public Property BestLpLockedPct As Double = -1.0
End Class

Public Class DexPairSnapshot
    Public Property MintAddress As String = ""
    Public Property PairAddress As String = ""
    Public Property DexId As String = ""
    Public Property Symbol As String = ""
    Public Property Name As String = ""
    Public Property QuoteAddress As String = ""
    Public Property QuoteSymbol As String = ""
    Public Property PriceUsd As Decimal = 0D
    Public Property LiquidityUsd As Double = 0.0
    Public Property Buys5m As Integer = 0
    Public Property Sells5m As Integer = 0
    Public Property Vol5mUsd As Double = 0.0
    Public Property Chg5mPct As Double = 0.0
    Public Property Fdv As Double = 0.0
    Public Property PairCreatedAtMs As Long = 0L
End Class

Public Class MarketAndSafetyClient
    Private ReadOnly _http As HttpClient
    Private ReadOnly _wallet As SolanaWalletManager

    Public Sub New(httpClient As HttpClient, walletManager As SolanaWalletManager)
        _http = httpClient
        _wallet = walletManager
    End Sub

    Public Async Function GetLiveSolPriceUsdAsync() As Task(Of Decimal)
        Try
            Dim uri As New Uri("https://api." & "dexscreener." & "com/tokens/v1/solana/" & SolanaWalletManager.SOL_MINT)
            Using res As HttpResponseMessage = Await _http.GetAsync(uri)
                If res.IsSuccessStatusCode Then
                    Dim body As String = Await res.Content.ReadAsStringAsync()
                    Using doc As JsonDocument = JsonDocument.Parse(body)
                        If doc.RootElement.ValueKind = JsonValueKind.Array AndAlso doc.RootElement.GetArrayLength() > 0 Then
                            Dim pStr As String = SolanaWalletManager.GetStr(doc.RootElement(0), "priceUsd")
                            Dim pVal As Decimal = 0D
                            If Decimal.TryParse(pStr, NumberStyles.Any, CultureInfo.InvariantCulture, pVal) AndAlso pVal > 10D Then
                                Return pVal
                            End If
                        End If
                    End Using
                End If
            End Using
        Catch
        End Try
        Return 100D
    End Function

    Public Async Function FetchDexScreenerFeedMintsAsync(feedUrl As String) As Task(Of (RateLimited As Boolean, Mints As List(Of String)))
        Dim mints As New List(Of String)()
        Try
            Using fRes As HttpResponseMessage = Await _http.GetAsync(feedUrl)
                If CInt(fRes.StatusCode) = 429 Then
                    Return (True, mints)
                End If
                If fRes.IsSuccessStatusCode Then
                    Dim fBody As String = Await fRes.Content.ReadAsStringAsync()
                    Using fDoc As JsonDocument = JsonDocument.Parse(fBody)
                        If fDoc.RootElement.ValueKind = JsonValueKind.Array Then
                            For Each el As JsonElement In fDoc.RootElement.EnumerateArray()
                                If Not SolanaWalletManager.GetStr(el, "chainId").Equals("solana", StringComparison.OrdinalIgnoreCase) Then Continue For
                                Dim mint As String = SolanaWalletManager.GetStr(el, "tokenAddress").Trim()
                                If Not String.IsNullOrWhiteSpace(mint) Then mints.Add(mint)
                            Next
                        End If
                    End Using
                End If
            End Using
        Catch
        End Try
        Return (False, mints)
    End Function

    Public Async Function SearchDexScreenerPairsAsync(query As String) As Task(Of (RateLimited As Boolean, Candidates As List(Of (Mint As String, DexId As String))))
        Dim results As New List(Of (Mint As String, DexId As String))()
        Try
            Dim searchUrl As String = "https://api." & "dexscreener." & "com/latest/dex/search?q=" & Uri.EscapeDataString(query)
            Using sRes As HttpResponseMessage = Await _http.GetAsync(searchUrl)
                If CInt(sRes.StatusCode) = 429 Then
                    Return (True, results)
                End If
                If sRes.IsSuccessStatusCode Then
                    Dim sBody As String = Await sRes.Content.ReadAsStringAsync()
                    Using sDoc As JsonDocument = JsonDocument.Parse(sBody)
                        Dim pairsArr As JsonElement = Nothing
                        If sDoc.RootElement.TryGetProperty("pairs", pairsArr) AndAlso pairsArr.ValueKind = JsonValueKind.Array Then
                            For Each pairEl As JsonElement In pairsArr.EnumerateArray()
                                If Not SolanaWalletManager.GetStr(pairEl, "chainId").Equals("solana", StringComparison.OrdinalIgnoreCase) Then Continue For
                                Dim baseTok As JsonElement = Nothing
                                If Not pairEl.TryGetProperty("baseToken", baseTok) Then Continue For
                                Dim mint As String = SolanaWalletManager.GetStr(baseTok, "address").Trim()
                                If String.IsNullOrWhiteSpace(mint) Then Continue For

                                Dim dexName As String = SolanaWalletManager.GetStr(pairEl, "dexId")
                                If String.IsNullOrWhiteSpace(dexName) Then dexName = "DEX-Search"
                                results.Add((mint, dexName))
                            Next
                        End If
                    End Using
                End If
            End Using
        Catch
        End Try
        Return (False, results)
    End Function

    Public Async Function FetchDexScreenerSnapshotsAsync(mints As IEnumerable(Of String)) As Task(Of List(Of DexPairSnapshot))
        Dim snapshots As New List(Of DexPairSnapshot)()
        Dim cleanMints = mints.
            Where(Function(m) Not String.IsNullOrWhiteSpace(m)).
            Select(Function(m) New String(m.Where(Function(ch) Char.IsLetterOrDigit(ch)).ToArray())).
            Where(Function(m) m.Length >= 32 AndAlso m.Length <= 44).
            Distinct().
            ToList()

        If cleanMints.Count = 0 Then Return snapshots

        Dim requestUri As New Uri("https://api." & "dexscreener." & "com/tokens/v1/solana/" & String.Join(",", cleanMints))
        Using req As New HttpRequestMessage(HttpMethod.Get, requestUri)
            req.Headers.TryAddWithoutValidation("Accept", "application/json")
            Using res As HttpResponseMessage = Await _http.SendAsync(req)
                If Not res.IsSuccessStatusCode Then Return snapshots
                Dim body As String = Await res.Content.ReadAsStringAsync()

                Using doc As JsonDocument = JsonDocument.Parse(body)
                    Dim pairsArray As JsonElement = Nothing
                    If doc.RootElement.ValueKind = JsonValueKind.Array Then
                        pairsArray = doc.RootElement
                    ElseIf doc.RootElement.ValueKind = JsonValueKind.Object AndAlso doc.RootElement.TryGetProperty("pairs", pairsArray) AndAlso pairsArray.ValueKind = JsonValueKind.Array Then
                    Else
                        Return snapshots
                    End If

                    For Each pairEl As JsonElement In pairsArray.EnumerateArray()
                        Dim snap As New DexPairSnapshot With {
                            .PairAddress = SolanaWalletManager.GetStr(pairEl, "pairAddress").Trim(),
                            .DexId = SolanaWalletManager.GetStr(pairEl, "dexId").Trim(),
                            .LiquidityUsd = GetNestedDouble(pairEl, "liquidity", "usd"),
                            .Vol5mUsd = GetNestedDouble(pairEl, "volume", "m5"),
                            .Chg5mPct = GetNestedDouble(pairEl, "priceChange", "m5")
                        }

                        Dim baseTok As JsonElement = Nothing
                        If pairEl.TryGetProperty("baseToken", baseTok) Then
                            snap.MintAddress = SolanaWalletManager.GetStr(baseTok, "address").Trim()
                            snap.Symbol = SolanaWalletManager.GetStr(baseTok, "symbol").Trim()
                            snap.Name = SolanaWalletManager.GetStr(baseTok, "name").Trim()
                        End If

                        Dim quoteTok As JsonElement = Nothing
                        If pairEl.TryGetProperty("quoteToken", quoteTok) Then
                            snap.QuoteAddress = SolanaWalletManager.GetStr(quoteTok, "address").Trim()
                            snap.QuoteSymbol = SolanaWalletManager.GetStr(quoteTok, "symbol").Trim()
                        End If

                        Dim priceStr As String = SolanaWalletManager.GetStr(pairEl, "priceUsd")
                        Dim pDec As Decimal = 0D
                        If Decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, pDec) Then
                            snap.PriceUsd = pDec
                        End If

                        Dim txnsObj As JsonElement = Nothing
                        Dim m5Txns As JsonElement = Nothing
                        If pairEl.TryGetProperty("txns", txnsObj) AndAlso txnsObj.TryGetProperty("m5", m5Txns) Then
                            snap.Buys5m = GetInt(m5Txns, "buys")
                            snap.Sells5m = GetInt(m5Txns, "sells")
                        End If

                        Dim fdvProp As JsonElement = Nothing
                        If pairEl.TryGetProperty("fdv", fdvProp) AndAlso fdvProp.ValueKind = JsonValueKind.Number Then
                            snap.Fdv = fdvProp.GetDouble()
                        End If

                        Dim createdProp As JsonElement = Nothing
                        If pairEl.TryGetProperty("pairCreatedAt", createdProp) AndAlso createdProp.ValueKind = JsonValueKind.Number Then
                            snap.PairCreatedAtMs = createdProp.GetInt64()
                        End If

                        If Not String.IsNullOrWhiteSpace(snap.MintAddress) Then
                            snapshots.Add(snap)
                        End If
                    Next
                End Using
            End Using
        End Using

        Return snapshots
    End Function

    Public Async Function FetchRugCheckReportAsync(mintAddress As String) As Task(Of RugCheckReportData)
        Dim report As New RugCheckReportData()
        Try
            Dim ub As New UriBuilder() With {
                .Scheme = "https",
                .Host = "api.rugcheck.xyz",
                .Path = "v1/tokens/" & mintAddress.Trim() & "/report"
            }

            Using res As HttpResponseMessage = Await _http.GetAsync(ub.Uri)
                report.HttpStatus = CInt(res.StatusCode)
                Dim body As String = Await res.Content.ReadAsStringAsync()
                If Not res.IsSuccessStatusCode OrElse body.TrimStart().StartsWith("<") Then
                    report.IsSuccess = False
                    Return report
                End If

                Using doc As JsonDocument = JsonDocument.Parse(body)
                    Dim root As JsonElement = doc.RootElement
                    report.IsSuccess = True

                    Dim meta As JsonElement = Nothing
                    If root.TryGetProperty("tokenMeta", meta) AndAlso meta.ValueKind = JsonValueKind.Object Then
                        report.Symbol = SolanaWalletManager.GetStr(meta, "symbol")
                        report.Name = SolanaWalletManager.GetStr(meta, "name")
                    End If

                    Dim detectedStr As String = SolanaWalletManager.GetStr(root, "detectedAt")
                    Dim parsedUtc As DateTimeOffset
                    If DateTimeOffset.TryParse(detectedStr, parsedUtc) Then
                        report.DetectedUtc = parsedUtc
                    End If

                    Dim liqProp As JsonElement = Nothing
                    If root.TryGetProperty("totalMarketLiquidity", liqProp) AndAlso liqProp.ValueKind = JsonValueKind.Number Then
                        report.TotalMarketLiquidity = liqProp.GetDecimal()
                    End If

                    Dim totalHoldersProp As JsonElement = Nothing
                    If root.TryGetProperty("totalHolders", totalHoldersProp) AndAlso totalHoldersProp.ValueKind = JsonValueKind.Number Then
                        report.TotalHolders = totalHoldersProp.GetInt32()
                    End If

                    Dim holdersArr As JsonElement = Nothing
                    If root.TryGetProperty("topHolders", holdersArr) AndAlso holdersArr.ValueKind = JsonValueKind.Array Then
                        report.HasTopHolders = True
                        Dim count As Integer = 0
                        Dim top10Sum As Double = 0.0
                        For Each h As JsonElement In holdersArr.EnumerateArray()
                            count += 1
                            If count <= 10 Then
                                Dim pctProp As JsonElement = Nothing
                                If h.TryGetProperty("pct", pctProp) AndAlso pctProp.ValueKind = JsonValueKind.Number Then
                                    top10Sum += pctProp.GetDouble()
                                End If
                            End If
                        Next
                        If report.TotalHolders = 0 Then report.TotalHolders = count
                        report.Top10Pct = top10Sum
                    End If

                    Dim risksArr As JsonElement = Nothing
                    If root.TryGetProperty("risks", risksArr) AndAlso risksArr.ValueKind = JsonValueKind.Array Then
                        For Each r As JsonElement In risksArr.EnumerateArray()
                            Dim rn As String = SolanaWalletManager.GetStr(r, "name")
                            If rn <> "" Then report.Risks.Add(rn)
                        Next
                    End If

                    Dim tokenInfo As JsonElement = Nothing
                    Dim totalSupply As Double = 0
                    If root.TryGetProperty("token", tokenInfo) AndAlso tokenInfo.ValueKind = JsonValueKind.Object Then
                        report.MintAuthority = SolanaWalletManager.GetStr(tokenInfo, "mintAuthority")
                        report.FreezeAuthority = SolanaWalletManager.GetStr(tokenInfo, "freezeAuthority")
                        Dim supProp As JsonElement = Nothing
                        If tokenInfo.TryGetProperty("supply", supProp) AndAlso supProp.ValueKind = JsonValueKind.Number Then
                            totalSupply = supProp.GetDouble()
                        End If
                    Else
                        report.MintAuthority = SolanaWalletManager.GetStr(root, "mintAuthority")
                        report.FreezeAuthority = SolanaWalletManager.GetStr(root, "freezeAuthority")
                    End If

                    Dim creatorBalProp As JsonElement = Nothing
                    If root.TryGetProperty("creatorBalance", creatorBalProp) AndAlso creatorBalProp.ValueKind = JsonValueKind.Number AndAlso totalSupply > 0 Then
                        report.CreatorPct = (creatorBalProp.GetDouble() / totalSupply) * 100.0
                    End If

                    Dim marketsArr As JsonElement = Nothing
                    Dim bestLpLocked As Double = -1.0
                    If root.TryGetProperty("markets", marketsArr) AndAlso marketsArr.ValueKind = JsonValueKind.Array Then
                        For Each m As JsonElement In marketsArr.EnumerateArray()
                            Dim lpObj As JsonElement = Nothing
                            If m.TryGetProperty("lp", lpObj) AndAlso lpObj.ValueKind = JsonValueKind.Object Then
                                Dim lockedProp As JsonElement = Nothing
                                If lpObj.TryGetProperty("lpLockedPct", lockedProp) AndAlso lockedProp.ValueKind = JsonValueKind.Number Then
                                    Dim pct As Double = lockedProp.GetDouble()
                                    If pct > bestLpLocked Then bestLpLocked = pct
                                End If
                            End If
                        Next
                    End If
                    report.BestLpLockedPct = bestLpLocked
                End Using
            End Using
        Catch
            report.HttpStatus = -1
            report.IsSuccess = False
        End Try
        Return report
    End Function

    Public Async Function ResolvePoolVaultsAsync(pairAddress As String, tokenMintAddress As String) As Task(Of (Found As Boolean, SolVault As String, TokenVault As String, SolReserve As Decimal, TokenReserve As Decimal))
        If String.IsNullOrWhiteSpace(pairAddress) OrElse String.IsNullOrWhiteSpace(tokenMintAddress) Then
            Return (False, "", "", 0D, 0D)
        End If

        Try
            Dim tokenPrograms As String() = {
                SolanaWalletManager.SPL_TOKEN_PROGRAM_ID,
                SolanaWalletManager.TOKEN_2022_PROGRAM_ID
            }

            Dim foundSolVault As String = ""
            Dim foundTokenVault As String = ""
            Dim initSolBal As Decimal = 0D
            Dim initTokBal As Decimal = 0D

            For Each progId As String In tokenPrograms
                Dim payload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getTokenAccountsByOwner"",""params"":[""{pairAddress}"",{{""programId"":""{progId}""}},{{""encoding"":""jsonParsed""}}]}}"
                Dim jsonResp As String = Await _wallet.PostRpcAsync(payload)

                Using doc As JsonDocument = JsonDocument.Parse(jsonResp)
                    Dim resObj As JsonElement = Nothing
                    Dim valArr As JsonElement = Nothing
                    If Not doc.RootElement.TryGetProperty("result", resObj) OrElse Not resObj.TryGetProperty("value", valArr) Then Continue For

                    For Each item As JsonElement In valArr.EnumerateArray()
                        Dim pubkey As String = SolanaWalletManager.GetStr(item, "pubkey")
                        Dim accObj As JsonElement = Nothing
                        Dim dataObj As JsonElement = Nothing
                        Dim parsedObj As JsonElement = Nothing
                        Dim infoObj As JsonElement = Nothing
                        Dim tokAmtObj As JsonElement = Nothing

                        If item.TryGetProperty("account", accObj) AndAlso accObj.TryGetProperty("data", dataObj) AndAlso
                           dataObj.TryGetProperty("parsed", parsedObj) AndAlso parsedObj.TryGetProperty("info", infoObj) Then

                            Dim mintStr As String = SolanaWalletManager.GetStr(infoObj, "mint")
                            Dim uiAmt As Decimal = 0D
                            If infoObj.TryGetProperty("tokenAmount", tokAmtObj) Then
                                Dim uiProp As JsonElement = Nothing
                                If tokAmtObj.TryGetProperty("uiAmount", uiProp) AndAlso uiProp.ValueKind = JsonValueKind.Number Then
                                    uiAmt = uiProp.GetDecimal()
                                End If
                            End If

                            If mintStr.Equals(SolanaWalletManager.SOL_MINT, StringComparison.OrdinalIgnoreCase) AndAlso uiAmt > 0D Then
                                foundSolVault = pubkey
                                initSolBal = uiAmt
                            ElseIf mintStr.Equals(tokenMintAddress, StringComparison.OrdinalIgnoreCase) AndAlso uiAmt > 0D Then
                                foundTokenVault = pubkey
                                initTokBal = uiAmt
                            End If
                        End If
                    Next
                End Using

                If foundSolVault <> "" AndAlso foundTokenVault <> "" Then Exit For
            Next

            If foundSolVault <> "" AndAlso foundTokenVault <> "" AndAlso initSolBal > 0D AndAlso initTokBal > 0D Then
                Return (True, foundSolVault, foundTokenVault, initSolBal, initTokBal)
            End If
        Catch
        End Try

        Return (False, "", "", 0D, 0D)
    End Function

    Private Shared Function GetInt(el As JsonElement, propName As String) As Integer
        Dim p As JsonElement = Nothing
        If el.TryGetProperty(propName, p) AndAlso p.ValueKind = JsonValueKind.Number Then Return p.GetInt32()
        Return 0
    End Function

    Private Shared Function GetNestedDouble(el As JsonElement, parentProp As String, childProp As String) As Double
        Dim parentObj As JsonElement = Nothing
        Dim childObj As JsonElement = Nothing
        If el.TryGetProperty(parentProp, parentObj) AndAlso parentObj.ValueKind = JsonValueKind.Object Then
            If parentObj.TryGetProperty(childProp, childObj) AndAlso childObj.ValueKind = JsonValueKind.Number Then
                Return childObj.GetDouble()
            End If
        End If
        Return 0.0
    End Function
End Class
