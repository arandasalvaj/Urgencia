Public Class BtnReutilizar
    Public Event controlClick As EventHandler

    Private Sub btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub btn_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.MouseLeave
        btn.Image = Imagenes.btn_Actualizar_e
    End Sub

    Private Sub btn_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles btn.MouseMove
        btn.Image = Imagenes.btn_Actualizar_s
    End Sub
End Class
