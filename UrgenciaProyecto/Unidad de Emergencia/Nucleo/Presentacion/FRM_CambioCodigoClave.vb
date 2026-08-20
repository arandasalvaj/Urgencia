Public Class FRM_CambioCodigoClave
    Private controlador As CLS_Controlador
    Private usuario As CLS_Usuario
    Public codCambio As String


    Sub New(_controlador As CLS_Controlador, _usuario As CLS_Usuario)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        usuario = _usuario
    End Sub

    Private Sub FRM_CambioCodigoClave_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim codigo As String = controlador.buscarCodigoActual(usuario.obtUsuario)

        lblCodigo.Text = codigo
        lblNomUsuario.Text = usuario.obtNombre

    End Sub


    Private Sub btnGenerar_Click(sender As System.Object, e As System.EventArgs) Handles btnGenerar.Click
        Dim codgen As String = controlador.generarCodigoUsuario(usuario.obtUsuario, lblCodigo.Text)
        codFuncionario.Text = codgen
        codCambio = codgen

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles btnCambiar.Click
        controlador.cambiarClaveSistemas(usuario.obtUsuario, txtClaveNew.Text)
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        codCambio = lblCodigo.Text
        controlador.Cerrar_Formulario(Me)
    End Sub
End Class