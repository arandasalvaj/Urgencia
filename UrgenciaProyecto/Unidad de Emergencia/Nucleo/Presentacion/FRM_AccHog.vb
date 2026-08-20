Public Class FRM_AccHog
    Private numPaciente As Integer
    Private numForm As String
    Private nroAccidente As Integer
    Private controlador As CLS_Controlador

    Sub New(_numPaciente As Integer, _numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        numForm = _numForm
        controlador = _controlador
    End Sub

    Private Sub FRM_AccHog_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        ACC_FechaAccidente.Text = tiempo.getFecha
        ACC_HoraAccidente.Text = "00:00"
        Dim accidente As CLS_AccidenteHogar = controlador.cargaDetalleAccidenteHogar(numPaciente, numForm)
        nroAccidente = accidente.obtNroAccidente
        If nroAccidente <> 0 Then
            ACC_FechaAccidente.Text = accidente.obtFechaAccidente
            ACC_HoraAccidente.Text = accidente.obtHoraAccidente
            ACC_DescripcionAcc.Text = accidente.obtDescripcionAcc
            ACC_LugarAcc.Text = accidente.obtLugarAcc
            ACC_TipoAgresionAcc.Text = accidente.obtTipoAgresionAcc
        End If
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        ACC_LugarAcc.Text = ""
        ACC_DescripcionAcc.Text = ""
        ACC_TipoAgresionAcc.Text = ""
    End Sub

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click
        If nroAccidente = 0 Then
            nroAccidente = controlador.generaNuevoNumeroAccidente()
        End If
        Dim ocasion As String = "1"  'Accidente del hogar
        Dim asociaAcc As Integer = 1 'Viene de Urgencia
        Dim claseAccidente As String = "08"

        Dim estado As String = controlador.grabaDetalleAccidenteHogar(numPaciente, numForm, asociaAcc, claseAccidente, nroAccidente, ACC_FechaAccidente.Text, _
                                                                                    ACC_HoraAccidente.Text, ACC_DescripcionAcc.Text, ACC_LugarAcc.Text, ACC_TipoAgresionAcc.Text)
        If Trim(estado) = "1" Then
            MsgBox("Los Datos Fueron Grabados", 48, "Grabacion")
            controlador.Cerrar_Formulario(Me)
            Exit Sub
        ElseIf Trim(estado) = "2" Then
            MsgBox("Los Datos Fueron Modificados", 48, "Grabacion")
            controlador.Cerrar_Formulario(Me)
            Exit Sub
        ElseIf Trim(estado) = "0" Then
            MsgBox("Problemas al Grabar Revise los Datos", 48, "Grabacion")
            Exit Sub
        End If
    End Sub
End Class