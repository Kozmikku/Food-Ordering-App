<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MobileSplashScreen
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
        Me.pctRotate = New Guna.UI2.WinForms.Guna2CirclePictureBox()
        Me.Guna2Shapes3 = New Guna.UI2.WinForms.Guna2Shapes()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.lblManjeOnTheGo = New System.Windows.Forms.Label()
        Me.Timer3 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.pctRotate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.BorderRadius = 20
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockForm = False
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.ResizeForm = False
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'pctRotate
        '
        Me.pctRotate.BackColor = System.Drawing.Color.Transparent
        Me.pctRotate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pctRotate.Image = Global.ManjeOnTheGo.My.Resources.Resources.logomanje_removebg_preview
        Me.pctRotate.ImageRotate = 0!
        Me.pctRotate.Location = New System.Drawing.Point(97, 220)
        Me.pctRotate.Name = "pctRotate"
        Me.pctRotate.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.pctRotate.Size = New System.Drawing.Size(166, 149)
        Me.pctRotate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctRotate.TabIndex = 10
        Me.pctRotate.TabStop = False
        Me.pctRotate.UseTransparentBackground = True
        '
        'Guna2Shapes3
        '
        Me.Guna2Shapes3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes3.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes3.BorderThickness = 5
        Me.Guna2Shapes3.FillColor = System.Drawing.Color.White
        Me.Guna2Shapes3.Location = New System.Drawing.Point(77, 196)
        Me.Guna2Shapes3.Name = "Guna2Shapes3"
        Me.Guna2Shapes3.PolygonSkip = 1
        Me.Guna2Shapes3.Rotate = 0!
        Me.Guna2Shapes3.Shape = Guna.UI2.WinForms.Enums.ShapeType.Ellipse
        Me.Guna2Shapes3.Size = New System.Drawing.Size(205, 205)
        Me.Guna2Shapes3.TabIndex = 9
        Me.Guna2Shapes3.Text = "Guna2Shapes3"
        Me.Guna2Shapes3.UseTransparentBackground = True
        Me.Guna2Shapes3.Zoom = 80
        '
        'Panel1
        '
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 628)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(360, 12)
        Me.Panel1.TabIndex = 11
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Location = New System.Drawing.Point(0, 628)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 12)
        Me.Panel2.TabIndex = 12
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 15
        '
        'Timer2
        '
        Me.Timer2.Enabled = True
        Me.Timer2.Interval = 79
        '
        'lblManjeOnTheGo
        '
        Me.lblManjeOnTheGo.AutoSize = True
        Me.lblManjeOnTheGo.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblManjeOnTheGo.Location = New System.Drawing.Point(112, 598)
        Me.lblManjeOnTheGo.Name = "lblManjeOnTheGo"
        Me.lblManjeOnTheGo.Size = New System.Drawing.Size(133, 14)
        Me.lblManjeOnTheGo.TabIndex = 13
        Me.lblManjeOnTheGo.Text = "MANJE ON THE GO...."
        '
        'Timer3
        '
        Me.Timer3.Enabled = True
        Me.Timer3.Interval = 200
        '
        'MobileSplashScreen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(360, 640)
        Me.Controls.Add(Me.lblManjeOnTheGo)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pctRotate)
        Me.Controls.Add(Me.Guna2Shapes3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "MobileSplashScreen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MobileSplashScreen"
        CType(Me.pctRotate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents pctRotate As Guna.UI2.WinForms.Guna2CirclePictureBox
    Friend WithEvents Guna2Shapes3 As Guna.UI2.WinForms.Guna2Shapes
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Timer2 As Timer
    Friend WithEvents lblManjeOnTheGo As Label
    Friend WithEvents Timer3 As Timer
End Class
