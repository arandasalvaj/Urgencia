Public Class btnLimpiar
    Public Event controlClick As EventHandler

    Private Sub picBoxLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxLimpiar.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub picBoxLimpiar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxLimpiar.MouseLeave
        picBoxLimpiar.Image = Imagenes.btn_borrar_e
    End Sub

    Private Sub picBoxLimpiar_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picBoxLimpiar.MouseMove
        picBoxLimpiar.Image = Imagenes.btn_borrar_s
    End Sub
End Class
