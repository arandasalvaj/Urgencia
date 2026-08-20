Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class PharmacyRequest
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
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

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Me.ucPharmacyRequest = New Solicitario.ControlesUsuario.Farmacia.RecetaCerrada()
            Me.SuspendLayout()
            '
            'ucPharmacyRequest
            '
            Me.ucPharmacyRequest.Dock = System.Windows.Forms.DockStyle.Fill
            Me.ucPharmacyRequest.Location = New System.Drawing.Point(0, 0)
            Me.ucPharmacyRequest.Name = "ucPharmacyRequest"
            Me.ucPharmacyRequest.numUsuario = Nothing
            Me.ucPharmacyRequest.RutMedico = Nothing
            Me.ucPharmacyRequest.rutUser = Nothing
            Me.ucPharmacyRequest.SalaBox = Nothing
            Me.ucPharmacyRequest.Size = New System.Drawing.Size(800, 450)
            Me.ucPharmacyRequest.TabIndex = 0
            Me.ucPharmacyRequest.tipoUser = Nothing
            '
            'PharmacyRequest
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(800, 450)
            Me.Controls.Add(Me.ucPharmacyRequest)
            Me.Name = "PharmacyRequest"
            Me.Text = "Receta"
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents ucPharmacyRequest As Solicitario.ControlesUsuario.Farmacia.RecetaCerrada
    End Class
End NameSpace