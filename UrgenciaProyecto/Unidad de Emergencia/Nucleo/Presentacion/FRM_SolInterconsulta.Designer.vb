<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_SolInterconsulta
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_SolInterconsulta))
        Me.SolicitudInterconsulta1 = New Solicitario.SolicitudInterconsulta()
        Me.SuspendLayout()
        '
        'SolicitudInterconsulta1
        '
        Me.SolicitudInterconsulta1.BackColor = System.Drawing.Color.White
        Me.SolicitudInterconsulta1.Cama = Nothing
        Me.SolicitudInterconsulta1.Debug = False
        Me.SolicitudInterconsulta1.Diagnostico = Nothing
        Me.SolicitudInterconsulta1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SolicitudInterconsulta1.FechaAtencion = New Date(CType(0, Long))
        Me.SolicitudInterconsulta1.GatillaConexionBaseDatos = False
        Me.SolicitudInterconsulta1.GatilloInicial = False
        Me.SolicitudInterconsulta1.IdActual = 0
        Me.SolicitudInterconsulta1.Location = New System.Drawing.Point(0, 0)
        Me.SolicitudInterconsulta1.MereceTimbre = Nothing
        Me.SolicitudInterconsulta1.Name = "SolicitudInterconsulta1"
        Me.SolicitudInterconsulta1.NumeroPaciente = 0R
        Me.SolicitudInterconsulta1.Password = Nothing
        Me.SolicitudInterconsulta1.ReferenciaEpisodio = Nothing
        Me.SolicitudInterconsulta1.RutMedico = Nothing
        Me.SolicitudInterconsulta1.Servicio = Nothing
        Me.SolicitudInterconsulta1.Servidor = Nothing
        Me.SolicitudInterconsulta1.Size = New System.Drawing.Size(800, 540)
        Me.SolicitudInterconsulta1.TabIndex = 0
        Me.SolicitudInterconsulta1.TipoAtencion = Nothing
        Me.SolicitudInterconsulta1.TipoDocumento = 1
        Me.SolicitudInterconsulta1.TipoServicio = ""
        Me.SolicitudInterconsulta1.Usuario = Nothing
        '
        'FRM_SolInterconsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 540)
        Me.Controls.Add(Me.SolicitudInterconsulta1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_SolInterconsulta"
        Me.Text = "Solicitud Interconsulta"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SolicitudInterconsulta1 As Solicitario.SolicitudInterconsulta
End Class
