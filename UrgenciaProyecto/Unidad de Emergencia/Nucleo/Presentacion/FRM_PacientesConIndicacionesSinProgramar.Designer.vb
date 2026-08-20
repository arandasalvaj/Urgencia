<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_PacientesConIndicacionesSinProgramar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_PacientesConIndicacionesSinProgramar))
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar = New System.Windows.Forms.Button()
        Me.dgPacientesIndicacionesSinProgramar = New System.Windows.Forms.DataGridView()
        Me.clmDau = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmPaciente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmSala = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmNumeroCamilla = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgPacientesIndicacionesSinProgramar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnCerrarFrmPacientesIndicacionesSinProgramar
        '
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.Image = CType(resources.GetObject("btnCerrarFrmPacientesIndicacionesSinProgramar.Image"), System.Drawing.Image)
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.Location = New System.Drawing.Point(485, 181)
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.Name = "btnCerrarFrmPacientesIndicacionesSinProgramar"
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.Size = New System.Drawing.Size(96, 33)
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.TabIndex = 0
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.Text = "Cerrar"
        Me.btnCerrarFrmPacientesIndicacionesSinProgramar.UseVisualStyleBackColor = True
        '
        'dgPacientesIndicacionesSinProgramar
        '
        Me.dgPacientesIndicacionesSinProgramar.AllowUserToAddRows = False
        Me.dgPacientesIndicacionesSinProgramar.AllowUserToDeleteRows = False
        Me.dgPacientesIndicacionesSinProgramar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgPacientesIndicacionesSinProgramar.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmDau, Me.clmPaciente, Me.clmBox, Me.clmSala, Me.clmNumeroCamilla})
        Me.dgPacientesIndicacionesSinProgramar.Location = New System.Drawing.Point(22, 30)
        Me.dgPacientesIndicacionesSinProgramar.Name = "dgPacientesIndicacionesSinProgramar"
        Me.dgPacientesIndicacionesSinProgramar.RowHeadersVisible = False
        Me.dgPacientesIndicacionesSinProgramar.Size = New System.Drawing.Size(576, 145)
        Me.dgPacientesIndicacionesSinProgramar.TabIndex = 0
        '
        'clmDau
        '
        Me.clmDau.HeaderText = "DAU"
        Me.clmDau.Name = "clmDau"
        Me.clmDau.ReadOnly = True
        '
        'clmPaciente
        '
        Me.clmPaciente.HeaderText = "Paciente"
        Me.clmPaciente.Name = "clmPaciente"
        Me.clmPaciente.ReadOnly = True
        Me.clmPaciente.Width = 170
        '
        'clmBox
        '
        Me.clmBox.HeaderText = "Box"
        Me.clmBox.Name = "clmBox"
        Me.clmBox.ReadOnly = True
        '
        'clmSala
        '
        Me.clmSala.HeaderText = "Sala"
        Me.clmSala.Name = "clmSala"
        Me.clmSala.ReadOnly = True
        '
        'clmNumeroCamilla
        '
        Me.clmNumeroCamilla.HeaderText = "N° Camilla"
        Me.clmNumeroCamilla.Name = "clmNumeroCamilla"
        '
        'FRM_PacientesConIndicacionesSinProgramar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(609, 218)
        Me.Controls.Add(Me.dgPacientesIndicacionesSinProgramar)
        Me.Controls.Add(Me.btnCerrarFrmPacientesIndicacionesSinProgramar)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(625, 257)
        Me.MinimumSize = New System.Drawing.Size(625, 257)
        Me.Name = "FRM_PacientesConIndicacionesSinProgramar"
        Me.Text = "Pacientes con indicaciones sin programar"
        CType(Me.dgPacientesIndicacionesSinProgramar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnCerrarFrmPacientesIndicacionesSinProgramar As Button
    Friend WithEvents dgPacientesIndicacionesSinProgramar As DataGridView
    Friend WithEvents clmDau As DataGridViewTextBoxColumn
    Friend WithEvents clmPaciente As DataGridViewTextBoxColumn
    Friend WithEvents clmBox As DataGridViewTextBoxColumn
    Friend WithEvents clmSala As DataGridViewTextBoxColumn
    Friend WithEvents clmNumeroCamilla As DataGridViewTextBoxColumn
End Class
