Public Class FRM_PacientesEsperaAtencion
    Private controlador As CLS_Controlador
    Private Ordenamiento As String
    Private codBox As String
    Private codigoHospital As String
    Private edificio As Integer

    Sub New(_controlador As CLS_Controlador, _edificio As Integer)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio

    End Sub

    Private Sub FRM_PacientesEsperaAtencion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Ordenamiento = "B"
        codBox = "01"
        btn_boxAdulto.BackColor = Color.LightSteelBlue
        BuscarHospital()
        InicializaTiempos()
        BuscarPacientes()

    End Sub

    Private Sub InicializaTiempos()
        Timer1.Start()
    End Sub

    Private Sub BuscarPacientes()
        cargaGrillaLlamadoBox()
        coloresGrillaPorCategorizacion()
        MarcarPacientesMotCardiovascular()
    End Sub

    Private Sub cargaGrillaLlamadoBox()
        Dim listaProced As List(Of Hashtable)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, Ordenamiento, codBox, "E", codigoHospital, edificio)
        GR_PacientesEspera.DataSource = Nothing
        GR_PacientesEspera.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                GR_PacientesEspera.Rows.Add()
                GR_PacientesEspera.Item("esp_dau", i).Value = tupla.Item("numerFormu")
                GR_PacientesEspera.Item("esp_paciente", i).Value = tupla.Item("nombre")
                GR_PacientesEspera.Item("esp_edad", i).Value = tupla.Item("edad")
                If tupla.Item("tipoConsulta") = 1 Then
                    GR_PacientesEspera.Item("esp_motcons", i).Value = tupla.Item("motivoConsulta")
                    GR_PacientesEspera.Item("esp_detcons", i).Value = tupla.Item("detConsulta")
                Else
                    GR_PacientesEspera.Item("esp_motcons", i).Value = "Accidente"
                    GR_PacientesEspera.Item("esp_detcons", i).Value = tupla.Item("tipoAccidente")
                End If
                GR_PacientesEspera.Item("esp_motcod", i).Value = tupla.Item("motivoConsultaCod")
                GR_PacientesEspera.Item("esp_categ", i).Value = tupla.Item("categorizacion")
                GR_PacientesEspera.Item("esp_tiempo", i).Value = tupla.Item("espera")
            Next
            GR_PacientesEspera.ClearSelection()
        End If

        listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, Ordenamiento, codBox, "A", codigoHospital, edificio)
        GR_PacientesAtencion.DataSource = Nothing
        GR_PacientesAtencion.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                GR_PacientesAtencion.Rows.Add()
                GR_PacientesAtencion.Item("ate_dau", i).Value = tupla.Item("numerFormu")
                GR_PacientesAtencion.Item("ate_paciente", i).Value = tupla.Item("nombre")
                GR_PacientesAtencion.Item("ate_edad", i).Value = tupla.Item("edad")
                If tupla.Item("tipoConsulta") = 1 Then
                    GR_PacientesAtencion.Item("ate_motcons", i).Value = tupla.Item("motivoConsulta")
                    GR_PacientesAtencion.Item("ate_detcons", i).Value = tupla.Item("detConsulta")
                Else
                    GR_PacientesAtencion.Item("ate_motcons", i).Value = "Accidente"
                    GR_PacientesAtencion.Item("ate_detcons", i).Value = tupla.Item("tipoAccidente")
                End If
                GR_PacientesAtencion.Item("ate_motcod", i).Value = tupla.Item("motivoConsultaCod")
                GR_PacientesAtencion.Item("ate_categ", i).Value = tupla.Item("categorizacion")
                GR_PacientesAtencion.Item("ate_tiempo", i).Value = tupla.Item("espera")
            Next
            GR_PacientesAtencion.ClearSelection()
        End If
    End Sub

    Private Sub coloresGrillaPorCategorizacion()
        For i = 0 To GR_PacientesEspera.Rows.Count - 1
            Select Case GR_PacientesEspera.Rows(i).Cells("esp_categ").Value
                Case "C1"
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case "C2"
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.Orange
                Case "C3"
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                Case "C4"
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                Case "C5"
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.LightSteelBlue
                Case Else
                    GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.LightGray
            End Select
        Next

        For i = 0 To GR_PacientesAtencion.Rows.Count - 1
            Select Case GR_PacientesAtencion.Rows(i).Cells("ate_categ").Value
                Case "C1"
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case "C2"
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.Orange
                Case "C3"
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                Case "C4"
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                Case "C5"
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.LightSteelBlue
                Case Else
                    GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.LightGray
            End Select
        Next
    End Sub

    Private Sub MarcarPacientesMotCardiovascular()
        For i = 0 To GR_PacientesEspera.RowCount - 1
            If Trim(GR_PacientesEspera.Rows(i).Cells("esp_motcod").Value) = "3" Then
                GR_PacientesEspera.Rows(i).DefaultCellStyle.BackColor = Color.Red
            End If
        Next

        For i = 0 To GR_PacientesAtencion.RowCount - 1
            If Trim(GR_PacientesAtencion.Rows(i).Cells("ate_motcod").Value) = "3" Then
                GR_PacientesAtencion.Rows(i).DefaultCellStyle.BackColor = Color.Red
            End If
        Next
    End Sub

    Private Sub quitarColorBotones()
        btn_boxAdulto.BackColor = Color.LightYellow
        btn_boxPediatria.BackColor = Color.LightYellow
        btn_boxMaternal.BackColor = Color.LightYellow
        btn_boxEspecial.BackColor = Color.LightYellow
    End Sub

    Private Sub btn_boxAdulto_Click(sender As System.Object, e As System.EventArgs) Handles btn_boxAdulto.Click
        quitarColorBotones()
        btn_boxAdulto.BackColor = Color.LightSteelBlue
        codBox = "01"
        BuscarPacientes()
    End Sub

    Private Sub btn_boxPediatria_Click(sender As System.Object, e As System.EventArgs) Handles btn_boxPediatria.Click
        quitarColorBotones()
        btn_boxPediatria.BackColor = Color.LightSteelBlue
        codBox = "02"
        BuscarPacientes()
    End Sub

    Private Sub btn_boxMaternal_Click(sender As System.Object, e As System.EventArgs) Handles btn_boxMaternal.Click
        quitarColorBotones()
        btn_boxMaternal.BackColor = Color.LightSteelBlue
        codBox = "03"
        BuscarPacientes()
    End Sub

    Private Sub btn_boxEspecial_Click(sender As System.Object, e As System.EventArgs) Handles btn_boxEspecial.Click
        quitarColorBotones()
        btn_boxEspecial.BackColor = Color.LightSteelBlue
        codBox = "04"
        BuscarPacientes()
    End Sub

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        BuscarPacientes()
    End Sub

    Private Sub BuscarHospital()
        name_hospital.Text = controlador.obtNameHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub

End Class