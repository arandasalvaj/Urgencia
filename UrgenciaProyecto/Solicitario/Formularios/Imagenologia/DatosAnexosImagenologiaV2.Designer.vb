Namespace Formularios.Imagenologia
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DatosAnexosImagenologiaV2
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
        Me.gbReconstruccion3D = New System.Windows.Forms.GroupBox()
        Me.cbReconstrucción3D = New System.Windows.Forms.CheckBox()
        Me.gbTipoImagen = New System.Windows.Forms.GroupBox()
        Me.rbVentanaOsea = New System.Windows.Forms.RadioButton()
        Me.rbPartesBlandas = New System.Windows.Forms.RadioButton()
        Me.gbContraste = New System.Windows.Forms.GroupBox()
        Me.rbContrasteNo = New System.Windows.Forms.RadioButton()
        Me.rbContrasteSi = New System.Windows.Forms.RadioButton()
        Me.gbSegmento = New System.Windows.Forms.GroupBox()
        Me.cmbSegmento = New System.Windows.Forms.ComboBox()
        Me.gbPlano = New System.Windows.Forms.GroupBox()
        Me.rbLateralidadBilateral = New System.Windows.Forms.RadioButton()
        Me.txtOtroPlano = New System.Windows.Forms.TextBox()
        Me.rbOtro = New System.Windows.Forms.RadioButton()
        Me.rbOblicua = New System.Windows.Forms.RadioButton()
        Me.rbLat = New System.Windows.Forms.RadioButton()
        Me.rbAp = New System.Windows.Forms.RadioButton()
        Me.gbLateralidad = New System.Windows.Forms.GroupBox()
        Me.rbDerecha = New System.Windows.Forms.RadioButton()
        Me.rbIzquierda = New System.Windows.Forms.RadioButton()
        Me.gbCarga = New System.Windows.Forms.GroupBox()
        Me.rbSinCarga = New System.Windows.Forms.RadioButton()
        Me.rbBipestacion = New System.Windows.Forms.RadioButton()
        Me.rbMonopodal = New System.Windows.Forms.RadioButton()
        Me.gbDetalle = New System.Windows.Forms.GroupBox()
        Me.txtDetalle = New System.Windows.Forms.TextBox()
        Me.btnGrabarYAgregarOtro = New System.Windows.Forms.Button()
        Me.btnGrabar = New System.Windows.Forms.Button()
        Me.gbReconstruccion3D.SuspendLayout
        Me.gbTipoImagen.SuspendLayout
        Me.gbContraste.SuspendLayout
        Me.gbSegmento.SuspendLayout
        Me.gbPlano.SuspendLayout
        Me.gbLateralidad.SuspendLayout
        Me.gbCarga.SuspendLayout
        Me.gbDetalle.SuspendLayout
        Me.SuspendLayout
        '
        'gbReconstruccion3D
        '
        Me.gbReconstruccion3D.Controls.Add(Me.cbReconstrucción3D)
        Me.gbReconstruccion3D.Location = New System.Drawing.Point(12, 12)
        Me.gbReconstruccion3D.Name = "gbReconstruccion3D"
        Me.gbReconstruccion3D.Size = New System.Drawing.Size(127, 44)
        Me.gbReconstruccion3D.TabIndex = 7
        Me.gbReconstruccion3D.TabStop = false
        Me.gbReconstruccion3D.Text = "Reconstrucción 3D"
        '
        'cbReconstrucción3D
        '
        Me.cbReconstrucción3D.AutoSize = true
        Me.cbReconstrucción3D.Location = New System.Drawing.Point(9, 19)
        Me.cbReconstrucción3D.Name = "cbReconstrucción3D"
        Me.cbReconstrucción3D.Size = New System.Drawing.Size(118, 17)
        Me.cbReconstrucción3D.TabIndex = 0
        Me.cbReconstrucción3D.Text = "Reconstrucción 3D"
        Me.cbReconstrucción3D.UseVisualStyleBackColor = true
        '
        'gbTipoImagen
        '
        Me.gbTipoImagen.Controls.Add(Me.rbVentanaOsea)
        Me.gbTipoImagen.Controls.Add(Me.rbPartesBlandas)
        Me.gbTipoImagen.Location = New System.Drawing.Point(12, 55)
        Me.gbTipoImagen.Name = "gbTipoImagen"
        Me.gbTipoImagen.Size = New System.Drawing.Size(127, 66)
        Me.gbTipoImagen.TabIndex = 6
        Me.gbTipoImagen.TabStop = false
        '
        'rbVentanaOsea
        '
        Me.rbVentanaOsea.AutoSize = true
        Me.rbVentanaOsea.Location = New System.Drawing.Point(6, 39)
        Me.rbVentanaOsea.Name = "rbVentanaOsea"
        Me.rbVentanaOsea.Size = New System.Drawing.Size(93, 17)
        Me.rbVentanaOsea.TabIndex = 1
        Me.rbVentanaOsea.TabStop = true
        Me.rbVentanaOsea.Text = "Ventana Osea"
        Me.rbVentanaOsea.UseVisualStyleBackColor = true
        '
        'rbPartesBlandas
        '
        Me.rbPartesBlandas.AutoSize = true
        Me.rbPartesBlandas.Location = New System.Drawing.Point(6, 16)
        Me.rbPartesBlandas.Name = "rbPartesBlandas"
        Me.rbPartesBlandas.Size = New System.Drawing.Size(95, 17)
        Me.rbPartesBlandas.TabIndex = 0
        Me.rbPartesBlandas.TabStop = true
        Me.rbPartesBlandas.Text = "Partes blandas"
        Me.rbPartesBlandas.UseVisualStyleBackColor = true
        '
        'gbContraste
        '
        Me.gbContraste.Controls.Add(Me.rbContrasteNo)
        Me.gbContraste.Controls.Add(Me.rbContrasteSi)
        Me.gbContraste.Location = New System.Drawing.Point(401, 12)
        Me.gbContraste.Name = "gbContraste"
        Me.gbContraste.Size = New System.Drawing.Size(81, 76)
        Me.gbContraste.TabIndex = 5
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
        'gbSegmento
        '
        Me.gbSegmento.Controls.Add(Me.cmbSegmento)
        Me.gbSegmento.Location = New System.Drawing.Point(12, 127)
        Me.gbSegmento.Name = "gbSegmento"
        Me.gbSegmento.Size = New System.Drawing.Size(470, 53)
        Me.gbSegmento.TabIndex = 10
        Me.gbSegmento.TabStop = false
        Me.gbSegmento.Text = "Segmento"
        '
        'cmbSegmento
        '
        Me.cmbSegmento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSegmento.FormattingEnabled = true
        Me.cmbSegmento.Location = New System.Drawing.Point(6, 19)
        Me.cmbSegmento.Name = "cmbSegmento"
        Me.cmbSegmento.Size = New System.Drawing.Size(458, 21)
        Me.cmbSegmento.TabIndex = 5
        '
        'gbPlano
        '
        Me.gbPlano.Controls.Add(Me.rbLateralidadBilateral)
        Me.gbPlano.Controls.Add(Me.txtOtroPlano)
        Me.gbPlano.Controls.Add(Me.rbOtro)
        Me.gbPlano.Controls.Add(Me.rbOblicua)
        Me.gbPlano.Controls.Add(Me.rbLat)
        Me.gbPlano.Controls.Add(Me.rbAp)
        Me.gbPlano.Location = New System.Drawing.Point(12, 294)
        Me.gbPlano.Name = "gbPlano"
        Me.gbPlano.Size = New System.Drawing.Size(174, 109)
        Me.gbPlano.TabIndex = 12
        Me.gbPlano.TabStop = false
        Me.gbPlano.Text = "Plano"
        Me.gbPlano.Visible = false
        '
        'rbLateralidadBilateral
        '
        Me.rbLateralidadBilateral.AutoSize = true
        Me.rbLateralidadBilateral.Location = New System.Drawing.Point(90, 19)
        Me.rbLateralidadBilateral.Name = "rbLateralidadBilateral"
        Me.rbLateralidadBilateral.Size = New System.Drawing.Size(62, 17)
        Me.rbLateralidadBilateral.TabIndex = 2
        Me.rbLateralidadBilateral.TabStop = true
        Me.rbLateralidadBilateral.Text = "Bilateral"
        Me.rbLateralidadBilateral.UseVisualStyleBackColor = true
        '
        'txtOtroPlano
        '
        Me.txtOtroPlano.Location = New System.Drawing.Point(66, 85)
        Me.txtOtroPlano.Name = "txtOtroPlano"
        Me.txtOtroPlano.Size = New System.Drawing.Size(102, 20)
        Me.txtOtroPlano.TabIndex = 4
        Me.txtOtroPlano.Visible = false
        '
        'rbOtro
        '
        Me.rbOtro.AutoSize = true
        Me.rbOtro.Location = New System.Drawing.Point(6, 86)
        Me.rbOtro.Name = "rbOtro"
        Me.rbOtro.Size = New System.Drawing.Size(45, 17)
        Me.rbOtro.TabIndex = 3
        Me.rbOtro.TabStop = true
        Me.rbOtro.Text = "Otro"
        Me.rbOtro.UseVisualStyleBackColor = true
        '
        'rbOblicua
        '
        Me.rbOblicua.AutoSize = true
        Me.rbOblicua.Location = New System.Drawing.Point(6, 65)
        Me.rbOblicua.Name = "rbOblicua"
        Me.rbOblicua.Size = New System.Drawing.Size(61, 17)
        Me.rbOblicua.TabIndex = 2
        Me.rbOblicua.TabStop = true
        Me.rbOblicua.Text = "Oblicua"
        Me.rbOblicua.UseVisualStyleBackColor = true
        '
        'rbLat
        '
        Me.rbLat.AutoSize = true
        Me.rbLat.Location = New System.Drawing.Point(6, 42)
        Me.rbLat.Name = "rbLat"
        Me.rbLat.Size = New System.Drawing.Size(45, 17)
        Me.rbLat.TabIndex = 1
        Me.rbLat.TabStop = true
        Me.rbLat.Text = "LAT"
        Me.rbLat.UseVisualStyleBackColor = true
        '
        'rbAp
        '
        Me.rbAp.AutoSize = true
        Me.rbAp.Location = New System.Drawing.Point(6, 19)
        Me.rbAp.Name = "rbAp"
        Me.rbAp.Size = New System.Drawing.Size(39, 17)
        Me.rbAp.TabIndex = 0
        Me.rbAp.TabStop = true
        Me.rbAp.Text = "AP"
        Me.rbAp.UseVisualStyleBackColor = true
        '
        'gbLateralidad
        '
        Me.gbLateralidad.Controls.Add(Me.rbDerecha)
        Me.gbLateralidad.Controls.Add(Me.rbIzquierda)
        Me.gbLateralidad.Location = New System.Drawing.Point(275, 12)
        Me.gbLateralidad.Name = "gbLateralidad"
        Me.gbLateralidad.Size = New System.Drawing.Size(120, 109)
        Me.gbLateralidad.TabIndex = 11
        Me.gbLateralidad.TabStop = false
        Me.gbLateralidad.Text = "Lateralidad"
        '
        'rbDerecha
        '
        Me.rbDerecha.AutoSize = true
        Me.rbDerecha.Location = New System.Drawing.Point(6, 42)
        Me.rbDerecha.Name = "rbDerecha"
        Me.rbDerecha.Size = New System.Drawing.Size(66, 17)
        Me.rbDerecha.TabIndex = 1
        Me.rbDerecha.TabStop = true
        Me.rbDerecha.Text = "Derecha"
        Me.rbDerecha.UseVisualStyleBackColor = true
        '
        'rbIzquierda
        '
        Me.rbIzquierda.AutoSize = true
        Me.rbIzquierda.Location = New System.Drawing.Point(6, 19)
        Me.rbIzquierda.Name = "rbIzquierda"
        Me.rbIzquierda.Size = New System.Drawing.Size(68, 17)
        Me.rbIzquierda.TabIndex = 0
        Me.rbIzquierda.TabStop = true
        Me.rbIzquierda.Text = "Izquierda"
        Me.rbIzquierda.UseVisualStyleBackColor = true
        '
        'gbCarga
        '
        Me.gbCarga.Controls.Add(Me.rbSinCarga)
        Me.gbCarga.Controls.Add(Me.rbBipestacion)
        Me.gbCarga.Controls.Add(Me.rbMonopodal)
        Me.gbCarga.Location = New System.Drawing.Point(149, 12)
        Me.gbCarga.Name = "gbCarga"
        Me.gbCarga.Size = New System.Drawing.Size(120, 109)
        Me.gbCarga.TabIndex = 9
        Me.gbCarga.TabStop = false
        Me.gbCarga.Text = "Carga"
        '
        'rbSinCarga
        '
        Me.rbSinCarga.AutoSize = true
        Me.rbSinCarga.Location = New System.Drawing.Point(6, 65)
        Me.rbSinCarga.Name = "rbSinCarga"
        Me.rbSinCarga.Size = New System.Drawing.Size(71, 17)
        Me.rbSinCarga.TabIndex = 2
        Me.rbSinCarga.TabStop = true
        Me.rbSinCarga.Text = "Sin Carga"
        Me.rbSinCarga.UseVisualStyleBackColor = true
        '
        'rbBipestacion
        '
        Me.rbBipestacion.AutoSize = true
        Me.rbBipestacion.Location = New System.Drawing.Point(6, 42)
        Me.rbBipestacion.Name = "rbBipestacion"
        Me.rbBipestacion.Size = New System.Drawing.Size(111, 17)
        Me.rbBipestacion.TabIndex = 1
        Me.rbBipestacion.TabStop = true
        Me.rbBipestacion.Text = "Carga Bipestación"
        Me.rbBipestacion.UseVisualStyleBackColor = true
        '
        'rbMonopodal
        '
        Me.rbMonopodal.AutoSize = true
        Me.rbMonopodal.Location = New System.Drawing.Point(6, 19)
        Me.rbMonopodal.Name = "rbMonopodal"
        Me.rbMonopodal.Size = New System.Drawing.Size(109, 17)
        Me.rbMonopodal.TabIndex = 0
        Me.rbMonopodal.TabStop = true
        Me.rbMonopodal.Text = "Carga Monopodal"
        Me.rbMonopodal.UseVisualStyleBackColor = true
        '
        'gbDetalle
        '
        Me.gbDetalle.Controls.Add(Me.txtDetalle)
        Me.gbDetalle.Location = New System.Drawing.Point(12, 186)
        Me.gbDetalle.Name = "gbDetalle"
        Me.gbDetalle.Size = New System.Drawing.Size(470, 82)
        Me.gbDetalle.TabIndex = 13
        Me.gbDetalle.TabStop = false
        Me.gbDetalle.Text = "Detalle"
        '
        'txtDetalle
        '
        Me.txtDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDetalle.Location = New System.Drawing.Point(3, 16)
        Me.txtDetalle.Multiline = true
        Me.txtDetalle.Name = "txtDetalle"
        Me.txtDetalle.Size = New System.Drawing.Size(464, 63)
        Me.txtDetalle.TabIndex = 0
        '
        'btnGrabarYAgregarOtro
        '
        Me.btnGrabarYAgregarOtro.Location = New System.Drawing.Point(326, 274)
        Me.btnGrabarYAgregarOtro.Name = "btnGrabarYAgregarOtro"
        Me.btnGrabarYAgregarOtro.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabarYAgregarOtro.TabIndex = 15
        Me.btnGrabarYAgregarOtro.Text = "Grabar y Agregar Otro"
        Me.btnGrabarYAgregarOtro.UseVisualStyleBackColor = true
        '
        'btnGrabar
        '
        Me.btnGrabar.Location = New System.Drawing.Point(407, 274)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabar.TabIndex = 14
        Me.btnGrabar.Text = "Grabar"
        Me.btnGrabar.UseVisualStyleBackColor = true
        '
        'DatosAnexosImagenologiaV2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(492, 326)
        Me.Controls.Add(Me.btnGrabarYAgregarOtro)
        Me.Controls.Add(Me.btnGrabar)
        Me.Controls.Add(Me.gbDetalle)
        Me.Controls.Add(Me.gbSegmento)
        Me.Controls.Add(Me.gbPlano)
        Me.Controls.Add(Me.gbLateralidad)
        Me.Controls.Add(Me.gbCarga)
        Me.Controls.Add(Me.gbReconstruccion3D)
        Me.Controls.Add(Me.gbTipoImagen)
        Me.Controls.Add(Me.gbContraste)
        Me.Name = "DatosAnexosImagenologiaV2"
        Me.Text = "Detalle de Solicitud"
        Me.gbReconstruccion3D.ResumeLayout(false)
        Me.gbReconstruccion3D.PerformLayout
        Me.gbTipoImagen.ResumeLayout(false)
        Me.gbTipoImagen.PerformLayout
        Me.gbContraste.ResumeLayout(false)
        Me.gbContraste.PerformLayout
        Me.gbSegmento.ResumeLayout(false)
        Me.gbPlano.ResumeLayout(false)
        Me.gbPlano.PerformLayout
        Me.gbLateralidad.ResumeLayout(false)
        Me.gbLateralidad.PerformLayout
        Me.gbCarga.ResumeLayout(false)
        Me.gbCarga.PerformLayout
        Me.gbDetalle.ResumeLayout(false)
        Me.gbDetalle.PerformLayout
        Me.ResumeLayout(false)

End Sub
        Friend WithEvents gbReconstruccion3D As GroupBox
        Friend WithEvents cbReconstrucción3D As CheckBox
        Friend WithEvents gbTipoImagen As GroupBox
        Friend WithEvents rbVentanaOsea As RadioButton
        Friend WithEvents rbPartesBlandas As RadioButton
        Friend WithEvents gbContraste As GroupBox
        Friend WithEvents rbContrasteNo As RadioButton
        Friend WithEvents rbContrasteSi As RadioButton
        Friend WithEvents gbSegmento As GroupBox
        Friend WithEvents cmbSegmento As ComboBox
        Friend WithEvents gbPlano As GroupBox
        Friend WithEvents txtOtroPlano As TextBox
        Friend WithEvents rbOtro As RadioButton
        Friend WithEvents rbOblicua As RadioButton
        Friend WithEvents rbLat As RadioButton
        Friend WithEvents rbAp As RadioButton
        Friend WithEvents gbLateralidad As GroupBox
        Friend WithEvents rbLateralidadBilateral As RadioButton
        Friend WithEvents rbDerecha As RadioButton
        Friend WithEvents rbIzquierda As RadioButton
        Friend WithEvents gbCarga As GroupBox
        Friend WithEvents rbSinCarga As RadioButton
        Friend WithEvents rbBipestacion As RadioButton
        Friend WithEvents rbMonopodal As RadioButton
        Friend WithEvents gbDetalle As GroupBox
        Friend WithEvents txtDetalle As TextBox
        Friend WithEvents btnGrabarYAgregarOtro As Button
        Friend WithEvents btnGrabar As Button
    End Class
End NameSpace