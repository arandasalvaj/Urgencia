Public Class BtnEpicrisis
    Public Event controlClick As EventHandler

    Private Sub picBoxEliminar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.MouseLeave
        btn.Image = My.Resources.epicrisis_off
    End Sub

    Private Sub picBoxEliminar_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles btn.MouseMove
        btn.Image = My.Resources.epicrisis_on
    End Sub

    Private Sub picBoxEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.Click
        RaiseEvent controlClick(sender, e)
    End Sub
End Class
