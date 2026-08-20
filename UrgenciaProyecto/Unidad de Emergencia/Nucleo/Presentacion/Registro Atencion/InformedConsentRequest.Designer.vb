Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class InformedConsentRequest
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
        Me.ucConsentRequest = New Solicitario.UC_Consentimiento()
        Me.SuspendLayout
        '
        'ucConsentRequest
        '
        Me.ucConsentRequest.Cama = Nothing
        Me.ucConsentRequest.Debug = false
        Me.ucConsentRequest.Diagnostico = ""
        Me.ucConsentRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucConsentRequest.FechaAtencion = New Date(CType(0,Long))
        Me.ucConsentRequest.GatillaConexionBaseDatos = false
        Me.ucConsentRequest.GatilloInicial = false
        Me.ucConsentRequest.IdActual = 0
        Me.ucConsentRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucConsentRequest.MereceTimbre = Nothing
        Me.ucConsentRequest.Name = "ucConsentRequest"
        Me.ucConsentRequest.NumeroPaciente = 0R
        Me.ucConsentRequest.Password = Nothing
        Me.ucConsentRequest.ReferenciaEpisodio = Nothing
        Me.ucConsentRequest.Servicio = Nothing
        Me.ucConsentRequest.Servidor = Nothing
        Me.ucConsentRequest.Size = New System.Drawing.Size(853, 549)
        Me.ucConsentRequest.TabIndex = 0
        Me.ucConsentRequest.TipoAtencion = Nothing
        Me.ucConsentRequest.TipoDocumento = 1
        Me.ucConsentRequest.TipoServicio = ""
        Me.ucConsentRequest.Usuario = Nothing
            '
            'InformedConsentRequest
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(853, 549)
        Me.Controls.Add(Me.ucConsentRequest)
        Me.Name = "InformedConsentRequest"
            Me.Text = "Consentimiento Informado"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.WindowState = System.Windows.Forms.FormWindowState.Normal
            Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucConsentRequest As Solicitario.UC_Consentimiento
    End Class
End NameSpace