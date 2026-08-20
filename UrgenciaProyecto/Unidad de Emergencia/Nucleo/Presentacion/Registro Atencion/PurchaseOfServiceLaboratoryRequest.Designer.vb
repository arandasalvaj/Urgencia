Namespace Nucleo.Presentacion.Registro_Atencion
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class PurchaseOfServiceLaboratoryRequest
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
        Me.ucPurchaseOfServiceLaboratoryRequest = New Solicitario.UC_ExamenesCompraServicio()
        Me.SuspendLayout
        '
        'ucPurchaseOfServiceLaboratoryRequest
        '
        Me.ucPurchaseOfServiceLaboratoryRequest.cama = Nothing
            Me.ucPurchaseOfServiceLaboratoryRequest.ColorFondo = System.Drawing.Color.Black
            Me.ucPurchaseOfServiceLaboratoryRequest.ColorFuente = System.Drawing.Color.Black
            Me.ucPurchaseOfServiceLaboratoryRequest.debug = False
            Me.ucPurchaseOfServiceLaboratoryRequest.diagnostico = Nothing
            Me.ucPurchaseOfServiceLaboratoryRequest.Dock = System.Windows.Forms.DockStyle.Fill
            Me.ucPurchaseOfServiceLaboratoryRequest.fechaAtencion = New Date(CType(0, Long))
            Me.ucPurchaseOfServiceLaboratoryRequest.gatillaConexionBaseDatos = False
            Me.ucPurchaseOfServiceLaboratoryRequest.gatilloInicial = False
            Me.ucPurchaseOfServiceLaboratoryRequest.idActual = 0
            Me.ucPurchaseOfServiceLaboratoryRequest.Integrado = False
            Me.ucPurchaseOfServiceLaboratoryRequest.Location = New System.Drawing.Point(0, 0)
        Me.ucPurchaseOfServiceLaboratoryRequest.mereceTimbre = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.Name = "ucPurchaseOfServiceLaboratoryRequest"
        Me.ucPurchaseOfServiceLaboratoryRequest.numeroPaciente = 0R
        Me.ucPurchaseOfServiceLaboratoryRequest.Password = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.referenciaEpisodio = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.RutMedico = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.servicio = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.servidor = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.Size = New System.Drawing.Size(800, 450)
        Me.ucPurchaseOfServiceLaboratoryRequest.TabIndex = 0
        Me.ucPurchaseOfServiceLaboratoryRequest.tipoAtencion = Nothing
        Me.ucPurchaseOfServiceLaboratoryRequest.tipoDocumento = 1
        Me.ucPurchaseOfServiceLaboratoryRequest.tipoServicio = ""
        Me.ucPurchaseOfServiceLaboratoryRequest.Usuario = Nothing
        '
        'PurchaseOfServiceLaboratoryRequest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ucPurchaseOfServiceLaboratoryRequest)
        Me.Name = "PurchaseOfServiceLaboratoryRequest"
        Me.Text = "Solicitud Examen Compra de Servicio"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents ucPurchaseOfServiceLaboratoryRequest As Solicitario.UC_ExamenesCompraServicio
    End Class
End NameSpace