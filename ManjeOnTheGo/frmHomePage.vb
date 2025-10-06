Imports Microsoft.VisualBasic.ApplicationServices
Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class frmHomePage
    ' List to hold the images from Resources
    Private images As New List(Of Image)
    Private currentIndex As Integer = 0 ' Index to track the current image

    Private Sub frmHomepage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        images.Add(My.Resources.MANJE)
        images.Add(My.Resources.MANJE__1_)


        If images.Count > 0 Then
            pctSlideShow.Image = images(currentIndex)
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        currentIndex += 1

        If currentIndex >= images.Count Then
            currentIndex = 0
        End If

        pctSlideShow.Image = images(currentIndex)
    End Sub

    Private aboutBox As AboutBox1 = AboutBox1 ' Assume AboutBox1 is already created

    ' Handle MouseEnter event
    Private Sub PictureBox1_MouseEnter(sender As Object, e As EventArgs) Handles PictureBox1.MouseEnter
        aboutBox.StartPosition = FormStartPosition.CenterScreen

        ' Show the AboutBox
        aboutBox.Show()
    End Sub

    ' Handle MouseLeave event
    Private Sub PictureBox1_MouseLeave(sender As Object, e As EventArgs) Handles PictureBox1.MouseLeave
        ' Hide the AboutBox
        aboutBox.Hide()
    End Sub

    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        frmMainPage.Hide()
        frmOrderStatus.Show()
    End Sub
End Class