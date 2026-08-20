Public Class FRM_IngresoIndicacionPabellon
    Private numForm As String
    Private usuario As String
    Private controlador As CLS_Controlador
    Private tiempoObs As CLS_TiempoAtencionMedica

    Sub New(ByVal _numForm As String, ByVal _controlador As CLS_Controlador, ByVal _usuario As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        usuario = _usuario
    End Sub

    Private Sub FRM_IngresoIndicacionPabellon_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        lblNumDau.Text = numForm

        Dim tieneT As String = controlador.existeIngresoTiempos(numForm)

        If Trim(tieneT) = "si" Then
            tiempoObs = controlador.obtenerTiempos(numForm)
            If tiempoObs.obtFechaIndPabellon = "01/01/1900" Then
                dtpFecha.Text = tiempo.getFecha
                txtHora.Text = tiempo.getHora
                lblMensaje.Visible = False
                lblMensaje.Text = ""
            Else
                dtpFecha.Text = tiempoObs.obtFechaObs
                txtHora.Text = tiempoObs.obtHoraObs
                lblMensaje.Visible = True
                lblMensaje.Text = "Fecha ingresada por: " + tiempoObs.obtUsuarioIndAtencion + ""
            End If
        Else
            dtpFecha.Text = tiempo.getFecha
            txtHora.Text = tiempo.getHora
            lblMensaje.Visible = False
            lblMensaje.Text = ""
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

        validar = controlador.validarFechaT(numForm, fechaIngreso)

        If validar = "si" Then
            grabo = controlador.ingresarFechaObservacion(numForm, fechaIngreso, usuario)
            If grabo = "Si" Then
                MsgBox("¡Se ha ingresado la información!", 64, "Ingreso Observación")
            Else
                MsgBox("¡Problemas al ingresar la fecha, si persiste el problema llamar a informática!", 16, "Ingreso Observación")
                Exit Sub
            End If
        Else
            MsgBox("¡La fecha es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Observación")
            Exit Sub
        End If
    End Sub
End Class