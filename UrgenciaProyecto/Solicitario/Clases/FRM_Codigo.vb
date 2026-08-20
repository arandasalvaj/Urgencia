Imports Solicitario.clases_generales
Imports Solicitario.Clases.Compartido

Public Class FRM_Codigo
    Private numPaciente As Integer
    Public numCodigo As String
    Public tipoUser As String
    Public rutUser As String
    Private controlador As ClsControlador
    Private codigoUsuario As ClsCombo

    Sub New(ByVal _controlador As ClsControlador)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub
    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        numCodigo = ""
        Me.Dispose()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        codigoUsuario = controlador.buscarCodigoUsuario(txtCodigo.Text)
        If codigoUsuario Is Nothing Then
            numCodigo = ""
            tipoUser = ""
            rutUser = ""
        Else
            numCodigo = codigoUsuario.ObtId
            tipoUser = codigoUsuario.ObtDescripcion
            rutUser = codigoUsuario.ObtUsuarioRut
        End If

        Me.Dispose()
    End Sub

End Class