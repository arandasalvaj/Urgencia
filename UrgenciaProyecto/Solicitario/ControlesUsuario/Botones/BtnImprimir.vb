Public Class btnImprimir
    Public Event controlClick As EventHandler

    Private Sub picBoxImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxImprimir.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub pibBoxImprimir_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxImprimir.MouseLeave
        picBoxImprimir.Image = Imagenes.btn_imprimir_e
    End Sub

    Private Sub pibBoxImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picBoxImprimir.MouseMove
        picBoxImprimir.Image = Imagenes.btn_imprimir_s
    End Sub
End Class
