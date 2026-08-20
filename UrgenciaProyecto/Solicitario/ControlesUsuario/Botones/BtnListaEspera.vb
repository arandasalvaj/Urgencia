Public Class btnListaEspera
    Public Event controlClick As EventHandler

    Private Sub picBoxListaEspera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub picBoxListaEspera_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        picBoxListaEspera.Image = Imagenes.btn_paciente_e
    End Sub

    Private Sub picBoxListaEspera_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        picBoxListaEspera.Image = Imagenes.btn_paciente_s
    End Sub
End Class
