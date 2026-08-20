Public Class FRM_IngresoTiempos
    Private numForm As String
    Private usuario As String
    Private controlador As CLS_Controlador
    Private tiempoObs As CLS_TiempoAtencionMedica
    Private tipoTiempoRegistro As String

    Public Property Tipo As tipoTiempo
    Public Enum tipoTiempo
        AtenMedico
        IndObservacion
        RegObservacion
        IndHospitalizacion
        RegHospitalizacion
        IndPabellon
        RegPabellon
        IndFallecimiento
    End Enum
    Sub New(_numForm As String, _controlador As CLS_Controlador, _usuario As String, _tipoTiempoRegistro As tipoTiempo)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        usuario = _usuario
        Tipo = _tipoTiempoRegistro

    End Sub


    Public Sub titulo()

        Select Case Tipo
            Case tipoTiempo.AtenMedico
                lbl_titulo.Text = "Atención Medico"
            Case tipoTiempo.IndObservacion
                lbl_titulo.Text = "Indicación de Observación"
            Case tipoTiempo.RegObservacion
                lbl_titulo.Text = "Ingreso a Observación"
            Case tipoTiempo.IndHospitalizacion
                lbl_titulo.Text = "Indicación de Hospitalización"
            Case tipoTiempo.RegHospitalizacion
                lbl_titulo.Text = "Ingreso a Hospitalización"
            Case tipoTiempo.IndPabellon
                lbl_titulo.Text = "Indicación de Pabellón"
            Case tipoTiempo.RegPabellon
                lbl_titulo.Text = "Ingreso a Pabellón"
            Case tipoTiempo.IndFallecimiento
                lbl_titulo.Text = "Ingreso Fecha / Hora Paciente Fallecido"

        End Select
    End Sub

    Public Shared Function obtProcedimiento(Tipo As tipoTiempo) As String

        Select Case Tipo
            Case tipoTiempo.AtenMedico
                Return "01"
            Case tipoTiempo.IndObservacion
                Return "02"
            Case tipoTiempo.RegObservacion
                Return "03"
            Case tipoTiempo.IndHospitalizacion
                Return "04"
            Case tipoTiempo.RegHospitalizacion
                Return "05"
            Case tipoTiempo.IndPabellon
                Return "06"
            Case tipoTiempo.RegPabellon
                Return "07"
            Case tipoTiempo.IndFallecimiento
                Return "IndFallecimiento"
            Case Else
                Return ""
        End Select
    End Function

    Private Sub bt_Aceptar_Click(sender As System.Object, e As System.EventArgs) Handles bt_Aceptar.Click
        Dim validar As String
        Dim grabo As String
        Dim fechaIngreso As String
        Dim tipoTiempo = obtProcedimiento(Tipo)
        fechaIngreso = dtpFecha.Text & " " & txtHora.Text

        validar = controlador.validarFechaT(numForm)

        If validar = "si" Then

            grabo = controlador.registroTiempo(numForm, fechaIngreso, usuario, tipoTiempo)

            If grabo = "Si" Then
                MsgBox("¡Se ha ingresado la información!", 64, "Ingreso Tiempos")
            Else
                MsgBox("¡Problemas al ingresar la fecha, si persiste el problema llamar a informática!", 16, "Ingreso Tiempos")
                Exit Sub
            End If
        Else
            MsgBox("¡La fecha es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Tiempos")
            Exit Sub
        End If
    End Sub

    Private Sub bt_cancelar_Click(sender As System.Object, e As System.EventArgs) Handles bt_cancelar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub FRM_IngresoTiempos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        lblNumDau.Text = numForm
        titulo()

        Dim tipoTiempo = obtProcedimiento(Tipo)

        If tipoTiempo = "IndFallecimiento" Then
            dtpFecha.Text = tiempo.getFecha
            txtHora.Text = tiempo.getHora
            lblMensaje.Visible = False
            lblMensaje.Text = ""
        Else
            Dim tieneT As String = controlador.existeIngresoTiempos(numForm, tipoTiempo)

            If Trim(tieneT) = "si" Then
                tiempoObs = controlador.obtenerTiempos(numForm, tipoTiempo)
                dtpFecha.Text = tiempoObs.obtFechaAtencion
                txtHora.Text = tiempoObs.obtHoraAtencion
                lblMensaje.Visible = True
                lblMensaje.Text = "Fecha ingresada por: " + tiempoObs.obtUsuarioDigit + "."
            Else
                dtpFecha.Text = tiempo.getFecha
                txtHora.Text = tiempo.getHora
                lblMensaje.Visible = False
                lblMensaje.Text = ""
            End If
        End If

    End Sub
End Class