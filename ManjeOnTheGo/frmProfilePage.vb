Imports MySql.Data.MySqlClient
Imports System.Configuration
Imports System.IO

Public Class frmProfilePage
    Private isEditMode As Boolean = False ' Tracks whether we are in edit mode

    Private Sub frmProfilePage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserProfile()
        ToggleEditMode(False) ' Initially set to view mode
    End Sub

    Private Sub LoadUserProfile()
        Dim conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
        Dim query As String = "SELECT Username, Email, ProfilePicture FROM Users WHERE UserID = @UserID"
        Try
            conn.Open()
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@UserID", LoggedInUser.UserID)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                ' Populate the textboxes with user data
                txtUsername.Text = reader("Username").ToString()
                txtEmail.Text = reader("Email").ToString()

                ' Load profile picture if it exists
                If Not IsDBNull(reader("ProfilePicture")) Then
                    Dim imgData As Byte() = CType(reader("ProfilePicture"), Byte())
                    Using ms As New MemoryStream(imgData)
                        picProfile.Image = Image.FromStream(ms)
                    End Using
                Else
                    picProfile.Image = Nothing ' Handle if no picture is present
                End If
            Else
                MsgBox("No user data found.", MsgBoxStyle.Exclamation, "Error")
            End If
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        Finally
            conn.Close()
        End Try
    End Sub

    ' Enable/disable edit mode for textboxes
    Private Sub ToggleEditMode(enableEdit As Boolean)
        txtUsername.ReadOnly = Not enableEdit
        txtEmail.ReadOnly = Not enableEdit
        txtPassword.ReadOnly = Not enableEdit
        txtPassword.Enabled = enableEdit ' Only enable password for editing in edit mode
        btnEditSave.Text = If(enableEdit, "Save Changes", "Edit Profile") ' Change button text based on mode
        isEditMode = enableEdit
    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click
        If Not isEditMode Then
            ' Enter Edit Mode
            ToggleEditMode(True)
            txtPassword.Clear() ' Allow the user to set a new password, but keep it blank initially
        Else
            ' Save Changes
            Dim newUsername As String = txtUsername.Text
            Dim newEmail As String = txtEmail.Text
            Dim newPassword As String = txtPassword.Text.Trim() ' Optional new password

            If String.IsNullOrWhiteSpace(newUsername) OrElse String.IsNullOrWhiteSpace(newEmail) Then
                MsgBox("Username and Email cannot be empty.", MsgBoxStyle.Exclamation, "Validation Error")
                Return
            End If

            Dim conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
            Try
                conn.Open()
                Dim query As String = "UPDATE Users SET Username = @Username, Email = @Email" &
                                      If(String.IsNullOrWhiteSpace(newPassword), "", ", Password = @Password") &
                                      " WHERE UserID = @UserID"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", newUsername)
                    cmd.Parameters.AddWithValue("@Email", newEmail)
                    cmd.Parameters.AddWithValue("@UserID", LoggedInUser.UserID)

                    If Not String.IsNullOrWhiteSpace(newPassword) Then
                        Dim hashedPassword As String = BCrypt.Net.BCrypt.HashPassword(newPassword)
                        cmd.Parameters.AddWithValue("@Password", hashedPassword)
                    End If

                    If cmd.ExecuteNonQuery() > 0 Then
                        MsgBox("Profile updated successfully!", MsgBoxStyle.Information, "Success")
                        ToggleEditMode(False) ' Return to view mode
                    Else
                        MsgBox("Failed to update profile. Please try again.", MsgBoxStyle.Exclamation, "Error")
                    End If
                End Using
            Catch ex As Exception
                MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Finally
                conn.Close()
            End Try
        End If
    End Sub
    Private Sub btnChangePhoto_Click(sender As Object, e As EventArgs) Handles btnChangePhoto.Click
        Dim openFileDialog As New OpenFileDialog() With {
        .Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
        .Title = "Select Profile Picture"
    }

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Dim imgPath As String = openFileDialog.FileName
            Dim imgData As Byte() = File.ReadAllBytes(imgPath)

            Try
                Using conn As New MySqlConnection(ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
                    conn.Open()
                    Dim query As String = "UPDATE Users SET ProfilePicture = @ProfilePicture WHERE UserID = @UserID"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@ProfilePicture", imgData)
                        cmd.Parameters.AddWithValue("@UserID", LoggedInUser.UserID)
                        If cmd.ExecuteNonQuery() > 0 Then
                            MsgBox("Profile picture updated successfully!", MsgBoxStyle.Information, "Success")
                            ' Refresh the profile picture
                            Using ms As New MemoryStream(imgData)
                                picProfile.Image = Image.FromStream(ms)
                            End Using
                        Else
                            MsgBox("Failed to update profile picture.", MsgBoxStyle.Exclamation, "Error")
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            End Try
        End If
    End Sub
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            frmLoginAccount.Show()
            frmMainPage.Close()
        End If
    End Sub
End Class