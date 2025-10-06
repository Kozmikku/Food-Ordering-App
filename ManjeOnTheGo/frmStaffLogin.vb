Imports System.Configuration
Imports MySql.Data.MySqlClient
Imports BCrypt.Net
Public Class frmStaffLogin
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
        frmAccessScreen.Show()
        Me.Close()
    End Sub
#End Region
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim staffID As String = txtStaffID.Text
        Dim password As String = txtPassword.Text

        ' Validate inputs
        If String.IsNullOrWhiteSpace(staffID) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("Please enter both Staff ID and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
                conn.Open()

                ' Query to retrieve hashed password for the given StaffID
                Dim query As String = "SELECT Password FROM Staff WHERE StaffID = @StaffID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StaffID", staffID)
                    Dim dbPassword As String = Convert.ToString(cmd.ExecuteScalar())

                    ' Check if password matches
                    If Not String.IsNullOrEmpty(dbPassword) AndAlso BCrypt.Net.BCrypt.Verify(password, dbPassword) Then
                        MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        frmStaffPage.Show()
                        Me.Close()
                        ' Redirect to staff dashboard or functionality
                    Else
                        MessageBox.Show("Invalid Staff ID or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class