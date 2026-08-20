Public Class FRM_IngresoTiemposMedicos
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

    Private Sub FRM_IngresoTiemposMedicos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        lblDau.Text = numForm

        Dim tieneT As String = controlador.existeIngresoTiempos(numForm)

        If Trim(tieneT) = "si" Then
            tiempoObs = controlador.obtenerTiempos(numForm)
            If tiempoObs.obtFechaAtenMed = "01/01/1900" And tiempoObs.obtHoraAtenMed = "00:00:00" Then
                dtpFecAtenMed.Text = tiempo.getFecha
                txtAtenMed.Text = tiempo.getHora
            Else
                dtpFecAtenMed.Text = tiempoObs.obtFechaAtenMed
                txtAtenMed.Text = tiempoObs.obtHoraAtenMed
            End If
            If tiempoObs.obtFechaIndHosp = "01/01/1900" And tiempoObs.obtHoraIndHosp = "00:00:00" Then
                dtpIndHo.Text = tiempo.getFecha
                IndHo.Text = tiempo.getHora
            Else
                dtpIndHo.Text = tiempoObs.obtFechaIndHosp
                IndHo.Text = tiempoObs.obtHoraIndHosp
            End If
            If tiempoObs.obtUsuarioAtencion = "" Then
                lblMensaje.Text = ""
                lblMensaje.Visible = False
            Else
                lblMensaje.Text = "Fecha ingresada por: " + tiempoObs.obtUsuarioAtencion + ", con fecha: " + tiempoObs.obtFechaDigitAtencion
                lblMensaje.Visible = True
            End If
            
        Else
            dtpFecAtenMed.Text = tiempo.getFecha
            txtAtenMed.Text = tiempo.getHora
            dtpIndHo.Text = tiempo.getFecha
            IndHo.Text = tiempo.getHora
            lblMensaje.Text = ""
            lblMensaje.Visible = False
        End If

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim validarInd As String
        Dim validarAten As String
        Dim grabo As String
        Dim fechaIndMed As String
        Dim fechaAtenMed As String

        fechaAtenMed = dtpFecAtenMed.Text & " " & txtAtenMed.Text
        fechaIndMed = dtpIndHo.Text & " " & IndHo.Text


        validarInd = controlador.validarFechaT(numForm, fechaIndMed)
        validarAten = controlador.validarFechaT(numForm, fechaAtenMed)

        If validarAten = "si" Then
            If validarInd = "si" Then
                grabo = controlador.ingresarFechasIndAtenMed(numForm, fechaAtenMed, fechaIndMed, usuario)
                If grabo = "Si" Then
                    MsgBox("¡Se ha ingresado la información!", 64, "Ingreso Observación")
                Else
                    MsgBox("¡Problemas al ingresar la fecha, si persiste el problema llamar a informática!", 16, "Ingreso Observación")
                    Exit Sub
                End If
            Else
                MsgBox("¡La fecha de indicación de hospitalización es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Observación")
                Exit Sub
            End If
        Else
            MsgBox("¡La fecha de atención del médico es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Observación")
            Exit Sub
        End If
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        controlador.Cerrar_Formulario(Me)
    End Sub
End Class