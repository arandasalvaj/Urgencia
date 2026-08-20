<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRM_Atencion
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRM_Atencion))
        Me.btnArgentina = New System.Windows.Forms.Button()
        Me.btnAzapa = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnArgentina
        '
        Me.btnArgentina.Image = CType(resources.GetObject("btnArgentina.Image"), System.Drawing.Image)
        Me.btnArgentina.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnArgentina.Location = New System.Drawing.Point(25, 61)
        Me.btnArgentina.Name = "btnArgentina"
        Me.btnArgentina.Size = New System.Drawing.Size(133, 90)
        Me.btnArgentina.TabIndex = 0
        Me.btnArgentina.Text = "Atención No Respiratoria"
        Me.btnArgentina.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnArgentina.UseVisualStyleBackColor = True
        '
        'btnAzapa
        '
        Me.btnAzapa.Image = CType(resources.GetObject("btnAzapa.Image"), System.Drawing.Image)
        Me.btnAzapa.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAzapa.Location = New System.Drawing.Point(164, 61)
        Me.btnAzapa.Name = "btnAzapa"
        Me.btnAzapa.Size = New System.Drawing.Size(133, 90)
        Me.btnAzapa.TabIndex = 1
        Me.btnAzapa.Text = "Atención Respiratoria"
        Me.btnAzapa.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAzapa.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(31, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(252, 24)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "SELECCIONE ATENCION"
        '
        'FRM_Atencion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(320, 210)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnAzapa)
        Me.Controls.Add(Me.btnArgentina)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FRM_Atencion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Atención"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnArgentina As System.Windows.Forms.Button
    Friend WithEvents btnAzapa As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
