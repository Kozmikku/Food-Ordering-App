Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class frmStaffPage
#Region "Drag Form"
    Private isDragging As Boolean = False
    Private startPoint As Point

    ' Handle MouseDown event on the Panel
    Private Sub Panel1_MouseDown(sender As Object, e As MouseEventArgs) Handles Panel1.MouseDown
        ' Enable dragging and store the starting point
        isDragging = True
        startPoint = e.Location
    End Sub

    ' Handle MouseMove event on the Panel
    Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs) Handles Panel1.MouseMove
        If isDragging Then
            ' Calculate the new position of the form
            Dim newX As Integer = Me.Left + (e.X - startPoint.X)
            Dim newY As Integer = Me.Top + (e.Y - startPoint.Y)
            Me.Location = New Point(newX, newY)
        End If
    End Sub

    ' Handle MouseUp event on the Panel
    Private Sub Panel1_MouseUp(sender As Object, e As MouseEventArgs) Handles Panel1.MouseUp
        ' Disable dragging
        isDragging = False
    End Sub
#End Region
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
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString

    ' Load data when the form opens
    Private Sub frmStaffPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserOrders()
    End Sub

    ' Load user and order details into DataGridView
    Private Sub LoadUserOrders()
        Try
            Dim query As String = "SELECT u.UserID, u.UserName, o.OrderID, o.OrderDateTime, o.TotalPrice 
                                   FROM manjeorderapp.Users u
                                   LEFT JOIN manjeorderapp.Orders o ON u.UserID = o.UserID
                                   ORDER BY o.OrderDateTime DESC"

            Dim userOrdersTable As New DataTable()

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(userOrdersTable)
                End Using
            End Using


            dgvStaffView.DataSource = userOrdersTable


            dgvStaffView.Columns("UserID").HeaderText = "User ID"
            dgvStaffView.Columns("UserName").HeaderText = "User Name"
            dgvStaffView.Columns("OrderID").HeaderText = "Order ID"
            dgvStaffView.Columns("OrderDateTime").HeaderText = "Order Date & Time"
            dgvStaffView.Columns("TotalPrice").DefaultCellStyle.Format = "C" ' Format as currency

        Catch ex As Exception
            MessageBox.Show($"Error loading user and order data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Refresh the data on button click
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadUserOrders()
    End Sub

    Private Sub btnUpdateOrder_Click(sender As Object, e As EventArgs) Handles btnUpdateOrder.Click
        Me.Hide()
        frmUpdateStatus.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        frmAccessScreen.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            frmStaffLogin.Show()
            Me.Close()
        End If
    End Sub
End Class
