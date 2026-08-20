Public Class FRM_Diagnostico
    Private controlador As CLS_Controlador
    Private ObjFormulario As FRM_RegistroAtencion
    Private ObjFormFav As FRM_FavDiagnosticosCie10


    'Se crea una nueva instancia del formulario
    Sub New(_controlador As CLS_Controlador, Objeto As FRM_RegistroAtencion, fav As FRM_FavDiagnosticosCie10)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        controlador = _controlador
        If fav IsNot Nothing Then
            ObjFormFav = fav
        Else
            ObjFormulario = Objeto
        End If


    End Sub
    Private Sub FRM_Diagnostico_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TXT_Descripcio_TextChanged(sender As System.Object, e As System.EventArgs) Handles TXT_Descripcio.TextChanged
        If TXT_Descripcio.Text = "" Then
            LimpiarGrilla(Me.dgCieHijo)
        Else
            'Call buscarDiagnostico(UCase(Me.TXT_Descripcio.Text.Trim))
            Call buscarDiagnosticoCie10(dgCieHijo, Trim(TXT_Descripcio.Text))
        End If


       
    End Sub
    Private Sub buscarDiagnosticoCie10(grillaResultados As DataGridView, texto As String)
        grillaResultados.DataSource = Nothing
        grillaResultados.Rows.Clear()
        If texto.Length >= 4 Then
            Try
                cargaGrillaDiagnosticoCie10(texto, grillaResultados)
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub cargaGrillaDiagnosticoCie10(texto As String, grilla As DataGridView)
        Dim listaRegistros As List(Of Hashtable)
        listaRegistros = controlador.buscarRegistroCie10(texto)

        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim tupla As Hashtable = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = tupla.Item("codRegistro")
                grilla.Item(1, i).Value = tupla.Item("registro")
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub buscarDiagnostico(_nombre As String)
        LimpiarGrilla(Me.grilla_resultado)


        Dim _diafnosticos As List(Of CLS_DiagnosticoNew) = controlador.buscarDiagnostico(_nombre)
        If Not _diafnosticos Is Nothing Then
            llenarGrilla(_diafnosticos)
        Else
            LimpiarGrilla(Me.grilla_resultado)
        End If
    End Sub

    Private Sub llenarGrillaHijo(Datos As List(Of CLS_Diagnostico))
        Dim i As Integer = 0
        Dim m As Integer = Datos.Count

        If Datos.Count > 0 Then

            For i = 0 To m - 1
                Me.dgCieHijo.Rows.Add()
                dgCieHijo.Item(0, i).Value = Datos.Item(i).obt_Codigo
                dgCieHijo.Item(1, i).Value = Datos.Item(i).obt_Descripcion

            Next i
            dgCieHijo.ClearSelection()
        End If
    End Sub

    Private Sub llenarGrilla(Datos As List(Of CLS_DiagnosticoNew))
        Dim i As Integer = 0
        Dim m As Integer = Datos.Count

        If Datos.Count > 0 Then

            For i = 0 To m - 1
                Me.grilla_resultado.Rows.Add()
                grilla_resultado.Item(0, i).Value = Datos.Item(i).obt_Id
                grilla_resultado.Item(1, i).Value = Datos.Item(i).obt_Codigo
                grilla_resultado.Item(2, i).Value = Datos.Item(i).obt_Descripcion

            Next i
            grilla_resultado.ClearSelection()
        End If
    End Sub

    Public Shared Sub LimpiarGrilla(obj_Grilla As DataGridView)
        Dim i As Integer
        For i = 0 To obj_Grilla.Rows.Count - 1
            obj_Grilla.Rows.RemoveAt(0)
        Next i

        ' obj_Grilla.Rows.Clear()
        obj_Grilla.ClearSelection()
    End Sub


    Private Sub grilla_resultado_DoubleClick(sender As Object, e As System.EventArgs) Handles grilla_resultado.DoubleClick

        Dim id As Integer
        Dim codigo As String
        Dim nombre As String


        LimpiarGrilla(Me.dgCieHijo)

        id = (grilla_resultado.Item(0, grilla_resultado.CurrentRow.Index).Value)
        codigo = Trim(grilla_resultado.Item(1, grilla_resultado.CurrentRow.Index).Value)
        nombre = Trim(grilla_resultado.Item(2, grilla_resultado.CurrentRow.Index).Value)

        Dim diagHijos As List(Of CLS_Diagnostico) = controlador.buscarDiagnosticoHijoCie10(id)

        If Not diagHijos Is Nothing Then
            If diagHijos.Count = 0 Then
                Me.dgCieHijo.Rows.Add(codigo, nombre)
            Else
                llenarGrillaHijo(diagHijos)
            End If

        Else
            LimpiarGrilla(Me.dgCieHijo)
        End If

    End Sub

    Private Sub dgCieHijo_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgCieHijo.CellDoubleClick
        Dim Codigo As String
        Dim Descripcion As String

        Codigo = (dgCieHijo.Item(0, dgCieHijo.CurrentRow.Index).Value)
        Descripcion = (dgCieHijo.Item(1, dgCieHijo.CurrentRow.Index).Value)

        If Codigo <> "" And Descripcion <> "" Then
            If ObjFormFav IsNot Nothing Then
                ObjFormFav.guardarDiagFav(Codigo)
                Me.Dispose()
            Else
                ObjFormulario.lb_codigo.Text = Codigo
                ObjFormulario.lb_descripcion.Text = Descripcion

                Me.Dispose()
            End If
        Else
            MsgBox("Debe Seleccionar un Diagnostico del Listado")
        End If
    End Sub

End Class