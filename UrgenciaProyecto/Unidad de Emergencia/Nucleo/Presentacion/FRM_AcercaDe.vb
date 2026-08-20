Public Class FRM_AcercaDe
    Private controlador As CLS_Controlador
    Private Sub FRM_AcercaDe_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        lb_version.Text = "Version : " & My.Application.Info.Version.ToString()
    End Sub

    Private Sub BT_Aceptar_Click(sender As System.Object, e As System.EventArgs) Handles BT_Aceptar.Click
        Me.Dispose()
    End Sub

End Class