Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class frmUpdateStatus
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

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Hide()
        frmStaffPage.Show()
    End Sub

#End Region
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString

    ' Load the form and populate DataGridView
    Private Sub frmUpdateStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOrderData()
    End Sub

    ' Load order data into DataGridView
    Private Sub LoadOrderData()
        Try
            Dim query As String = "SELECT o.OrderID, o.UserID, p.ProductName, o.Status
                                   FROM manjeorderapp.Orders o
                                   JOIN manjeorderapp.Products p ON o.ProductID = p.ProductID
                                   ORDER BY o.OrderDateTime DESC"

            Dim ordersTable As New DataTable()

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(ordersTable)
                End Using
            End Using

            ' Bind data to DataGridView
            dgvUpdateStatus.DataSource = ordersTable

            ' Set up the Status column as a ComboBox
            Dim statusCombo As New DataGridViewComboBoxColumn()
            statusCombo.HeaderText = "Status"
            statusCombo.Name = "Status"
            statusCombo.DataSource = New String() {"In the Kitchen", "Ready"}
            statusCombo.DataPropertyName = "Status"
            dgvUpdateStatus.Columns.Remove("Status") ' Remove old column
            dgvUpdateStatus.Columns.Add(statusCombo)

            ' Hide OrderID column (optional)
            dgvUpdateStatus.Columns("OrderID").Visible = False

        Catch ex As Exception
            MessageBox.Show($"Error loading order data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvUpdateStatus_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUpdateStatus.CellValueChanged
        If e.RowIndex >= 0 AndAlso dgvUpdateStatus.Columns(e.ColumnIndex).Name = "Status" Then
            Try
                Dim orderID As Integer = Convert.ToInt32(dgvUpdateStatus.Rows(e.RowIndex).Cells("OrderID").Value)
                Dim newStatus As String = dgvUpdateStatus.Rows(e.RowIndex).Cells("Status").Value.ToString()

                Dim query As String = "UPDATE manjeorderapp.Orders SET Status = @Status WHERE OrderID = @OrderID"

                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@Status", newStatus)
                        cmd.Parameters.AddWithValue("@OrderID", orderID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Order status updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show($"Error updating status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub btnRemoveOrder_Click(sender As Object, e As EventArgs) Handles btnRemoveOrder.Click
        If dgvUpdateStatus.SelectedRows.Count > 0 Then
            Try
                Dim orderID As Integer = Convert.ToInt32(dgvUpdateStatus.SelectedRows(0).Cells("OrderID").Value)

                Dim query As String = "DELETE FROM manjeorderapp.Orders WHERE OrderID = @OrderID"

                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@OrderID", orderID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Order removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadOrderData() ' Refresh the DataGridView
            Catch ex As Exception
                MessageBox.Show($"Error removing order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Please select an order to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class