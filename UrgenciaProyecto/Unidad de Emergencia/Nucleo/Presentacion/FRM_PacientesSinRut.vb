Public Class FRM_PacientesSinRut
    Private controlador As CLS_Controlador
    Private fecha As String
    Private box As String
    Private boxGlosa As String
    Public numForm As String
    Private codigoHospital As String
    Private edificio As String

    Sub New(_controlador As CLS_Controlador, _fecha As String, _box As String, _boxGlosa As String, _edificio As Integer)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        fecha = _fecha
        box = _box
        boxGlosa = _boxGlosa
        edificio = _edificio

    End Sub

    Private Sub FRM_PacientesSinRut_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        lbl_fecha.Text = fecha
        lbl_box.Text = boxGlosa
        BuscarHospital()
        cargaGrillaSinRut()

    End Sub
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub
    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub cargaGrillaSinRut()
        Dim listaProced As List(Of Hashtable)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Dim criterioPac As String = ""
        listaProced = controlador.listadoPacientesDemanda(fecha, "N", box, criterioPac, codigoHospital, edificio)
        grilla_sinrut.DataSource = Nothing
        grilla_sinrut.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                grilla_sinrut.Rows.Add()
                grilla_sinrut.Item("gr_dau", i).Value = tupla.Item("numerFormu")
                grilla_sinrut.Item("gr_paciente", i).Value = tupla.Item("nombre")
                grilla_sinrut.Item("gr_edad", i).Value = tupla.Item("edad")
                grilla_sinrut.Item("gr_tipoaten", i).Value = tupla.Item("tipoAtencion")
                If tupla.Item("tipoConsulta") = 1 Then
                    grilla_sinrut.Item("gr_motcon", i).Value = tupla.Item("motivoConsulta")
                    grilla_sinrut.Item("gr_detcon", i).Value = tupla.Item("detConsulta")
                Else
                    grilla_sinrut.Item("gr_motcon", i).Value = "Accidente"
                    grilla_sinrut.Item("gr_detcon", i).Value = tupla.Item("tipoAccidente")
                End If
                grilla_sinrut.Item("gr_motcod", i).Value = tupla.Item("motivoConsultaCod")
                grilla_sinrut.Item("gr_fecha", i).Value = tupla.Item("fecha")
                grilla_sinrut.Item("gr_hora", i).Value = tupla.Item("hora")
                grilla_sinrut.Item("gr_categ", i).Value = tupla.Item("categorizacion")
            Next
            grilla_sinrut.ClearSelection()
        End If
    End Sub

    Private Sub grilla_sinrut_DoubleClick(sender As Object, e As System.EventArgs) Handles grilla_sinrut.DoubleClick
        numForm = (Convert.ToString(grilla_sinrut.CurrentRow.Cells(0).Value))
        Me.Dispose()
    End Sub
End Class