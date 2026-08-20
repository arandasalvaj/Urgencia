Public Class FRM_UrgConsulta
    Private GLB_RPA_FOR_NumerFormu As String
    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub

    Private Sub FRM_UrgConsulta_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        GLB_RPA_FOR_NumerFormu = ""
        controlador.LlenarCombo(CLS_Combo.tipoCombo.estadoCancelacion, Nothing, TAB_EstadCanceGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoAtencion, Nothing, TAB_TipoUrgenciaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.motivoConsulta, Nothing, TAB_MotConGlosa)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Desde.Text = Trim(tiempo.getFecha)
        Hasta.Text = Trim(tiempo.getFecha)
        Cmd_Siguiente.Enabled = False
        'GLB_TAB_MotConCodigo = "T"
        'GLB_TAB_TipoUrgenciaCodigo = "T"
        'GLB_TAB_EstadCanceCodigo = "T"
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        DAUs.DataSource = Nothing
        DAUs.Rows.Clear()
        TAB_EstadCanceGlosa.SelectedIndex = -1
        TAB_MotConGlosa.SelectedIndex = -1
        TAB_TipoUrgenciaGlosa.SelectedIndex = -1
        GLB_RPA_FOR_NumerFormu = ""
        Cmd_Buscar.Enabled = True
        Cmd_Siguiente.Enabled = False
        Lbl_Total.Text = 0
        BT_ImprimirExcel.Enabled = False
        'GLB_TAB_MotConCodigo = "T"
        'GLB_TAB_TipoUrgenciaCodigo = "T"
        'GLB_TAB_EstadCanceCodigo = "T"
    End Sub

    Private Sub Cmd_Buscar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Buscar.Click
        Dim listaDatos As List(Of Hashtable) = controlador.VBG_SC_URG_TraeDatosDau_Exec(Desde.Text, Hasta.Text, TAB_MotConGlosa.SelectedValue, TAB_TipoUrgenciaGlosa.SelectedValue, _
                                                                                                      TAB_EstadCanceGlosa.SelectedValue, GLB_RPA_FOR_NumerFormu)
        DAUs.DataSource = Nothing
        DAUs.Rows.Clear()
        If listaDatos IsNot Nothing Then
            For i = 0 To listaDatos.Count - 1
                Dim tupla As Hashtable = listaDatos.Item(i)
                Me.DAUs.Rows.Add()
                DAUs.Item("gr_dau_paciente", i).Value = tupla.Item("nombres")
                DAUs.Item("gr_dau_dau", i).Value = tupla.Item("nDau")
                DAUs.Item("gr_dau_fecha", i).Value = tupla.Item("fecha")
                DAUs.Item("gr_dau_hora", i).Value = tupla.Item("hora")
            Next
            DAUs.ClearSelection()
            Lbl_Total.Text = controlador.VBG_SC_URG_TraeTotal_Exec(Desde.Value, Hasta.Value, TAB_MotConGlosa.SelectedValue, TAB_TipoUrgenciaGlosa.SelectedValue, _
                                                                                                      TAB_EstadCanceGlosa.SelectedValue)

            Cmd_Buscar.Enabled = False
            Cmd_Siguiente.Enabled = True
            Me.BT_ImprimirExcel.Enabled = True
        End If
        
        
    End Sub

    Private Sub Cmd_Siguiente_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Siguiente.Click
        Dim filaFinal As Integer = DAUs.Rows.Count - 1
        Try
            GLB_RPA_FOR_NumerFormu = DAUs.Rows(filaFinal).Cells(1).Value
            Dim listaDatos As List(Of Hashtable) = controlador.VBG_SC_URG_TraeDatosDau_Exec(Desde.Text, Hasta.Text, TAB_MotConGlosa.SelectedValue, TAB_TipoUrgenciaGlosa.SelectedValue, _
                                                                                                      TAB_EstadCanceGlosa.SelectedValue, GLB_RPA_FOR_NumerFormu)
            DAUs.DataSource = Nothing
            DAUs.Rows.Clear()
            If listaDatos IsNot Nothing Then
                For i = 0 To listaDatos.Count - 1
                    Dim tupla As Hashtable = listaDatos.Item(i)
                    Me.DAUs.Rows.Add()
                    DAUs.Item("gr_dau_paciente", i).Value = tupla.Item("nombres")
                    DAUs.Item("gr_dau_dau", i).Value = tupla.Item("nDau")
                    DAUs.Item("gr_dau_fecha", i).Value = tupla.Item("fecha")
                    DAUs.Item("gr_dau_hora", i).Value = tupla.Item("hora")
                Next
                DAUs.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show("No existen más registros.")
            Cmd_Siguiente.Enabled = False
        End Try
        
    End Sub

    Private Sub BT_ImprimirExcel_Click(sender As System.Object, e As System.EventArgs) Handles BT_ImprimirExcel.Click
        GLB_RPA_FOR_NumerFormu = ""
        controlador.VBG_SC_URG_TraeDatosDau_Excel(Desde.Text, Hasta.Text, TAB_MotConGlosa.SelectedValue, TAB_TipoUrgenciaGlosa.SelectedValue, _
                                                                                                      TAB_EstadCanceGlosa.SelectedValue, GLB_RPA_FOR_NumerFormu)
    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub TAB_MotConGlosa_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles TAB_MotConGlosa.SelectedIndexChanged

    End Sub
End Class