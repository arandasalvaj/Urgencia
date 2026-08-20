Public Class btnEliminar
    Public Event controlClick As EventHandler

    Private Sub picBoxEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxEliminar.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub picBoxEliminar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxEliminar.MouseLeave
        picBoxEliminar.Image = Imagenes.btn_eliminar_e
    End Sub

    Private Sub picBoxEliminar_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picBoxEliminar.MouseMove
        picBoxEliminar.Image = Imagenes.btn_eliminar_s
    End Sub
End Class
