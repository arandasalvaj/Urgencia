Public Class ModalTipoDiagnostico

    Public [retorno] As String
    Private Sub ModalTipoDiagnostico_Click(sender As Control, e As EventArgs) Handles MyBase.Click, btnSecundario.Click, btnPrincipal.Click
        [retorno] = sender.Tag
        Close()
    End Sub
End Class