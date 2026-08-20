Imports Unidad_de_Emergencia

Public Class FRM_Indicadores
    Private controlador As CLS_Controlador
    Private userAccount As String
    Private userType As String
    Private userMood As String
    Private userSaturacion As String
    Private timeintervalo As Integer
    Private FechaDigit As String
    Private idCalculoIntervalo As Int64
    Private intervaloGenerado As CLS_NedocsCedocs



    Sub New(_controlador As CLS_Controlador, _userAccount As String, _userType As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        userAccount = _userAccount
        userType = _userType

    End Sub

    Private Sub FRM_Indicadores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tiempoIndicador, Nothing, cbTiempo)
        If userType = "0001" Then
            rbTypeUserMed.Checked = True
            rbTypeUserEU.Checked = False
        ElseIf userType = "0010" Then
            rbTypeUserMed.Checked = False
            rbTypeUserEU.Checked = True
        Else
            rbTypeUserMed.Checked = False
            rbTypeUserEU.Checked = False
        End If
        iniciarGbMood(False)
    End Sub
    Private Sub iniciarGbMood(detalle As Boolean)
        cbAnnoyance.Checked = False
        cbHappy.Checked = False
        cbSad.Checked = False
        cbInsecurity.Checked = False
    End Sub
    Private Sub BtCerrar_Click(sender As Object, e As EventArgs) Handles BtCerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub OpS1_Click(sender As Object, e As EventArgs) Handles OpS1.Click
        userSaturacion = "1"
    End Sub

    Private Sub OpS2_Click(sender As Object, e As EventArgs) Handles OpS2.Click
        userSaturacion = "2"
    End Sub

    Private Sub OpS3_Click(sender As Object, e As EventArgs) Handles OpS3.Click
        userSaturacion = "3"
    End Sub

    Private Sub OpS4_Click(sender As Object, e As EventArgs) Handles OpS4.Click
        userSaturacion = "4"
    End Sub

    Private Sub OpS5_Click(sender As Object, e As EventArgs) Handles OpS5.Click
        userSaturacion = "5"
    End Sub

    Private Sub OpS6_Click(sender As Object, e As EventArgs) Handles OpS6.Click
        userSaturacion = "6"
    End Sub

    Private Sub BtGrabar_Click(sender As Object, e As EventArgs) Handles BtGrabar.Click
        If intervaloGenerado.obtID = 0 Then
            MessageBox.Show("Debe ingresar nivel saturacion de urgencia", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If userSaturacion = "" Then
            MessageBox.Show("Debe ingresar nivel saturacion de urgencia", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If userMood = "" Then
            MessageBox.Show("Debe indicar su estado de ánimo", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        grabarDatos()
    End Sub

    Private Sub grabarDatos()
        Dim grabo As String

        Dim indicadorUser As CLS_IndicadorStatistics = New CLS_IndicadorStatistics(timeintervalo, FechaDigit, userAccount, userType, userSaturacion, userMood, idCalculoIntervalo)

        grabo = controlador.grabarDatos(indicadorUser)

        If grabo = "S" Then
            MessageBox.Show("¡ Datos Grabados !", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf grabo = "N" Then
            MessageBox.Show("¡ Ya existe registro ingresado para este intervalo. !", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("¡ Problemas al Grabar Revise los Datos !", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


    End Sub

    Private Sub cbAnnoyance_Click(sender As Object, e As EventArgs) Handles cbAnnoyance.Click
        userMood = "1"
        cbHappy.Checked = False
        cbInsecurity.Checked = False
        cbSad.Checked = False
    End Sub

    Private Sub cbSad_Click(sender As Object, e As EventArgs) Handles cbSad.Click
        userMood = "2"
        cbAnnoyance.Checked = False
        cbHappy.Checked = False
        cbInsecurity.Checked = False
    End Sub

    Private Sub cbInsecurity_Click(sender As Object, e As EventArgs) Handles cbInsecurity.Click
        userMood = "3"
        cbSad.Checked = False
        cbAnnoyance.Checked = False
        cbHappy.Checked = False

    End Sub

    Private Sub cbHappy_Click(sender As Object, e As EventArgs) Handles cbHappy.Click
        userMood = "4"
        cbAnnoyance.Checked = False
        cbSad.Checked = False
        cbInsecurity.Checked = False
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        intervaloGenerado = controlador.generarIndicadorSaturacion(userType)

        If intervaloGenerado.obtID <> 0 Then
            desplegarDatosInt(intervaloGenerado)
        Else
            MessageBox.Show("¡ Ya existe registro ingresado para este intervalo. !", "Unidad de Emergencia", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub desplegarDatosInt(intervaloGenerado As CLS_NedocsCedocs)
        cbTiempo.SelectedValue = RTrim(intervaloGenerado.obtTimeInterval)
        txtPacSalaEspera.Text = CInt(intervaloGenerado.obtNPacSalaEspera)
        txtNPacURG.Text = CInt(intervaloGenerado.obtNPacURG)
        txtNPacPediatrico.Text = CInt(intervaloGenerado.obtNPacPediatrico)
        txtNPacObstetra.Text = intervaloGenerado.obtNPacObstetra
        txtNPacAdulto.Text = intervaloGenerado.obtNPacAdulto
        txtNCamasHo.Text = intervaloGenerado.obtNCamasHo
        txtTEPIL.Text = intervaloGenerado.obtTEPIL
        txtTEPSEL.Text = intervaloGenerado.obtTEPSEL
        txtNPacHoURG.Text = intervaloGenerado.obtNPacHoURG
        txtNPacObsURG.Text = intervaloGenerado.obtNPacObsURG
        txtNPacVM.Text = intervaloGenerado.obtNPacVM
        txtNPacESI2.Text = intervaloGenerado.obtNPacESI2
        txtNPacESI3.Text = intervaloGenerado.obtNPacESI3
        txtNPacRea.Text = intervaloGenerado.obtNPacRea
        txtNPacPendingTransfer.Text = intervaloGenerado.obtNPacPendingTransfer
        txtNCamDispURG.Text = intervaloGenerado.obtNCamDispURG
        txtNCamProcedimientos.Text = intervaloGenerado.obtNCamProcedimientos
        txtNCamBox.Text = intervaloGenerado.obtNCamBox
        txtNCamAltoRiesgo.Text = intervaloGenerado.obtNCamAltoRiesgo
        idCalculoIntervalo = intervaloGenerado.obtID
        timeintervalo = intervaloGenerado.obtTimeInterval
        FechaDigit = intervaloGenerado.obtFechaDigit


    End Sub
End Class