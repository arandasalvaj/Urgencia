<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_ElegirIntervencion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_ElegirIntervencion))
        Me.btnIntervencionEnfermeria = New System.Windows.Forms.Button()
        Me.btnIntervencionTecnicoParamedico = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnIntervencionEnfermeria
        '
        Me.btnIntervencionEnfermeria.Location = New System.Drawing.Point(12, 33)
        Me.btnIntervencionEnfermeria.Name = "btnIntervencionEnfermeria"
        Me.btnIntervencionEnfermeria.Size = New System.Drawing.Size(114, 45)
        Me.btnIntervencionEnfermeria.TabIndex = 0
        Me.btnIntervencionEnfermeria.Text = "Intervención de enfermería"
        Me.btnIntervencionEnfermeria.UseVisualStyleBackColor = True
        '
        'btnIntervencionTecnicoParamedico
        '
        Me.btnIntervencionTecnicoParamedico.Location = New System.Drawing.Point(148, 33)
        Me.btnIntervencionTecnicoParamedico.Name = "btnIntervencionTecnicoParamedico"
        Me.btnIntervencionTecnicoParamedico.Size = New System.Drawing.Size(111, 45)
        Me.btnIntervencionTecnicoParamedico.TabIndex = 1
        Me.btnIntervencionTecnicoParamedico.Text = "Intervención técnico paramédico"
        Me.btnIntervencionTecnicoParamedico.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(184, 112)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'FRM_ElegirIntervencion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(266, 137)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnIntervencionTecnicoParamedico)
        Me.Controls.Add(Me.btnIntervencionEnfermeria)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(282, 176)
        Me.Name = "FRM_ElegirIntervencion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Elegir programación"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnIntervencionEnfermeria As Button
    Friend WithEvents btnIntervencionTecnicoParamedico As Button
    Friend WithEvents Button1 As Button
End Class
