Imports ManjeOnTheGo.frmLoginAccount
Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class frmCartPage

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
        frmOrderMenu.Show()
    End Sub
#End Region
    ' Database connection string
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString

    ' Current UserID Login
    Dim currentUserId As Integer = LoggedInUser.UserID

    ' Load Cart Data
    Public Sub LoadCart()
        Try
            Dim query As String = "SELECT c.CartID, p.ProductName, p.Price AS UnitPrice, c.Quantity, c.TotalPrice " &
                                  "FROM manjeorderapp.Cart c " &
                                  "JOIN manjeorderapp.Products p ON c.ProductID = p.ProductID " &
                                  "WHERE c.UserID = @UserID"

            Using conn As New MySqlConnection(connectionString)
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@UserID", currentUserId)
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim cartTable As New DataTable()
                adapter.Fill(cartTable)

                ' Bind the data to the DataGridView
                dgvCart.DataSource = cartTable

                ' Add "Remove" Button Column if not already added
                If dgvCart.Columns.Contains("RemoveButton") = False Then
                    dgvCart.Columns.Add(New DataGridViewButtonColumn With {
                        .Name = "RemoveButton",
                        .HeaderText = "Remove",
                        .Text = "Remove",
                        .UseColumnTextForButtonValue = True
                })
                End If

                ' Set ReadOnly properties for specific columns
                dgvCart.Columns("ProductName").ReadOnly = True
                dgvCart.Columns("UnitPrice").ReadOnly = True
                dgvCart.Columns("TotalPrice").ReadOnly = True

                ' Hide CartID column for cleaner UI
                dgvCart.Columns("CartID").Visible = False

                Dim totalPrice As Decimal = 0
                For Each row As DataRow In cartTable.Rows
                    totalPrice += Convert.ToDecimal(row("TotalPrice"))
                Next

                ' Update lblTotalPrice
                lblTotalPrice.Text = $"Total Price: ${totalPrice:F2}"
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading cart: {ex.Message}")
        End Try
    End Sub

    ' Form Load Event
    Private Sub frmCartPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCart()
    End Sub


    ' Update Quantity and TotalPrice on Cell Value Change
    Private Sub dgvCart_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCart.CellValueChanged
        Try
            ' Ensure it's the "Quantity" column
            If e.ColumnIndex = dgvCart.Columns("Quantity").Index Then
                Dim row As DataGridViewRow = dgvCart.Rows(e.RowIndex)
                Dim cartId As Integer = CInt(row.Cells("CartID").Value)
                Dim newQuantity As Integer = CInt(row.Cells("Quantity").Value)
                Dim unitPrice As Decimal = CDec(row.Cells("UnitPrice").Value)
                Dim newTotalPrice As Decimal = newQuantity * unitPrice

                ' Update TotalPrice in the database
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Dim updateQuery As String = "UPDATE manjeorderapp.Cart SET Quantity = @Quantity, TotalPrice = @TotalPrice WHERE CartID = @CartID"
                    Dim cmd As New MySqlCommand(updateQuery, conn)
                    cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    cmd.Parameters.AddWithValue("@TotalPrice", newTotalPrice)
                    cmd.Parameters.AddWithValue("@CartID", cartId)
                    cmd.ExecuteNonQuery()
                End Using

                ' Update TotalPrice in the DataGridView
                row.Cells("TotalPrice").Value = newTotalPrice

                UpdateTotalPrice()
            End If
        Catch ex As Exception
            MessageBox.Show($"Error updating quantity: {ex.Message}")
        End Try
    End Sub
    Private Sub UpdateTotalPrice()
        Try
            Dim totalPrice As Decimal = 0
            For Each row As DataGridViewRow In dgvCart.Rows
                If Not row.IsNewRow Then
                    totalPrice += Convert.ToDecimal(row.Cells("TotalPrice").Value)
                End If
            Next
            lblTotalPrice.Text = $"Total Price: ${totalPrice:F2}"
        Catch ex As Exception
            MessageBox.Show($"Error calculating total price: {ex.Message}")
        End Try
    End Sub

    ' Remove Item on Button Click
    Private Sub dgvCart_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCart.CellClick
        Try
            ' Ensure the clicked column is the "Remove" button column
            If dgvCart.Columns(e.ColumnIndex).Name = "RemoveButton" Then
                Dim cartId As Integer = CInt(dgvCart.Rows(e.RowIndex).Cells("CartID").Value)

                ' Delete the item from the database
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Dim deleteQuery As String = "DELETE FROM manjeorderapp.Cart WHERE CartID = @CartID"
                    Dim cmd As New MySqlCommand(deleteQuery, conn)
                    cmd.Parameters.AddWithValue("@CartID", cartId)
                    cmd.ExecuteNonQuery()
                End Using

                ' Remove the row from the DataGridView
                dgvCart.Rows.RemoveAt(e.RowIndex)
                UpdateTotalPrice()
            End If
        Catch ex As Exception
            MessageBox.Show($"Error removing item: {ex.Message}")
        End Try
    End Sub

    ' Update Cart Data Button Click
    Private Sub btnUpdateCart_Click(sender As Object, e As EventArgs) Handles btnUpdateCart.Click
        Try
            RefreshCartData()
            UpdateTotalPrice()
            MessageBox.Show("Cart data has been updated successfully!")
        Catch ex As Exception
            MessageBox.Show($"Error updating cart: {ex.Message}")
        End Try
    End Sub

    ' Refresh Cart Data
    Private Sub RefreshCartData()
        Try
            Dim query As String = "SELECT c.CartID, p.ProductName, p.Price AS UnitPrice, c.Quantity, c.TotalPrice " &
                                  "FROM manjeorderapp.Cart c " &
                                  "JOIN manjeorderapp.Products p ON c.ProductID = p.ProductID " &
                                  "WHERE c.UserID = @UserID"

            Using conn As New MySqlConnection(connectionString)
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@UserID", currentUserId)
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim cartTable As New DataTable()
                adapter.Fill(cartTable)

                ' Rebind the updated data to the DataGridView
                dgvCart.DataSource = cartTable
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error refreshing cart data: {ex.Message}")
        End Try
    End Sub

    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        Try
            ' Calculate total price of all items in the cart
            Dim totalPrice As Decimal = 0

            ' Sum up TotalPrice column in DataGridView
            For Each row As DataGridViewRow In dgvCart.Rows
                If Not row.IsNewRow Then
                    totalPrice += Convert.ToDecimal(row.Cells("TotalPrice").Value)
                End If
            Next

            ' Navigate to the payment page and pass the total price
            Dim paymentPage As New frmPaymentPage()
            paymentPage.TotalPrice = totalPrice ' Pass the total price to the payment page
            paymentPage.Show() ' Show the correct instance of frmPaymentReceipt
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show($"Error calculating total price: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class