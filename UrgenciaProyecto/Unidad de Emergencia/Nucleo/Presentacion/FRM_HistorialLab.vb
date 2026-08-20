Public Class FRM_HistorialLab

    Private numForm As String
    Private controlador As CLS_Controlador

    Sub New(_numForm As String, _controlador As CLS_Controlador)
        InitializeComponent()
        numForm = _numForm
        controlador = _controlador
    End Sub

    Private Sub FRM_HistorialLab_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim listaRegistros As List(Of CLS_Registro)
        listaRegistros = controlador.cargaDatosRegistroLAB(numForm)
        DataGrid_ExRealiLab.DataSource = Nothing
        DataGrid_ExRealiLab.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim registro As CLS_Registro = listaRegistros.Item(i)
                DataGrid_ExRealiLab.Rows.Add()
                DataGrid_ExRealiLab.Item(0, i).Value = registro.obtCorrelativo
                DataGrid_ExRealiLab.Item(1, i).Value = registro.obtFecha
                DataGrid_ExRealiLab.Item(2, i).Value = registro.obtHora
                DataGrid_ExRealiLab.Item(3, i).Value = registro.obtRegistro
                DataGrid_ExRealiLab.Item(4, i).Value = registro.obtProfesional
            Next
            DataGrid_ExRealiLab.ClearSelection()
        End If
    End Sub

End Class