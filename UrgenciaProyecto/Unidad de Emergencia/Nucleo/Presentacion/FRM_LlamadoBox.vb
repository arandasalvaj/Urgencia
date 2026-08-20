Public Class FRM_LlamadoBox
    Private PAC_PAC_Numero As Integer
    Private Ordenamiento As String
    Private controlador As CLS_Controlador
    Private codigoHospital As String
    Private edificio As String


    Sub New(_controlador As CLS_Controlador, _edificio As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio

    End Sub

    Private Sub FRM_LlamadoBox_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        BuscarHospital()
        Call InicializaParametros()
        Call InicializaTiempos()
        Call InicializaFecha()
        Call InicializaBotones()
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

    Private Sub InicializaTiempos()
        Timer1.Start()
    End Sub

    Private Sub InicializaFecha()
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Me.calendario_llamadobox.Text = tiempo.getFecha
    End Sub

    Private Sub InicializaBotones()
        BT_AnularDAU.Enabled = False
    End Sub

    Private Sub GR_Pacientes_Click(sender As Object, e As System.EventArgs) Handles GR_Pacientes.Click
        Select Case GR_Pacientes.CurrentCellAddress.X
            Case 0
                If GR_Pacientes.CurrentRow.Cells(0).Value = "X" Then
                    GR_Pacientes.CurrentRow.Cells(0).Value = ""
                Else
                    GR_Pacientes.CurrentRow.Cells(0).Value = "X"
                End If
            Case Else
                Try
                    If GR_Pacientes.CurrentRow.Cells(1).Value <> "" Then
                        'contRecepcion.obtDAU.obtNumForm = Convert.ToString(ObjLlamadoBox.GR_Pacientes.CurrentRow.Cells(1).Value)
                        BT_AnularDAU.Enabled = True
                        'Call Cambia_Color_Fila(ObjLlamadoBox.GR_Pacientes, 11, &HFFFF&)
                        'contRecepcion.obtDAU.obtTipoLlamada = "1"
                    Else
                        BT_AnularDAU.Enabled = False
                    End If
                Catch ex As Exception
                End Try
        End Select
    End Sub

    Private Sub RAU_GrillaPacientes_DoubleClick(sender As Object, e As System.EventArgs) Handles GR_Pacientes.DoubleClick
        If GR_Pacientes.CurrentCellAddress.X >= 1 Then
            Dim regAtencion = New FRM_RegistroAtencion(Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value), controlador, edificio)
            CLS_Controlador.Abrir_Formulario(regAtencion, False)
        End If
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
        Dim listaProced As List(Of Hashtable)
        listaProced = controlador.listadoPacientesDemanda(calendario_llamadobox.Text, Ordenamiento, TAB_BoxText.SelectedValue, "E", codigoHospital, edificio)
        GR_Pacientes.DataSource = Nothing
        GR_Pacientes.Rows.Clear()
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
                GR_Pacientes.Item("gr_time_horas", i).Value = tupla.Item("hora_espera")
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

    Private Sub BT_SacarVentLlamado_Click(sender As System.Object, e As System.EventArgs) Handles BT_SacarVentLlamado.Click
       Call QuitarPacienteLlamado
    End Sub

    Private Sub QuitarPacienteLlamado()
        Call EliminarLlamados()
        Call BuscarPacientes()
        Call InicializaParametros()
        Call InicializaBotones()
    End Sub

    Private Sub EliminarLlamados()
        Dim i As Integer
        If (GR_Pacientes.RowCount > 1) Then
            For i = 0 To GR_Pacientes.RowCount - 1
                If GR_Pacientes.Rows(i).Cells(0).Value = "X" Then
                    controlador.VBG_SC_SacaPaciList_Exec(GR_Pacientes.Rows(i).Cells(1).Value)
                    ' Saca a los pacientes selecionados del llamado
                End If
            Next i
        Else
            MsgBox("El Listado está Vacio", vbCritical)
        End If
    End Sub

    Private Sub BT_Salir_Click(sender As System.Object, e As System.EventArgs) Handles BT_Salir.Click
        Me.Dispose()
    End Sub

    'Private Sub BT_AnularDAU_Click(sender As System.Object, e As System.EventArgs) Handles BT_AnularDAU.Click
    '    If GR_Pacientes.CurrentRow.Cells(1).Value <> "" Then
    '        Dim camilla As String = ""
    '        Dim numForm As String = Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value)
    '        Dim nombreCompleto As String = Convert.ToString(GR_Pacientes.CurrentRow.Cells(2).Value)
    '        Dim estadoFormulario As String = "01"

    '        'FRM_AnularRecepcion.Txt_DAU.Text = Mi_Dau
    '        Dim anularRecepcion As FRM_AnularRecepcion = New FRM_AnularRecepcion(camilla, estadoFormulario, numForm, nombreCompleto, controlador, "recepcion")
    '        CLS_Controlador.Abrir_Formulario(anularRecepcion, True)
    '        '  Call BT_OrdenarDiag_Click(e, e)
    '    Else
    '        MsgBox("Debe seleccionar un Paciente del Listado", vbCritical)
    '    End If
    'End Sub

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

    Private Sub rbtEsperando_Click(sender As Object, e As EventArgs) Handles rbtEsperando.Click
        Call BuscarPacientes()
    End Sub



    'Private Sub Timer1_Tick(sender As Object, e As System.EventArgs) Handles Timer1.Tick
    '    If Me.calendario_llamadobox.Text <> "" And TAB_BoxText.Text <> "" Then
    '        Call BT_Buscar_Click(e, e)  ' refresca la informacion de la pantalla
    '    End If
    'End Sub


End Class