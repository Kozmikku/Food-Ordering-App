Imports System.Configuration
Imports MySql.Data.MySqlClient
Imports BCrypt.Net
Imports System.Net
Imports System.Net.Mail
Imports Microsoft.VisualBasic.ApplicationServices
Imports Mysqlx.XDevAPI.Common
Public Class frmLoginAccount
#Region "Custom Control Box"
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to proceed", "Exit Application", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
        frmAccessScreen.Show()
    End Sub
#End Region
#Region "UserLogin"
    Public Function LoginUser(username As String, password As String) As (String, Integer)
        Dim conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
        Dim query As String = "SELECT UserID, Password FROM Users WHERE Username = @Username"
        Try
            conn.Open()
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Username", username)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim dbPassword As String = reader("Password").ToString()
                Dim userID As Integer = Convert.ToInt32(reader("UserID"))

                ' Verify the password
                If BCrypt.Net.BCrypt.Verify(password, dbPassword) Then
                    Return ("Login Successful", userID)
                Else
                    Return ("Wrong Password", -1)
                End If
            Else
                Return ("Wrong Username", -1)
            End If
        Catch ex As MySqlException
            Return ("Database Error: " & ex.Message, -1)
        Finally
            conn.Close()
        End Try
    End Function

    Public Function VerifyPassword(plainPassword As String, hashedPassword As String) As Boolean
        Try
            Return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword)
        Catch ex As Exception
            MessageBox.Show("Error during password verification: " & ex.Message)
            Return False
        End Try
    End Function

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text

        Dim loginResult As (Result As String, UserID As Integer) = LoginUser(username, password)

        If loginResult.Result = "Login Successful" Then
            LoggedInUser.UserID = loginResult.UserID
            MessageBox.Show("Welcome!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            frmMainPage.Show()
            Me.Close()
        Else
            MessageBox.Show(loginResult.Result, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
#End Region
#Region "Forgot Password"
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim email As String = InputBox("Enter your registered email:", "Forgot Password")
        If String.IsNullOrWhiteSpace(email) Then
            MsgBox("Email is required!")
            Return
        End If

        Dim resetCode As String = GenerateResetCode()
        Try
            Using conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
                conn.Open()
                ' Store the reset code in the database for the given email
                Dim query As String = "UPDATE Users SET ResetCode = @ResetCode WHERE Email = @Email"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ResetCode", resetCode)
                    cmd.Parameters.AddWithValue("@Email", email)
                    If cmd.ExecuteNonQuery() > 0 Then
                        MsgBox("A reset code has been sent to your email.")
                        SendResetCodeEmail(email, resetCode)
                        PromptForResetCode(email) ' Prompt user to enter the reset code
                    Else
                        MsgBox("Email not found.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message)
        End Try
    End Sub
    Private Sub PromptForResetCode(email As String)
        Dim enteredCode As String = InputBox("Enter the reset code sent to your email:", "Reset Code")
        If String.IsNullOrWhiteSpace(enteredCode) Then
            MsgBox("Reset code is required!")
            Return
        End If

        Try
            Using conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
                conn.Open()
                ' Verify the reset code matches
                Dim query As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND ResetCode = @ResetCode"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@ResetCode", enteredCode)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If count > 0 Then
                        ' Reset code is valid, allow user to set a new password
                        SetNewPassword(email)
                    Else
                        MsgBox("Invalid reset code. Please try again.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message)
        End Try
    End Sub
    Private Sub SetNewPassword(email As String)
        Dim newPassword As String = InputBox("Enter your new password:", "New Password")
        If String.IsNullOrWhiteSpace(newPassword) Then
            MsgBox("Password cannot be empty!")
            Return
        End If

        Dim hashedPassword As String = BCrypt.Net.BCrypt.HashPassword(newPassword)
        Try
            Using conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
                conn.Open()
                ' Update the password in the database
                Dim query As String = "UPDATE Users SET Password = @Password, ResetCode = NULL WHERE Email = @Email"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)
                    cmd.Parameters.AddWithValue("@Email", email)
                    If cmd.ExecuteNonQuery() > 0 Then
                        MsgBox("Your password has been successfully updated!")
                    Else
                        MsgBox("Failed to update password. Please try again.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message)
        End Try
    End Sub
    Private Function GenerateResetCode() As String
        Dim random As New Random()
        Return random.Next(100000, 999999).ToString() ' 6-digit reset code
    End Function

    Private Sub SendResetCodeEmail(email As String, resetCode As String)
        Try
            Dim fromAddress As New MailAddress("noreply@gmail.com", "Manje's Burger Order Application")
            Dim toAddress As New MailAddress(email)
            Dim subject As String = "Password Reset Code"
            Dim body As String = $"Your password reset code is: {resetCode}"

            Dim smtp As New SmtpClient() With {
                .Host = "smtp.gmail.com",
                .Port = 587,
                .EnableSsl = True,
                .Credentials = New NetworkCredential("manje.on.the.go@gmail.com", "davy vynn jihb rehx")
            }
            Dim message As New MailMessage(fromAddress, toAddress) With {
                .Subject = subject,
                .Body = body
            }

            smtp.Send(message)
        Catch ex As Exception
            MsgBox("Failed to send reset code: " & ex.Message)
        End Try
    End Sub
#End Region
End Class