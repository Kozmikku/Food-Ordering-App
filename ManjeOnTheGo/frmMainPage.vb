Public Class frmMainPage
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
    Sub switchPanel(ByVal panel As Form)
        pnlUserPage.Controls.Clear()
        panel.TopLevel = False
        pnlUserPage.Controls.Add(panel)
        panel.Show()
    End Sub
    Private currentUserId As Integer = LoggedInUser.UserID
    Private Sub pctHomePage_Click(sender As Object, e As EventArgs) Handles pctHomePage.Click
        switchPanel(frmHomePage)
        pctHomePage.Image = My.Resources.icons8_home_502
        pctOrderPage.Image = My.Resources.icons8_food_cart_50
        pctProfilePage.Image = My.Resources.icons8_user_profile_501
        pctMain.Image = My.Resources.icons8_home_503
        lblMainPage.Text = "Home Page"
    End Sub

    Private Sub pctOrderPage_Click(sender As Object, e As EventArgs) Handles pctOrderPage.Click
        switchPanel(frmOrderCategoriesPage)
        pctHomePage.Image = My.Resources.icons8_home_50
        pctOrderPage.Image = My.Resources.icons8_food_cart_501
        pctProfilePage.Image = My.Resources.icons8_user_profile_501
        pctMain.Image = My.Resources.food
        lblMainPage.Text = "Order Page"
    End Sub

    Private Sub pctProfilePage_Click(sender As Object, e As EventArgs) Handles pctProfilePage.Click
        switchPanel(frmProfilePage)
        pctHomePage.Image = My.Resources.icons8_home_50
        pctOrderPage.Image = My.Resources.icons8_food_cart_50
        pctProfilePage.Image = My.Resources.icons8_user_profile_50
        pctMain.Image = My.Resources.male
        lblMainPage.Text = "Profile Page"
    End Sub

    Private Sub frmUserPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        switchPanel(frmHomePage)
    End Sub
End Class