<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Prueba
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
        Me.ConsentimientoBancoSangre1 = New Solicitario.ConsentimientoBancoSangre()
        Me.SuspendLayout()
        '
        'ConsentimientoBancoSangre1
        '
        Me.ConsentimientoBancoSangre1.Cama = Nothing
        Me.ConsentimientoBancoSangre1.DatosClinicos = Nothing
        Me.ConsentimientoBancoSangre1.Diagnostico = Nothing
        Me.ConsentimientoBancoSangre1.FechaAtencion = New Date(CType(0, Long))
        Me.ConsentimientoBancoSangre1.GatillaConexionBaseDatos = False
        Me.ConsentimientoBancoSangre1.GatilloInicial = False
        Me.ConsentimientoBancoSangre1.IdActual = 0
        Me.ConsentimientoBancoSangre1.Location = New System.Drawing.Point(-1, -2)
        Me.ConsentimientoBancoSangre1.MereceTimbre = Nothing
        Me.ConsentimientoBancoSangre1.Name = "ConsentimientoBancoSangre1"
        Me.ConsentimientoBancoSangre1.NumeroPaciente = 0R
        Me.ConsentimientoBancoSangre1.Password = Nothing
        Me.ConsentimientoBancoSangre1.ReferenciaEpisodio = Nothing
        Me.ConsentimientoBancoSangre1.RutMedico = Nothing
        Me.ConsentimientoBancoSangre1.Servicio = Nothing
        Me.ConsentimientoBancoSangre1.Servidor = Nothing
        Me.ConsentimientoBancoSangre1.Size = New System.Drawing.Size(655, 332)
        Me.ConsentimientoBancoSangre1.TabIndex = 0
        Me.ConsentimientoBancoSangre1.TipoAtencion = Nothing
        Me.ConsentimientoBancoSangre1.TipoDocumento = 1
        Me.ConsentimientoBancoSangre1.TipoServicio = ""
        Me.ConsentimientoBancoSangre1.Usuario = Nothing
        '
        'FRM_Prueba
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(655, 330)
        Me.Controls.Add(Me.ConsentimientoBancoSangre1)
        Me.Name = "FRM_Prueba"
        Me.Text = "FRM_Prueba"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ConsentimientoBancoSangre1 As Solicitario.ConsentimientoBancoSangre
End Class
