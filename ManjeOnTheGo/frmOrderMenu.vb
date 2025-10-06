Imports System.Configuration
Imports System.IO
Imports MySql.Data.MySqlClient
Imports Guna.UI2.WinForms

Public Class frmOrderMenu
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
    Dim products As DataTable

    Private Sub frmOrderMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load products from database
        LoadProducts()

        ' Map ProductIDs to NumericUpDown controls
        MapControlsToProducts()
    End Sub

    Private Sub LoadProducts()
        Dim query As String = "SELECT ProductID, ProductName, Price FROM Products"
        Using conn As New MySqlConnection(connectionString)
            Dim adapter As New MySqlDataAdapter(query, conn)
            products = New DataTable()
            adapter.Fill(products)
        End Using
    End Sub

    ' Map ProductIDs to NumericUpDown controls
    Private Sub MapControlsToProducts()
        num1.Tag = 1
        num2.Tag = 2
        num3.Tag = 3
        num4.Tag = 4
        num5.Tag = 5
        num6.Tag = 6
        num7.Tag = 7
        num8.Tag = 8
        num9.Tag = 9
        num10.Tag = 10
        num11.Tag = 11
        num12.Tag = 12
        num13.Tag = 13
        num14.Tag = 14
        num15.Tag = 15
        num16.Tag = 16
        num17.Tag = 17
        num18.Tag = 18
    End Sub
    Private Sub NumericUpDown_ValueChanged(sender As Object, e As EventArgs) _
        Handles num1.ValueChanged, num2.ValueChanged, num3.ValueChanged, num4.ValueChanged, num5.ValueChanged, num6.ValueChanged, num7.ValueChanged, num8.ValueChanged, num9.ValueChanged, num10.ValueChanged, num11.ValueChanged, num12.ValueChanged, num13.ValueChanged, num14.ValueChanged, num15.ValueChanged, num16.ValueChanged, num17.ValueChanged, num18.ValueChanged
        ' Add all NumericUpDown controls to the Handles clause above
        Dim numUpDown As Guna2NumericUpDown = DirectCast(sender, Guna2NumericUpDown)
        Dim productId As Integer = CInt(numUpDown.Tag) ' Get ProductID from Tag
        Dim quantity As Integer = CInt(numUpDown.Value) ' Get selected quantity

        ' Find the price of the product from the products DataTable
        Dim priceRow = products.Select("ProductID = " & productId).FirstOrDefault()
        Dim price As Decimal = If(priceRow IsNot Nothing, CDec(priceRow("Price")), 0)

        ' Calculate total price
        Dim totalPrice As Decimal = quantity * price

        ' Update the temporary cart table

        UpdateCart(productId, quantity, totalPrice)
    End Sub

    ' Update or insert into the Cart table
    Private Sub UpdateCart(productId As Integer, quantity As Integer, totalPrice As Decimal)
        Using conn As New MySqlConnection(connectionString)
            conn.Open()


            Dim currentUserId As Integer = LoggedInUser.UserID

            ' Check if the UserID exists in the Users table
            Dim userExistsQuery As String = "SELECT COUNT(*) FROM manjeorderapp.Users WHERE UserID = @UserID"
            Dim userExistsCmd As New MySqlCommand(userExistsQuery, conn)
            userExistsCmd.Parameters.AddWithValue("@UserID", currentUserId)

            Dim userExists As Integer = CInt(userExistsCmd.ExecuteScalar())
            If userExists = 0 Then
                Throw New Exception($"UserID {currentUserId} does not exist in the Users table.")
            End If

            ' Now proceed to check if the product already exists in the cart
            Dim existsQuery As String = "SELECT COUNT(*) FROM manjeorderapp.Cart WHERE ProductID = @ProductID AND UserID = @UserID"
            Dim existsCmd As New MySqlCommand(existsQuery, conn)
            existsCmd.Parameters.AddWithValue("@ProductID", productId)
            existsCmd.Parameters.AddWithValue("@UserID", currentUserId)

            Dim exists As Integer = CInt(existsCmd.ExecuteScalar())

            ' Decide whether to update or insert based on existence
            If exists > 0 Then
                ' If the product exists, update it
                If quantity = 0 Then
                    ' If quantity is zero, delete the item from the cart
                    Dim deleteQuery As String = "DELETE FROM manjeorderapp.Cart WHERE ProductID = @ProductID AND UserID = @UserID"
                    Dim deleteCmd As New MySqlCommand(deleteQuery, conn)
                    deleteCmd.Parameters.AddWithValue("@ProductID", productId)
                    deleteCmd.Parameters.AddWithValue("@UserID", currentUserId)
                    deleteCmd.ExecuteNonQuery()
                Else
                    ' Update the existing row
                    Dim updateQuery As String = "UPDATE manjeorderapp.Cart SET Quantity = @Quantity, TotalPrice = @TotalPrice WHERE ProductID = @ProductID AND UserID = @UserID"
                    Dim updateCmd As New MySqlCommand(updateQuery, conn)
                    updateCmd.Parameters.AddWithValue("@ProductID", productId)
                    updateCmd.Parameters.AddWithValue("@Quantity", quantity)
                    updateCmd.Parameters.AddWithValue("@TotalPrice", totalPrice)
                    updateCmd.Parameters.AddWithValue("@UserID", currentUserId)
                    updateCmd.ExecuteNonQuery()
                End If
            Else
                ' If the product does not exist, insert it
                Dim insertQuery As String = "INSERT INTO manjeorderapp.Cart (ProductID, Quantity, TotalPrice, UserID) VALUES (@ProductID, @Quantity, @TotalPrice, @UserID)"
                Dim insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@ProductID", productId)
                insertCmd.Parameters.AddWithValue("@Quantity", quantity)
                insertCmd.Parameters.AddWithValue("@TotalPrice", totalPrice)
                insertCmd.Parameters.AddWithValue("@UserID", currentUserId)
                insertCmd.ExecuteNonQuery()
            End If
        End Using
    End Sub

#Region "ScrollIntoView"
    Private Sub btnBurger_Click(sender As Object, e As EventArgs) Handles btnBurger.Click
        pnlFlow.ScrollControlIntoView(txtBurger)
    End Sub

    Private Sub btnBurgerSet_Click(sender As Object, e As EventArgs) Handles btnBurgerSet.Click
        pnlFlow.ScrollControlIntoView(pnlBurgerSet)
    End Sub

    Private Sub btnCK_Click(sender As Object, e As EventArgs) Handles btnCK.Click
        pnlFlow.ScrollControlIntoView(pnlCK)
    End Sub

    Private Sub btnCW_Click(sender As Object, e As EventArgs) Handles btnCW.Click
        pnlFlow.ScrollControlIntoView(pnlCW)
    End Sub

    Private Sub btnCS_Click(sender As Object, e As EventArgs) Handles btnCS.Click
        pnlFlow.ScrollControlIntoView(pnlCS)
    End Sub

    Private Sub btnCart_Click(sender As Object, e As EventArgs) Handles btnCart.Click
        Me.Close()
        frmCartPage.Show()
    End Sub
#End Region
End Class
