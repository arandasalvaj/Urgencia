<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTimbre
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTimbre))
        Me.pnlTimbre = New System.Windows.Forms.Panel
        Me.pbTimbre = New System.Windows.Forms.PictureBox
        Me.pnlTimbre.SuspendLayout()
        CType(Me.pbTimbre, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTimbre
        '
        Me.pnlTimbre.Controls.Add(Me.pbTimbre)
        Me.pnlTimbre.Location = New System.Drawing.Point(60, 26)
        Me.pnlTimbre.Name = "pnlTimbre"
        Me.pnlTimbre.Size = New System.Drawing.Size(295, 224)
        Me.pnlTimbre.TabIndex = 89
        '
        'pbTimbre
        '
        Me.pbTimbre.Image = CType(resources.GetObject("pbTimbre.Image"), System.Drawing.Image)
        Me.pbTimbre.Location = New System.Drawing.Point(0, 0)
        Me.pbTimbre.Name = "pbTimbre"
        Me.pbTimbre.Size = New System.Drawing.Size(293, 223)
        Me.pbTimbre.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pbTimbre.TabIndex = 0
        Me.pbTimbre.TabStop = False
        '
        'FRM_Timbre
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(414, 276)
        Me.Controls.Add(Me.pnlTimbre)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_Timbre"
        Me.Padding = New System.Windows.Forms.Padding(9)
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FRM_Timbre"
        Me.pnlTimbre.ResumeLayout(False)
        Me.pnlTimbre.PerformLayout()
        CType(Me.pbTimbre, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlTimbre As System.Windows.Forms.Panel
    Friend WithEvents pbTimbre As System.Windows.Forms.PictureBox

End Class
