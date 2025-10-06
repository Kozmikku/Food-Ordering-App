Imports System.Configuration
Imports BCrypt.Net
Imports System.Net
Imports System.Net.Mail
Imports MySql.Data.MySqlClient

Public Class frmCreateAccount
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
    Dim verificationCode As String = GenerateVerificationCode()
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString

#Region "Email Verification"
    Private Function GenerateVerificationCode() As String
        Dim random As New Random()
        Return random.Next(100000, 1000000).ToString()
    End Function

    Private Sub sendVerificationCode()
        Try
            Dim fromAddress As New MailAddress("noreply@gmail.com", "Manje's Burger Order Application")
            Dim toAddress As New MailAddress(txtEmail.Text)
            Dim subject As String = "Verify your email address"
            Dim body As String = $"Your verification code is: {verificationCode}"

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
            MsgBox("Verification code sent successfully!")
        Catch ex As Exception
            MsgBox("Failed to send verification email: " & ex.Message)
        End Try
    End Sub

    Private Sub checkVerificationCode()
        If txtVerification.Text.Equals(verificationCode, StringComparison.OrdinalIgnoreCase) Then
            If AddUserToDatabase(txtUsername.Text, txtPassword.Text, txtEmail.Text) Then
                MsgBox("Account created successfully!")
                ' Log in the user automatically
                LoggedInUser.UserID = GetUserID(txtUsername.Text)
                LoggedInUser.Username = txtUsername.Text
                frmMainPage.Show()
                Me.Close()
            End If
        Else
            MsgBox("Verification failed!")
        End If
    End Sub
#End Region
#Region "Database Interaction"
    Private Function AddUserToDatabase(username As String, password As String, email As String) As Boolean
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO Users (Username, Password, Email) VALUES (@Username, @Password, @Email)"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hashedPassword As String = BCrypt.Net.BCrypt.HashPassword(password)
                    cmd.Parameters.AddWithValue("@Username", username)
                    cmd.Parameters.AddWithValue("@Password", hashedPassword)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As MySqlException
            MsgBox("Database Error: " & ex.Message)
            Return False
        End Try
    End Function

    Private Function GetUserID(username As String) As Integer
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT UserID FROM Users WHERE Username = @Username"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", username)
                    Dim userID As Object = cmd.ExecuteScalar()
                    Return If(userID IsNot Nothing, Convert.ToInt32(userID), -1)
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Database Error: " & ex.Message)
            Return -1
        End Try
    End Function
#End Region
#Region "Form Features"
    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        Dim maxChars As Integer = 15
        lblUsernameCharCount.Text = $"{txtUsername.Text.Length}/{maxChars}"

        ' Enforce the character limit
        If txtUsername.Text.Length >= maxChars Then
            lblUsernameCharCount.ForeColor = Color.Red
        Else
            lblUsernameCharCount.ForeColor = Color.Black
        End If

        ' Remove any invalid characters (numbers or symbols)
        Dim validText As String = New String(txtUsername.Text.Where(Function(c) Char.IsLetter(c)).ToArray())
        If txtUsername.Text <> validText Then
            txtUsername.Text = validText
            txtUsername.SelectionStart = txtUsername.Text.Length ' Maintain cursor position
        End If
    End Sub

    Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress
        ' Allow only letters (a-z, A-Z) and control characters (e.g., Backspace)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsLetter(e.KeyChar) Then
            e.Handled = True ' Reject invalid input
        End If
    End Sub
    Private Function IsUsernameDuplicate(username As String) As Boolean
        ' Establish database connection
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM users WHERE Username = @Username"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", username)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0 ' Return True if username exists
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking username: " & ex.Message)
                Return True ' Assume duplicate on error to prevent issues
            End Try
        End Using
    End Function

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        Dim strength As String = CheckPasswordStrength(txtPassword.Text)
        lblPasswordStrength.Text = $"Password Strength: {strength}"
        Select Case strength
            Case "Weak"
                lblPasswordStrength.ForeColor = Color.Red
            Case "Medium"
                lblPasswordStrength.ForeColor = Color.Orange
            Case "Strong"
                lblPasswordStrength.ForeColor = Color.Green
        End Select
    End Sub

    Private Function CheckPasswordStrength(password As String) As String
        Dim hasUpperCase = password.Any(Function(c) Char.IsUpper(c))
        Dim hasLowerCase = password.Any(Function(c) Char.IsLower(c))
        Dim hasDigit = password.Any(Function(c) Char.IsDigit(c))
        Dim hasSpecial = password.Any(Function(c) Not Char.IsLetterOrDigit(c))
        Dim lengthCheck = password.Length >= 8

        Dim score As Integer = Convert.ToInt32(hasUpperCase) + Convert.ToInt32(hasLowerCase) + Convert.ToInt32(hasDigit) + Convert.ToInt32(hasSpecial) + Convert.ToInt32(lengthCheck)

        Select Case score
            Case >= 4
                Return "Strong"
            Case 3
                Return "Medium"
            Case Else
                Return "Weak"
        End Select
    End Function
#End Region
#Region "Account Verification"
    Private Function IsEmailRegistered(email As String) As Boolean
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Database Error: " & ex.Message)
            Return False
        End Try
    End Function

    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtEmail.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MsgBox("All fields are required!")
            Return
        End If

        ' Check if email is already registered
        If IsEmailRegistered(txtEmail.Text) Then
            MsgBox("This email is already registered. Redirecting to the login page...")
            frmLoginAccount.Show()
            Me.Hide()
            Return
        End If

        ' Password strength check
        Dim passwordStrength As String = CheckPasswordStrength(txtPassword.Text)
        If passwordStrength = "Weak" Then
            MsgBox("Password is too weak. Please choose a stronger password.")
            Return
        ElseIf passwordStrength = "Medium" Then
            If MessageBox.Show("Your password is medium strength. Do you wish to proceed?", "Confirm Password", MessageBoxButtons.YesNo) = DialogResult.No Then
                Return
            End If
        End If

        ' Email verification workflow
        If btnSignUp.Text = "Sign Up" Then
            sendVerificationCode()
            btnSignUp.Text = "Verify"
            MsgBox("Verification code has been sent to your email.")
        Else
            checkVerificationCode()
        End If
    End Sub
#End Region

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        frmLoginAccount.Show()
        Me.Close()
    End Sub
End Class

Public Class LoggedInUser
    Public Shared UserID As Integer = -1
    Public Shared Username As String = ""
End Class
