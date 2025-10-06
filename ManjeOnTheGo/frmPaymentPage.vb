Imports ManjeOnTheGo.frmLoginAccount
Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class frmPaymentPage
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
        frmCartPage.Show()
    End Sub
#End Region
    Dim connectionString As String = ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString
    Dim currentUserId As Integer = LoggedInUser.UserID
    Private Sub GenerateReferenceAndDateTime()
        Try
            ' Generate a random 8-digit number for Reference ID
            Dim rand As New Random()
            Dim referenceID As Integer = rand.Next(10000000, 99999999)
            lblReferenceID.Text = $"{referenceID}"

            ' Display the current date and time in the desired format
            Dim currentDateTime As String = DateTime.Now.ToString("dd MMM yyyy, h:mm tt")
            lblDateTime.Text = $"{currentDateTime}"
        Catch ex As Exception
            MessageBox.Show($"Error generating reference ID or date/time: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Property TotalPrice As Decimal
    Private Sub frmPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTotalPrice.Text = $"{TotalPrice:C}"
        GenerateReferenceAndDateTime()
    End Sub

    Private receiptPath As String = String.Empty

    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        Dim openFileDialog As New OpenFileDialog With {
        .Filter = "PDF Files|*.pdf",
        .Title = "Select a Receipt PDF"
    }

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            receiptPath = openFileDialog.FileName
            txtReceiptPath.Text = $"{receiptPath}"
            MessageBox.Show("Receipt uploaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        pctPayment.Image = My.Resources.Screenshot_2024_11_20_221354
        lblReferenceID.Visible = True
        lblDateTime.Visible = True
        lblTotalPrice.Visible = True
    End Sub
    Private Sub btnSubmitOrder_Click(sender As Object, e As EventArgs) Handles btnSubmitOrder.Click
        Try
            ' Step 1: Validate Receipt Upload
            If String.IsNullOrWhiteSpace(receiptPath) OrElse Not IO.File.Exists(receiptPath) Then
                MessageBox.Show("Please upload a valid receipt before submitting your order.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Step 2: Retrieve Cart Data for Current User
            Dim cartData As New DataTable()
            Dim queryCart As String = "SELECT c.CartID, c.ProductID, c.Quantity, c.TotalPrice " &
                                      "FROM manjeorderapp.Cart c " &
                                      "WHERE c.UserID = @UserID"

            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Using cmd As New MySqlCommand(queryCart, conn)
                    cmd.Parameters.AddWithValue("@UserID", currentUserId)
                    Dim adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(cartData)
                End Using

                ' Step 3: Validate Cart Data
                If cartData.Rows.Count = 0 Then
                    MessageBox.Show("Your cart is empty. Please add items to your cart before submitting your order.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Step 4: Insert Cart Data into Orders Table
                Dim insertOrderQuery As String = "INSERT INTO manjeorderapp.Orders (UserID, ProductID, Quantity, TotalPrice, ReferenceID, ReceiptPath, OrderDateTime) " &
                                                 "VALUES (@UserID, @ProductID, @Quantity, @TotalPrice, @ReferenceID, @ReceiptPath, @OrderDateTime)"

                For Each row As DataRow In cartData.Rows
                    Using cmd As New MySqlCommand(insertOrderQuery, conn)
                        cmd.Parameters.AddWithValue("@UserID", currentUserId)
                        cmd.Parameters.AddWithValue("@ProductID", row("ProductID"))
                        cmd.Parameters.AddWithValue("@Quantity", row("Quantity"))
                        cmd.Parameters.AddWithValue("@TotalPrice", row("TotalPrice"))
                        cmd.Parameters.AddWithValue("@ReferenceID", lblReferenceID.Text)
                        cmd.Parameters.AddWithValue("@ReceiptPath", receiptPath)
                        cmd.Parameters.AddWithValue("@OrderDateTime", DateTime.Now)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' Step 5: Clear the Cart
                Dim deleteCartQuery As String = "DELETE FROM manjeorderapp.Cart WHERE UserID = @UserID"
                Using cmd As New MySqlCommand(deleteCartQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", currentUserId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Step 6: Confirmation and UI Update
            MessageBox.Show("Your order has been successfully submitted!", "Order Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close() ' Close the payment page
            frmMainPage.Show()
            Dim cartPage As New frmCartPage()
            cartPage.LoadCart() ' Refresh the cart page (optional)

        Catch ex As Exception
            MessageBox.Show($"Error submitting order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class