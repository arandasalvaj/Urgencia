<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ProgramacionIndicacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ProgramacionIndicacion))
        Me.btnCerrar = New System.Windows.Forms.Button()
        Me.btnGuardarProgramacionIndicacion = New System.Windows.Forms.Button()
        Me.chkHabilitarFechaHoraAnterior = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'btnCerrar
        '
        Me.btnCerrar.Image = CType(resources.GetObject("btnCerrar.Image"), System.Drawing.Image)
        Me.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCerrar.Location = New System.Drawing.Point(809, 87)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(78, 29)
        Me.btnCerrar.TabIndex = 0
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.UseVisualStyleBackColor = True
        '
        'btnGuardarProgramacionIndicacion
        '
        Me.btnGuardarProgramacionIndicacion.BackColor = System.Drawing.SystemColors.ControlLight
        Me.btnGuardarProgramacionIndicacion.Image = CType(resources.GetObject("btnGuardarProgramacionIndicacion.Image"), System.Drawing.Image)
        Me.btnGuardarProgramacionIndicacion.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnGuardarProgramacionIndicacion.Location = New System.Drawing.Point(715, 87)
        Me.btnGuardarProgramacionIndicacion.Name = "btnGuardarProgramacionIndicacion"
        Me.btnGuardarProgramacionIndicacion.Size = New System.Drawing.Size(88, 29)
        Me.btnGuardarProgramacionIndicacion.TabIndex = 1
        Me.btnGuardarProgramacionIndicacion.Text = "Guardar"
        Me.btnGuardarProgramacionIndicacion.UseVisualStyleBackColor = False
        '
        'chkHabilitarFechaHoraAnterior
        '
        Me.chkHabilitarFechaHoraAnterior.AutoSize = True
        Me.chkHabilitarFechaHoraAnterior.Location = New System.Drawing.Point(12, 94)
        Me.chkHabilitarFechaHoraAnterior.Name = "chkHabilitarFechaHoraAnterior"
        Me.chkHabilitarFechaHoraAnterior.Size = New System.Drawing.Size(158, 17)
        Me.chkHabilitarFechaHoraAnterior.TabIndex = 2
        Me.chkHabilitarFechaHoraAnterior.Text = "Habilitar fecha/hora anterior"
        Me.chkHabilitarFechaHoraAnterior.UseVisualStyleBackColor = True
        '
        'FRM_ProgramacionIndicacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(899, 120)
        Me.Controls.Add(Me.chkHabilitarFechaHoraAnterior)
        Me.Controls.Add(Me.btnGuardarProgramacionIndicacion)
        Me.Controls.Add(Me.btnCerrar)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(915, 159)
        Me.Name = "FRM_ProgramacionIndicacion"
        Me.Text = "Programación tratamiento/indicación"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnCerrar As Button
    Friend WithEvents btnGuardarProgramacionIndicacion As Button
    Friend WithEvents chkHabilitarFechaHoraAnterior As CheckBox
End Class
