Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports Solnet.Rpc
Imports Solnet.Rpc.Builders
Imports Solnet.Rpc.Models
Imports Solnet.Rpc.Types
Imports Solnet.Wallet
Imports Solnet.Wallet.Utilities

Public Class SolanaWalletManager
    Public Const SOL_MINT As String = "So11111111111111111111111111111111111111112"
    Public Const USDC_MINT As String = "EPjFWdd5AufqSSqeM2qN1xzybapC8G4wEGGkZwyTDt1v"
    Public Const SPL_TOKEN_PROGRAM_ID As String = "TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA"
    Public Const TOKEN_2022_PROGRAM_ID As String = "TokenzQdBNbLqP5VEhdkAS6EPFLC1PHnBqCXEpPxuEb"

    Private ReadOnly _http As HttpClient
    Public Property RpcUrl As String = ""
    Public Property BurnerAccount As Account = Nothing
    Public Property SolRpc As IRpcClient = Nothing
    Public Property LiveSolBalance As Decimal = 0D

    Public Sub New(httpClient As HttpClient)
        _http = httpClient
    End Sub

    Public Function Initialize(rpcUrl As String, rawBurnerKey As String, ByRef statusMessage As String) As Boolean
        Me.RpcUrl = If(rpcUrl, "").Trim()
        Me.BurnerAccount = Nothing
        Me.SolRpc = Nothing
        Me.LiveSolBalance = 0D
        statusMessage = ""

        Try
            If Not String.IsNullOrWhiteSpace(Me.RpcUrl) Then
                Me.SolRpc = ClientFactory.GetClient(Me.RpcUrl)
            End If

            Dim cleanKey As String = If(rawBurnerKey, "").Trim()
            If Not String.IsNullOrWhiteSpace(cleanKey) Then
                Dim keyBytes As Byte()
                If cleanKey.StartsWith("[") AndAlso cleanKey.EndsWith("]") Then
                    keyBytes = JsonSerializer.Deserialize(Of Byte())(cleanKey)
                Else
                    keyBytes = Encoders.Base58.DecodeData(cleanKey)
                End If

                If keyBytes.Length = 64 Then
                    Me.BurnerAccount = New Account(keyBytes, keyBytes.Skip(32).Take(32).ToArray())
                ElseIf keyBytes.Length = 32 Then
                    Dim w As New Wallet(keyBytes)
                    Me.BurnerAccount = w.Account
                Else
                    statusMessage = $"Whoa—burner key byte length looks funky ({keyBytes.Length} bytes)!"
                    Return False
                End If
            End If

            Return True
        Catch ex As Exception
            statusMessage = "Burner wallet hiccup: " & ex.Message
            Return False
        End Try
    End Function

    Public Async Function PostRpcAsync(jsonPayload As String) As Task(Of String)
        Using content As New StringContent(jsonPayload, Encoding.UTF8, "application/json")
            Using res As HttpResponseMessage = Await _http.PostAsync(RpcUrl, content)
                Dim body As String = Await res.Content.ReadAsStringAsync()
                If Not res.IsSuccessStatusCode Then
                    Throw New Exception($"RPC HTTP {CInt(res.StatusCode)}: {body}")
                End If
                Return body
            End Using
        End Using
    End Function

    Public Async Function RefreshSolBalanceAsync() As Task(Of Decimal)
        If BurnerAccount Is Nothing OrElse String.IsNullOrWhiteSpace(RpcUrl) Then Return LiveSolBalance
        Try
            Dim payload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getBalance"",""params"":[""{BurnerAccount.PublicKey}"",{{""commitment"":""confirmed""}}]}}"
            Dim resp As String = Await PostRpcAsync(payload)
            Using doc As JsonDocument = JsonDocument.Parse(resp)
                Dim resObj As JsonElement = Nothing
                Dim valProp As JsonElement = Nothing
                If doc.RootElement.TryGetProperty("result", resObj) AndAlso
                   resObj.TryGetProperty("value", valProp) AndAlso
                   valProp.ValueKind = JsonValueKind.Number Then
                    LiveSolBalance = CDec(valProp.GetUInt64()) / 1000000000D
                End If
            End Using
        Catch
        End Try
        Return LiveSolBalance
    End Function

    Public Async Function GetTokenBalanceAsync(mintAddress As String) As Task(Of (TokenAccountPubkey As String, OwnerProgramId As String, RawAmount As ULong, UiAmount As Decimal))
        If BurnerAccount Is Nothing Then Return ("", "", 0UL, 0D)
        Try
            Dim payload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getTokenAccountsByOwner"",""params"":[""{BurnerAccount.PublicKey}"",{{""mint"":""{mintAddress}""}},{{""encoding"":""jsonParsed""}}]}}"
            Dim resp As String = Await PostRpcAsync(payload)
            Using doc As JsonDocument = JsonDocument.Parse(resp)
                Dim resObj As JsonElement = Nothing
                Dim valArr As JsonElement = Nothing
                If doc.RootElement.TryGetProperty("result", resObj) AndAlso resObj.TryGetProperty("value", valArr) Then
                    For Each item As JsonElement In valArr.EnumerateArray()
                        Dim pubkey As String = GetStr(item, "pubkey")
                        Dim accObj As JsonElement = Nothing
                        Dim dataObj As JsonElement = Nothing
                        Dim parsedObj As JsonElement = Nothing
                        Dim infoObj As JsonElement = Nothing
                        Dim tokAmtObj As JsonElement = Nothing
                        If item.TryGetProperty("account", accObj) Then
                            Dim ownerProg As String = GetStr(accObj, "owner")
                            If accObj.TryGetProperty("data", dataObj) AndAlso
                               dataObj.TryGetProperty("parsed", parsedObj) AndAlso
                               parsedObj.TryGetProperty("info", infoObj) AndAlso
                               infoObj.TryGetProperty("tokenAmount", tokAmtObj) Then

                                Dim rawStr As String = GetStr(tokAmtObj, "amount")
                                Dim rawVal As ULong = 0UL
                                ULong.TryParse(rawStr, rawVal)
                                Dim uiVal As Decimal = 0D
                                Dim uiProp As JsonElement = Nothing
                                If tokAmtObj.TryGetProperty("uiAmount", uiProp) AndAlso uiProp.ValueKind = JsonValueKind.Number Then
                                    uiVal = uiProp.GetDecimal()
                                End If
                                Return (pubkey, ownerProg, rawVal, uiVal)
                            End If
                        End If
                    Next
                End If
            End Using
        Catch
        End Try
        Return ("", "", 0UL, 0D)
    End Function

    Public Async Function CloseEmptyTokenAccountAsync(tokenAccountPubkey As String, Optional tokenProgramId As String = SPL_TOKEN_PROGRAM_ID) As Task
        If SolRpc Is Nothing OrElse BurnerAccount Is Nothing Then Return
        If String.IsNullOrWhiteSpace(tokenProgramId) Then tokenProgramId = SPL_TOKEN_PROGRAM_ID
        Try
            Dim bhRes = Await SolRpc.GetLatestBlockHashAsync(Commitment.Confirmed)
            If Not bhRes.WasSuccessful OrElse bhRes.Result Is Nothing Then Return

            Dim closeIx As New TransactionInstruction With {
                .ProgramId = New PublicKey(tokenProgramId).KeyBytes,
                .Keys = New List(Of AccountMeta) From {
                    AccountMeta.Writable(New PublicKey(tokenAccountPubkey), False),
                    AccountMeta.Writable(BurnerAccount.PublicKey, False),
                    AccountMeta.ReadOnly(BurnerAccount.PublicKey, True)
                },
                .Data = New Byte() {9}
            }

            Dim txBuilder As New TransactionBuilder()
            txBuilder.SetRecentBlockHash(bhRes.Result.Value.Blockhash)
            txBuilder.SetFeePayer(BurnerAccount.PublicKey)
            txBuilder.AddInstruction(closeIx)

            Dim signedBytes As Byte() = txBuilder.Build(BurnerAccount)
            Await SolRpc.SendTransactionAsync(signedBytes, skipPreflight:=True)
        Catch
        End Try
    End Function

    Public Async Function ReclaimAllEmptyRentAsync() As Task(Of Integer)
        If BurnerAccount Is Nothing OrElse SolRpc Is Nothing Then Return 0
        Dim closedCount As Integer = 0
        Try
            Dim tokenPrograms As String() = {SPL_TOKEN_PROGRAM_ID, TOKEN_2022_PROGRAM_ID}

            For Each progId As String In tokenPrograms
                Dim payload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getTokenAccountsByOwner"",""params"":[""{BurnerAccount.PublicKey}"",{{""programId"":""{progId}""}},{{""encoding"":""jsonParsed""}}]}}"
                Dim resp As String = Await PostRpcAsync(payload)
                Using doc As JsonDocument = JsonDocument.Parse(resp)
                    Dim resObj As JsonElement = Nothing
                    Dim valArr As JsonElement = Nothing
                    If doc.RootElement.TryGetProperty("result", resObj) AndAlso resObj.TryGetProperty("value", valArr) Then
                        For Each item As JsonElement In valArr.EnumerateArray()
                            Dim pubkey As String = GetStr(item, "pubkey")
                            Dim accObj As JsonElement = Nothing
                            Dim dataObj As JsonElement = Nothing
                            Dim parsedObj As JsonElement = Nothing
                            Dim infoObj As JsonElement = Nothing
                            Dim tokAmtObj As JsonElement = Nothing
                            If item.TryGetProperty("account", accObj) AndAlso accObj.TryGetProperty("data", dataObj) AndAlso
                               dataObj.TryGetProperty("parsed", parsedObj) AndAlso parsedObj.TryGetProperty("info", infoObj) AndAlso
                               infoObj.TryGetProperty("tokenAmount", tokAmtObj) Then
                                Dim itemMint As String = GetStr(infoObj, "mint")
                                Dim rawStr As String = GetStr(tokAmtObj, "amount")
                                If rawStr = "0" AndAlso pubkey <> "" AndAlso Not itemMint.Equals(SOL_MINT, StringComparison.OrdinalIgnoreCase) Then
                                    Await CloseEmptyTokenAccountAsync(pubkey, progId)
                                    closedCount += 1
                                End If
                            End If
                        Next
                    End If
                End Using
            Next

            If closedCount > 0 Then
                Await Task.Delay(2500)
                Await RefreshSolBalanceAsync()
            End If
        Catch
        End Try
        Return closedCount
    End Function

    Friend Shared Function GetStr(el As JsonElement, propName As String) As String
        Dim p As JsonElement = Nothing
        If el.TryGetProperty(propName, p) AndAlso p.ValueKind = JsonValueKind.String Then Return If(p.GetString(), "")
        Return ""
    End Function
End Class
