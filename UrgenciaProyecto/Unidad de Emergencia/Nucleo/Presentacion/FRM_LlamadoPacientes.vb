Public Class FRM_LlamadoPacientes
    Private PAC_PAC_Numero As Integer
    Private Ordenamiento As String
    Private controlador As CLS_Controlador
    Private codigoHospital As String
    Private edificio As String
    Private criterio As String



    Sub New(_controlador As CLS_Controlador, _edificio As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio

    End Sub

    Private Sub FRM_LlamadoPacientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuscarHospital()
        Call InicializaParametros()
        Call InicializaFecha()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, TAB_BoxText)
        TAB_BoxText.SelectedValue = "01"
    End Sub
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub
    Private Sub InicializaParametros()
        PAC_PAC_Numero = 0
        Ordenamiento = "B"
    End Sub
    Private Sub InicializaFecha()
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Me.calendario_llamadobox.Text = tiempo.getFecha
    End Sub

    Private Sub rbtEsperando_Click(sender As Object, e As EventArgs) Handles rbtEsperando.Click
        criterio = "E"
        Call BuscarPacientes()
    End Sub
    Private Sub BuscarPacientes()
        If TAB_BoxText.SelectedValue = "" Then
            MsgBox("Debe Ingresar Box de Atención", vbCritical)
            Exit Sub
        End If

        cargaGrillaLlamadoBox()
        If GR_Pacientes.Rows.Count = 0 Then
            MessageBox.Show("No hay pacientes en los criterios de búsqueda seleccionados.")
        Else
            coloresGrillaPorCategorizacion()
            MarcarPacientesMotCardiovascular()
        End If
    End Sub

    Private Sub cargaGrillaLlamadoBox()
        GR_Pacientes.DataSource = Nothing
        GR_Pacientes.Rows.Clear()
        Dim listaProced As List(Of Hashtable)
        listaProced = controlador.listadoPacientesDemanda(calendario_llamadobox.Text, Ordenamiento, TAB_BoxText.SelectedValue, criterio, codigoHospital, edificio)
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                GR_Pacientes.Rows.Add()
                GR_Pacientes.Item("gr_llambox_dau", i).Value = tupla.Item("numerFormu")
                GR_Pacientes.Item("gr_llambox_pac", i).Value = tupla.Item("nombre")
                GR_Pacientes.Item("gr_llambox_edad", i).Value = tupla.Item("edad")
                GR_Pacientes.Item("gr_llambox_tipoaten", i).Value = tupla.Item("tipoAtencion")
                GR_Pacientes.Item("gr_llambox_motcon", i).Value = tupla.Item("motivoConsulta")
                GR_Pacientes.Item("gr_llambox_motcod", i).Value = tupla.Item("motivoConsultaCod")
                GR_Pacientes.Item("gr_llambox_detcon", i).Value = tupla.Item("detConsulta")
                GR_Pacientes.Item("gr_llambox_fecha", i).Value = tupla.Item("fecha")
                GR_Pacientes.Item("gr_llambox_hora", i).Value = tupla.Item("hora")
                GR_Pacientes.Item("gr_llambox_categ", i).Value = tupla.Item("categorizacion")
                GR_Pacientes.Item("gr_llambox_pacnum", i).Value = tupla.Item("numerPac")
                GR_Pacientes.Item("gr_llambox_box", i).Value = tupla.Item("box")
                GR_Pacientes.Item("gr_llambox_espera", i).Value = tupla.Item("espera")
                GR_Pacientes.Item("gr_time_horas", i).Value = tupla.Item("horas_espera")
            Next
            GR_Pacientes.ClearSelection()
        End If
    End Sub
    Private Sub MarcarPacientesMotCardiovascular()
        For i = 0 To GR_Pacientes.RowCount - 1
            If Trim(GR_Pacientes.Rows(i).Cells("gr_llambox_motcod").Value) = "3" Then
                GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Red
            End If
        Next
    End Sub
    Private Sub coloresGrillaPorCategorizacion()
        For i = 0 To GR_Pacientes.Rows.Count - 1
            Select Case GR_Pacientes.Rows(i).Cells("gr_llambox_categ").Value
                Case "C1"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case "C2"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Orange
                Case "C3"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                Case "C4"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                Case "C5"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightSteelBlue
                Case Else
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightGray
            End Select
        Next
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Dispose()
    End Sub

    Private Sub rbtAtendidos_Click(sender As Object, e As EventArgs) Handles rbtAtendidos.Click
        criterio = "A"
        Call BuscarPacientes()
    End Sub

    Private Sub rbtSinDefinicion_Click(sender As Object, e As EventArgs) Handles rbtSinDefinicion.Click
        criterio = "S"
        Call BuscarPacientes()
    End Sub

    Private Sub rbtHospitalizado_Click(sender As Object, e As EventArgs) Handles rbtHospitalizado.Click
        criterio = "I"
        Call BuscarPacientes()
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        GR_Pacientes.DataSource = Nothing
        GR_Pacientes.Rows.Clear()
        rbtAtendidos.Checked = False
        rbtEsperando.Checked = False
        rbtHospitalizado.Checked = False
        rbtSinDefinicion.Checked = False
    End Sub
    Private Sub GR_Pacientes_CellContentDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GR_Pacientes.CellContentDoubleClick
        If GR_Pacientes.CurrentCellAddress.X >= 1 Then
            Dim regAtencion = New FRM_RegistroAtencion(Convert.ToString(GR_Pacientes.CurrentRow.Cells(0).Value), controlador, edificio)
            CLS_Controlador.Abrir_Formulario(regAtencion, False)
        End If
    End Sub

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        If criterio = "A" Then
            controlador.levantarExcellPacientesAtendidos(calendario_llamadobox.Text, TAB_BoxText.SelectedValue)
        ElseIf criterio = "E" Then
            controlador.levantarExcellPacientesEspera(calendario_llamadobox.Text, TAB_BoxText.SelectedValue)
        Else
            controlador.levantarDetallePacientes(TAB_BoxText.SelectedValue, criterio)
        End If
    End Sub
End Class