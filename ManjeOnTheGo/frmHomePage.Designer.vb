<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHomePage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pctSlideShow = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Guna2Shapes1 = New Guna.UI2.WinForms.Guna2Shapes()
        Me.btnPayment = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Shapes2 = New Guna.UI2.WinForms.Guna2Shapes()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Guna2Shapes4 = New Guna.UI2.WinForms.Guna2Shapes()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctSlideShow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.AnimateWindow = True
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockForm = False
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.DragForm = False
        Me.Guna2BorderlessForm1.ResizeForm = False
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 5000
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.ManjeOnTheGo.My.Resources.Resources.icons8_about_50
        Me.PictureBox1.Location = New System.Drawing.Point(321, 6)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(27, 30)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'pctSlideShow
        '
        Me.pctSlideShow.BackColor = System.Drawing.Color.Transparent
        Me.pctSlideShow.BorderRadius = 20
        Me.pctSlideShow.ImageRotate = 0!
        Me.pctSlideShow.Location = New System.Drawing.Point(12, 49)
        Me.pctSlideShow.Name = "pctSlideShow"
        Me.pctSlideShow.Size = New System.Drawing.Size(336, 201)
        Me.pctSlideShow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pctSlideShow.TabIndex = 0
        Me.pctSlideShow.TabStop = False
        Me.pctSlideShow.UseTransparentBackground = True
        '
        'Guna2Shapes1
        '
        Me.Guna2Shapes1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes1.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes1.FillColor = System.Drawing.Color.White
        Me.Guna2Shapes1.Location = New System.Drawing.Point(-66, 43)
        Me.Guna2Shapes1.Name = "Guna2Shapes1"
        Me.Guna2Shapes1.PolygonSkip = 1
        Me.Guna2Shapes1.Rotate = 0!
        Me.Guna2Shapes1.Shape = Guna.UI2.WinForms.Enums.ShapeType.Rectangle
        Me.Guna2Shapes1.Size = New System.Drawing.Size(505, 688)
        Me.Guna2Shapes1.TabIndex = 8
        Me.Guna2Shapes1.Text = "Guna2Shapes1"
        Me.Guna2Shapes1.UseTransparentBackground = True
        Me.Guna2Shapes1.Zoom = 80
        '
        'btnPayment
        '
        Me.btnPayment.Animated = True
        Me.btnPayment.AutoRoundedCorners = True
        Me.btnPayment.BackColor = System.Drawing.Color.Transparent
        Me.btnPayment.BorderRadius = 45
        Me.btnPayment.BorderThickness = 3
        Me.btnPayment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPayment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnPayment.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.btnPayment.Font = New System.Drawing.Font("Snap ITC", 20.25!)
        Me.btnPayment.ForeColor = System.Drawing.Color.Black
        Me.btnPayment.Location = New System.Drawing.Point(38, 385)
        Me.btnPayment.Name = "btnPayment"
        Me.btnPayment.Size = New System.Drawing.Size(285, 93)
        Me.btnPayment.TabIndex = 26
        Me.btnPayment.Text = "CHECK ORDER STATUS"
        Me.btnPayment.UseTransparentBackground = True
        '
        'Guna2Shapes2
        '
        Me.Guna2Shapes2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes2.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes2.BorderThickness = 0
        Me.Guna2Shapes2.FillColor = System.Drawing.Color.Black
        Me.Guna2Shapes2.Location = New System.Drawing.Point(-52, 330)
        Me.Guna2Shapes2.Name = "Guna2Shapes2"
        Me.Guna2Shapes2.PolygonSkip = 1
        Me.Guna2Shapes2.Rotate = 0!
        Me.Guna2Shapes2.Shape = Guna.UI2.WinForms.Enums.ShapeType.Line
        Me.Guna2Shapes2.Size = New System.Drawing.Size(464, 10)
        Me.Guna2Shapes2.TabIndex = 27
        Me.Guna2Shapes2.Text = "Guna2Shapes2"
        Me.Guna2Shapes2.UseTransparentBackground = True
        Me.Guna2Shapes2.Zoom = 80
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Snap ITC", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(58, 281)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(240, 45)
        Me.Label3.TabIndex = 32
        Me.Label3.Text = "WELCOME"
        '
        'Guna2Shapes4
        '
        Me.Guna2Shapes4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes4.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes4.BorderThickness = 0
        Me.Guna2Shapes4.FillColor = System.Drawing.Color.Black
        Me.Guna2Shapes4.Location = New System.Drawing.Point(-52, 267)
        Me.Guna2Shapes4.Name = "Guna2Shapes4"
        Me.Guna2Shapes4.PolygonSkip = 1
        Me.Guna2Shapes4.Rotate = 0!
        Me.Guna2Shapes4.Shape = Guna.UI2.WinForms.Enums.ShapeType.Line
        Me.Guna2Shapes4.Size = New System.Drawing.Size(464, 10)
        Me.Guna2Shapes4.TabIndex = 33
        Me.Guna2Shapes4.Text = "Guna2Shapes4"
        Me.Guna2Shapes4.UseTransparentBackground = True
        Me.Guna2Shapes4.Zoom = 80
        '
        'frmHomePage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ManjeOnTheGo.My.Resources.Resources._10
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(360, 553)
        Me.Controls.Add(Me.Guna2Shapes4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Guna2Shapes2)
        Me.Controls.Add(Me.btnPayment)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.pctSlideShow)
        Me.Controls.Add(Me.Guna2Shapes1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmHomePage"
        Me.Text = "frmHomePage"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctSlideShow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents pctSlideShow As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Guna2Shapes1 As Guna.UI2.WinForms.Guna2Shapes
    Friend WithEvents btnPayment As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Shapes2 As Guna.UI2.WinForms.Guna2Shapes
    Friend WithEvents Label3 As Label
    Friend WithEvents Guna2Shapes4 As Guna.UI2.WinForms.Guna2Shapes
End Class
