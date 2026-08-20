Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImagingRequest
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
        Me.ucImagingRequest = New Solicitario.ControlesUsuario.Imagenologia.SolicitudRayos()
        Me.SuspendLayout
        '
        'ucImagingRequest
        '
        Me.ucImagingRequest.Cama = Nothing
            Me.ucImagingRequest.ColorFondo = System.Drawing.Color.Black
            Me.ucImagingRequest.ColorFuente = System.Drawing.Color.Black
            Me.ucImagingRequest.DatosClinicos = Nothing
            Me.ucImagingRequest.Debug = False
            Me.ucImagingRequest.Diagnostico = Nothing
        Me.ucImagingRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucImagingRequest.FechaAtencion = New Date(CType(0,Long))
        Me.ucImagingRequest.GatillaConexionBaseDatos = false
        Me.ucImagingRequest.GatilloInicial = false
        Me.ucImagingRequest.IdActual = 0
        Me.ucImagingRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucImagingRequest.MereceTimbre = Nothing
        Me.ucImagingRequest.Name = "ucImagingRequest"
        Me.ucImagingRequest.NumeroPaciente = 0R
        Me.ucImagingRequest.Password = Nothing
        Me.ucImagingRequest.ReferenciaEpisodio = Nothing
        Me.ucImagingRequest.RutMedico = Nothing
        Me.ucImagingRequest.Servicio = Nothing
        Me.ucImagingRequest.Servidor = Nothing
        Me.ucImagingRequest.Size = New System.Drawing.Size(800, 450)
        Me.ucImagingRequest.TabIndex = 0
        Me.ucImagingRequest.TipoAtencion = Nothing
        Me.ucImagingRequest.TipoDocumento = 1
        Me.ucImagingRequest.TipoServicio = ""
        Me.ucImagingRequest.Usuario = Nothing
        '
        'ImagingRequest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ucImagingRequest)
        Me.Name = "ImagingRequest"
        Me.Text = "Solicitud de Imagenología"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucImagingRequest As Solicitario.ControlesUsuario.Imagenologia.SolicitudRayos
    End Class
End NameSpace