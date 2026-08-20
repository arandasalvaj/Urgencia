<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_InformesMaternal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_InformesMaternal))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.opciones_informe = New System.Windows.Forms.ComboBox()
        Me.Option1 = New System.Windows.Forms.RadioButton()
        Me.DTPicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Txt_Ano = New System.Windows.Forms.TextBox()
        Me.DTPicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Cmb_Mes = New System.Windows.Forms.ComboBox()
        Me.Lbl_Titulo = New System.Windows.Forms.Label()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.Cmd_Imprimir = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.opciones_informe)
        Me.GroupBox1.Controls.Add(Me.Option1)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(219, 51)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Informes"
        '
        'opciones_informe
        '
        Me.opciones_informe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.opciones_informe.FormattingEnabled = True
        Me.opciones_informe.Items.AddRange(New Object() {"Tránsito", "Escolar", "Trabajo", "Hogar", "Intrafamiliar", "Geca", "Historico C1 y C2"})
        Me.opciones_informe.Location = New System.Drawing.Point(6, 18)
        Me.opciones_informe.Name = "opciones_informe"
        Me.opciones_informe.Size = New System.Drawing.Size(207, 21)
        Me.opciones_informe.TabIndex = 21
        '
        'Option1
        '
        Me.Option1.AutoSize = True
        Me.Option1.Location = New System.Drawing.Point(6, 19)
        Me.Option1.Name = "Option1"
        Me.Option1.Size = New System.Drawing.Size(63, 17)
        Me.Option1.TabIndex = 1
        Me.Option1.TabStop = True
        Me.Option1.Text = "Tránsito"
        Me.Option1.UseVisualStyleBackColor = True
        Me.Option1.Visible = False
        '
        'DTPicker2
        '
        Me.DTPicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DTPicker2.Location = New System.Drawing.Point(11, 125)
        Me.DTPicker2.Name = "DTPicker2"
        Me.DTPicker2.Size = New System.Drawing.Size(85, 20)
        Me.DTPicker2.TabIndex = 22
        '
        'Txt_Ano
        '
        Me.Txt_Ano.Location = New System.Drawing.Point(11, 128)
        Me.Txt_Ano.Name = "Txt_Ano"
        Me.Txt_Ano.Size = New System.Drawing.Size(60, 20)
        Me.Txt_Ano.TabIndex = 21
        '
        'DTPicker1
        '
        Me.DTPicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DTPicker1.Location = New System.Drawing.Point(11, 98)
        Me.DTPicker1.Name = "DTPicker1"
        Me.DTPicker1.Size = New System.Drawing.Size(85, 20)
        Me.DTPicker1.TabIndex = 20
        '
        'Cmb_Mes
        '
        Me.Cmb_Mes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Mes.FormattingEnabled = True
        Me.Cmb_Mes.Location = New System.Drawing.Point(11, 98)
        Me.Cmb_Mes.Name = "Cmb_Mes"
        Me.Cmb_Mes.Size = New System.Drawing.Size(121, 21)
        Me.Cmb_Mes.TabIndex = 19
        '
        'Lbl_Titulo
        '
        Me.Lbl_Titulo.AutoSize = True
        Me.Lbl_Titulo.Location = New System.Drawing.Point(8, 82)
        Me.Lbl_Titulo.Name = "Lbl_Titulo"
        Me.Lbl_Titulo.Size = New System.Drawing.Size(43, 13)
        Me.Lbl_Titulo.TabIndex = 18
        Me.Lbl_Titulo.Text = "Periodo"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(237, 94)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(51, 54)
        Me.Cmd_Salir.TabIndex = 24
        Me.Cmd_Salir.Text = "Salir"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'Cmd_Imprimir
        '
        Me.Cmd_Imprimir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.imprimir
        Me.Cmd_Imprimir.Location = New System.Drawing.Point(237, 12)
        Me.Cmd_Imprimir.Name = "Cmd_Imprimir"
        Me.Cmd_Imprimir.Size = New System.Drawing.Size(51, 54)
        Me.Cmd_Imprimir.TabIndex = 23
        Me.Cmd_Imprimir.Text = "Imprimir"
        Me.Cmd_Imprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Imprimir.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(157, 98)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 45)
        Me.PictureBox1.TabIndex = 25
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'FRM_InformesMaternal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(300, 167)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.Cmd_Imprimir)
        Me.Controls.Add(Me.DTPicker2)
        Me.Controls.Add(Me.Txt_Ano)
        Me.Controls.Add(Me.DTPicker1)
        Me.Controls.Add(Me.Cmb_Mes)
        Me.Controls.Add(Me.Lbl_Titulo)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_InformesMaternal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Módulo Informe Maternal"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents opciones_informe As System.Windows.Forms.ComboBox
    Friend WithEvents Option1 As System.Windows.Forms.RadioButton
    Friend WithEvents DTPicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Txt_Ano As System.Windows.Forms.TextBox
    Friend WithEvents DTPicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Cmb_Mes As System.Windows.Forms.ComboBox
    Friend WithEvents Lbl_Titulo As System.Windows.Forms.Label
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents Cmd_Imprimir As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
