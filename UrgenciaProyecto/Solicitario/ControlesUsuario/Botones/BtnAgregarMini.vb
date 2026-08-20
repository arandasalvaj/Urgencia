Public Class BtnAgregarMini
    Public Event controlClick As EventHandler

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub PictureBox1_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.MouseLeave
        btn.Image = Imagenes.btnMas_e
    End Sub

    Private Sub btn_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles btn.MouseMove
        btn.Image = Imagenes.btnMas_s
    End Sub
End Class
