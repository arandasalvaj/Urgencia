Public Class FRM_LlamadoDemanda
    Private PAC_PAC_Numero As Integer
    Private Ordenamiento As String
    Private Llamado As String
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

    Private Sub FRM_LlamadoDemanda_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Call InicializaParametros()
        BT_SacarVentLlamado.Visible = False
        BuscarHospital()
        'Call InicializaGrilla()
        Call InicializaFecha()
    End Sub
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub
    Private Sub InicializaParametros()
        PAC_PAC_Numero = 0
        Ordenamiento = "F"
    End Sub

    Private Sub InicializaFecha()
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Me.TXT_FechaBusqueda.Text = tiempo.getFecha
    End Sub

    Private Sub BT_Buscar_Click(sender As System.Object, e As System.EventArgs) Handles BT_Buscar.Click
        Ordenamiento = "F"
        Call BuscarPacientes()
        Llamado = "0"
    End Sub

    Private Sub BuscarPacientes()
        If Me.TXT_FechaBusqueda.Text = "" Then
            MsgBox("Debe Ingresar una Fecha para la Busqueda", vbCritical)
            Exit Sub
        End If

        cargaGrillaLlamadoDemanda()
        If GR_Pacientes.Rows.Count = 0 Then
            MessageBox.Show("No hay pacientes en los criterios de búsqueda seleccionados.")
        Else
            coloresGrillaPorCategorizacion()
            MarcarPacientesMotCardiovascular()
        End If
    End Sub

    Private Sub cargaGrillaLlamadoDemanda()
        Dim listaProced As List(Of Hashtable)
        listaProced = controlador.listadoPacientesDemanda(TXT_FechaBusqueda.Text, Ordenamiento, "", "E", codigoHospital, edificio)
        GR_Pacientes.DataSource = Nothing
        GR_Pacientes.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                GR_Pacientes.Rows.Add()
                GR_Pacientes.Item("gr_llambox_sel", i).Value = ""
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
                GR_Pacientes.Item("gr_llambox_espera", i).Value = tupla.Item("espera")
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

    Private Sub GR_Pacientes_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GR_Pacientes.CellContentClick
        Select Case GR_Pacientes.CurrentCellAddress.X
            Case 0
                If GR_Pacientes.CurrentRow.Cells(0).Value = "X" Then
                    GR_Pacientes.CurrentRow.Cells(0).Value = ""
                Else
                    GR_Pacientes.CurrentRow.Cells(0).Value = "X"
                End If
        End Select
    End Sub


    Private Sub GR_Pacientes_CellContentDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GR_Pacientes.CellContentDoubleClick
        If GR_Pacientes.CurrentCellAddress.X >= 1 Then
            Dim regAtencion = New FRM_RegistroAtencion(Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value), controlador, edificio)
            CLS_Controlador.Abrir_Formulario(regAtencion, False)
        End If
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

    Private Sub BT_SacarVentLlamado_Click(sender As System.Object, e As System.EventArgs) Handles BT_SacarVentLlamado.Click
        Call QuitarPacienteLlamado()
    End Sub

    Private Sub QuitarPacienteLlamado()
        Call EliminarLlamados()
        Call BuscarPacientes()
        Call InicializaParametros()
    End Sub

    Private Sub EliminarLlamados()
        Dim Mi_Dau As String
        If (GR_Pacientes.Rows.Count > 1) Then
            For i = 0 To GR_Pacientes.Rows.Count - 1
                If GR_Pacientes.CurrentRow.Cells(0).Value = "X" Then
                    Mi_Dau = GR_Pacientes.CurrentRow.Cells(1).Value
                    Call controlador.VBG_SC_SacaPaciList_Exec(Mi_Dau)
                    ' Saca a los pacientes selecionados del llamado
                End If
            Next i
        Else
            MsgBox("El Listado está Vacio", vbCritical)
        End If
    End Sub

    Private Sub BT_Salir_Click(sender As System.Object, e As System.EventArgs) Handles BT_Salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub


    Private Sub BT_OrdenarDiag_Click(sender As System.Object, e As System.EventArgs) Handles BT_OrdenarDiag.Click
        Ordenamiento = "D"
        Call BuscarPacientes()
    End Sub

    Private Sub BT_ImprimirDau_Click(sender As Object, e As EventArgs) Handles BT_ImprimirDau.Click
        controlador.levantarReporteDauTotal("DauRegional.rpt", Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value), 1, " ")
    End Sub
End Class