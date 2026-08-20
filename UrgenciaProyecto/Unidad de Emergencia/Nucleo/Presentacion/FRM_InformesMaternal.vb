Public Class FRM_InformesMaternal
    Private rpt As String
    Private mes As Integer
    Private ano As String
    Private periodo As String
    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub


    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub FRM_InformesMaternal_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        DTPicker1.Value = tiempo.getFecha
        DTPicker2.Value = tiempo.getFecha
        Call cargarComboMes()
        Call Inicializar()
        Dim opciones As List(Of cmbBoxItem) = New List(Of cmbBoxItem)
        opciones.Add(New cmbBoxItem(-1, "Seleccione aquí..."))
        opciones.Add(New cmbBoxItem(23, "Historico C1 y C2 Maternal"))
        opciones.Add(New cmbBoxItem(13, "Recepción Maternal"))
        opciones.Add(New cmbBoxItem(14, "Extracción de DIU"))
        opciones.Add(New cmbBoxItem(15, "Interconsultas Maternal"))
        opciones.Add(New cmbBoxItem(27, "Tratamientos Maternal"))
        opciones.Add(New cmbBoxItem(28, "Diagnosticos Maternal"))
        opciones.Add(New cmbBoxItem(29, "Procedimientos Maternal"))
        opciones.Add(New cmbBoxItem(30, "Derivación Hospital tipo IV Maternal"))
        opciones.Add(New cmbBoxItem(16, "Exámenes Maternal"))
        opciones.Add(New cmbBoxItem(17, "Medico-Legal Maternal"))
        opciones.Add(New cmbBoxItem(18, "Postinor Maternal"))
        opciones.Add(New cmbBoxItem(19, "Medicos Ecografía"))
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
    End Sub
    Private Sub InicializarDos()
        Lbl_Titulo.Text = "Seleccione día"
        Cmb_Mes.Visible = False
        DTPicker1.Visible = True
        DTPicker2.Visible = False
        Txt_Ano.Visible = False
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
    End Sub
    Private Sub Cmb_Mes_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles Cmb_Mes.SelectedIndexChanged
        Try
            mes = Cmb_Mes.SelectedValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub opciones_informe_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles opciones_informe.SelectedIndexChanged
        Dim _seleccionado As cmbBoxItem = opciones_informe.SelectedValue
        Dim seleccionado As Integer = _seleccionado.codigo
        Cmd_Imprimir.Enabled = True

        Select Case seleccionado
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
            Case 23
                Call Inicializar()
            Case 27
                Call MesyAnio()
            Case 28
                Call MesyAnio()
            Case 29
                Call MesyAnio()
            Case 30
                Call MesyAnio()
        End Select
    End Sub

    Private Sub Cmd_Imprimir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Imprimir.Click
        ' Dim periodo As String = "Periodo: " + Cmb_Mes.Text + " de " & ano
        periodo = "Periodo: " + Cmb_Mes.Text + " de " & ano
        Dim _seleccionado As cmbBoxItem = opciones_informe.SelectedValue
        Dim seleccionado As Integer = _seleccionado.codigo

        Select Case seleccionado
            Case -1
                MsgBox("Por favor seleccione un informe o un resumen")
            Case 13
                If Trim(mes <> "00") Then
                    Call controlador.ReporteIngresoMaternal(Trim(mes), Txt_Ano.Text, periodo)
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
            Case 23
                controlador.reporteC1C2(DTPicker1.Value, DTPicker2.Value, "URG_GetC1C2ForDateMaternal")
            Case 27
                If Trim(mes <> "00") Then
                    Call controlador.ReporteTratamientosMaternal(Trim(mes), Txt_Ano.Text, periodo)
                Else
                    MsgBox("Seleccione Mes")
                    Cmb_Mes.Select()
                End If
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
        End Select
    End Sub

End Class