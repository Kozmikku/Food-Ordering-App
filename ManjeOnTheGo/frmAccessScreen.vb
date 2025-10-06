Imports System.Configuration
Imports MySql.Data.MySqlClient
Public Class frmAccessScreen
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
#End Region
#Region "MySQL Connection"
    Public Class DatabaseConnection
        ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString

        Public Function Connect() As MySqlConnection
            Dim conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                MessageBox.Show("Connection successful!", "MySQL Database")
                Return conn
            Catch ex As MySqlException
                MessageBox.Show("Error: " & ex.Message)
                Return Nothing
            End Try
        End Function
    End Class
    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        Dim db As New DatabaseConnection()
        Dim connection = db.Connect()
    End Sub
#End Region
    Private Sub btnCreateAccount_Click(sender As Object, e As EventArgs) Handles btnCreateAccount.Click
        frmCreateAccount.Show()
        Me.Hide()
    End Sub

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        frmLoginAccount.Show()
        Me.Hide()
    End Sub

    Private Sub btnStaffLogin_Click(sender As Object, e As EventArgs) Handles btnStaffLogin.Click
        frmStaffLogin.Show()
        Me.Hide()
    End Sub

End Class
