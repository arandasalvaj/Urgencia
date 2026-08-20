Public Class btnGrabar
    Public Event controlClick As EventHandler

    Private Sub picBoxGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxGrabar.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub picboxGrabar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxGrabar.MouseLeave
        picBoxGrabar.Image = Imagenes.btn_grabar_e
    End Sub

    Private Sub picBoxGrabar_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picBoxGrabar.MouseMove
        picBoxGrabar.Image = Imagenes.btn_grabar_s
    End Sub
End Class
