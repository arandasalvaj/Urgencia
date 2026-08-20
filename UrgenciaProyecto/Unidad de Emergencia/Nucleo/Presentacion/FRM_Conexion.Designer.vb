<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Conexion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Conexion))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.TX_Contraseña = New System.Windows.Forms.TextBox()
        Me.TX_Usuario = New System.Windows.Forms.TextBox()
        Me.CMB_Servidor = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BT_Cancelar = New System.Windows.Forms.Button()
        Me.BT_Aceptar = New System.Windows.Forms.Button()
        Me.lb_proceso = New System.Windows.Forms.Label()
        Me.lb_version = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox1.Controls.Add(Me.PictureBox2)
        Me.GroupBox1.Controls.Add(Me.PictureBox3)
        Me.GroupBox1.Controls.Add(Me.TX_Contraseña)
        Me.GroupBox1.Controls.Add(Me.TX_Usuario)
        Me.GroupBox1.Controls.Add(Me.CMB_Servidor)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 43)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(232, 122)
        Me.GroupBox1.TabIndex = 19
        Me.GroupBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(6, 75)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(35, 31)
        Me.PictureBox2.TabIndex = 24
        Me.PictureBox2.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(6, 35)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(35, 34)
        Me.PictureBox3.TabIndex = 23
        Me.PictureBox3.TabStop = False
        '
        'TX_Contraseña
        '
        Me.TX_Contraseña.BackColor = System.Drawing.Color.AliceBlue
        Me.TX_Contraseña.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TX_Contraseña.Location = New System.Drawing.Point(120, 82)
        Me.TX_Contraseña.Name = "TX_Contraseña"
        Me.TX_Contraseña.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TX_Contraseña.Size = New System.Drawing.Size(96, 20)
        Me.TX_Contraseña.TabIndex = 16
        '
        'TX_Usuario
        '
        Me.TX_Usuario.BackColor = System.Drawing.Color.AliceBlue
        Me.TX_Usuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TX_Usuario.Location = New System.Drawing.Point(120, 49)
        Me.TX_Usuario.Name = "TX_Usuario"
        Me.TX_Usuario.Size = New System.Drawing.Size(96, 20)
        Me.TX_Usuario.TabIndex = 15
        '
        'CMB_Servidor
        '
        Me.CMB_Servidor.BackColor = System.Drawing.Color.AliceBlue
        Me.CMB_Servidor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CMB_Servidor.Location = New System.Drawing.Point(120, 18)
        Me.CMB_Servidor.Name = "CMB_Servidor"
        Me.CMB_Servidor.Size = New System.Drawing.Size(96, 21)
        Me.CMB_Servidor.TabIndex = 14
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.Window
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(47, 84)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Contraseña"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Window
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(47, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Usuario"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Window
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(47, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Servidor"
        '
        'BT_Cancelar
        '
        Me.BT_Cancelar.Image = CType(resources.GetObject("BT_Cancelar.Image"), System.Drawing.Image)
        Me.BT_Cancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BT_Cancelar.Location = New System.Drawing.Point(164, 171)
        Me.BT_Cancelar.Name = "BT_Cancelar"
        Me.BT_Cancelar.Size = New System.Drawing.Size(80, 24)
        Me.BT_Cancelar.TabIndex = 18
        Me.BT_Cancelar.Text = "Cancelar"
        Me.BT_Cancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BT_Aceptar
        '
        Me.BT_Aceptar.Image = CType(resources.GetObject("BT_Aceptar.Image"), System.Drawing.Image)
        Me.BT_Aceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BT_Aceptar.Location = New System.Drawing.Point(12, 171)
        Me.BT_Aceptar.Name = "BT_Aceptar"
        Me.BT_Aceptar.Size = New System.Drawing.Size(80, 24)
        Me.BT_Aceptar.TabIndex = 17
        Me.BT_Aceptar.Text = "Aceptar"
        Me.BT_Aceptar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lb_proceso
        '
        Me.lb_proceso.AutoSize = True
        Me.lb_proceso.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_proceso.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lb_proceso.Location = New System.Drawing.Point(15, 9)
        Me.lb_proceso.Name = "lb_proceso"
        Me.lb_proceso.Size = New System.Drawing.Size(133, 13)
        Me.lb_proceso.TabIndex = 30
        Me.lb_proceso.Text = "SISTEMA :URGENCIA"
        '
        'lb_version
        '
        Me.lb_version.AutoSize = True
        Me.lb_version.ForeColor = System.Drawing.Color.Blue
        Me.lb_version.Location = New System.Drawing.Point(147, 27)
        Me.lb_version.Name = "lb_version"
        Me.lb_version.Size = New System.Drawing.Size(45, 13)
        Me.lb_version.TabIndex = 31
        Me.lb_version.Text = "Version "
        '
        'FRM_Conexion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(257, 199)
        Me.Controls.Add(Me.lb_version)
        Me.Controls.Add(Me.lb_proceso)
        Me.Controls.Add(Me.BT_Cancelar)
        Me.Controls.Add(Me.BT_Aceptar)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_Conexion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conexión"
        Me.TransparencyKey = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TX_Contraseña As System.Windows.Forms.TextBox
    Friend WithEvents TX_Usuario As System.Windows.Forms.TextBox
    Friend WithEvents CMB_Servidor As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents BT_Cancelar As System.Windows.Forms.Button
    Friend WithEvents BT_Aceptar As System.Windows.Forms.Button
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents lb_proceso As System.Windows.Forms.Label
    Friend WithEvents lb_version As System.Windows.Forms.Label

End Class
