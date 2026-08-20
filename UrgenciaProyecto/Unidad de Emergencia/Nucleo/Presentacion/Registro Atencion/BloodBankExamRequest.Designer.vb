Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class BloodBankExamRequest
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
        Me.ucBloodBankRequest = New Solicitario.SolicitudBancoSangreAnalitica()
        Me.SuspendLayout
        '
        'ucBloodBankRequest
        '
        Me.ucBloodBankRequest.Cama = Nothing
        Me.ucBloodBankRequest.Debug = false
        Me.ucBloodBankRequest.Diagnostico = Nothing
        Me.ucBloodBankRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucBloodBankRequest.FechaAtencion = New Date(CType(0,Long))
        Me.ucBloodBankRequest.GatillaConexionBaseDatos = false
        Me.ucBloodBankRequest.GatilloInicial = false
        Me.ucBloodBankRequest.IdActual = 0
        Me.ucBloodBankRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucBloodBankRequest.MereceTimbre = Nothing
        Me.ucBloodBankRequest.Name = "ucBloodBankRequest"
        Me.ucBloodBankRequest.NumeroPaciente = 0R
        Me.ucBloodBankRequest.Password = Nothing
        Me.ucBloodBankRequest.ReferenciaEpisodio = Nothing
        Me.ucBloodBankRequest.RutMedico = Nothing
        Me.ucBloodBankRequest.Servicio = Nothing
        Me.ucBloodBankRequest.Servidor = Nothing
        Me.ucBloodBankRequest.Size = New System.Drawing.Size(760, 562)
        Me.ucBloodBankRequest.TabIndex = 0
        Me.ucBloodBankRequest.TipoAtencion = Nothing
        Me.ucBloodBankRequest.TipoDocumento = 1
        Me.ucBloodBankRequest.TipoServicio = ""
        Me.ucBloodBankRequest.Usuario = Nothing
        '
        'BloodBankExamRequest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 562)
        Me.Controls.Add(Me.ucBloodBankRequest)
        Me.Name = "BloodBankExamRequest"
        Me.Text = "Solicitud Examen Banco de Sangre"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucBloodBankRequest As Solicitario.SolicitudBancoSangreAnalitica
    End Class
End NameSpace