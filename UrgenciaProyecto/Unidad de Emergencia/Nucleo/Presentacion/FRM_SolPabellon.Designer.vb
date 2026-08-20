<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_SolPabellon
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_SolPabellon))
        Me.UC_Pabellon1 = New Solicitario.UC_Pabellon()
        Me.SuspendLayout()
        '
        'UC_Pabellon1
        '
        Me.UC_Pabellon1.BackColor = System.Drawing.Color.White
        Me.UC_Pabellon1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UC_Pabellon1.FechaAtencion = New Date(CType(0, Long))
        Me.UC_Pabellon1.GatillaConexionBaseDatos = False
        Me.UC_Pabellon1.GatilloInicial = False
        Me.UC_Pabellon1.Location = New System.Drawing.Point(0, 0)
        Me.UC_Pabellon1.Name = "UC_Pabellon1"
        Me.UC_Pabellon1.nEstad = Nothing
        Me.UC_Pabellon1.NumeroPaciente = 0R
        Me.UC_Pabellon1.Password = Nothing
        Me.UC_Pabellon1.ReferenciaEpisodio = Nothing
        Me.UC_Pabellon1.RutMedico = Nothing
        Me.UC_Pabellon1.Servicio = Nothing
        Me.UC_Pabellon1.Servidor = Nothing
        Me.UC_Pabellon1.Size = New System.Drawing.Size(961, 624)
        Me.UC_Pabellon1.TabIndex = 0
        Me.UC_Pabellon1.tipo = Nothing
        Me.UC_Pabellon1.TipoAtencion = Nothing
        Me.UC_Pabellon1.TipoServicio = Nothing
        Me.UC_Pabellon1.Usuario = Nothing
        '
        'FRM_SolPabellon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(961, 624)
        Me.Controls.Add(Me.UC_Pabellon1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_SolPabellon"
        Me.Text = "Solicitud Pabellón"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UC_Pabellon1 As Solicitario.UC_Pabellon
End Class
