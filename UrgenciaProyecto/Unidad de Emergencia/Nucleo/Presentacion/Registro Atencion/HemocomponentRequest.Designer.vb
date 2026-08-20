Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class HemocomponentRequest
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
        Me.ucHemocomponentRequest = New Solicitario.UcBolsasLaboratorio()
        Me.SuspendLayout
        '
        'ucHemocomponentRequest
        '
        Me.ucHemocomponentRequest.Cama = Nothing
        Me.ucHemocomponentRequest.Debug = false
        Me.ucHemocomponentRequest.Diagnostico = Nothing
        Me.ucHemocomponentRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucHemocomponentRequest.FechaAtencion = New Date(CType(0,Long))
        Me.ucHemocomponentRequest.GatillaConexionBaseDatos = false
        Me.ucHemocomponentRequest.GatilloInicial = false
        Me.ucHemocomponentRequest.IdActual = 0
        Me.ucHemocomponentRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucHemocomponentRequest.MereceTimbre = Nothing
        Me.ucHemocomponentRequest.Name = "ucHemocomponentRequest"
        Me.ucHemocomponentRequest.NumeroPaciente = 0R
        Me.ucHemocomponentRequest.Password = Nothing
        Me.ucHemocomponentRequest.ReferenciaEpisodio = Nothing
        Me.ucHemocomponentRequest.RutMedico = Nothing
        Me.ucHemocomponentRequest.Servicio = Nothing
        Me.ucHemocomponentRequest.Servidor = Nothing
        Me.ucHemocomponentRequest.Size = New System.Drawing.Size(800, 450)
        Me.ucHemocomponentRequest.TabIndex = 0
        Me.ucHemocomponentRequest.TipoAtencion = Nothing
        Me.ucHemocomponentRequest.TipoDocumento = 1
        Me.ucHemocomponentRequest.TipoServicio = ""
        Me.ucHemocomponentRequest.Usuario = Nothing
        '
        'HemocomponentRequest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ucHemocomponentRequest)
        Me.Name = "HemocomponentRequest"
        Me.Text = "Solicitud Hemocomponente"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucHemocomponentRequest As Solicitario.UcBolsasLaboratorio
    End Class
End NameSpace