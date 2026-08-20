Namespace Formularios.Imagenologia
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DatosAnexosRadiografia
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
        Me.gbCarga = New System.Windows.Forms.GroupBox()
        Me.rbSinCarga = New System.Windows.Forms.RadioButton()
        Me.rbBipestacion = New System.Windows.Forms.RadioButton()
        Me.rbMonopodal = New System.Windows.Forms.RadioButton()
        Me.gbLateralidad = New System.Windows.Forms.GroupBox()
        Me.rbLateralidadNoAplica = New System.Windows.Forms.RadioButton()
        Me.rbLateralidadBilateral = New System.Windows.Forms.RadioButton()
        Me.rbDerecha = New System.Windows.Forms.RadioButton()
        Me.rbIzquierda = New System.Windows.Forms.RadioButton()
        Me.gbPlano = New System.Windows.Forms.GroupBox()
        Me.txtOtroPlano = New System.Windows.Forms.TextBox()
        Me.rbOtro = New System.Windows.Forms.RadioButton()
        Me.rbOblicua = New System.Windows.Forms.RadioButton()
        Me.rbLat = New System.Windows.Forms.RadioButton()
        Me.rbAp = New System.Windows.Forms.RadioButton()
        Me.cmbSegmento = New System.Windows.Forms.ComboBox()
        Me.gbSegmento = New System.Windows.Forms.GroupBox()
        Me.btnGrabarYAgregarOtro = New System.Windows.Forms.Button()
        Me.btnGrabar = New System.Windows.Forms.Button()
        Me.gbDetalle = New System.Windows.Forms.GroupBox()
        Me.txtDetalle = New System.Windows.Forms.TextBox()
        Me.gbCarga.SuspendLayout
        Me.gbLateralidad.SuspendLayout
        Me.gbPlano.SuspendLayout
        Me.gbSegmento.SuspendLayout
        Me.gbDetalle.SuspendLayout
        Me.SuspendLayout
        '
        'gbCarga
        '
        Me.gbCarga.Controls.Add(Me.rbSinCarga)
        Me.gbCarga.Controls.Add(Me.rbBipestacion)
        Me.gbCarga.Controls.Add(Me.rbMonopodal)
        Me.gbCarga.Location = New System.Drawing.Point(12, 12)
        Me.gbCarga.Name = "gbCarga"
        Me.gbCarga.Size = New System.Drawing.Size(120, 109)
        Me.gbCarga.TabIndex = 1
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
        'gbLateralidad
        '
        Me.gbLateralidad.Controls.Add(Me.rbLateralidadNoAplica)
        Me.gbLateralidad.Controls.Add(Me.rbLateralidadBilateral)
        Me.gbLateralidad.Controls.Add(Me.rbDerecha)
        Me.gbLateralidad.Controls.Add(Me.rbIzquierda)
        Me.gbLateralidad.Location = New System.Drawing.Point(138, 12)
        Me.gbLateralidad.Name = "gbLateralidad"
        Me.gbLateralidad.Size = New System.Drawing.Size(120, 109)
        Me.gbLateralidad.TabIndex = 3
        Me.gbLateralidad.TabStop = false
        Me.gbLateralidad.Text = "Lateralidad"
        '
        'rbLateralidadNoAplica
        '
        Me.rbLateralidadNoAplica.AutoSize = true
        Me.rbLateralidadNoAplica.Location = New System.Drawing.Point(6, 86)
        Me.rbLateralidadNoAplica.Name = "rbLateralidadNoAplica"
        Me.rbLateralidadNoAplica.Size = New System.Drawing.Size(71, 17)
        Me.rbLateralidadNoAplica.TabIndex = 3
        Me.rbLateralidadNoAplica.TabStop = true
        Me.rbLateralidadNoAplica.Text = "No Aplica"
        Me.rbLateralidadNoAplica.UseVisualStyleBackColor = true
        '
        'rbLateralidadBilateral
        '
        Me.rbLateralidadBilateral.AutoSize = true
        Me.rbLateralidadBilateral.Location = New System.Drawing.Point(6, 65)
        Me.rbLateralidadBilateral.Name = "rbLateralidadBilateral"
        Me.rbLateralidadBilateral.Size = New System.Drawing.Size(62, 17)
        Me.rbLateralidadBilateral.TabIndex = 2
        Me.rbLateralidadBilateral.TabStop = true
        Me.rbLateralidadBilateral.Text = "Bilateral"
        Me.rbLateralidadBilateral.UseVisualStyleBackColor = true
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
        'gbPlano
        '
        Me.gbPlano.Controls.Add(Me.txtOtroPlano)
        Me.gbPlano.Controls.Add(Me.rbOtro)
        Me.gbPlano.Controls.Add(Me.rbOblicua)
        Me.gbPlano.Controls.Add(Me.rbLat)
        Me.gbPlano.Controls.Add(Me.rbAp)
        Me.gbPlano.Location = New System.Drawing.Point(264, 12)
        Me.gbPlano.Name = "gbPlano"
        Me.gbPlano.Size = New System.Drawing.Size(217, 109)
        Me.gbPlano.TabIndex = 4
        Me.gbPlano.TabStop = false
        Me.gbPlano.Text = "Plano"
        '
        'txtOtroPlano
        '
        Me.txtOtroPlano.Location = New System.Drawing.Point(66, 85)
        Me.txtOtroPlano.Name = "txtOtroPlano"
        Me.txtOtroPlano.Size = New System.Drawing.Size(145, 20)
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
        'cmbSegmento
        '
        Me.cmbSegmento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSegmento.FormattingEnabled = true
        Me.cmbSegmento.Location = New System.Drawing.Point(6, 19)
        Me.cmbSegmento.Name = "cmbSegmento"
        Me.cmbSegmento.Size = New System.Drawing.Size(457, 21)
        Me.cmbSegmento.TabIndex = 5
        '
        'gbSegmento
        '
        Me.gbSegmento.Controls.Add(Me.cmbSegmento)
        Me.gbSegmento.Location = New System.Drawing.Point(12, 127)
        Me.gbSegmento.Name = "gbSegmento"
        Me.gbSegmento.Size = New System.Drawing.Size(469, 53)
        Me.gbSegmento.TabIndex = 3
        Me.gbSegmento.TabStop = false
        Me.gbSegmento.Text = "Segmento"
        '
        'btnGrabarYAgregarOtro
        '
        Me.btnGrabarYAgregarOtro.Location = New System.Drawing.Point(325, 274)
        Me.btnGrabarYAgregarOtro.Name = "btnGrabarYAgregarOtro"
        Me.btnGrabarYAgregarOtro.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabarYAgregarOtro.TabIndex = 9
        Me.btnGrabarYAgregarOtro.Text = "Grabar y Agregar Otro"
        Me.btnGrabarYAgregarOtro.UseVisualStyleBackColor = true
        '
        'btnGrabar
        '
        Me.btnGrabar.Location = New System.Drawing.Point(406, 274)
        Me.btnGrabar.Name = "btnGrabar"
        Me.btnGrabar.Size = New System.Drawing.Size(75, 39)
        Me.btnGrabar.TabIndex = 8
        Me.btnGrabar.Text = "Grabar"
        Me.btnGrabar.UseVisualStyleBackColor = true
        '
        'gbDetalle
        '
        Me.gbDetalle.Controls.Add(Me.txtDetalle)
        Me.gbDetalle.Location = New System.Drawing.Point(12, 186)
        Me.gbDetalle.Name = "gbDetalle"
        Me.gbDetalle.Size = New System.Drawing.Size(469, 82)
        Me.gbDetalle.TabIndex = 7
        Me.gbDetalle.TabStop = false
        Me.gbDetalle.Text = "Detalle"
        '
        'txtDetalle
        '
        Me.txtDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDetalle.Location = New System.Drawing.Point(3, 16)
        Me.txtDetalle.Multiline = true
        Me.txtDetalle.Name = "txtDetalle"
        Me.txtDetalle.Size = New System.Drawing.Size(463, 63)
        Me.txtDetalle.TabIndex = 0
        '
        'DatosAnexosRadiografia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(493, 323)
        Me.Controls.Add(Me.btnGrabarYAgregarOtro)
        Me.Controls.Add(Me.btnGrabar)
        Me.Controls.Add(Me.gbDetalle)
        Me.Controls.Add(Me.gbSegmento)
        Me.Controls.Add(Me.gbPlano)
        Me.Controls.Add(Me.gbLateralidad)
        Me.Controls.Add(Me.gbCarga)
        Me.Name = "DatosAnexosRadiografia"
        Me.Text = "Agregar Examen: "
        Me.gbCarga.ResumeLayout(false)
        Me.gbCarga.PerformLayout
        Me.gbLateralidad.ResumeLayout(false)
        Me.gbLateralidad.PerformLayout
        Me.gbPlano.ResumeLayout(false)
        Me.gbPlano.PerformLayout
        Me.gbSegmento.ResumeLayout(false)
        Me.gbDetalle.ResumeLayout(false)
        Me.gbDetalle.PerformLayout
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents gbCarga As GroupBox
        Friend WithEvents rbSinCarga As RadioButton
        Friend WithEvents rbBipestacion As RadioButton
        Friend WithEvents rbMonopodal As RadioButton
        Friend WithEvents gbLateralidad As GroupBox
        Friend WithEvents rbLateralidadBilateral As RadioButton
        Friend WithEvents rbDerecha As RadioButton
        Friend WithEvents rbIzquierda As RadioButton
        Friend WithEvents rbLateralidadNoAplica As RadioButton
        Friend WithEvents gbPlano As GroupBox
        Friend WithEvents rbOtro As RadioButton
        Friend WithEvents rbOblicua As RadioButton
        Friend WithEvents rbLat As RadioButton
        Friend WithEvents rbAp As RadioButton
        Friend WithEvents txtOtroPlano As TextBox
        Friend WithEvents cmbSegmento As ComboBox
        Friend WithEvents gbSegmento As GroupBox
        Friend WithEvents btnGrabarYAgregarOtro As Button
        Friend WithEvents btnGrabar As Button
        Friend WithEvents gbDetalle As GroupBox
        Friend WithEvents txtDetalle As TextBox
    End Class
End NameSpace