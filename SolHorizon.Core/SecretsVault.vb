Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json

Public Class UserSecretsConfig
    Public Property RpcUrl As String = ""
    Public Property GeminiKey As String = ""
    Public Property BurnerPrivKey As String = ""
    Public Property HeliusWssUrl As String = ""
End Class

Public NotInheritable Class SecretsVault
    Private Sub New()
    End Sub

    Public Shared ReadOnly Property SecretsFolder As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SolHorizon")

    Public Shared ReadOnly Property SecretsFilePath As String = Path.Combine(SecretsFolder, "user_secrets.dat")

    Public Shared Function LoadSecrets() As UserSecretsConfig
        Try
            If File.Exists(SecretsFilePath) Then
                Dim encryptedBytes As Byte() = File.ReadAllBytes(SecretsFilePath)
                Dim plainBytes As Byte() = ProtectedData.Unprotect(encryptedBytes, Nothing, DataProtectionScope.CurrentUser)
                Dim json As String = Encoding.UTF8.GetString(plainBytes)
                Dim cfg = JsonSerializer.Deserialize(Of UserSecretsConfig)(json)
                If cfg IsNot Nothing Then Return cfg
            End If
        Catch
        End Try

        Return New UserSecretsConfig()
    End Function

    Public Shared Sub SaveSecrets(cfg As UserSecretsConfig)
        Directory.CreateDirectory(SecretsFolder)
        Dim json As String = JsonSerializer.Serialize(cfg)
        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(json)
        Dim encryptedBytes As Byte() = ProtectedData.Protect(plainBytes, Nothing, DataProtectionScope.CurrentUser)
        File.WriteAllBytes(SecretsFilePath, encryptedBytes)
    End Sub
End Class
