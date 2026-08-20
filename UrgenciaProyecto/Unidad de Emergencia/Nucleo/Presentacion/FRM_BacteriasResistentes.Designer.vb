<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_BacteriasResistentes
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
        Me.btnBacterias = New System.Windows.Forms.Button()
        Me.txtBacterias = New System.Windows.Forms.TextBox()
        Me.LabelTituloBacteria = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnBacterias
        '
        Me.btnBacterias.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBacterias.Location = New System.Drawing.Point(295, 331)
        Me.btnBacterias.Name = "btnBacterias"
        Me.btnBacterias.Size = New System.Drawing.Size(127, 36)
        Me.btnBacterias.TabIndex = 5
        Me.btnBacterias.Text = "Aceptar"
        Me.btnBacterias.UseVisualStyleBackColor = True
        '
        'txtBacterias
        '
        Me.txtBacterias.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!)
        Me.txtBacterias.Location = New System.Drawing.Point(13, 107)
        Me.txtBacterias.Multiline = True
        Me.txtBacterias.Name = "txtBacterias"
        Me.txtBacterias.ReadOnly = True
        Me.txtBacterias.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtBacterias.Size = New System.Drawing.Size(694, 184)
        Me.txtBacterias.TabIndex = 6
        '
        'LabelTituloBacteria
        '
        Me.LabelTituloBacteria.AutoSize = True
        Me.LabelTituloBacteria.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTituloBacteria.ForeColor = System.Drawing.Color.Red
        Me.LabelTituloBacteria.Location = New System.Drawing.Point(247, 9)
        Me.LabelTituloBacteria.Name = "LabelTituloBacteria"
        Me.LabelTituloBacteria.Size = New System.Drawing.Size(218, 42)
        Me.LabelTituloBacteria.TabIndex = 7
        Me.LabelTituloBacteria.Text = "ATENCIÓN"
        '
        'Label1
        '
        Me.Label1.AutoEllipsis = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 51)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(698, 53)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "El paciente en atención tiene registradas las siguientes bacterias con mecanismos" &
    " de resistencia:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(96, 304)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(537, 24)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Favor de seguir las normativas de aislamiento indicadas."
        '
        'FRM_BacteriasResistentes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(719, 387)
        Me.Controls.Add(Me.btnBacterias)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LabelTituloBacteria)
        Me.Controls.Add(Me.txtBacterias)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FRM_BacteriasResistentes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FRM_BacteriasResistentes"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnBacterias As Button
    Friend WithEvents txtBacterias As TextBox
    Friend WithEvents LabelTituloBacteria As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
