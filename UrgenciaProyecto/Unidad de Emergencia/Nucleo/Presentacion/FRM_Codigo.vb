Public Class FRM_Codigo
    Private numPaciente As Integer
    Public numCodigo As String
    Public tipoUser As String
    Public rutUser As String
    Private controlador As CLS_Controlador
    Private codigoUsuario As CLS_CodigoUser
    Private marcaSupervisor As Integer



    Sub New(_controlador As CLS_Controlador, _marca As Integer)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        marcaSupervisor = _marca

    End Sub
    Private Sub FRM_Codigo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = Button1 ' Asocia ENTER con el botón Aceptar
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click 'boton cerrar
        numCodigo = ""
        Me.Dispose()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click 'boton aceptar
        If RTrim(txtCodigo.Text) = "" Then
            MsgBox("Debe ingresar código válido", vbObjectError)
            Exit Sub
        Else
            codigoUsuario = controlador.buscarCodigoUsuario(txtCodigo.Text, marcaSupervisor)
            numCodigo = codigoUsuario.obtCodigo
            tipoUser = codigoUsuario.obtTipoProf
            rutUser = codigoUsuario.obtRutProf
            Me.Dispose()
        End If

    End Sub

End Class