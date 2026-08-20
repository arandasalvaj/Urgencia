Public Class FRM_DetalleFormulario
    Private numForm As String
    Private controlador As CLS_Controlador
    Sub New(_numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
    End Sub

    Private Sub FRM_DetalleFormulario_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        RPA_FOR_FechaDigit.Text = controlador.getDau.obtFechaDigit 'detalle.Item("fechaDigit")
        Txt_HoraDigit.Text = controlador.getDau.obtHoraDigit 'detalle.Item("horaDigit")
        RPA_FOR_FechaForm.Text = controlador.getDau.obtFechaSolic 'detalle.Item("fechaForm")
        Txt_HoraForm.Text = controlador.getDau.obtHoraDigit 'detalle.Item("horaForm")
        Txt_Usuario.Text = controlador.getDau.obtCodigRecep 'detalle.Item("usuario")
        Dim vigencia As String = ""
        If controlador.getDau.obtVigencia = "V" Then
            vigencia = "Vigente"
        End If
        If controlador.getDau.obtVigencia = "N" Then
            vigencia = "Nulo"
        End If
        Txt_EstadoDAU.Text = vigencia 'detalle.Item("vigencia")
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

End Class