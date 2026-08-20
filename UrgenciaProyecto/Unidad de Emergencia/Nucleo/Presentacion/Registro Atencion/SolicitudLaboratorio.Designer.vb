Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class SolicitudLaboratorio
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
        Me.ucSolicitudLaboratorio = New Solicitario.UcSolicitudLaboratorio()
        Me.SuspendLayout
        '
        'ucSolicitudLaboratorio
        '
        Me.ucSolicitudLaboratorio.Cama = Nothing
            Me.ucSolicitudLaboratorio.ColorFondo = System.Drawing.Color.Black
            Me.ucSolicitudLaboratorio.ColorFuente = System.Drawing.Color.Black
            Me.ucSolicitudLaboratorio.Debug = False
            Me.ucSolicitudLaboratorio.Diagnostico = Nothing
            Me.ucSolicitudLaboratorio.Dock = System.Windows.Forms.DockStyle.Fill
            Me.ucSolicitudLaboratorio.FechaAtencion = New Date(CType(0, Long))
            Me.ucSolicitudLaboratorio.GatillaConexionBaseDatos = False
            Me.ucSolicitudLaboratorio.GatilloInicial = False
            Me.ucSolicitudLaboratorio.IdActual = 0
            Me.ucSolicitudLaboratorio.Integrado = False
            Me.ucSolicitudLaboratorio.Location = New System.Drawing.Point(0, 0)
            Me.ucSolicitudLaboratorio.MereceTimbre = Nothing
            Me.ucSolicitudLaboratorio.Name = "ucSolicitudLaboratorio"
            Me.ucSolicitudLaboratorio.NumeroPaciente = 0R
            Me.ucSolicitudLaboratorio.Password = Nothing
            Me.ucSolicitudLaboratorio.ReferenciaEpisodio = Nothing
            Me.ucSolicitudLaboratorio.RutMedico = Nothing
            Me.ucSolicitudLaboratorio.Servicio = Nothing
            Me.ucSolicitudLaboratorio.Servidor = Nothing
            Me.ucSolicitudLaboratorio.Size = New System.Drawing.Size(850, 518)
            Me.ucSolicitudLaboratorio.TabIndex = 0
            Me.ucSolicitudLaboratorio.TipoAtencion = Nothing
            Me.ucSolicitudLaboratorio.TipoDocumento = 1
            Me.ucSolicitudLaboratorio.TipoServicio = ""
            Me.ucSolicitudLaboratorio.Usuario = Nothing
            '
            'SolicitudLaboratorio
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(850, 518)
            Me.Controls.Add(Me.ucSolicitudLaboratorio)
        Me.Name = "SolicitudLaboratorio"
        Me.Text = "Exámenes de Laboratorio Clínicoo"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucSolicitudLaboratorio As Solicitario.UcSolicitudLaboratorio
    End Class
End NameSpace