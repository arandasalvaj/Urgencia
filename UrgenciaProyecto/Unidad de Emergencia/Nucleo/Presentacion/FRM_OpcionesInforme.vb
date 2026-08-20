Public Class FRM_OpcionesInforme
    Private rpt As String
    Private mes As Integer
    Private ano As String
    Private tipo As String
    Private titulo As String

    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub

    Private Sub FRM_OpcionesInforme_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        DTPicker1.Value = tiempo.getFecha
        DTPicker2.Value = tiempo.getFecha
        Call cargarComboMes()
        Call Inicializar()
        Dim opciones As List(Of cmbBoxItem) = New List(Of cmbBoxItem)
        opciones.Add(New cmbBoxItem(-1, "SECCION: INFORME"))
        'opciones.Add(New cmbBoxItem(1, "Tránsito"))
        opciones.Add(New cmbBoxItem(2, "Escolar"))
        opciones.Add(New cmbBoxItem(3, "Trabajo"))
        opciones.Add(New cmbBoxItem(4, "Hogar"))
        opciones.Add(New cmbBoxItem(5, "Intrafamiliar"))
        opciones.Add(New cmbBoxItem(6, "Geca"))
        opciones.Add(New cmbBoxItem(7, "Historico C1 a C5 Global"))
        opciones.Add(New cmbBoxItem(32, "DAU Emitidos"))
        opciones.Add(New cmbBoxItem(33, "Fallecidos UE"))
        opciones.Add(New cmbBoxItem(1, "Nómina Remisión Alcoholemia"))
        opciones.Add(New cmbBoxItem(24, "Compromiso Gestión"))
        opciones.Add(New cmbBoxItem(-1, "SECCION: Resumen"))
        opciones.Add(New cmbBoxItem(8, "Resumen"))
        opciones.Add(New cmbBoxItem(9, "Resumen de Insumos Registrados Urgencia"))
        opciones.Add(New cmbBoxItem(10, "Categorización"))
        opciones.Add(New cmbBoxItem(21, "Categorización Pediatrica"))
        opciones.Add(New cmbBoxItem(31, "Estadística Diaria"))
        opciones.Add(New cmbBoxItem(11, "Tiempos Categ"))
        opciones.Add(New cmbBoxItem(22, "Tiempos Categ Pediatrica"))
        opciones.Add(New cmbBoxItem(34, "Atenciones REM08A"))
        opciones.Add(New cmbBoxItem(12, "Atenciones REM08B"))
        opciones.Add(New cmbBoxItem(13, "Atenciones REM08B Hospitalizados"))
        opciones.Add(New cmbBoxItem(20, "Resumen Prestaciones Realizadas Urgencia"))
        opciones.Add(New cmbBoxItem(25, "Categorizacion por Rango Etareo"))
        opciones.Add(New cmbBoxItem(27, "Cat./Hospitalizados por Rango Etareo"))
        opciones.Add(New cmbBoxItem(26, "Prestaciones Realizadas DAU"))
        opciones_informe.DataSource = opciones
    End Sub

    Private Sub cargarComboMes()
        Dim j As Integer, month As String, listaCombo As List(Of CLS_Combo)
        j = 1
        month = ""
        listaCombo = New List(Of CLS_Combo)
        Do While j <= 12
            If j = 1 Then month = "Enero"
            If j = 2 Then month = "Febrero"
            If j = 3 Then month = "Marzo"
            If j = 4 Then month = "Abril"
            If j = 5 Then month = "Mayo"
            If j = 6 Then month = "Junio"
            If j = 7 Then month = "Julio"
            If j = 8 Then month = "Agosto"
            If j = 9 Then month = "Septiembre"
            If j = 10 Then month = "Octubre"
            If j = 11 Then month = "Noviembre"
            If j = 12 Then month = "Diciembre"
            Dim combo As CLS_Combo = New CLS_Combo(j, month)
            listaCombo.Add(combo)
            j = j + 1
        Loop
        Cmb_Mes.DataSource = listaCombo
        Cmb_Mes.DisplayMember = "display"
        Cmb_Mes.ValueMember = "value"
        Cmb_Mes.SelectedIndex = -1
    End Sub

    Private Sub Inicializar()
        Lbl_Titulo.Text = "Período"
        Cmb_Mes.Visible = False
        DTPicker1.Visible = True
        DTPicker2.Visible = True
        Txt_Ano.Visible = False
        gbxTipos.Visible = False
        titulo = ""
        tipo = ""
        rb1.Checked = False
        rb2.Checked = False
        rb3.Checked = False
    End Sub
    Private Sub InicializarDos()
        Lbl_Titulo.Text = "Seleccione día"
        Cmb_Mes.Visible = False
        DTPicker1.Visible = True
        DTPicker2.Visible = False
        Txt_Ano.Visible = False
        gbxTipos.Visible = False
    End Sub
    
    Private Sub MesyAnio()
        Lbl_Titulo.Text = "Mes y Año"
        Cmb_Mes.Visible = True
        DTPicker1.Visible = False
        DTPicker2.Visible = False
        Txt_Ano.Visible = True
        ano = DatePart("yyyy", Date.Now.ToString)
        Dim month As String = DatePart("m", Date.Now.ToString)
        Txt_Ano.Text = ano
        Cmb_Mes.SelectedValue = month
        gbxTipos.Visible = False
    End Sub
    Private Sub MesAnioTipo()
        Lbl_Titulo.Text = "Mes,Año y Tipo"
        Cmb_Mes.Visible = True
        DTPicker1.Visible = False
        DTPicker2.Visible = False
        Txt_Ano.Visible = True
        ano = DatePart("yyyy", Date.Now.ToString)
        Dim month As String = DatePart("m", Date.Now.ToString)
        Txt_Ano.Text = ano
        Cmb_Mes.SelectedValue = month
        gbxTipos.Visible = True
        rb1.Checked = False
        rb2.Checked = False
        rb3.Checked = False
    End Sub

    Private Sub Option1_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option1.CheckedChanged
        Call Inicializar()
    End Sub


    Private Sub Option2_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option2.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Option3_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option3.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Option4_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option4.CheckedChanged
        Call Inicializar()
    End Sub

    Private Sub Option5_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option5.CheckedChanged
        Call Inicializar()
    End Sub

    Private Sub Option7_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option7.CheckedChanged
        Call Inicializar()
        rpt = "geca"
    End Sub

    Private Sub Option6_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option6.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Option8_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Option8.CheckedChanged
        Call Inicializar()
        rpt = "insumos"
    End Sub

    Private Sub Option9_CheckedChanged(sender As Object, e As System.EventArgs) Handles Option9.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Option10_CheckedChanged(sender As Object, e As System.EventArgs) Handles Option10.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Option11_CheckedChanged(sender As Object, e As System.EventArgs) Handles Option11.CheckedChanged
        Call MesyAnio()
    End Sub

    Private Sub Txt_Ano_LostFocus(sender As Object, e As System.EventArgs) Handles Txt_Ano.LostFocus
        ano = Txt_Ano.Text
        If Val(ano) > 1990 And Val(ano) < 2090 Then
            Cmd_Imprimir.Select()
        Else
            MsgBox("Año Incorrecto")
            Txt_Ano.Select()
        End If
    End Sub

    Private Sub BT_Excel_Click(sender As System.Object, e As System.EventArgs) Handles BT_Excel.Click
        If rpt = "geca" Then
            Call controlador.ReporteGecaExcel(Me.DTPicker1.Text, Me.DTPicker2.Text)
        Else
            If rpt = "insumos" Then
                Call controlador.ReporteInsumosDauExcel(Me.DTPicker1.Text, Me.DTPicker2.Text)
            End If
        End If
    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Imprimir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Imprimir.Click
        

        Dim periodo As String = "Periodo: " + Cmb_Mes.Text + " de " & ano

        Dim _seleccionado As cmbBoxItem = opciones_informe.SelectedValue
        Dim seleccionado As Integer = _seleccionado.codigo

        Select Case seleccionado
            Case -1
                MsgBox("El informe seleccionado corresponde a un Titulo, por favor seleccione un informe o un resumen")
            Case 1
                controlador.levantarReporteAccidentePeriodo("Rpt_nomina_alcoholemia.rpt", DTPicker1.Text, DTPicker2.Text)
            Case 2
                If Trim(mes <> "00") Then
                    If tipo = "" And titulo = "" Then
                        MsgBox("Seleccione tipo de informe")
                        Cmb_Mes.Select()
                    Else
                        Call controlador.ReporteAccEscolarExcel(Trim(mes), Txt_Ano.Text, periodo, tipo, titulo)
                    End If
                    '-- Esto era para el rpt de crystal-------
                    'Report1.ReportFileName = Ruta + "accescol.rpt"
                    'Report1.StoredProcParam(0) = Trim(mes)
                    'Report1.StoredProcParam(1) = ano
                    'Report1.Action = 1
                    '---Esto es para excell---------
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 3
                If Trim(mes <> "00") Then
                    If tipo = "" And titulo = "" Then
                        MsgBox("Seleccione tipo de informe")
                        Cmb_Mes.Select()
                    Else
                        Call controlador.ReporteAccTrabajoExcel(Trim(mes), Txt_Ano.Text, periodo, tipo, titulo)
                    End If
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 4
                controlador.levantarReporteAccidentePeriodo("acchogar.rpt", DTPicker1.Text, DTPicker2.Text)
            Case 5
                controlador.levantarReporteAccidentePeriodo("accintra.rpt", DTPicker1.Text, DTPicker2.Text)
            Case 6
                controlador.levantarReporteAccidentePeriodo("RPT_ATENCIONGECA.rpt", DTPicker1.Text, DTPicker2.Text)
            Case 7
                controlador.reporteC1C2(DTPicker1.Value, DTPicker2.Value, "URG_GetC1C2ForDateGlobal")
                'controlador.reporteC1C2(DTPicker1.Value, DTPicker2.Value, "URG_GetC1C2ForDateGlobal3")
            Case 8
                If Trim(mes <> "00") Then
                    controlador.levantarReporteMesyAnio("resurg.rpt", Trim(mes), Txt_Ano.Text)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 9 'Insumos DAU
                periodo = "Dia " & DTPicker1.Value
                controlador.ReporteInsumosDau(periodo, DTPicker1.Value)


            Case 10
                If Trim(mes <> "00") Then
                    Call controlador.ReporteCategorizacionExcel(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 11
                If Trim(mes <> "00") Then
                    Call controlador.ReporteTiemposCategExcel(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 12
                If Trim(mes <> "00") Then
                    Call controlador.ReporteREMExcel(Trim(mes), Txt_Ano.Text, periodo, "01")
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 13
                If Trim(mes <> "00") Then
                    Call controlador.ReporteREMExcel(Trim(mes), Txt_Ano.Text, periodo, "02")
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 14
                If Trim(mes <> "00") Then
                    Call controlador.ReporteDiu(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 15
                If Trim(mes <> "00") Then
                    Call controlador.ReporteInterconsultaMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 16
                If Trim(mes <> "00") Then
                    Call controlador.ReporteExamenesMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 17
                If Trim(mes <> "00") Then
                    Call controlador.ReporteMedLegalMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 18
                If Trim(mes <> "00") Then
                    Call controlador.ReportePostinorMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 19
                If Trim(mes <> "00") Then
                    Call controlador.ReporteMedicoEcoMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 20
                If Trim(mes <> "00") Then
                    Call controlador.ReporteResumenUrgencia(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 21
                If Trim(mes <> "00") Then
                    Call controlador.ReporteCategorizacionPediatricaExcel(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 22
                If Trim(mes <> "00") Then
                    Call controlador.ReporteTiemposCategPediatricaExcel(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 23
                controlador.reporteC1C2(DTPicker1.Value, DTPicker2.Value, "URG_GetC1C2ForDateMaternal")
            Case 24
                controlador.reporteGestion(DTPicker1.Value, DTPicker2.Value, "Rpt_CompromisoGestionUrgencia")
            Case 25
                controlador.levantarReporteCatUrgenciaEdad("rem_Cat_urgencia.rpt", Trim(mes), Txt_Ano.Text)
            Case 26
                periodo = "Dia" & Date.Today
                controlador.ReportePrestacionesRegDau(periodo)
            Case 27
                controlador.levantarReporteCatUrgenciaEdad("rem_Cat_hospitalizacion.rpt", Trim(mes), Txt_Ano.Text)
                'If Trim(mes <> "00") Then
                '    Call controlador.ReporteTratamientosMaternal(Trim(mes), Txt_Ano.Text, periodo)
                'Else
                '    MsgBox("Seleccione Mes")
                '    Cmb_Mes.Select()
                'End If
            Case 28
                If Trim(mes <> "00") Then
                    Call controlador.ReporteDiagnosticosMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 29
                If Trim(mes <> "00") Then
                    Call controlador.ReporteProcedimientoMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 30
                If Trim(mes <> "00") Then
                    Call controlador.ReporteDerivadorMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 31
                If Trim(mes <> "00") Then
                    Call controlador.ReporteEstadisticasDiarias(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
            Case 32
                controlador.reporteTotalDAU(DTPicker1.Value, DTPicker2.Value, "URG_GetEmisionDAU")
            Case 33
                controlador.reporteFallecidos(DTPicker1.Value, DTPicker2.Value, "URG_ObtenerFallecidos")
            Case 34
                If Trim(mes <> "00") Then
                    Call controlador.ReporteREMExcel(Trim(mes), Txt_Ano.Text, periodo, "03")
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
        End Select
    End Sub

    Private Sub Cmb_Mes_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles Cmb_Mes.SelectedIndexChanged
        Try
            mes = Cmb_Mes.SelectedValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub C1yC2_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles C1yC2.CheckedChanged
        Call Inicializar()
    End Sub

    Private Sub opciones_informe_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles opciones_informe.SelectedIndexChanged
        Dim _seleccionado As cmbBoxItem = opciones_informe.SelectedValue
        Dim seleccionado As Integer = _seleccionado.codigo
        Cmd_Imprimir.Enabled = True

        Select Case seleccionado
            Case -1
                Cmd_Imprimir.Enabled = False
                'Dim gatillador As ComboBox = sender
                'gatillador.SelectedIndex = gatillador.SelectedIndex + 1

                Cmb_Mes.Visible = False
                DTPicker1.Visible = False
                DTPicker2.Visible = False
                Txt_Ano.Visible = False
                Lbl_Titulo.Text = ""
            Case 1
                Call Inicializar()
            Case 2
                Call MesAnioTipo()
            Case 3
                Call MesAnioTipo()
            Case 4
                Call Inicializar()
            Case 5
                Call Inicializar()
            Case 6
                Call Inicializar()
                rpt = "geca"
            Case 7
                Call Inicializar()
            Case 8
                Call MesyAnio()
            Case 9
                InicializarDos()
                rpt = "insumos"
            Case 10
                Call MesyAnio()
            Case 11
                Call MesyAnio()
            Case 12
                Call MesyAnio()
            Case 13
                Call MesyAnio()
            Case 14
                Call MesyAnio()
            Case 15
                Call MesyAnio()
            Case 16
                Call MesyAnio()
            Case 17
                Call MesyAnio()
            Case 18
                Call MesyAnio()
            Case 19
                Call MesyAnio()
            Case 20
                Call MesyAnio()
            Case 21
                Call MesyAnio()
            Case 22
                Call MesyAnio()
            Case 23
                Call Inicializar()
            Case 24
                Call Inicializar()
            Case 25
                Call MesyAnio()
            Case 27
                Call MesyAnio()
            Case 28
                Call MesyAnio()
            Case 29
                Call MesyAnio()
            Case 30
                Call MesyAnio()
            Case 31
                Call MesyAnio()
            Case 32
                Call Inicializar()
            Case 33
                Call Inicializar()
            Case 34
                Call MesyAnio()

        End Select
    End Sub


    Private Sub rb1_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rb1.CheckedChanged
        tipo = "04"
        titulo = rb1.Text
    End Sub

    Private Sub rb2_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rb2.CheckedChanged
        tipo = "02"
        titulo = rb2.Text
    End Sub

    Private Sub rb3_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rb3.CheckedChanged
        tipo = "03"
        titulo = rb3.Text
    End Sub

    Private Sub rbtAll_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbtAll.CheckedChanged
        tipo = "05"
        titulo = rbtAll.Text
    End Sub
End Class