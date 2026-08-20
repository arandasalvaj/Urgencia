Public Class FRM_EstadosDAU
    Private numForm As String
    Private controlador As CLS_Controlador
    Sub New(_numForm As String, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
    End Sub

    Private Sub FRM_EstadosDAU_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        llenaGrilla()
    End Sub

    Private Sub llenaGrilla()
        Dim lista As List(Of Hashtable)
        lista = controlador.consultarEstadosFormulario(numForm)
        If lista.Count > 0 Then
            GridEstado.DataSource = Nothing
            GridEstado.Rows.Clear()
            If lista IsNot Nothing Then
                For i = 0 To lista.Count - 1
                    Dim tupla As Hashtable = lista.Item(i)
                    GridEstado.Rows.Add()
                    GridEstado.Item("estadosdau_estado", i).Value = tupla.Item("Estado")
                    GridEstado.Item("estadosdau_hora", i).Value = tupla.Item("Hora")
                    GridEstado.Item("estadosdau_fecha", i).Value = tupla.Item("Fecha")
                    GridEstado.Item("estadosdau_motivo", i).Value = tupla.Item("Motivo")
                    GridEstado.Item("estadosdau_obs", i).Value = tupla.Item("Observacion")
                    GridEstado.Item("estadosdau_usuario", i).Value = tupla.Item("Usuario")
                Next
                GridEstado.ClearSelection()
            End If
            For i = 0 To GridEstado.Rows.Count - 1
                If GridEstado.Rows(i).Cells(0).Value = "01" Then
                    GridEstado.Rows(i).Cells(0).Value = "Nulo"
                Else
                    GridEstado.Rows(i).Cells(0).Value = "Vigente"
                End If
            Next
        End If

    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        Me.Dispose()
    End Sub
End Class