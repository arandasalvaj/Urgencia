Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class MicrobiologyRequest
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
        Me.ucMicrobiologyRequest = New Solicitario.UcSolicitudMicrobiologico()
        Me.SuspendLayout
        '
        'ucMicrobiologyRequest
        '
        Me.ucMicrobiologyRequest.Cama = Nothing
            Me.ucMicrobiologyRequest.ColorFondo = System.Drawing.Color.Black
            Me.ucMicrobiologyRequest.ColorFuente = System.Drawing.Color.Black
            Me.ucMicrobiologyRequest.Debug = False
            Me.ucMicrobiologyRequest.Diagnostico = Nothing
            Me.ucMicrobiologyRequest.Dock = System.Windows.Forms.DockStyle.Fill
            Me.ucMicrobiologyRequest.FechaAtencion = New Date(CType(0,Long))
        Me.ucMicrobiologyRequest.GatillaConexionBaseDatos = false
        Me.ucMicrobiologyRequest.GatilloInicial = false
        Me.ucMicrobiologyRequest.IdActual = 0
        Me.ucMicrobiologyRequest.Integrado = true
        Me.ucMicrobiologyRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucMicrobiologyRequest.MereceTimbre = Nothing
        Me.ucMicrobiologyRequest.Name = "ucMicrobiologyRequest"
        Me.ucMicrobiologyRequest.NumeroPaciente = 0R
        Me.ucMicrobiologyRequest.Password = Nothing
        Me.ucMicrobiologyRequest.ReferenciaEpisodio = Nothing
        Me.ucMicrobiologyRequest.RutMedico = Nothing
        Me.ucMicrobiologyRequest.Servicio = Nothing
        Me.ucMicrobiologyRequest.Servidor = Nothing
        Me.ucMicrobiologyRequest.Size = New System.Drawing.Size(800, 450)
        Me.ucMicrobiologyRequest.TabIndex = 0
        Me.ucMicrobiologyRequest.TipoAtencion = Nothing
        Me.ucMicrobiologyRequest.TipoDocumento = 1
        Me.ucMicrobiologyRequest.TipoServicio = ""
        Me.ucMicrobiologyRequest.Usuario = Nothing
        '
        'MicrobiologyRequest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ucMicrobiologyRequest)
        Me.Name = "MicrobiologyRequest"
        Me.Text = "Solicitud Examen Microbiologico"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucMicrobiologyRequest As Solicitario.UcSolicitudMicrobiologico
    End Class
End NameSpace