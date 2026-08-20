Public Class FRM_AccesoListaFavorito
    Private numPaciente As Integer
    Public numCodigo As String
    Public tipoUser As String
    Public rutUser As String
    Private controlador As CLS_Controlador
    Private codigoUsuario As CLS_CodigoUser
    Private llamadoUser As String
    Sub New(_controlador As CLS_Controlador, varllamado As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().     
        controlador = _controlador
        'abrir solamente una ventana..
        llamadoUser = varllamado
    End Sub
    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tbPass.KeyPress
        'validar la key para guardar.
        If e.KeyChar = ChrW(Keys.Enter) Then
            If RTrim(tbPass.Text) = "" Then
                MsgBox("Debe ingresar código válido", MsgBoxStyle.Exclamation)
                Exit Sub
            Else
                codigoUsuario = controlador.buscarCodigoUsuario(tbPass.Text, 0)
                numCodigo = codigoUsuario.obtCodigo
                If numCodigo = Nothing Then
                    MsgBox("ERROR: USUARIO NO ENCONTRADO", MsgBoxStyle.Critical)
                Else
                    DesplegarFavoritos(codigoUsuario)
                End If
            End If
        End If
    End Sub

    'METODO A REVISAR
    'Private Sub CargarDataGridview(usuario As CLS_CodigoUser)
    '    'Dim objList As New List(Of Favorito)
    '    'objList = controlador.GetListaFavorito(usuario.obtCodigo)
    '    'Mostrar el form del listado de favorio en la datagriev del la lista de formulario
    '    'Dim formLista = New FRM_ListaFavorito(objList, usuario, controlador)

    'End Sub
    Private Sub DesplegarFavoritos(usuario As CLS_CodigoUser)

        If llamadoUser = "varfavoritos" Then
            'Dim formLista = New FRM_FavoritosMedicos(usuario, controlador)
            'Me.Close()
            'formLista.Show()
        ElseIf llamadoUser = "vartrat" Then
            'Dim formLista = New FRM_FavoritosMedicos(usuario, controlador)
            'Me.Close()
            'formLista.Show()
        Else
            Dim formDiagnostico = New FRM_FavDiagnosticosCie10(usuario, controlador)
            Me.Close()
            formDiagnostico.Show()

        End If
    End Sub



End Class