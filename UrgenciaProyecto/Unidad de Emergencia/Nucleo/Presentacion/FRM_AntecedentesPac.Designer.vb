<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_AntecedentesPac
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_AntecedentesPac))
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.RPA_FDA_TelAcomp = New System.Windows.Forms.TextBox()
        Me.RPA_FDA_NombAcomp = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.RPA_FDA_RutAcomp = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbl_nombrePac = New System.Windows.Forms.Label()
        Me.TAB_TipoPrevGlosa = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TAB_FormaPagoGlosa = New System.Windows.Forms.ComboBox()
        Me.Llb_Benef2 = New System.Windows.Forms.Label()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.SER_DER_Descripcio = New System.Windows.Forms.ComboBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.SER_PRO_Descripcio = New System.Windows.Forms.ComboBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Lbl_NroAmbu = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TAB_Text = New System.Windows.Forms.ComboBox()
        Me.RPA_FDA_NumerAmbu = New System.Windows.Forms.TextBox()
        Me.RPA_FDA_EnferText = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.Label16)
        Me.GroupBox9.Controls.Add(Me.RPA_FDA_TelAcomp)
        Me.GroupBox9.Controls.Add(Me.RPA_FDA_NombAcomp)
        Me.GroupBox9.Controls.Add(Me.Label12)
        Me.GroupBox9.Controls.Add(Me.Label17)
        Me.GroupBox9.Controls.Add(Me.RPA_FDA_RutAcomp)
        Me.GroupBox9.Location = New System.Drawing.Point(2, 125)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(562, 62)
        Me.GroupBox9.TabIndex = 21
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Datos del Familiar"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(17, 20)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(96, 13)
        Me.Label16.TabIndex = 6
        Me.Label16.Text = "Nombre del familiar"
        '
        'RPA_FDA_TelAcomp
        '
        Me.RPA_FDA_TelAcomp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FDA_TelAcomp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_TelAcomp.Location = New System.Drawing.Point(429, 36)
        Me.RPA_FDA_TelAcomp.Name = "RPA_FDA_TelAcomp"
        Me.RPA_FDA_TelAcomp.ReadOnly = True
        Me.RPA_FDA_TelAcomp.Size = New System.Drawing.Size(114, 20)
        Me.RPA_FDA_TelAcomp.TabIndex = 11
        '
        'RPA_FDA_NombAcomp
        '
        Me.RPA_FDA_NombAcomp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FDA_NombAcomp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_NombAcomp.Location = New System.Drawing.Point(20, 36)
        Me.RPA_FDA_NombAcomp.Name = "RPA_FDA_NombAcomp"
        Me.RPA_FDA_NombAcomp.ReadOnly = True
        Me.RPA_FDA_NombAcomp.Size = New System.Drawing.Size(278, 20)
        Me.RPA_FDA_NombAcomp.TabIndex = 7
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(426, 20)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(49, 13)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "Teléfono"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(302, 20)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(24, 13)
        Me.Label17.TabIndex = 8
        Me.Label17.Text = "Rut"
        '
        'RPA_FDA_RutAcomp
        '
        Me.RPA_FDA_RutAcomp.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FDA_RutAcomp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_RutAcomp.Location = New System.Drawing.Point(305, 37)
        Me.RPA_FDA_RutAcomp.Name = "RPA_FDA_RutAcomp"
        Me.RPA_FDA_RutAcomp.ReadOnly = True
        Me.RPA_FDA_RutAcomp.Size = New System.Drawing.Size(114, 20)
        Me.RPA_FDA_RutAcomp.TabIndex = 9
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(17, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Nombre:"
        '
        'lbl_nombrePac
        '
        Me.lbl_nombrePac.AutoSize = True
        Me.lbl_nombrePac.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbl_nombrePac.Location = New System.Drawing.Point(98, 16)
        Me.lbl_nombrePac.Name = "lbl_nombrePac"
        Me.lbl_nombrePac.Size = New System.Drawing.Size(37, 13)
        Me.lbl_nombrePac.TabIndex = 23
        Me.lbl_nombrePac.Text = "----------"
        '
        'TAB_TipoPrevGlosa
        '
        Me.TAB_TipoPrevGlosa.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TAB_TipoPrevGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_TipoPrevGlosa.FormattingEnabled = True
        Me.TAB_TipoPrevGlosa.Location = New System.Drawing.Point(310, 45)
        Me.TAB_TipoPrevGlosa.Name = "TAB_TipoPrevGlosa"
        Me.TAB_TipoPrevGlosa.Size = New System.Drawing.Size(174, 21)
        Me.TAB_TipoPrevGlosa.TabIndex = 25
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(17, 53)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(64, 13)
        Me.Label10.TabIndex = 26
        Me.Label10.Text = "Forma Pago"
        '
        'TAB_FormaPagoGlosa
        '
        Me.TAB_FormaPagoGlosa.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TAB_FormaPagoGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_FormaPagoGlosa.FormattingEnabled = True
        Me.TAB_FormaPagoGlosa.Location = New System.Drawing.Point(101, 45)
        Me.TAB_FormaPagoGlosa.Name = "TAB_FormaPagoGlosa"
        Me.TAB_FormaPagoGlosa.Size = New System.Drawing.Size(100, 21)
        Me.TAB_FormaPagoGlosa.TabIndex = 24
        '
        'Llb_Benef2
        '
        Me.Llb_Benef2.AutoSize = True
        Me.Llb_Benef2.Location = New System.Drawing.Point(218, 53)
        Me.Llb_Benef2.Name = "Llb_Benef2"
        Me.Llb_Benef2.Size = New System.Drawing.Size(86, 13)
        Me.Llb_Benef2.TabIndex = 27
        Me.Llb_Benef2.Text = "Tipo Beneficiario"
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(468, 59)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(75, 38)
        Me.Cmd_Salir.TabIndex = 28
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'GroupBox6
        '
        Me.GroupBox6.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox6.Controls.Add(Me.SER_DER_Descripcio)
        Me.GroupBox6.Controls.Add(Me.Label19)
        Me.GroupBox6.Controls.Add(Me.Cmd_Salir)
        Me.GroupBox6.Controls.Add(Me.SER_PRO_Descripcio)
        Me.GroupBox6.Controls.Add(Me.Label18)
        Me.GroupBox6.Controls.Add(Me.Lbl_NroAmbu)
        Me.GroupBox6.Controls.Add(Me.Label14)
        Me.GroupBox6.Controls.Add(Me.TAB_Text)
        Me.GroupBox6.Controls.Add(Me.RPA_FDA_NumerAmbu)
        Me.GroupBox6.Location = New System.Drawing.Point(2, 193)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(562, 101)
        Me.GroupBox6.TabIndex = 29
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Datos Procedencia"
        '
        'SER_DER_Descripcio
        '
        Me.SER_DER_Descripcio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.SER_DER_Descripcio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SER_DER_Descripcio.FormattingEnabled = True
        Me.SER_DER_Descripcio.Location = New System.Drawing.Point(157, 32)
        Me.SER_DER_Descripcio.Name = "SER_DER_Descripcio"
        Me.SER_DER_Descripcio.Size = New System.Drawing.Size(147, 21)
        Me.SER_DER_Descripcio.TabIndex = 3
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(157, 16)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(53, 13)
        Me.Label19.TabIndex = 2
        Me.Label19.Text = "Derivador"
        '
        'SER_PRO_Descripcio
        '
        Me.SER_PRO_Descripcio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.SER_PRO_Descripcio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SER_PRO_Descripcio.FormattingEnabled = True
        Me.SER_PRO_Descripcio.Location = New System.Drawing.Point(20, 32)
        Me.SER_PRO_Descripcio.Name = "SER_PRO_Descripcio"
        Me.SER_PRO_Descripcio.Size = New System.Drawing.Size(110, 21)
        Me.SER_PRO_Descripcio.TabIndex = 1
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(17, 16)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(67, 13)
        Me.Label18.TabIndex = 0
        Me.Label18.Text = "Procedencia"
        '
        'Lbl_NroAmbu
        '
        Me.Lbl_NroAmbu.AutoSize = True
        Me.Lbl_NroAmbu.Location = New System.Drawing.Point(17, 72)
        Me.Lbl_NroAmbu.Name = "Lbl_NroAmbu"
        Me.Lbl_NroAmbu.Size = New System.Drawing.Size(77, 13)
        Me.Lbl_NroAmbu.TabIndex = 4
        Me.Lbl_NroAmbu.Text = "Nº Ambulancia"
        Me.Lbl_NroAmbu.Visible = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(334, 16)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(105, 13)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "Medio de Transporte"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TAB_Text
        '
        Me.TAB_Text.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TAB_Text.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_Text.FormattingEnabled = True
        Me.TAB_Text.Location = New System.Drawing.Point(337, 32)
        Me.TAB_Text.Name = "TAB_Text"
        Me.TAB_Text.Size = New System.Drawing.Size(174, 21)
        Me.TAB_Text.TabIndex = 3
        '
        'RPA_FDA_NumerAmbu
        '
        Me.RPA_FDA_NumerAmbu.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FDA_NumerAmbu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_NumerAmbu.Location = New System.Drawing.Point(101, 70)
        Me.RPA_FDA_NumerAmbu.Name = "RPA_FDA_NumerAmbu"
        Me.RPA_FDA_NumerAmbu.ReadOnly = True
        Me.RPA_FDA_NumerAmbu.Size = New System.Drawing.Size(74, 20)
        Me.RPA_FDA_NumerAmbu.TabIndex = 5
        Me.RPA_FDA_NumerAmbu.Visible = False
        '
        'RPA_FDA_EnferText
        '
        Me.RPA_FDA_EnferText.BackColor = System.Drawing.Color.LightSteelBlue
        Me.RPA_FDA_EnferText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_EnferText.Location = New System.Drawing.Point(101, 82)
        Me.RPA_FDA_EnferText.Name = "RPA_FDA_EnferText"
        Me.RPA_FDA_EnferText.ReadOnly = True
        Me.RPA_FDA_EnferText.Size = New System.Drawing.Size(442, 20)
        Me.RPA_FDA_EnferText.TabIndex = 31
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(17, 84)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(67, 13)
        Me.Label13.TabIndex = 30
        Me.Label13.Text = "Observación"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.RPA_FDA_EnferText)
        Me.GroupBox1.Controls.Add(Me.lbl_nombrePac)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.TAB_FormaPagoGlosa)
        Me.GroupBox1.Controls.Add(Me.Llb_Benef2)
        Me.GroupBox1.Controls.Add(Me.TAB_TipoPrevGlosa)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(562, 110)
        Me.GroupBox1.TabIndex = 32
        Me.GroupBox1.TabStop = False
        '
        'FRM_AntecedentesPac
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.ClientSize = New System.Drawing.Size(572, 298)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.GroupBox9)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_AntecedentesPac"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Antecedentes de la Admisión del Paciente"
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents RPA_FDA_TelAcomp As System.Windows.Forms.TextBox
    Friend WithEvents RPA_FDA_NombAcomp As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents RPA_FDA_RutAcomp As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lbl_nombrePac As System.Windows.Forms.Label
    Friend WithEvents TAB_TipoPrevGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents TAB_FormaPagoGlosa As System.Windows.Forms.ComboBox
    Friend WithEvents Llb_Benef2 As System.Windows.Forms.Label
    Friend WithEvents Cmd_Salir As System.Windows.Forms.Button
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents SER_DER_Descripcio As System.Windows.Forms.ComboBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents SER_PRO_Descripcio As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents TAB_Text As System.Windows.Forms.ComboBox
    Friend WithEvents RPA_FDA_NumerAmbu As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_NroAmbu As System.Windows.Forms.Label
    Friend WithEvents RPA_FDA_EnferText As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
End Class
