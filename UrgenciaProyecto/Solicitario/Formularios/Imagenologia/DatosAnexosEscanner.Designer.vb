Namespace Formularios.Imagenologia
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DatosAnexosEscanner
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
        Me.gbContraste = New System.Windows.Forms.GroupBox()
        Me.rbContrasteNo = New System.Windows.Forms.RadioButton()
        Me.rbContrasteSi = New System.Windows.Forms.RadioButton()
        Me.gb = New System.Windows.Forms.GroupBox()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.gbReconstruccion3D = New System.Windows.Forms.GroupBox()
        Me.gbDetalle = New System.Windows.Forms.GroupBox()
        Me.txtDetalle = New System.Windows.Forms.TextBox()
        Me.btnGrabar = New System.Windows.Forms.Button()
        Me.btnGrabarYAgregarOtro = New System.Windows.Forms.Button()
        Me.cbReconstrucción3D = New System.Windows.Forms.CheckBox()
        Me.gbContraste.SuspendLayout
        Me.gb.SuspendLayout
        Me.gbReconstruccion3D.SuspendLayout
        Me.gbDetalle.SuspendLayout
        Me.SuspendLayout
        '
        'gbContraste
        '
        Me.gbContraste.Controls.Add(Me.rbContrasteNo)
        Me.gbContraste.Controls.Add(Me.rbContrasteSi)
        Me.gbContraste.Location = New System.Drawing.Point(12, 12)
        Me.gbContraste.Name = "gbContraste"
        Me.gbContraste.Size = New System.Drawing.Size(81, 76)
        Me.gbContraste.TabIndex = 0
        Me.gbContraste.TabStop = false
        Me.gbContraste.Text = "Contraste"
        '
        'rbContrasteNo
        '
        Me.rbContrasteNo.AutoSize = true
        Me.rbContrasteNo.Location = New System.Drawing.Point(6, 42)
        Me.rbContrasteNo.Name = "rbContrasteNo"
        Me.rbContrasteNo.Size = New System.Drawing.Size(39, 17)
        Me.rbContrasteNo.TabIndex = 1
        Me.rbContrasteNo.TabStop = true
        Me.rbContrasteNo.Text = "No"
        Me.rbContrasteNo.UseVisualStyleBackColor = true
        '
        'rbContrasteSi
        '
        Me.rbContrasteSi.AutoSize = true
        Me.rbContrasteSi.Location = New System.Drawing.Point(6, 19)
        Me.rbContrasteSi.Name = "rbContrasteSi"
        Me.rbContrasteSi.Size = New System.Drawing.Size(36, 17)
        Me.rbContrasteSi.TabIndex = 0
        Me.rbContrasteSi.TabStop = true
        Me.rbContrasteSi.Text = "Sí"
        Me.rbContrasteSi.UseVisualStyleBackColor = true
        '
        'gb
        '
        Me.gb.Controls.Add(Me.RadioButton1)
        Me.gb.Controls.Add(Me.RadioButton2)
        Me.gb.Location = New System.Drawing.Point(99, 12)
        Me.gb.Name = "gb"
        Me.gb.Size = New System.Drawing.Size(111, 76)
        Me.gb.TabIndex = 2
        Me.gb.TabStop = false
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = true
        Me.RadioButton1.Location = New System.Drawing.Point(6, 42)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(93, 17)
        Me.RadioButton1.TabIndex = 1
        Me.RadioButton1.TabStop = true
        Me.RadioButton1.Text = "Ventana Osea"
        Me.RadioButton1.UseVisualStyleBackColor = true
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = true
        Me.RadioButton2.Location = New System.Drawing.Point(6, 19)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(95, 17)
        Me.RadioButton2.TabIndex = 0
        Me.RadioButton2.TabStop = true
        Me.RadioButton2.Text = "Partes blandas"
        Me.RadioButton2.UseVisualStyleBackColor = true
        '
        'gbReconstruccion3D
        '
        Me.gbReconstruccion3D.Controls.Add(Me.cbReconstrucción3D)
        Me.gbReconstruccion3D.Location = New System.Drawing.Point(216, 12)
        Me.gbReconstruccion3D.Name = "gbReconstruccion3D"
        Me.gbReconstruccion3D.Size = New System.Drawing.Size(120, 76)
        Me.gbReconstruccion3D.TabIndex = 3
        Me.gbReconstruccion3D.TabStop = false
        Me.gbReconstruccion3D.Text = "Reconstrucción 3D"
        '
        'gbDetalle
        '
        Me.gbDetalle.Controls.Add(Me.txtDetalle)
        Me.gbDetalle.Location = New System.Drawing.Point(12, 94)
        Me.gbDetalle.Name = "gbDetalle"
        Me.gbDetalle.Size = New System.Drawing.Size(324, 82)
        Me.gbDetalle.TabIndex = 4
        Me.gbDetalle.TabStop = false
        Me.gbDetalle.Text = "Detalle"
        '
        'txtDetalle
        '
        Me.txtDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDetalle.Location = New System.Drawing.Point(3, 16)
        Me.txtDetalle.Multiline = true
        Me.txtDetalle.Name = "txtDetalle"
        Me.txtDetalle.Size = New System.Drawing.Size(318, 63)
        Me.txtDetalle.TabIndex = 0
        '
        'btnGrabar
        '
        Me.btnGrabar.Location = New System.Drawing.Point(264, 182)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabar.TabIndex = 5
        Me.btnGrabar.Text = "Grabar"
        Me.btnGrabar.UseVisualStyleBackColor = true
        '
        'btnGrabarYAgregarOtro
        '
        Me.btnGrabarYAgregarOtro.Location = New System.Drawing.Point(183, 182)
        Me.btnGrabarYAgregarOtro.Name = "btnGrabarYAgregarOtro"
        Me.btnGrabarYAgregarOtro.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabarYAgregarOtro.TabIndex = 6
        Me.btnGrabarYAgregarOtro.Text = "Grabar y Agregar Otro"
        Me.btnGrabarYAgregarOtro.UseVisualStyleBackColor = true
        '
        'cbReconstrucción3D
        '
        Me.cbReconstrucción3D.AutoSize = true
        Me.cbReconstrucción3D.Location = New System.Drawing.Point(6, 33)
        Me.cbReconstrucción3D.Name = "cbReconstrucción3D"
        Me.cbReconstrucción3D.Size = New System.Drawing.Size(118, 17)
        Me.cbReconstrucción3D.TabIndex = 0
        Me.cbReconstrucción3D.Text = "Reconstrucción 3D"
        Me.cbReconstrucción3D.UseVisualStyleBackColor = true
        '
        'DatosAnexosEscanner
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 233)
        Me.Controls.Add(Me.btnGrabarYAgregarOtro)
        Me.Controls.Add(Me.btnGrabar)
        Me.Controls.Add(Me.gbDetalle)
        Me.Controls.Add(Me.gbReconstruccion3D)
        Me.Controls.Add(Me.gb)
        Me.Controls.Add(Me.gbContraste)
        Me.Name = "DatosAnexosEscanner"
        Me.Text = "Agregar Examen"
        Me.gbContraste.ResumeLayout(false)
        Me.gbContraste.PerformLayout
        Me.gb.ResumeLayout(false)
        Me.gb.PerformLayout
        Me.gbReconstruccion3D.ResumeLayout(false)
        Me.gbReconstruccion3D.PerformLayout
        Me.gbDetalle.ResumeLayout(false)
        Me.gbDetalle.PerformLayout
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents gbContraste As GroupBox
        Friend WithEvents rbContrasteNo As RadioButton
        Friend WithEvents rbContrasteSi As RadioButton
        Friend WithEvents gb As GroupBox
        Friend WithEvents RadioButton1 As RadioButton
        Friend WithEvents RadioButton2 As RadioButton
        Friend WithEvents gbReconstruccion3D As GroupBox
        Friend WithEvents gbDetalle As GroupBox
        Friend WithEvents btnGrabar As Button
        Friend WithEvents btnGrabarYAgregarOtro As Button
        Friend WithEvents txtDetalle As TextBox
        Friend WithEvents cbReconstrucción3D As CheckBox
    End Class
End NameSpace