<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class User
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dash = New Guna.UI2.WinForms.Guna2Button()
        Me.ext = New Guna.UI2.WinForms.Guna2Button()
        Me.brgyofc = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.Panel1.Controls.Add(Me.dash)
        Me.Panel1.Controls.Add(Me.ext)
        Me.Panel1.Controls.Add(Me.brgyofc)
        Me.Panel1.Controls.Add(Me.Guna2PictureBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(205, 1041)
        Me.Panel1.TabIndex = 2
        '
        'dash
        '
        Me.dash.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.dash.BorderColor = System.Drawing.Color.Transparent
        Me.dash.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.dash.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.dash.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.dash.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.dash.FillColor = System.Drawing.Color.Transparent
        Me.dash.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dash.ForeColor = System.Drawing.Color.White
        Me.dash.Location = New System.Drawing.Point(0, 235)
        Me.dash.Name = "dash"
        Me.dash.Size = New System.Drawing.Size(205, 58)
        Me.dash.TabIndex = 12
        Me.dash.Text = "Dashboard"
        '
        'ext
        '
        Me.ext.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.ext.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.ext.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.ext.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.ext.FillColor = System.Drawing.SystemColors.ControlDark
        Me.ext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ext.ForeColor = System.Drawing.Color.White
        Me.ext.Location = New System.Drawing.Point(43, 916)
        Me.ext.Name = "ext"
        Me.ext.Size = New System.Drawing.Size(126, 30)
        Me.ext.TabIndex = 10
        Me.ext.Text = "EXIT"
        '
        'brgyofc
        '
        Me.brgyofc.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.brgyofc.BorderColor = System.Drawing.Color.Transparent
        Me.brgyofc.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.brgyofc.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.brgyofc.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.brgyofc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.brgyofc.FillColor = System.Drawing.Color.Transparent
        Me.brgyofc.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.brgyofc.ForeColor = System.Drawing.Color.White
        Me.brgyofc.Location = New System.Drawing.Point(-5, 336)
        Me.brgyofc.Name = "brgyofc"
        Me.brgyofc.Size = New System.Drawing.Size(210, 58)
        Me.brgyofc.TabIndex = 8
        Me.brgyofc.Text = "Barangay Officials"
        '
        'Guna2PictureBox1
        '
        Me.Guna2PictureBox1.Image = Global.CanedoAndrea_BSIT2B.My.Resources.Resources.santodomingo_removebg_preview
        Me.Guna2PictureBox1.ImageRotate = 0!
        Me.Guna2PictureBox1.Location = New System.Drawing.Point(3, 3)
        Me.Guna2PictureBox1.Name = "Guna2PictureBox1"
        Me.Guna2PictureBox1.Size = New System.Drawing.Size(197, 169)
        Me.Guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Guna2PictureBox1.TabIndex = 0
        Me.Guna2PictureBox1.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Transparent
        Me.Panel5.Controls.Add(Me.Label3)
        Me.Panel5.Location = New System.Drawing.Point(206, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(1716, 1077)
        Me.Panel5.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!)
        Me.Label3.Location = New System.Drawing.Point(523, 3)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(512, 31)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Barangay Transactions Inventory System"
        '
        'User
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1904, 1041)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "User"
        Me.Text = "User"
        Me.Panel1.ResumeLayout(False)
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents dash As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents ext As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents brgyofc As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label3 As Label
End Class
