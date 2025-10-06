<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPaymentPage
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
        Me.btnPayment = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Guna2Shapes1 = New Guna.UI2.WinForms.Guna2Shapes()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnExit = New System.Windows.Forms.PictureBox()
        Me.txtReceiptPath = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSubmitOrder = New Guna.UI2.WinForms.Guna2Button()
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.lblReferenceID = New System.Windows.Forms.Label()
        Me.lblTotalPrice = New System.Windows.Forms.Label()
        Me.pctPayment = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Shapes2 = New Guna.UI2.WinForms.Guna2Shapes()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnExit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.AnimateWindow = True
        Me.Guna2BorderlessForm1.BorderRadius = 20
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockForm = False
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.ResizeForm = False
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'btnPayment
        '
        Me.btnPayment.Animated = True
        Me.btnPayment.AutoRoundedCorners = True
        Me.btnPayment.BackColor = System.Drawing.Color.Transparent
        Me.btnPayment.BorderRadius = 13
        Me.btnPayment.BorderThickness = 1
        Me.btnPayment.DefaultAutoSize = True
        Me.btnPayment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPayment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnPayment.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.btnPayment.Font = New System.Drawing.Font("Snap ITC", 9.75!)
        Me.btnPayment.ForeColor = System.Drawing.Color.Black
        Me.btnPayment.Location = New System.Drawing.Point(107, 498)
        Me.btnPayment.Name = "btnPayment"
        Me.btnPayment.Size = New System.Drawing.Size(144, 28)
        Me.btnPayment.TabIndex = 25
        Me.btnPayment.Text = "Upload Receipt"
        Me.btnPayment.UseTransparentBackground = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Guna2Shapes1)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.btnExit)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(360, 42)
        Me.Panel1.TabIndex = 26
        '
        'Guna2Shapes1
        '
        Me.Guna2Shapes1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes1.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes1.BorderThickness = 0
        Me.Guna2Shapes1.FillColor = System.Drawing.Color.Black
        Me.Guna2Shapes1.LineThickness = 2
        Me.Guna2Shapes1.Location = New System.Drawing.Point(-64, 35)
        Me.Guna2Shapes1.Name = "Guna2Shapes1"
        Me.Guna2Shapes1.PolygonSkip = 1
        Me.Guna2Shapes1.Rotate = 0!
        Me.Guna2Shapes1.Shape = Guna.UI2.WinForms.Enums.ShapeType.Line
        Me.Guna2Shapes1.Size = New System.Drawing.Size(481, 10)
        Me.Guna2Shapes1.TabIndex = 23
        Me.Guna2Shapes1.Text = "Guna2Shapes1"
        Me.Guna2Shapes1.UseTransparentBackground = True
        Me.Guna2Shapes1.Zoom = 80
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(49, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(161, 23)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "PAYMENT PAGE"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.ManjeOnTheGo.My.Resources.Resources.icons8_go_back_50
        Me.PictureBox2.Location = New System.Drawing.Point(12, 7)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 2
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ManjeOnTheGo.My.Resources.Resources.icons8_minimize_window_502
        Me.PictureBox1.Location = New System.Drawing.Point(277, 6)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.Image = Global.ManjeOnTheGo.My.Resources.Resources.icons8_close_window_504
        Me.btnExit.Location = New System.Drawing.Point(315, 6)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(25, 25)
        Me.btnExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnExit.TabIndex = 0
        Me.btnExit.TabStop = False
        '
        'txtReceiptPath
        '
        Me.txtReceiptPath.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtReceiptPath.DefaultText = ""
        Me.txtReceiptPath.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtReceiptPath.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtReceiptPath.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtReceiptPath.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtReceiptPath.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtReceiptPath.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtReceiptPath.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtReceiptPath.Location = New System.Drawing.Point(48, 463)
        Me.txtReceiptPath.Name = "txtReceiptPath"
        Me.txtReceiptPath.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtReceiptPath.PlaceholderText = ""
        Me.txtReceiptPath.ReadOnly = True
        Me.txtReceiptPath.SelectedText = ""
        Me.txtReceiptPath.Size = New System.Drawing.Size(265, 29)
        Me.txtReceiptPath.TabIndex = 28
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(45, 445)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(271, 13)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = """Upload your receipt as a PDF to complete your order."""
        '
        'btnSubmitOrder
        '
        Me.btnSubmitOrder.Animated = True
        Me.btnSubmitOrder.AutoRoundedCorners = True
        Me.btnSubmitOrder.BackColor = System.Drawing.Color.Transparent
        Me.btnSubmitOrder.BorderRadius = 13
        Me.btnSubmitOrder.BorderThickness = 1
        Me.btnSubmitOrder.DefaultAutoSize = True
        Me.btnSubmitOrder.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSubmitOrder.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSubmitOrder.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSubmitOrder.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSubmitOrder.FillColor = System.Drawing.Color.White
        Me.btnSubmitOrder.Font = New System.Drawing.Font("Snap ITC", 9.75!)
        Me.btnSubmitOrder.ForeColor = System.Drawing.Color.Black
        Me.btnSubmitOrder.Location = New System.Drawing.Point(113, 22)
        Me.btnSubmitOrder.Name = "btnSubmitOrder"
        Me.btnSubmitOrder.Size = New System.Drawing.Size(133, 28)
        Me.btnSubmitOrder.TabIndex = 30
        Me.btnSubmitOrder.Text = "Submit Order"
        Me.btnSubmitOrder.UseTransparentBackground = True
        '
        'lblDateTime
        '
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.BackColor = System.Drawing.Color.White
        Me.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(171, Byte), Integer))
        Me.lblDateTime.Location = New System.Drawing.Point(219, 186)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(24, 13)
        Me.lblDateTime.TabIndex = 34
        Me.lblDateTime.Text = "RM"
        Me.lblDateTime.Visible = False
        '
        'lblReferenceID
        '
        Me.lblReferenceID.AutoSize = True
        Me.lblReferenceID.BackColor = System.Drawing.Color.White
        Me.lblReferenceID.Location = New System.Drawing.Point(24, 186)
        Me.lblReferenceID.Name = "lblReferenceID"
        Me.lblReferenceID.Size = New System.Drawing.Size(24, 13)
        Me.lblReferenceID.TabIndex = 33
        Me.lblReferenceID.Text = "RM"
        Me.lblReferenceID.Visible = False
        '
        'lblTotalPrice
        '
        Me.lblTotalPrice.AutoSize = True
        Me.lblTotalPrice.BackColor = System.Drawing.Color.White
        Me.lblTotalPrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPrice.Location = New System.Drawing.Point(23, 301)
        Me.lblTotalPrice.Name = "lblTotalPrice"
        Me.lblTotalPrice.Size = New System.Drawing.Size(45, 25)
        Me.lblTotalPrice.TabIndex = 32
        Me.lblTotalPrice.Text = "RM"
        Me.lblTotalPrice.Visible = False
        '
        'pctPayment
        '
        Me.pctPayment.Image = Global.ManjeOnTheGo.My.Resources.Resources.Screenshot_2024_11_22_060351
        Me.pctPayment.ImageRotate = 0!
        Me.pctPayment.Location = New System.Drawing.Point(0, 42)
        Me.pctPayment.Name = "pctPayment"
        Me.pctPayment.Size = New System.Drawing.Size(360, 394)
        Me.pctPayment.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pctPayment.TabIndex = 31
        Me.pctPayment.TabStop = False
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.Guna2Panel1.Controls.Add(Me.Guna2Shapes2)
        Me.Guna2Panel1.Controls.Add(Me.btnSubmitOrder)
        Me.Guna2Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Guna2Panel1.Location = New System.Drawing.Point(0, 558)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(360, 82)
        Me.Guna2Panel1.TabIndex = 35
        '
        'Guna2Shapes2
        '
        Me.Guna2Shapes2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Shapes2.BorderColor = System.Drawing.Color.Black
        Me.Guna2Shapes2.BorderThickness = 0
        Me.Guna2Shapes2.FillColor = System.Drawing.Color.Black
        Me.Guna2Shapes2.LineThickness = 2
        Me.Guna2Shapes2.Location = New System.Drawing.Point(-64, -4)
        Me.Guna2Shapes2.Name = "Guna2Shapes2"
        Me.Guna2Shapes2.PolygonSkip = 1
        Me.Guna2Shapes2.Rotate = 0!
        Me.Guna2Shapes2.Shape = Guna.UI2.WinForms.Enums.ShapeType.Line
        Me.Guna2Shapes2.Size = New System.Drawing.Size(481, 10)
        Me.Guna2Shapes2.TabIndex = 36
        Me.Guna2Shapes2.Text = "Guna2Shapes2"
        Me.Guna2Shapes2.UseTransparentBackground = True
        Me.Guna2Shapes2.Zoom = 80
        '
        'frmPaymentPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(360, 640)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Controls.Add(Me.lblDateTime)
        Me.Controls.Add(Me.lblReferenceID)
        Me.Controls.Add(Me.lblTotalPrice)
        Me.Controls.Add(Me.pctPayment)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtReceiptPath)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnPayment)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPaymentPage"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmQR1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnExit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents btnPayment As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Guna2Shapes1 As Guna.UI2.WinForms.Guna2Shapes
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnExit As PictureBox
    Friend WithEvents txtReceiptPath As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSubmitOrder As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pctPayment As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents lblDateTime As Label
    Friend WithEvents lblReferenceID As Label
    Friend WithEvents lblTotalPrice As Label
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Shapes2 As Guna.UI2.WinForms.Guna2Shapes
End Class
