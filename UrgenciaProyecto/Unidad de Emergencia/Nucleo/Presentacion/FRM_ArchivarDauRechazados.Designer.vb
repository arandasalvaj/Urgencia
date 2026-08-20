<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ArchivarDauRechazados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ArchivarDauRechazados))
        Me.GroupBox36 = New System.Windows.Forms.GroupBox()
        Me.cbxMedAlta = New System.Windows.Forms.ComboBox()
        Me.Label75 = New System.Windows.Forms.Label()
        Me.cbxTipoAlta = New System.Windows.Forms.ComboBox()
        Me.Label74 = New System.Windows.Forms.Label()
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.Btn_BuscarDau = New System.Windows.Forms.Button()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.grupo_pac = New System.Windows.Forms.GroupBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.PAC_NUM = New System.Windows.Forms.Label()
        Me.PAC_PAC_Nombre = New System.Windows.Forms.Label()
        Me.PAC_Unidad = New System.Windows.Forms.Label()
        Me.PAC_CAR_NumerFicha = New System.Windows.Forms.Label()
        Me.PAC_Edad = New System.Windows.Forms.Label()
        Me.PAC_PAC_Rut = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.btnSubirPDF = New System.Windows.Forms.Button()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.GroupBox36.SuspendLayout()
        Me.grupo_numfolio.SuspendLayout()
        Me.grupo_pac.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox36
        '
        Me.GroupBox36.Controls.Add(Me.cbxMedAlta)
        Me.GroupBox36.Controls.Add(Me.Label75)
        Me.GroupBox36.Controls.Add(Me.cbxTipoAlta)
        Me.GroupBox36.Controls.Add(Me.Label74)
        Me.GroupBox36.Location = New System.Drawing.Point(10, 81)
        Me.GroupBox36.Name = "GroupBox36"
        Me.GroupBox36.Size = New System.Drawing.Size(414, 73)
        Me.GroupBox36.TabIndex = 72
        Me.GroupBox36.TabStop = False
        Me.GroupBox36.Text = "Profesional que Ingresa Rechazo "
        '
        'cbxMedAlta
        '
        Me.cbxMedAlta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxMedAlta.FormattingEnabled = True
        Me.cbxMedAlta.Location = New System.Drawing.Point(147, 35)
        Me.cbxMedAlta.Name = "cbxMedAlta"
        Me.cbxMedAlta.Size = New System.Drawing.Size(254, 21)
        Me.cbxMedAlta.TabIndex = 3
        '
        'Label75
        '
        Me.Label75.AutoSize = True
        Me.Label75.Location = New System.Drawing.Point(147, 20)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(144, 13)
        Me.Label75.TabIndex = 2
        Me.Label75.Text = "Médico / Matrón (a) Tratante"
        '
        'cbxTipoAlta
        '
        Me.cbxTipoAlta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxTipoAlta.FormattingEnabled = True
        Me.cbxTipoAlta.Location = New System.Drawing.Point(7, 35)
        Me.cbxTipoAlta.Name = "cbxTipoAlta"
        Me.cbxTipoAlta.Size = New System.Drawing.Size(121, 21)
        Me.cbxTipoAlta.TabIndex = 1
        '
        'Label74
        '
        Me.Label74.AutoSize = True
        Me.Label74.Location = New System.Drawing.Point(7, 20)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(83, 13)
        Me.Label74.TabIndex = 0
        Me.Label74.Text = "Tipo Profesional"
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.Btn_BuscarDau)
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Location = New System.Drawing.Point(10, 10)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(193, 63)
        Me.grupo_numfolio.TabIndex = 73
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Número de Folio"
        '
        'Btn_BuscarDau
        '
        Me.Btn_BuscarDau.BackgroundImage = Global.Unidad_de_Emergencia.My.Resources.Resources.search1
        Me.Btn_BuscarDau.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_BuscarDau.Location = New System.Drawing.Point(147, 20)
        Me.Btn_BuscarDau.Name = "Btn_BuscarDau"
        Me.Btn_BuscarDau.Size = New System.Drawing.Size(34, 29)
        Me.Btn_BuscarDau.TabIndex = 51
        Me.Btn_BuscarDau.UseVisualStyleBackColor = True
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(7, 19)
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(134, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'grupo_pac
        '
        Me.grupo_pac.Controls.Add(Me.Label35)
        Me.grupo_pac.Controls.Add(Me.PAC_NUM)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Nombre)
        Me.grupo_pac.Controls.Add(Me.PAC_Unidad)
        Me.grupo_pac.Controls.Add(Me.PAC_CAR_NumerFicha)
        Me.grupo_pac.Controls.Add(Me.PAC_Edad)
        Me.grupo_pac.Controls.Add(Me.PAC_PAC_Rut)
        Me.grupo_pac.Controls.Add(Me.Label36)
        Me.grupo_pac.Controls.Add(Me.Label34)
        Me.grupo_pac.Location = New System.Drawing.Point(211, 10)
        Me.grupo_pac.Name = "grupo_pac"
        Me.grupo_pac.Size = New System.Drawing.Size(362, 63)
        Me.grupo_pac.TabIndex = 74
        Me.grupo_pac.TabStop = False
        Me.grupo_pac.Text = "DATOS PACIENTE"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(208, 40)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(32, 13)
        Me.Label35.TabIndex = 53
        Me.Label35.Text = "Edad"
        '
        'PAC_NUM
        '
        Me.PAC_NUM.AutoSize = True
        Me.PAC_NUM.Location = New System.Drawing.Point(287, 11)
        Me.PAC_NUM.Name = "PAC_NUM"
        Me.PAC_NUM.Size = New System.Drawing.Size(45, 13)
        Me.PAC_NUM.TabIndex = 62
        Me.PAC_NUM.Text = "Label13"
        Me.PAC_NUM.Visible = False
        '
        'PAC_PAC_Nombre
        '
        Me.PAC_PAC_Nombre.AutoSize = True
        Me.PAC_PAC_Nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Nombre.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Nombre.Location = New System.Drawing.Point(3, 15)
        Me.PAC_PAC_Nombre.Name = "PAC_PAC_Nombre"
        Me.PAC_PAC_Nombre.Size = New System.Drawing.Size(81, 18)
        Me.PAC_PAC_Nombre.TabIndex = 61
        Me.PAC_PAC_Nombre.Text = "NOMBRE"
        '
        'PAC_Unidad
        '
        Me.PAC_Unidad.AutoSize = True
        Me.PAC_Unidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Unidad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Unidad.Location = New System.Drawing.Point(285, 40)
        Me.PAC_Unidad.Name = "PAC_Unidad"
        Me.PAC_Unidad.Size = New System.Drawing.Size(55, 13)
        Me.PAC_Unidad.TabIndex = 60
        Me.PAC_Unidad.Text = "UNIDAD"
        '
        'PAC_CAR_NumerFicha
        '
        Me.PAC_CAR_NumerFicha.AutoSize = True
        Me.PAC_CAR_NumerFicha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_CAR_NumerFicha.ForeColor = System.Drawing.Color.Blue
        Me.PAC_CAR_NumerFicha.Location = New System.Drawing.Point(145, 40)
        Me.PAC_CAR_NumerFicha.Name = "PAC_CAR_NumerFicha"
        Me.PAC_CAR_NumerFicha.Size = New System.Drawing.Size(43, 13)
        Me.PAC_CAR_NumerFicha.TabIndex = 60
        Me.PAC_CAR_NumerFicha.Text = "FICHA"
        '
        'PAC_Edad
        '
        Me.PAC_Edad.AutoSize = True
        Me.PAC_Edad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_Edad.ForeColor = System.Drawing.Color.Blue
        Me.PAC_Edad.Location = New System.Drawing.Point(245, 40)
        Me.PAC_Edad.Name = "PAC_Edad"
        Me.PAC_Edad.Size = New System.Drawing.Size(41, 13)
        Me.PAC_Edad.TabIndex = 59
        Me.PAC_Edad.Text = "EDAD"
        '
        'PAC_PAC_Rut
        '
        Me.PAC_PAC_Rut.AutoSize = True
        Me.PAC_PAC_Rut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAC_PAC_Rut.ForeColor = System.Drawing.Color.Blue
        Me.PAC_PAC_Rut.Location = New System.Drawing.Point(25, 40)
        Me.PAC_PAC_Rut.Name = "PAC_PAC_Rut"
        Me.PAC_PAC_Rut.Size = New System.Drawing.Size(33, 13)
        Me.PAC_PAC_Rut.TabIndex = 59
        Me.PAC_PAC_Rut.Text = "RUT"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(102, 40)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(45, 13)
        Me.Label36.TabIndex = 51
        Me.Label36.Text = "N°Ficha"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(2, 40)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(24, 13)
        Me.Label34.TabIndex = 43
        Me.Label34.Text = "Rut"
        '
        'btnSubirPDF
        '
        Me.btnSubirPDF.Image = CType(resources.GetObject("btnSubirPDF.Image"), System.Drawing.Image)
        Me.btnSubirPDF.Location = New System.Drawing.Point(439, 105)
        Me.btnSubirPDF.Name = "btnSubirPDF"
        Me.btnSubirPDF.Size = New System.Drawing.Size(42, 49)
        Me.btnSubirPDF.TabIndex = 75
        Me.btnSubirPDF.UseVisualStyleBackColor = True
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(531, 105)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(42, 49)
        Me.Cmd_Salir.TabIndex = 95
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Image = CType(resources.GetObject("btnLimpiar.Image"), System.Drawing.Image)
        Me.btnLimpiar.Location = New System.Drawing.Point(485, 105)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(42, 49)
        Me.btnLimpiar.TabIndex = 96
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'FRM_ArchivarDauRechazados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(583, 167)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.btnSubirPDF)
        Me.Controls.Add(Me.grupo_pac)
        Me.Controls.Add(Me.grupo_numfolio)
        Me.Controls.Add(Me.GroupBox36)
        Me.MaximizeBox = False
        Me.Name = "FRM_ArchivarDauRechazados"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Archivar Dau Rechazados"
        Me.GroupBox36.ResumeLayout(False)
        Me.GroupBox36.PerformLayout()
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.grupo_pac.ResumeLayout(False)
        Me.grupo_pac.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox36 As GroupBox
    Friend WithEvents cbxMedAlta As ComboBox
    Friend WithEvents Label75 As Label
    Friend WithEvents cbxTipoAlta As ComboBox
    Friend WithEvents Label74 As Label
    Friend WithEvents grupo_numfolio As GroupBox
    Friend WithEvents Btn_BuscarDau As Button
    Friend WithEvents RPA_FOR_NumerFormu As TextBox
    Friend WithEvents grupo_pac As GroupBox
    Friend WithEvents Label35 As Label
    Friend WithEvents PAC_NUM As Label
    Friend WithEvents PAC_PAC_Nombre As Label
    Friend WithEvents PAC_Unidad As Label
    Friend WithEvents PAC_CAR_NumerFicha As Label
    Friend WithEvents PAC_Edad As Label
    Friend WithEvents PAC_PAC_Rut As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents btnSubirPDF As Button
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents btnLimpiar As Button
End Class
