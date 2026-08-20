<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ModalTipoDiagnostico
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
        Me.lblModalTipoDiag = New System.Windows.Forms.Label()
        Me.btnSecundario = New System.Windows.Forms.Button()
        Me.btnPrincipal = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblModalTipoDiag
        '
        Me.lblModalTipoDiag.AutoSize = True
        Me.lblModalTipoDiag.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblModalTipoDiag.Location = New System.Drawing.Point(14, 9)
        Me.lblModalTipoDiag.Name = "lblModalTipoDiag"
        Me.lblModalTipoDiag.Size = New System.Drawing.Size(188, 18)
        Me.lblModalTipoDiag.TabIndex = 7
        Me.lblModalTipoDiag.Text = "Elija tipo de diagnóstico"
        '
        'btnSecundario
        '
        Me.btnSecundario.Location = New System.Drawing.Point(12, 79)
        Me.btnSecundario.Name = "btnSecundario"
        Me.btnSecundario.Size = New System.Drawing.Size(193, 32)
        Me.btnSecundario.TabIndex = 6
        Me.btnSecundario.Tag = "SECUNDARIO"
        Me.btnSecundario.Text = "Secundario"
        Me.btnSecundario.UseVisualStyleBackColor = True
        '
        'btnPrincipal
        '
        Me.btnPrincipal.Location = New System.Drawing.Point(12, 39)
        Me.btnPrincipal.Name = "btnPrincipal"
        Me.btnPrincipal.Size = New System.Drawing.Size(193, 32)
        Me.btnPrincipal.TabIndex = 5
        Me.btnPrincipal.Tag = "PRINCIPAL"
        Me.btnPrincipal.Text = "Principal"
        Me.btnPrincipal.UseVisualStyleBackColor = True
        '
        'ModalTipoDiagnostico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(218, 121)
        Me.ControlBox = False
        Me.Controls.Add(Me.lblModalTipoDiag)
        Me.Controls.Add(Me.btnSecundario)
        Me.Controls.Add(Me.btnPrincipal)
        Me.Name = "ModalTipoDiagnostico"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblModalTipoDiag As Label
    Friend WithEvents btnSecundario As Button
    Friend WithEvents btnPrincipal As Button
End Class
