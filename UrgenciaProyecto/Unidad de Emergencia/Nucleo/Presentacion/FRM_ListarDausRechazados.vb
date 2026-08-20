Imports System.IO
Public Class FRM_ListarDausRechazados
    Public controlador As CLS_Controlador
    Private ftpArchivos As CLS_Ftp = Nothing
    Sub New(micontrolador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = micontrolador

    End Sub
    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As Object, e As EventArgs) Handles Cmd_Limpiar.Click
        LimpiaGrilla(dgvDatos)
    End Sub

    Private Sub LimpiaGrilla(grilla As DataGridView)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        grilla.ClearSelection()
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        If dtpInicio.Value > dtpFin.Value Then
            MsgBox("La Fecha de Termino debe ser igual o superior a la Fecha de Inicio", MsgBoxStyle.Exclamation)
            Exit Sub
        Else
            cargarGrilla()
        End If
    End Sub
    Private Sub cargarGrilla()
        Dim listaProced As List(Of Hashtable)
        listaProced = controlador.listadoDauRechazados(dtpInicio.Value, dtpFin.Value)
        dgvDatos.DataSource = Nothing
        dgvDatos.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                dgvDatos.Rows.Add()
                dgvDatos.Item("dgID", i).Value = tupla.Item("dgID")
                dgvDatos.Item("dgDau", i).Value = tupla.Item("dgDau")
                dgvDatos.Item("dgNombrePac", i).Value = tupla.Item("dgNombrePac")
                dgvDatos.Item("dgRut", i).Value = tupla.Item("dgRut")
                dgvDatos.Item("dgFechaAdm", i).Value = tupla.Item("dgFechaAdm")
                dgvDatos.Item("dgFechaEgreso", i).Value = tupla.Item("dgFechaEgreso")
                dgvDatos.Item("dgFechaArchivo", i).Value = tupla.Item("dgFechaArchivo")
                dgvDatos.Item("dgNombreArchivo", i).Value = tupla.Item("dgNombreArchivo")
                dgvDatos.Item("dgArchivo", i).Value = tupla.Item("dgArchivo")


            Next
            dgvDatos.ClearSelection()
        End If
    End Sub

    Private Sub dgvDatos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDatos.CellContentClick
        Dim columna As Integer = Me.dgvDatos.CurrentCell.ColumnIndex
        If columna = 7 Then
            Dim ruta As String = Me.dgvDatos.Rows(e.RowIndex).Cells(9).Value.ToString
            Me.ftpArchivos = New CLS_Ftp("ftp://" + ConexionesFtp("urgencia").Direccion, ConexionesFtp("urgencia").Usuario, ConexionesFtp("urgencia").Contrasenia)
            ftpArchivos.rutaArchivo = ruta

            Dim a As Byte() = ftpArchivos.getFile()
            Dim f As New MemoryStream(a)

            Dim viewForm As Form = New FRM_PDFReader(f, "hola mundo")
            viewForm.ShowDialog()


        End If
    End Sub
End Class
