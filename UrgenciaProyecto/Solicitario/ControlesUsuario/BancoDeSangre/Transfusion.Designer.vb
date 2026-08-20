<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Transfusion
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Transfusion))
        Me.rbCaracterEmergencia = New System.Windows.Forms.RadioButton()
        Me.rbCaracterInmediata = New System.Windows.Forms.RadioButton()
        Me.rbCaracterUrgente = New System.Windows.Forms.RadioButton()
        Me.rbCaracterNoUrgente = New System.Windows.Forms.RadioButton()
        Me.rbCaracterOtros = New System.Windows.Forms.RadioButton()
        Me.gbCaracter = New System.Windows.Forms.GroupBox()
        Me.txtCaracterOtros = New System.Windows.Forms.TextBox()
        Me.btnGlobulosRojos = New System.Windows.Forms.Button()
        Me.btnCrioprecipitado = New System.Windows.Forms.Button()
        Me.btnPlaquetas = New System.Windows.Forms.Button()
        Me.btnPlasmaFescoCongelado = New System.Windows.Forms.Button()
        Me.gbAcciones = New System.Windows.Forms.GroupBox()
        Me.dgvSolicitud = New System.Windows.Forms.DataGridView()
        Me.btnGrabar = New System.Windows.Forms.PictureBox()
        Me.btnImprimir = New System.Windows.Forms.PictureBox()
        Me.gbBotonera = New System.Windows.Forms.GroupBox()
        Me.gbCaracter.SuspendLayout
        Me.gbAcciones.SuspendLayout
        CType(Me.dgvSolicitud,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.btnGrabar,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.btnImprimir,System.ComponentModel.ISupportInitialize).BeginInit
        Me.gbBotonera.SuspendLayout
        Me.SuspendLayout
        '
        'rbCaracterEmergencia
        '
        Me.rbCaracterEmergencia.AutoSize = true
        Me.rbCaracterEmergencia.Location = New System.Drawing.Point(6, 19)
        Me.rbCaracterEmergencia.Name = "rbCaracterEmergencia"
        Me.rbCaracterEmergencia.Size = New System.Drawing.Size(540, 17)
        Me.rbCaracterEmergencia.TabIndex = 1
        Me.rbCaracterEmergencia.TabStop = true
        Me.rbCaracterEmergencia.Text = "Emergencia (Sin pruebas de compatibilidad, 20 minutos. De exclusiva responsabilid"& _ 
    "ad del médico que indica.)"
        Me.rbCaracterEmergencia.UseVisualStyleBackColor = true
        '
        'rbCaracterInmediata
        '
        Me.rbCaracterInmediata.AutoSize = true
        Me.rbCaracterInmediata.Location = New System.Drawing.Point(6, 42)
        Me.rbCaracterInmediata.Name = "rbCaracterInmediata"
        Me.rbCaracterInmediata.Size = New System.Drawing.Size(261, 17)
        Me.rbCaracterInmediata.TabIndex = 2
        Me.rbCaracterInmediata.TabStop = true
        Me.rbCaracterInmediata.Text = "Inmediata (Con pruebas de compatibilidad, 1 hora)"
        Me.rbCaracterInmediata.UseVisualStyleBackColor = true
        '
        'rbCaracterUrgente
        '
        Me.rbCaracterUrgente.AutoSize = true
        Me.rbCaracterUrgente.Location = New System.Drawing.Point(6, 65)
        Me.rbCaracterUrgente.Name = "rbCaracterUrgente"
        Me.rbCaracterUrgente.Size = New System.Drawing.Size(154, 17)
        Me.rbCaracterUrgente.TabIndex = 3
        Me.rbCaracterUrgente.TabStop = true
        Me.rbCaracterUrgente.Text = "Urgente (entre 1 y 4 horas )"
        Me.rbCaracterUrgente.UseVisualStyleBackColor = true
        '
        'rbCaracterNoUrgente
        '
        Me.rbCaracterNoUrgente.AutoSize = true
        Me.rbCaracterNoUrgente.Location = New System.Drawing.Point(6, 88)
        Me.rbCaracterNoUrgente.Name = "rbCaracterNoUrgente"
        Me.rbCaracterNoUrgente.Size = New System.Drawing.Size(153, 17)
        Me.rbCaracterNoUrgente.TabIndex = 4
        Me.rbCaracterNoUrgente.TabStop = true
        Me.rbCaracterNoUrgente.Text = "No urgente (dentro del día)"
        Me.rbCaracterNoUrgente.UseVisualStyleBackColor = true
        '
        'rbCaracterOtros
        '
        Me.rbCaracterOtros.AutoSize = true
        Me.rbCaracterOtros.Location = New System.Drawing.Point(6, 111)
        Me.rbCaracterOtros.Name = "rbCaracterOtros"
        Me.rbCaracterOtros.Size = New System.Drawing.Size(50, 17)
        Me.rbCaracterOtros.TabIndex = 5
        Me.rbCaracterOtros.TabStop = true
        Me.rbCaracterOtros.Text = "Otros"
        Me.rbCaracterOtros.UseVisualStyleBackColor = true
        '
        'gbCaracter
        '
        Me.gbCaracter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.gbCaracter.Controls.Add(Me.txtCaracterOtros)
        Me.gbCaracter.Controls.Add(Me.rbCaracterEmergencia)
        Me.gbCaracter.Controls.Add(Me.rbCaracterOtros)
        Me.gbCaracter.Controls.Add(Me.rbCaracterInmediata)
        Me.gbCaracter.Controls.Add(Me.rbCaracterNoUrgente)
        Me.gbCaracter.Controls.Add(Me.rbCaracterUrgente)
        Me.gbCaracter.Location = New System.Drawing.Point(3, 3)
        Me.gbCaracter.Name = "gbCaracter"
        Me.gbCaracter.Size = New System.Drawing.Size(842, 152)
        Me.gbCaracter.TabIndex = 6
        Me.gbCaracter.TabStop = false
        Me.gbCaracter.Text = "Carácter de la Transfusión"
        '
        'txtCaracterOtros
        '
        Me.txtCaracterOtros.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtCaracterOtros.Location = New System.Drawing.Point(62, 111)
        Me.txtCaracterOtros.Name = "txtCaracterOtros"
        Me.txtCaracterOtros.Size = New System.Drawing.Size(774, 20)
        Me.txtCaracterOtros.TabIndex = 6
        '
        'btnGlobulosRojos
        '
        Me.btnGlobulosRojos.Location = New System.Drawing.Point(15, 19)
        Me.btnGlobulosRojos.Name = "btnGlobulosRojos"
        Me.btnGlobulosRojos.Size = New System.Drawing.Size(88, 40)
        Me.btnGlobulosRojos.TabIndex = 7
        Me.btnGlobulosRojos.Text = "Globulos"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"Rojos"
        Me.btnGlobulosRojos.UseVisualStyleBackColor = true
        '
        'btnCrioprecipitado
        '
        Me.btnCrioprecipitado.Location = New System.Drawing.Point(15, 65)
        Me.btnCrioprecipitado.Name = "btnCrioprecipitado"
        Me.btnCrioprecipitado.Size = New System.Drawing.Size(88, 40)
        Me.btnCrioprecipitado.TabIndex = 8
        Me.btnCrioprecipitado.Text = "Crioprecipitado"
        Me.btnCrioprecipitado.UseVisualStyleBackColor = true
        '
        'btnPlaquetas
        '
        Me.btnPlaquetas.Location = New System.Drawing.Point(109, 19)
        Me.btnPlaquetas.Name = "btnPlaquetas"
        Me.btnPlaquetas.Size = New System.Drawing.Size(88, 40)
        Me.btnPlaquetas.TabIndex = 9
        Me.btnPlaquetas.Text = "Plaquetas"
        Me.btnPlaquetas.UseVisualStyleBackColor = true
        '
        'btnPlasmaFescoCongelado
        '
        Me.btnPlasmaFescoCongelado.Location = New System.Drawing.Point(109, 65)
        Me.btnPlasmaFescoCongelado.Name = "btnPlasmaFescoCongelado"
        Me.btnPlasmaFescoCongelado.Size = New System.Drawing.Size(88, 40)
        Me.btnPlasmaFescoCongelado.TabIndex = 10
        Me.btnPlasmaFescoCongelado.Text = "Plasma Fresco Congelado"
        Me.btnPlasmaFescoCongelado.UseVisualStyleBackColor = true
        '
        'gbAcciones
        '
        Me.gbAcciones.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gbAcciones.Controls.Add(Me.btnGlobulosRojos)
        Me.gbAcciones.Controls.Add(Me.btnPlasmaFescoCongelado)
        Me.gbAcciones.Controls.Add(Me.btnCrioprecipitado)
        Me.gbAcciones.Controls.Add(Me.btnPlaquetas)
        Me.gbAcciones.Location = New System.Drawing.Point(316, 161)
        Me.gbAcciones.Name = "gbAcciones"
        Me.gbAcciones.Size = New System.Drawing.Size(209, 114)
        Me.gbAcciones.TabIndex = 11
        Me.gbAcciones.TabStop = false
        Me.gbAcciones.Text = "Agregar Componente"
        '
        'dgvSolicitud
        '
        Me.dgvSolicitud.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.dgvSolicitud.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSolicitud.Location = New System.Drawing.Point(9, 281)
        Me.dgvSolicitud.Name = "dgvSolicitud"
        Me.dgvSolicitud.Size = New System.Drawing.Size(836, 150)
        Me.dgvSolicitud.TabIndex = 12
        '
        'btnGrabar
        '
        Me.btnGrabar.AccessibleDescription = "&Grabar"
        Me.btnGrabar.AccessibleName = "&Grabar"
        Me.btnGrabar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnGrabar.BackColor = System.Drawing.Color.Transparent
        Me.btnGrabar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGrabar.Image = CType(resources.GetObject("btnGrabar.Image"),System.Drawing.Image)
        Me.btnGrabar.Location = New System.Drawing.Point(779, 19)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(50, 50)
        Me.btnGrabar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btnGrabar.TabIndex = 89
        Me.btnGrabar.TabStop = false
        Me.btnGrabar.Tag = "&Grabar"
        '
        'btnImprimir
        '
        Me.btnImprimir.AccessibleDescription = "&Imprimir"
        Me.btnImprimir.AccessibleName = "&Imprimir"
        Me.btnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnImprimir.BackColor = System.Drawing.Color.Transparent
        Me.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"),System.Drawing.Image)
        Me.btnImprimir.Location = New System.Drawing.Point(723, 19)
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Size = New System.Drawing.Size(50, 50)
        Me.btnImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.btnImprimir.TabIndex = 88
        Me.btnImprimir.TabStop = false
        '
        'gbBotonera
        '
        Me.gbBotonera.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.gbBotonera.Controls.Add(Me.btnImprimir)
        Me.gbBotonera.Controls.Add(Me.btnGrabar)
        Me.gbBotonera.Location = New System.Drawing.Point(9, 437)
        Me.gbBotonera.Name = "gbBotonera"
        Me.gbBotonera.Size = New System.Drawing.Size(836, 80)
        Me.gbBotonera.TabIndex = 90
        Me.gbBotonera.TabStop = false
        '
        'Transfusion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.gbBotonera)
        Me.Controls.Add(Me.dgvSolicitud)
        Me.Controls.Add(Me.gbAcciones)
        Me.Controls.Add(Me.gbCaracter)
        Me.Name = "Transfusion"
        Me.Size = New System.Drawing.Size(848, 525)
        Me.gbCaracter.ResumeLayout(false)
        Me.gbCaracter.PerformLayout
        Me.gbAcciones.ResumeLayout(false)
        CType(Me.dgvSolicitud,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.btnGrabar,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.btnImprimir,System.ComponentModel.ISupportInitialize).EndInit
        Me.gbBotonera.ResumeLayout(false)
        Me.gbBotonera.PerformLayout
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents rbCaracterEmergencia As RadioButton
    Friend WithEvents rbCaracterInmediata As RadioButton
    Friend WithEvents rbCaracterUrgente As RadioButton
    Friend WithEvents rbCaracterNoUrgente As RadioButton
    Friend WithEvents rbCaracterOtros As RadioButton
    Friend WithEvents gbCaracter As GroupBox
    Friend WithEvents txtCaracterOtros As TextBox
    Friend WithEvents btnGlobulosRojos As Button
    Friend WithEvents btnCrioprecipitado As Button
    Friend WithEvents btnPlaquetas As Button
    Friend WithEvents btnPlasmaFescoCongelado As Button
    Friend WithEvents gbAcciones As GroupBox
    Friend WithEvents dgvSolicitud As DataGridView
    Friend WithEvents btnGrabar As PictureBox
    Friend WithEvents btnImprimir As PictureBox
    Friend WithEvents gbBotonera As GroupBox
End Class
