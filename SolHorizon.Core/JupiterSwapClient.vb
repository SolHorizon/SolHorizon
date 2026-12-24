Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports Solnet.Wallet

Public Class JupiterSwapClient
    Public Const JUPITER_REFERRAL_ACCOUNT As String = "J2Rcz8hzZ9NzHg4FkeLXuFpMJ59MdZvCAwJ6c7G69pbe"
    Public Const JUPITER_FEE_BPS As Integer = 100

    Private ReadOnly _http As HttpClient
    Private ReadOnly _wallet As SolanaWalletManager
    Private ReadOnly _jupApiLock As New SemaphoreSlim(1, 1)
    Private _lastJupCallUtc As DateTimeOffset = DateTimeOffset.MinValue
    Private _resolvedWsolFeeAccount As String = ""

    Public Sub New(httpClient As HttpClient, walletManager As SolanaWalletManager)
        _http = httpClient
        _wallet = walletManager
    End Sub

    Public Sub ResetCachedFeeAccount()
        _resolvedWsolFeeAccount = ""
    End Sub

    Public Async Function ResolveStandardWsolFeeAccountAsync() As Task(Of String)
        If Not String.IsNullOrWhiteSpace(_resolvedWsolFeeAccount) Then Return _resolvedWsolFeeAccount
        Dim cfgAddr As String = JUPITER_REFERRAL_ACCOUNT.Trim()
        If String.IsNullOrWhiteSpace(cfgAddr) OrElse cfgAddr.StartsWith("PASTE_") OrElse cfgAddr = SolanaWalletManager.SOL_MINT Then Return ""

        Try
            Dim tokPayload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getTokenAccountsByOwner"",""params"":[""{cfgAddr}"",{{""mint"":""{SolanaWalletManager.SOL_MINT}""}},{{""encoding"":""jsonParsed""}}]}}"
            Dim tokResp As String = Await _wallet.PostRpcAsync(tokPayload)
            Using doc As JsonDocument = JsonDocument.Parse(tokResp)
                Dim resObj As JsonElement = Nothing
                Dim valArr As JsonElement = Nothing
                If doc.RootElement.TryGetProperty("result", resObj) AndAlso resObj.TryGetProperty("value", valArr) AndAlso valArr.GetArrayLength() > 0 Then
                    Dim pubkey As String = SolanaWalletManager.GetStr(valArr(0), "pubkey")
                    If pubkey <> "" Then
                        _resolvedWsolFeeAccount = pubkey
                        Return _resolvedWsolFeeAccount
                    End If
                End If
            End Using
        Catch
        End Try
        Return ""
    End Function

    Public Async Function ExecuteSwapAsync(
        inputMint As String,
        outputMint As String,
        amountRaw As ULong,
        slippageBps As Integer,
        priorityFeeSol As Decimal,
        Optional resolvedFeeAccount As String = "") As Task(Of (Success As Boolean, OutAmountRaw As ULong, TxSignature As String, ErrorMsg As String))

        If _wallet.BurnerAccount Is Nothing Then
            Return (False, 0UL, "", "Burner wallet not initialized")
        End If

        Dim sig As String = ""
        Dim outAmt As ULong = 0UL

        Await _jupApiLock.WaitAsync()
        Try
            Dim elapsedMs As Double = (DateTimeOffset.UtcNow - _lastJupCallUtc).TotalMilliseconds
            If elapsedMs < 1100 Then
                Await Task.Delay(CInt(Math.Ceiling(1100 - elapsedMs)))
            End If
            _lastJupCallUtc = DateTimeOffset.UtcNow

            Dim isSolOut As Boolean = outputMint.Equals(SolanaWalletManager.SOL_MINT, StringComparison.OrdinalIgnoreCase)
            Dim useFee As Boolean = (isSolOut AndAlso JUPITER_FEE_BPS > 0 AndAlso Not String.IsNullOrWhiteSpace(resolvedFeeAccount))
            Dim feeQueryParam As String = If(useFee, $"&platformFeeBps={JUPITER_FEE_BPS}", "")

            Dim jupHost As String = "lite-api.jup.ag"
            Dim quoteUrl As String = $"https://{jupHost}/swap/v1/quote?inputMint={inputMint}&outputMint={outputMint}&amount={amountRaw}&slippageBps={slippageBps}{feeQueryParam}"

            Dim quoteJson As String = ""
            Using qRes As HttpResponseMessage = Await _http.GetAsync(quoteUrl)
                quoteJson = Await qRes.Content.ReadAsStringAsync()
                If Not qRes.IsSuccessStatusCode Then
                    Return (False, 0UL, "", $"Quote HTTP {CInt(qRes.StatusCode)}: {quoteJson.Substring(0, Math.Min(80, quoteJson.Length))}")
                End If
            End Using

            Using qDoc As JsonDocument = JsonDocument.Parse(quoteJson)
                Dim outStr As String = SolanaWalletManager.GetStr(qDoc.RootElement, "outAmount")
                ULong.TryParse(outStr, outAmt)
            End Using

            Dim feeJsonField As String = If(useFee, $",""feeAccount"":""{resolvedFeeAccount.Trim()}""", "")
            Dim prioLamports As ULong = CULng(Math.Clamp(Math.Round(priorityFeeSol * 1000000000D), 10000D, 50000000D))
            Dim swapBody As String = $"{{""quoteResponse"":{quoteJson},""userPublicKey"":""{_wallet.BurnerAccount.PublicKey}""{feeJsonField},""wrapAndUnwrapSol"":true,""dynamicComputeUnitLimit"":true,""prioritizationFeeLamports"":{prioLamports}}}"
            Dim swapUrl As String = $"https://{jupHost}/swap/v1/swap"

            Dim swapTxBase64 As String = ""
            Using content As New StringContent(swapBody, Encoding.UTF8, "application/json")
                Using sRes As HttpResponseMessage = Await _http.PostAsync(swapUrl, content)
                    Dim sRespText As String = Await sRes.Content.ReadAsStringAsync()
                    If Not sRes.IsSuccessStatusCode Then
                        Return (False, 0UL, "", $"Swap HTTP {CInt(sRes.StatusCode)}: {sRespText.Substring(0, Math.Min(80, sRespText.Length))}")
                    End If
                    Using sDoc As JsonDocument = JsonDocument.Parse(sRespText)
                        swapTxBase64 = SolanaWalletManager.GetStr(sDoc.RootElement, "swapTransaction")
                    End Using
                End Using
            End Using

            If String.IsNullOrWhiteSpace(swapTxBase64) Then
                Return (False, 0UL, "", "Empty swapTransaction")
            End If

            Dim rawTxBytes As Byte() = Convert.FromBase64String(swapTxBase64)
            Dim signedTxBase64 As String = SignSerializedSolanaTransaction(rawTxBytes, _wallet.BurnerAccount)

            Dim sendPayload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""sendTransaction"",""params"":[""{signedTxBase64}"",{{""encoding"":""base64"",""skipPreflight"":true,""maxRetries"":3}}]}}"
            Dim sendResp As String = Await _wallet.PostRpcAsync(sendPayload)

            Using sendDoc As JsonDocument = JsonDocument.Parse(sendResp)
                Dim errObj As JsonElement = Nothing
                If sendDoc.RootElement.TryGetProperty("error", errObj) Then
                    Return (False, 0UL, "", errObj.ToString())
                End If
                sig = SolanaWalletManager.GetStr(sendDoc.RootElement, "result")
                If String.IsNullOrWhiteSpace(sig) Then
                    Return (False, 0UL, "", "No signature returned")
                End If
            End Using
        Catch ex As Exception
            Return (False, 0UL, "", ex.Message)
        Finally
            _jupApiLock.Release()
        End Try

        Dim conf = Await WaitForTransactionConfirmedAsync(sig, 15)
        If Not conf.Confirmed Then
            Return (False, 0UL, sig, conf.ErrMsg)
        End If
        Return (True, outAmt, sig, "")
    End Function

    Public Async Function WaitForTransactionConfirmedAsync(signature As String, Optional timeoutSeconds As Integer = 15) As Task(Of (Confirmed As Boolean, ErrMsg As String))
        Dim deadline As DateTimeOffset = DateTimeOffset.UtcNow.AddSeconds(timeoutSeconds)
        While DateTimeOffset.UtcNow < deadline
            Try
                Dim payload As String = $"{{""jsonrpc"":""2.0"",""id"":1,""method"":""getSignatureStatuses"",""params"":[[""{signature}""],{{""searchTransactionHistory"":false}}]}}"
                Dim resp As String = Await _wallet.PostRpcAsync(payload)
                Using doc As JsonDocument = JsonDocument.Parse(resp)
                    Dim resObj As JsonElement = Nothing
                    Dim valArr As JsonElement = Nothing
                    If doc.RootElement.TryGetProperty("result", resObj) AndAlso resObj.TryGetProperty("value", valArr) AndAlso valArr.GetArrayLength() > 0 Then
                        Dim statusEl As JsonElement = valArr(0)
                        If statusEl.ValueKind = JsonValueKind.Object Then
                            Dim errEl As JsonElement = Nothing
                            If statusEl.TryGetProperty("err", errEl) AndAlso errEl.ValueKind <> JsonValueKind.Null Then
                                Return (False, $"On-chain tx failed: {errEl}")
                            End If
                            Dim confStatus As String = SolanaWalletManager.GetStr(statusEl, "confirmationStatus")
                            If confStatus = "confirmed" OrElse confStatus = "finalized" Then
                                Return (True, "")
                            End If
                        End If
                    End If
                End Using
            Catch
            End Try
            Await Task.Delay(1000)
        End While
        Return (False, "Tx confirmation timeout (15s)")
    End Function

    Public Shared Function SignSerializedSolanaTransaction(txBytes As Byte(), signer As Account) As String
        Dim numSigs As Integer = txBytes(0)
        Dim msgOffset As Integer = 1 + (numSigs * 64)
        Dim messageBytes As Byte() = txBytes.Skip(msgOffset).ToArray()
        Dim sigBytes As Byte() = signer.Sign(messageBytes)

        Dim signedTx As Byte() = CType(txBytes.Clone(), Byte())
        Array.Copy(sigBytes, 0, signedTx, 1, 64)
        Return Convert.ToBase64String(signedTx)
    End Function
End Class
