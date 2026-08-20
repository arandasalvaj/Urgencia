Public Class FRM_IngresoObservacion
    Private numForm As String
    Private usuario As String
    Private camilla As String
    Public marca As String
    Private controlador As CLS_Controlador
    Private tiempoObs As CLS_TiempoAtencionMedica

    Sub New(_numForm As String, _controlador As CLS_Controlador, _usuario As String, _camilla As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        usuario = _usuario
        camilla = _camilla
    End Sub

    Private Sub FRM_IngresoObservacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        lblNumDau.Text = numForm

        Dim tieneT As String = controlador.existeIngresoTiempos(numForm, "03")

        If Trim(tieneT) = "si" Then
            tiempoObs = controlador.obtenerTiempos(numForm, "03")
            dtpFecha.Text = tiempoObs.obtFechaAtencion
            txtHora.Text = tiempoObs.obtHoraAtencion
            lblMensaje.Visible = True
            lblMensaje.Text = "Fecha ingresada por: " + tiempoObs.obtUsuarioDigit + ", con fecha: " + tiempoObs.obtFechaDigit
            marca = "si"
        Else
            dtpFecha.Text = tiempo.getFecha
            txtHora.Text = tiempo.getHora
            lblMensaje.Visible = False
            lblMensaje.Text = ""
            marca = "no"
        End If
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim validar As String
        Dim grabo As String
        Dim fechaIngreso As String

        fechaIngreso = dtpFecha.Text & " " & txtHora.Text

        validar = controlador.validarFechaT(numForm)

        If validar = "si" Then
            grabo = controlador.registroTiempo(numForm, fechaIngreso, usuario, "03")
            If grabo = "Si" Then
                controlador.actualizarObservacion(numForm, "Sí")
                controlador.AsignarActualizarDauEnCamilla(numForm, camilla, "03")
                MsgBox("¡Se ha ingresado la información!", 64, "Ingreso Observación")
                marca = "si"
                Me.Dispose()
            Else
                marca = "no"
                MsgBox("¡Problemas al ingresar la fecha, si persiste el problema llamar a informática!", 16, "Ingreso Observación")
                Exit Sub
            End If
        Else
            marca = "no"
            MsgBox("¡La fecha es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Observación")
            Exit Sub
        End If
    End Sub
End Class