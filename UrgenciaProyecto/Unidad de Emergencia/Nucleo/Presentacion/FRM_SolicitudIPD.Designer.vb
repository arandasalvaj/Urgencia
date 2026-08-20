<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_SolicitudIPD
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
        Me.UC_IPDGes1 = New Solicitario.UC_IPDGes()
        Me.SuspendLayout()
        '
        'UC_IPDGes1
        '
        Me.UC_IPDGes1._diagnosticoUrgencia = Nothing
        Me.UC_IPDGes1._GesUrgencia = Nothing
        Me.UC_IPDGes1._RutMedico = Nothing
        Me.UC_IPDGes1._tratamientoUrgencia = Nothing
        Me.UC_IPDGes1.Cama = Nothing
        Me.UC_IPDGes1.Debug = False
        Me.UC_IPDGes1.Diagnostico = Nothing
        Me.UC_IPDGes1.DiagnosticoUrgencia = Nothing
        Me.UC_IPDGes1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_IPDGes1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_IPDGes1.GatillaConexionBaseDatos = False
        Me.UC_IPDGes1.GatilloInicial = False
        Me.UC_IPDGes1.GesUrgencia = Nothing
        Me.UC_IPDGes1.IdActual = 0
        Me.UC_IPDGes1.Location = New System.Drawing.Point(0, 0)
        Me.UC_IPDGes1.MereceTimbre = Nothing
        Me.UC_IPDGes1.Name = "UC_IPDGes1"
        Me.UC_IPDGes1.NumeroPaciente = 0R
        Me.UC_IPDGes1.Password = Nothing
        Me.UC_IPDGes1.ReferenciaEpisodio = Nothing
        Me.UC_IPDGes1.RutMedico = Nothing
        Me.UC_IPDGes1.Servicio = Nothing
        Me.UC_IPDGes1.Servidor = Nothing
        Me.UC_IPDGes1.Size = New System.Drawing.Size(710, 628)
        Me.UC_IPDGes1.TabIndex = 0
        Me.UC_IPDGes1.TipoAtencion = Nothing
        Me.UC_IPDGes1.TipoDocumento = 1
        Me.UC_IPDGes1.TipoServicio = ""
        Me.UC_IPDGes1.TratamientoUrgencia = Nothing
        Me.UC_IPDGes1.Usuario = Nothing
        '
        'FRM_SolicitudIPD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(710, 628)
        Me.Controls.Add(Me.UC_IPDGes1)
        Me.MinimizeBox = False
        Me.Name = "FRM_SolicitudIPD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "IPD Ges"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UC_IPDGes1 As Solicitario.UC_IPDGes
End Class
