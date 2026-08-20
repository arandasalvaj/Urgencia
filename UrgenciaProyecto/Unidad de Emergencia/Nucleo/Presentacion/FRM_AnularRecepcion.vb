Public Class FRM_AnularRecepcion
    Dim camilla As String
    Dim estadoFormulario As String
    Dim numForm As String
    Dim nombreCompleto As String
    Dim controlador As CLS_Controlador
    Dim tipoAtencion As String

    Sub New(_camilla As String, _estadoFormulario As String, _numForm As String, _nombreCompleto As String, _controlador As CLS_Controlador, _tipoAtencion As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        camilla = _camilla
        estadoFormulario = _estadoFormulario
        numForm = _numForm
        nombreCompleto = _nombreCompleto
        controlador = _controlador
        tipoAtencion = _tipoAtencion
    End Sub

    Private Sub FRM_AnularRecepcion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        If estadoFormulario = "02" Then
            Text = "Desanular DAU"
        End If
        Txt_Nombre.Text = nombreCompleto
        Txt_DAU.Text = numForm
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Txt_Fecha.Text = tiempo.getFecha
        Txt_Usuario.Text = controlador.get_Usuario.obtUsuario
        Dim param As List(Of String) = New List(Of String)
        param.Add(estadoFormulario)
        If tipoAtencion = "recepcion" Then
            controlador.LlenarCombo(CLS_Combo.tipoCombo.causaAnulacion, param, Cmb_CausaAnulacion)
            Btn_ImprimirDato100.Visible = False
        Else
            controlador.LlenarCombo(CLS_Combo.tipoCombo.causaAnulacionRegistro, param, Cmb_CausaAnulacion)
            Btn_ImprimirDato100.Visible = True
        End If

    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub


    Private Sub Cmd_Aceptar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Aceptar.Click
        If Cmb_CausaAnulacion.SelectedIndex = -1 Then
            MsgBox("Error: Debe seleccionar Causa...")
            Exit Sub
        End If
        If estadoFormulario = "01" Then
            Call controlador.SC_URG_URG_AnulaDAU_Exec(numForm)
        Else
            Call controlador.VBG_SC_URG_DesAnulaDAU_Exec(numForm)
        End If

        Dim grabo As String = controlador.GrabarEstadoFormulario(numForm, Txt_Fecha.Text, estadoFormulario, Cmb_CausaAnulacion.SelectedValue, Txt_Usuario.Text, _
                                                          Txt_Observacion.Text)
        If grabo = "si" Then
            MsgBox("Atención:Los Datos han sido ingresados...")
            '***************Grabar alta Camilla
            If camilla <> "" Then
                controlador.AltaCamillaXFormulario(numForm)
                Dim _evento As String
                _evento = "Se anuló  DAU " & numForm & " de camilla " & camilla 'Cmb_Camilla.SelectedValue
                controlador.SetLogCamilla(camilla, numForm, _evento, "E")
            End If
            '*******
        End If
    End Sub

    Private Sub Btn_ImprimirDato100_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ImprimirDato100.Click
        controlador.levantarReporteDauTotal("DauRegional.rpt", numForm, 1, " ")
    End Sub

End Class