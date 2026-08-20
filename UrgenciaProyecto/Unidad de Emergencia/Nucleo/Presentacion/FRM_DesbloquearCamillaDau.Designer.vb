<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_DesbloquearCamillaDau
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_DesbloquearCamillaDau))
        Me.grupo_numfolio = New System.Windows.Forms.GroupBox()
        Me.RPA_FOR_NumerFormu = New System.Windows.Forms.TextBox()
        Me.Cmd_Salir = New System.Windows.Forms.Button()
        Me.btn_grIngreso = New System.Windows.Forms.Button()
        Me.grupo_numfolio.SuspendLayout()
        Me.SuspendLayout()
        '
        'grupo_numfolio
        '
        Me.grupo_numfolio.Controls.Add(Me.RPA_FOR_NumerFormu)
        Me.grupo_numfolio.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grupo_numfolio.ForeColor = System.Drawing.Color.DarkRed
        Me.grupo_numfolio.Location = New System.Drawing.Point(12, 12)
        Me.grupo_numfolio.Name = "grupo_numfolio"
        Me.grupo_numfolio.Size = New System.Drawing.Size(162, 52)
        Me.grupo_numfolio.TabIndex = 53
        Me.grupo_numfolio.TabStop = False
        Me.grupo_numfolio.Text = "Ingrese Número de Formulario"
        '
        'RPA_FOR_NumerFormu
        '
        Me.RPA_FOR_NumerFormu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.RPA_FOR_NumerFormu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RPA_FOR_NumerFormu.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RPA_FOR_NumerFormu.ForeColor = System.Drawing.Color.Red
        Me.RPA_FOR_NumerFormu.Location = New System.Drawing.Point(6, 16)
        Me.RPA_FOR_NumerFormu.MaxLength = 10
        Me.RPA_FOR_NumerFormu.Name = "RPA_FOR_NumerFormu"
        Me.RPA_FOR_NumerFormu.Size = New System.Drawing.Size(150, 29)
        Me.RPA_FOR_NumerFormu.TabIndex = 50
        '
        'Cmd_Salir
        '
        Me.Cmd_Salir.Image = Global.Unidad_de_Emergencia.My.Resources.Resources.exit2
        Me.Cmd_Salir.Location = New System.Drawing.Point(304, 22)
        Me.Cmd_Salir.Name = "Cmd_Salir"
        Me.Cmd_Salir.Size = New System.Drawing.Size(90, 42)
        Me.Cmd_Salir.TabIndex = 60
        Me.Cmd_Salir.Text = "Cerrar"
        Me.Cmd_Salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Cmd_Salir.UseVisualStyleBackColor = True
        '
        'btn_grIngreso
        '
        Me.btn_grIngreso.Image = CType(resources.GetObject("btn_grIngreso.Image"), System.Drawing.Image)
        Me.btn_grIngreso.Location = New System.Drawing.Point(180, 22)
        Me.btn_grIngreso.Name = "btn_grIngreso"
        Me.btn_grIngreso.Size = New System.Drawing.Size(118, 42)
        Me.btn_grIngreso.TabIndex = 59
        Me.btn_grIngreso.Text = "Liberar Camilla"
        Me.btn_grIngreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_grIngreso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_grIngreso.UseVisualStyleBackColor = True
        '
        'FRM_DesbloquearCamillaDau
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(422, 84)
        Me.Controls.Add(Me.Cmd_Salir)
        Me.Controls.Add(Me.btn_grIngreso)
        Me.Controls.Add(Me.grupo_numfolio)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_DesbloquearCamillaDau"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Liberar Camilla "
        Me.grupo_numfolio.ResumeLayout(False)
        Me.grupo_numfolio.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grupo_numfolio As GroupBox
    Friend WithEvents RPA_FOR_NumerFormu As TextBox
    Friend WithEvents Cmd_Salir As Button
    Friend WithEvents btn_grIngreso As Button
End Class
