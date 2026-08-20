<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ElementosEliminados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ElementosEliminados))
        Me.grupo_motivo = New System.Windows.Forms.GroupBox()
        Me.cmb_TipoProf = New System.Windows.Forms.ComboBox()
        Me.lblTipoProf = New System.Windows.Forms.Label()
        Me.btnFavorito = New System.Windows.Forms.Button()
        Me.rbtObsMatrona = New System.Windows.Forms.RadioButton()
        Me.lbl_matronaTrat = New System.Windows.Forms.Label()
        Me.CmbMatronaTratante = New System.Windows.Forms.ComboBox()
        Me.Cmb_Turno = New System.Windows.Forms.ComboBox()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.CmbMedicoTratante = New System.Windows.Forms.ComboBox()
        Me.TAB_EnferNotGlosa = New System.Windows.Forms.ComboBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.grb_procedencia = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SER_DER_Descripcio = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.SER_PRO_Descripcio = New System.Windows.Forms.ComboBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.RPA_FDA_HipotDiagn = New System.Windows.Forms.RichTextBox()
        Me.grupo_motivo.SuspendLayout()
        Me.grb_procedencia.SuspendLayout()
        Me.SuspendLayout()
        '
        'grupo_motivo
        '
        Me.grupo_motivo.Controls.Add(Me.cmb_TipoProf)
        Me.grupo_motivo.Controls.Add(Me.lblTipoProf)
        Me.grupo_motivo.Controls.Add(Me.btnFavorito)
        Me.grupo_motivo.Controls.Add(Me.rbtObsMatrona)
        Me.grupo_motivo.Controls.Add(Me.lbl_matronaTrat)
        Me.grupo_motivo.Controls.Add(Me.CmbMatronaTratante)
        Me.grupo_motivo.Controls.Add(Me.Cmb_Turno)
        Me.grupo_motivo.Controls.Add(Me.Label33)
        Me.grupo_motivo.Controls.Add(Me.Label24)
        Me.grupo_motivo.Controls.Add(Me.CmbMedicoTratante)
        Me.grupo_motivo.Controls.Add(Me.TAB_EnferNotGlosa)
        Me.grupo_motivo.Controls.Add(Me.Label39)
        Me.grupo_motivo.Location = New System.Drawing.Point(2, 12)
        Me.grupo_motivo.Name = "grupo_motivo"
        Me.grupo_motivo.Size = New System.Drawing.Size(232, 230)
        Me.grupo_motivo.TabIndex = 55
        Me.grupo_motivo.TabStop = False
        '
        'cmb_TipoProf
        '
        Me.cmb_TipoProf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_TipoProf.FormattingEnabled = True
        Me.cmb_TipoProf.Location = New System.Drawing.Point(7, 65)
        Me.cmb_TipoProf.Name = "cmb_TipoProf"
        Me.cmb_TipoProf.Size = New System.Drawing.Size(219, 21)
        Me.cmb_TipoProf.TabIndex = 63
        '
        'lblTipoProf
        '
        Me.lblTipoProf.AutoSize = True
        Me.lblTipoProf.Location = New System.Drawing.Point(4, 49)
        Me.lblTipoProf.Name = "lblTipoProf"
        Me.lblTipoProf.Size = New System.Drawing.Size(83, 13)
        Me.lblTipoProf.TabIndex = 62
        Me.lblTipoProf.Text = "Tipo Profesional"
        '
        'btnFavorito
        '
        Me.btnFavorito.Image = CType(resources.GetObject("btnFavorito.Image"), System.Drawing.Image)
        Me.btnFavorito.Location = New System.Drawing.Point(104, 34)
        Me.btnFavorito.Name = "btnFavorito"
        Me.btnFavorito.Size = New System.Drawing.Size(30, 30)
        Me.btnFavorito.TabIndex = 61
        Me.btnFavorito.UseVisualStyleBackColor = True
        '
        'rbtObsMatrona
        '
        Me.rbtObsMatrona.AutoSize = True
        Me.rbtObsMatrona.Location = New System.Drawing.Point(10, 18)
        Me.rbtObsMatrona.Name = "rbtObsMatrona"
        Me.rbtObsMatrona.Size = New System.Drawing.Size(85, 17)
        Me.rbtObsMatrona.TabIndex = 60
        Me.rbtObsMatrona.TabStop = True
        Me.rbtObsMatrona.Text = "Observación"
        Me.rbtObsMatrona.UseVisualStyleBackColor = True
        Me.rbtObsMatrona.Visible = False
        '
        'lbl_matronaTrat
        '
        Me.lbl_matronaTrat.AutoSize = True
        Me.lbl_matronaTrat.Location = New System.Drawing.Point(4, 136)
        Me.lbl_matronaTrat.Name = "lbl_matronaTrat"
        Me.lbl_matronaTrat.Size = New System.Drawing.Size(89, 13)
        Me.lbl_matronaTrat.TabIndex = 54
        Me.lbl_matronaTrat.Text = "Matrona Tratante"
        Me.lbl_matronaTrat.Visible = False
        '
        'CmbMatronaTratante
        '
        Me.CmbMatronaTratante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbMatronaTratante.FormattingEnabled = True
        Me.CmbMatronaTratante.Location = New System.Drawing.Point(7, 152)
        Me.CmbMatronaTratante.Name = "CmbMatronaTratante"
        Me.CmbMatronaTratante.Size = New System.Drawing.Size(220, 21)
        Me.CmbMatronaTratante.TabIndex = 55
        Me.CmbMatronaTratante.Visible = False
        '
        'Cmb_Turno
        '
        Me.Cmb_Turno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Turno.FormattingEnabled = True
        Me.Cmb_Turno.Location = New System.Drawing.Point(141, 14)
        Me.Cmb_Turno.Name = "Cmb_Turno"
        Me.Cmb_Turno.Size = New System.Drawing.Size(85, 21)
        Me.Cmb_Turno.TabIndex = 58
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(101, 18)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(35, 13)
        Me.Label33.TabIndex = 57
        Me.Label33.Text = "Turno"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(4, 92)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(85, 13)
        Me.Label24.TabIndex = 45
        Me.Label24.Text = "Médico Tratante"
        '
        'CmbMedicoTratante
        '
        Me.CmbMedicoTratante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbMedicoTratante.FormattingEnabled = True
        Me.CmbMedicoTratante.Location = New System.Drawing.Point(7, 108)
        Me.CmbMedicoTratante.Name = "CmbMedicoTratante"
        Me.CmbMedicoTratante.Size = New System.Drawing.Size(220, 21)
        Me.CmbMedicoTratante.TabIndex = 46
        '
        'TAB_EnferNotGlosa
        '
        Me.TAB_EnferNotGlosa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TAB_EnferNotGlosa.FormattingEnabled = True
        Me.TAB_EnferNotGlosa.Location = New System.Drawing.Point(7, 200)
        Me.TAB_EnferNotGlosa.Name = "TAB_EnferNotGlosa"
        Me.TAB_EnferNotGlosa.Size = New System.Drawing.Size(221, 21)
        Me.TAB_EnferNotGlosa.TabIndex = 15
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Location = New System.Drawing.Point(4, 183)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(116, 13)
        Me.Label39.TabIndex = 14
        Me.Label39.Text = "Notificación Obligatoria"
        '
        'grb_procedencia
        '
        Me.grb_procedencia.BackColor = System.Drawing.Color.Transparent
        Me.grb_procedencia.Controls.Add(Me.Button1)
        Me.grb_procedencia.Controls.Add(Me.SER_DER_Descripcio)
        Me.grb_procedencia.Controls.Add(Me.Label13)
        Me.grb_procedencia.Controls.Add(Me.SER_PRO_Descripcio)
        Me.grb_procedencia.Controls.Add(Me.Label21)
        Me.grb_procedencia.Location = New System.Drawing.Point(240, 12)
        Me.grb_procedencia.Name = "grb_procedencia"
        Me.grb_procedencia.Size = New System.Drawing.Size(253, 67)
        Me.grb_procedencia.TabIndex = 67
        Me.grb_procedencia.TabStop = False
        Me.grb_procedencia.Visible = False
        '
        'Button1
        '
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.Location = New System.Drawing.Point(225, 39)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(22, 22)
        Me.Button1.TabIndex = 8
        Me.Button1.UseVisualStyleBackColor = True
        '
        'SER_DER_Descripcio
        '
        Me.SER_DER_Descripcio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.SER_DER_Descripcio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SER_DER_Descripcio.FormattingEnabled = True
        Me.SER_DER_Descripcio.Location = New System.Drawing.Point(65, 41)
        Me.SER_DER_Descripcio.Name = "SER_DER_Descripcio"
        Me.SER_DER_Descripcio.Size = New System.Drawing.Size(157, 21)
        Me.SER_DER_Descripcio.TabIndex = 7
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(6, 45)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(53, 13)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Derivador"
        '
        'SER_PRO_Descripcio
        '
        Me.SER_PRO_Descripcio.BackColor = System.Drawing.Color.LightSteelBlue
        Me.SER_PRO_Descripcio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SER_PRO_Descripcio.FormattingEnabled = True
        Me.SER_PRO_Descripcio.Location = New System.Drawing.Point(75, 14)
        Me.SER_PRO_Descripcio.Name = "SER_PRO_Descripcio"
        Me.SER_PRO_Descripcio.Size = New System.Drawing.Size(157, 21)
        Me.SER_PRO_Descripcio.TabIndex = 5
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(5, 17)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(67, 13)
        Me.Label21.TabIndex = 4
        Me.Label21.Text = "Procedencia"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(245, 82)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(48, 39)
        Me.Label25.TabIndex = 69
        Me.Label25.Text = "Motivo " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "de" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Consulta"
        Me.Label25.Visible = False
        '
        'RPA_FDA_HipotDiagn
        '
        Me.RPA_FDA_HipotDiagn.BackColor = System.Drawing.Color.White
        Me.RPA_FDA_HipotDiagn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FDA_HipotDiagn.Location = New System.Drawing.Point(307, 82)
        Me.RPA_FDA_HipotDiagn.Name = "RPA_FDA_HipotDiagn"
        Me.RPA_FDA_HipotDiagn.Size = New System.Drawing.Size(318, 70)
        Me.RPA_FDA_HipotDiagn.TabIndex = 68
        Me.RPA_FDA_HipotDiagn.Text = ""
        Me.RPA_FDA_HipotDiagn.Visible = False
        '
        'FRM_ElementosEliminados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 258)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.RPA_FDA_HipotDiagn)
        Me.Controls.Add(Me.grb_procedencia)
        Me.Controls.Add(Me.grupo_motivo)
        Me.Name = "FRM_ElementosEliminados"
        Me.Text = "FRM_ElementosEliminados"
        Me.grupo_motivo.ResumeLayout(False)
        Me.grupo_motivo.PerformLayout()
        Me.grb_procedencia.ResumeLayout(False)
        Me.grb_procedencia.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grupo_motivo As GroupBox
    Friend WithEvents cmb_TipoProf As ComboBox
    Friend WithEvents lblTipoProf As Label
    Friend WithEvents btnFavorito As Button
    Friend WithEvents rbtObsMatrona As RadioButton
    Friend WithEvents lbl_matronaTrat As Label
    Friend WithEvents CmbMatronaTratante As ComboBox
    Friend WithEvents Cmb_Turno As ComboBox
    Friend WithEvents Label33 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents CmbMedicoTratante As ComboBox
    Friend WithEvents TAB_EnferNotGlosa As ComboBox
    Friend WithEvents Label39 As Label
    Friend WithEvents grb_procedencia As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents SER_DER_Descripcio As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents SER_PRO_Descripcio As ComboBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents RPA_FDA_HipotDiagn As RichTextBox
End Class
