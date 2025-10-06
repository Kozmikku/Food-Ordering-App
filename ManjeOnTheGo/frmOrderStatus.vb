Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class frmOrderStatus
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
        Me.Hide()
        frmMainPage.Show()
    End Sub
#End Region
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString
    Dim currentUserId As Integer = LoggedInUser.UserID

    ' Load the order status and details
    Private Sub frmOrderStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOrderStatusAndDetails()
    End Sub

    ' Load order status and details
    Private Sub LoadOrderStatusAndDetails()
        Try
            ' Step 1: Fetch the most recent order status
            Dim orderStatus As String = ""
            Dim queryStatus As String = "SELECT Status FROM manjeorderapp.Orders WHERE UserID = @UserID ORDER BY OrderDateTime DESC LIMIT 1"

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(queryStatus, conn)
                    cmd.Parameters.AddWithValue("@UserID", currentUserId)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        orderStatus = result.ToString()
                    Else
                        dgvOrderDetails.DataSource = Nothing
                        Return
                    End If
                End Using
            End Using

            ' Step 2: Fetch the details of the most recent order, including Status
            Dim queryDetails As String = "SELECT p.ProductName, o.Quantity, o.TotalPrice, o.OrderDateTime, o.Status " &
                                     "FROM manjeorderapp.Orders o " &
                                     "JOIN manjeorderapp.Products p ON o.ProductID = p.ProductID " &
                                     "WHERE o.UserID = @UserID " &
                                     "ORDER BY o.OrderDateTime DESC"

            Dim orderTable As New DataTable()

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(queryDetails, conn)
                    cmd.Parameters.AddWithValue("@UserID", currentUserId)
                    Dim adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(orderTable)
                End Using
            End Using

            ' Bind the order details to the DataGridView
            dgvOrderDetails.DataSource = orderTable

            ' Format DataGridView
            dgvOrderDetails.Columns("OrderDateTime").HeaderText = "Order Date & Time"
            dgvOrderDetails.Columns("TotalPrice").DefaultCellStyle.Format = "C" ' Format as currency

            ' Set Status column as read-only
            If dgvOrderDetails.Columns.Contains("Status") Then
                dgvOrderDetails.Columns("Status").ReadOnly = True
                dgvOrderDetails.Columns("Status").HeaderText = "Order Status"
            End If

        Catch ex As Exception
            MessageBox.Show($"Error loading order status or details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Refresh status and order details when the user clicks the Refresh button
    Private Sub btnRefreshStatus_Click(sender As Object, e As EventArgs) Handles btnRefreshStatus.Click
        LoadOrderStatusAndDetails()
    End Sub
End Class