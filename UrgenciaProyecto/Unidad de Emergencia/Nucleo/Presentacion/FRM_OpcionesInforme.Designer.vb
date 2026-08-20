<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_OpcionesInforme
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_OpcionesInforme))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.opciones_informe = New System.Windows.Forms.ComboBox()
        Me.C1yC2 = New System.Windows.Forms.RadioButton()
        Me.Option11 = New System.Windows.Forms.RadioButton()
        Me.Option10 = New System.Windows.Forms.RadioButton()
        Me.Option9 = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Option8 = New System.Windows.Forms.RadioButton()
        Me.Option7 = New System.Windows.Forms.RadioButton()
        Me.Option5 = New System.Windows.Forms.RadioButton()
        Me.Option6 = New System.Windows.Forms.RadioButton()
        Me.Option4 = New System.Windows.Forms.RadioButton()
        Me.Option3 = New System.Windows.Forms.RadioButton()
        Me.Option2 = New System.Windows.Forms.RadioButton()
        Me.Option1 = New System.Windows.Forms.RadioButton()
        Me.Lbl_Titulo = New System.Windows.Forms.Label()
        Me.Cmb_Mes = New System.Windows.Forms.ComboBox()
        Me.DTPicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Txt_Ano = New System.Windows.Forms.TextBox()
        Me.DTPicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Cmd_Imprimir = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.BT_Excel = New System.Windows.Forms.Button()
        Me.gbxTipos = New System.Windows.Forms.GroupBox()
        Me.rbtAll = New System.Windows.Forms.RadioButton()
        Me.rb3 = New System.Windows.Forms.RadioButton()
        Me.rb2 = New System.Windows.Forms.RadioButton()
        Me.rb1 = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.gbxTipos.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.opciones_informe)
        Me.GroupBox1.Controls.Add(Me.C1yC2)
        Me.GroupBox1.Controls.Add(Me.Option11)
        Me.GroupBox1.Controls.Add(Me.Option10)
        Me.GroupBox1.Controls.Add(Me.Option9)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Option8)
        Me.GroupBox1.Controls.Add(Me.Option7)
        Me.GroupBox1.Controls.Add(Me.Option5)
        Me.GroupBox1.Controls.Add(Me.Option6)
        Me.GroupBox1.Controls.Add(Me.Option4)
        Me.GroupBox1.Controls.Add(Me.Option3)
        Me.GroupBox1.Controls.Add(Me.Option2)
        Me.GroupBox1.Controls.Add(Me.Option1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(256, 46)
        Me.GroupBox1.TabIndex = 0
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
        Me.opciones_informe.Size = New System.Drawing.Size(241, 21)
        Me.opciones_informe.TabIndex = 21
        '
        'C1yC2
        '
        Me.C1yC2.AutoSize = True
        Me.C1yC2.Location = New System.Drawing.Point(6, 157)
        Me.C1yC2.Name = "C1yC2"
        Me.C1yC2.Size = New System.Drawing.Size(106, 17)
        Me.C1yC2.TabIndex = 25
        Me.C1yC2.TabStop = True
        Me.C1yC2.Text = "Historico C1 y C2"
        Me.C1yC2.UseVisualStyleBackColor = True
        Me.C1yC2.Visible = False
        '
        'Option11
        '
        Me.Option11.AutoSize = True
        Me.Option11.Location = New System.Drawing.Point(6, 288)
        Me.Option11.Name = "Option11"
        Me.Option11.Size = New System.Drawing.Size(117, 17)
        Me.Option11.TabIndex = 24
        Me.Option11.TabStop = True
        Me.Option11.Text = "Atenciones REM08"
        Me.Option11.UseVisualStyleBackColor = True
        Me.Option11.Visible = False
        '
        'Option10
        '
        Me.Option10.AutoSize = True
        Me.Option10.Location = New System.Drawing.Point(6, 265)
        Me.Option10.Name = "Option10"
        Me.Option10.Size = New System.Drawing.Size(99, 17)
        Me.Option10.TabIndex = 23
        Me.Option10.TabStop = True
        Me.Option10.Text = "Tiempos Categ."
        Me.Option10.UseVisualStyleBackColor = True
        Me.Option10.Visible = False
        '
        'Option9
        '
        Me.Option9.AutoSize = True
        Me.Option9.Location = New System.Drawing.Point(6, 242)
        Me.Option9.Name = "Option9"
        Me.Option9.Size = New System.Drawing.Size(95, 17)
        Me.Option9.TabIndex = 22
        Me.Option9.TabStop = True
        Me.Option9.Text = "Categorización"
        Me.Option9.UseVisualStyleBackColor = True
        Me.Option9.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 177)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "Resumen"
        Me.Label1.Visible = False
        '
        'Option8
        '
        Me.Option8.AutoSize = True
        Me.Option8.Location = New System.Drawing.Point(6, 219)
        Me.Option8.Name = "Option8"
        Me.Option8.Size = New System.Drawing.Size(87, 17)
        Me.Option8.TabIndex = 3
        Me.Option8.TabStop = True
        Me.Option8.Text = "Insumos Dau"
        Me.Option8.UseVisualStyleBackColor = True
        Me.Option8.Visible = False
        '
        'Option7
        '
        Me.Option7.AutoSize = True
        Me.Option7.Location = New System.Drawing.Point(6, 134)
        Me.Option7.Name = "Option7"
        Me.Option7.Size = New System.Drawing.Size(51, 17)
        Me.Option7.TabIndex = 6
        Me.Option7.TabStop = True
        Me.Option7.Text = "Geca"
        Me.Option7.UseVisualStyleBackColor = True
        Me.Option7.Visible = False
        '
        'Option5
        '
        Me.Option5.AutoSize = True
        Me.Option5.Location = New System.Drawing.Point(6, 111)
        Me.Option5.Name = "Option5"
        Me.Option5.Size = New System.Drawing.Size(78, 17)
        Me.Option5.TabIndex = 5
        Me.Option5.TabStop = True
        Me.Option5.Text = "Intrafamiliar"
        Me.Option5.UseVisualStyleBackColor = True
        Me.Option5.Visible = False
        '
        'Option6
        '
        Me.Option6.AutoSize = True
        Me.Option6.Location = New System.Drawing.Point(6, 199)
        Me.Option6.Name = "Option6"
        Me.Option6.Size = New System.Drawing.Size(70, 17)
        Me.Option6.TabIndex = 2
        Me.Option6.TabStop = True
        Me.Option6.Text = "Resumen"
        Me.Option6.UseVisualStyleBackColor = True
        Me.Option6.Visible = False
        '
        'Option4
        '
        Me.Option4.AutoSize = True
        Me.Option4.Location = New System.Drawing.Point(6, 88)
        Me.Option4.Name = "Option4"
        Me.Option4.Size = New System.Drawing.Size(54, 17)
        Me.Option4.TabIndex = 4
        Me.Option4.TabStop = True
        Me.Option4.Text = "Hogar"
        Me.Option4.UseVisualStyleBackColor = True
        Me.Option4.Visible = False
        '
        'Option3
        '
        Me.Option3.AutoSize = True
        Me.Option3.Location = New System.Drawing.Point(6, 65)
        Me.Option3.Name = "Option3"
        Me.Option3.Size = New System.Drawing.Size(61, 17)
        Me.Option3.TabIndex = 3
        Me.Option3.TabStop = True
        Me.Option3.Text = "Trabajo"
        Me.Option3.UseVisualStyleBackColor = True
        Me.Option3.Visible = False
        '
        'Option2
        '
        Me.Option2.AutoSize = True
        Me.Option2.Location = New System.Drawing.Point(6, 42)
        Me.Option2.Name = "Option2"
        Me.Option2.Size = New System.Drawing.Size(60, 17)
        Me.Option2.TabIndex = 2
        Me.Option2.TabStop = True
        Me.Option2.Text = "Escolar"
        Me.Option2.UseVisualStyleBackColor = True
        Me.Option2.Visible = False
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
        'Lbl_Titulo
        '
        Me.Lbl_Titulo.AutoSize = True
        Me.Lbl_Titulo.Location = New System.Drawing.Point(15, 67)
        Me.Lbl_Titulo.Name = "Lbl_Titulo"
        Me.Lbl_Titulo.Size = New System.Drawing.Size(43, 13)
        Me.Lbl_Titulo.TabIndex = 2
        Me.Lbl_Titulo.Text = "Periodo"
        '
        'Cmb_Mes
        '
        Me.Cmb_Mes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Mes.FormattingEnabled = True
        Me.Cmb_Mes.Location = New System.Drawing.Point(18, 83)
        Me.Cmb_Mes.Name = "Cmb_Mes"
        Me.Cmb_Mes.Size = New System.Drawing.Size(121, 21)
        Me.Cmb_Mes.TabIndex = 3
        '
        'DTPicker1
        '
        Me.DTPicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DTPicker1.Location = New System.Drawing.Point(18, 83)
        Me.DTPicker1.Name = "DTPicker1"
        Me.DTPicker1.Size = New System.Drawing.Size(85, 20)
        Me.DTPicker1.TabIndex = 15
        '
        'Txt_Ano
        '
        Me.Txt_Ano.Location = New System.Drawing.Point(18, 113)
        Me.Txt_Ano.Name = "Txt_Ano"
        Me.Txt_Ano.Size = New System.Drawing.Size(60, 20)
        Me.Txt_Ano.TabIndex = 16
        '
        'DTPicker2
        '
        Me.DTPicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DTPicker2.Location = New System.Drawing.Point(18, 110)
        Me.DTPicker2.Name = "DTPicker2"
        Me.DTPicker2.Size = New System.Drawing.Size(85, 20)
        Me.DTPicker2.TabIndex = 17
        '
        'Cmd_Imprimir
        '
        Me.Cmd_Imprimir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.imprimir
        Me.Cmd_Imprimir.Location = New System.Drawing.Point(274, 17)
        Me.Cmd_Imprimir.Name = "Cmd_Imprimir"
        Me.Cmd_Imprimir.Size = New System.Drawing.Size(51, 54)
        Me.Cmd_Imprimir.TabIndex = 19
        Me.Cmd_Imprimir.Text = "Imprimir"
        Me.Cmd_Imprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Imprimir.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(274, 192)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(51, 54)
        Me.Cmd_Salir.TabIndex = 20
        Me.Cmd_Salir.Text = "Salir"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'BT_Excel
        '
        Me.BT_Excel.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.excel_icon
        Me.BT_Excel.Location = New System.Drawing.Point(274, 17)
        Me.BT_Excel.Name = "BT_Excel"
        Me.BT_Excel.Size = New System.Drawing.Size(51, 54)
        Me.BT_Excel.TabIndex = 18
        Me.BT_Excel.Text = "Excel"
        Me.BT_Excel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.BT_Excel.UseVisualStyleBackColor = True
        Me.BT_Excel.Visible = False
        '
        'gbxTipos
        '
        Me.gbxTipos.Controls.Add(Me.rbtAll)
        Me.gbxTipos.Controls.Add(Me.rb3)
        Me.gbxTipos.Controls.Add(Me.rb2)
        Me.gbxTipos.Controls.Add(Me.rb1)
        Me.gbxTipos.Location = New System.Drawing.Point(12, 139)
        Me.gbxTipos.Name = "gbxTipos"
        Me.gbxTipos.Size = New System.Drawing.Size(191, 109)
        Me.gbxTipos.TabIndex = 21
        Me.gbxTipos.TabStop = False
        Me.gbxTipos.Visible = False
        '
        'rbtAll
        '
        Me.rbtAll.AutoSize = True
        Me.rbtAll.Location = New System.Drawing.Point(6, 81)
        Me.rbtAll.Name = "rbtAll"
        Me.rbtAll.Size = New System.Drawing.Size(113, 17)
        Me.rbtAll.TabIndex = 3
        Me.rbtAll.TabStop = True
        Me.rbtAll.Text = "Todos los ingresos"
        Me.rbtAll.UseVisualStyleBackColor = True
        '
        'rb3
        '
        Me.rb3.AutoSize = True
        Me.rb3.Location = New System.Drawing.Point(6, 57)
        Me.rb3.Name = "rb3"
        Me.rb3.Size = New System.Drawing.Size(152, 17)
        Me.rb3.TabIndex = 2
        Me.rb3.TabStop = True
        Me.rb3.Text = "Ingreso por Hospitalización"
        Me.rb3.UseVisualStyleBackColor = True
        '
        'rb2
        '
        Me.rb2.AutoSize = True
        Me.rb2.Location = New System.Drawing.Point(6, 34)
        Me.rb2.Name = "rb2"
        Me.rb2.Size = New System.Drawing.Size(181, 17)
        Me.rb2.TabIndex = 1
        Me.rb2.TabStop = True
        Me.rb2.Text = "Ingreso por Ordenes de Atención"
        Me.rb2.UseVisualStyleBackColor = True
        '
        'rb1
        '
        Me.rb1.AutoSize = True
        Me.rb1.Location = New System.Drawing.Point(6, 10)
        Me.rb1.Name = "rb1"
        Me.rb1.Size = New System.Drawing.Size(169, 17)
        Me.rb1.TabIndex = 0
        Me.rb1.TabStop = True
        Me.rb1.Text = "Ingreso por Atención Urgencia"
        Me.rb1.UseVisualStyleBackColor = True
        '
        'FRM_OpcionesInforme
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(335, 255)
        Me.Controls.Add(Me.gbxTipos)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.Cmd_Imprimir)
        Me.Controls.Add(Me.BT_Excel)
        Me.Controls.Add(Me.DTPicker2)
        Me.Controls.Add(Me.Txt_Ano)
        Me.Controls.Add(Me.DTPicker1)
        Me.Controls.Add(Me.Cmb_Mes)
        Me.Controls.Add(Me.Lbl_Titulo)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "FRM_OpcionesInforme"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Módulo de Informes"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbxTipos.ResumeLayout(False)
        Me.gbxTipos.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Option7 As System.Windows.Forms.RadioButton
    Friend WithEvents Option5 As System.Windows.Forms.RadioButton
    Friend WithEvents Option4 As System.Windows.Forms.RadioButton
    Friend WithEvents Option3 As System.Windows.Forms.RadioButton
    Friend WithEvents Option2 As System.Windows.Forms.RadioButton
    Friend WithEvents Option1 As System.Windows.Forms.RadioButton
    Friend WithEvents Option8 As System.Windows.Forms.RadioButton
    Friend WithEvents Option6 As System.Windows.Forms.RadioButton
    Friend WithEvents Lbl_Titulo As System.Windows.Forms.Label
    Friend WithEvents Cmb_Mes As System.Windows.Forms.ComboBox
    Friend WithEvents DTPicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Txt_Ano As System.Windows.Forms.TextBox
    Friend WithEvents DTPicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents BT_Excel As System.Windows.Forms.Button
    Friend WithEvents Cmd_Imprimir As System.Windows.Forms.Button
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Option10 As System.Windows.Forms.RadioButton
    Friend WithEvents Option9 As System.Windows.Forms.RadioButton
    Friend WithEvents Option11 As System.Windows.Forms.RadioButton
    Friend WithEvents C1yC2 As System.Windows.Forms.RadioButton
    Friend WithEvents opciones_informe As System.Windows.Forms.ComboBox
    Friend WithEvents gbxTipos As System.Windows.Forms.GroupBox
    Friend WithEvents rb1 As System.Windows.Forms.RadioButton
    Friend WithEvents rb3 As System.Windows.Forms.RadioButton
    Friend WithEvents rb2 As System.Windows.Forms.RadioButton
    Friend WithEvents rbtAll As System.Windows.Forms.RadioButton
End Class
