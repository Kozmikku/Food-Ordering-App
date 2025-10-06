Public Class MobileSplashScreen
    Private angle As Integer = 0
    Private dotCount As Integer = 0
    Private ReadOnly maxDots As Integer = 4
    Private WithEvents timer As New Timer()
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Panel2.Width += 3
        If Panel2.Width >= 360 Then
            Timer1.Stop()
            frmAccessScreen.Show()
            Me.Hide()
        End If
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        angle += 1 ' Increase angle by 2 degrees each tick

        If angle >= 360 Then
            angle = 0 ' Reset angle to 0 after a full rotation
        End If

        RotateImage(pctRotate, angle)

    End Sub
    Private Sub RotateImage(picBox As PictureBox, angle As Integer)
        Dim bmp As New Bitmap(picBox.Image)
        Dim rotatedBmp As New Bitmap(bmp.Width, bmp.Height)

        Using g As Graphics = Graphics.FromImage(rotatedBmp)
            g.TranslateTransform(CSng(bmp.Width / 2), CSng(bmp.Height / 2))
            g.RotateTransform(angle)
            g.TranslateTransform(-CSng(bmp.Width / 2), -CSng(bmp.Height / 2))
            g.DrawImage(bmp, New Point(0, 0))
        End Using

        picBox.Image = rotatedBmp
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        dotCount = (dotCount + 1) Mod (maxDots + 1)
        lblManjeOnTheGo.Text = $"MANJE ON THE GO{New String("."c, dotCount)}"
    End Sub
End Class