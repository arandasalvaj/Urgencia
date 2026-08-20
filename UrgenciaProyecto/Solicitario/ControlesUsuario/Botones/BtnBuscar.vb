Public Class BtnBuscar
    Public Event controlClick As EventHandler

    Private Sub picBoxBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxBuscar.Click
        RaiseEvent controlClick(sender, e)
    End Sub

    Private Sub picBoxBuscar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picBoxBuscar.MouseLeave
        picBoxBuscar.Image = Imagenes.buscar2
    End Sub

    Private Sub picBoxBuscar_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picBoxBuscar.MouseMove
        picBoxBuscar.Image = Imagenes.buscar1
    End Sub
End Class
