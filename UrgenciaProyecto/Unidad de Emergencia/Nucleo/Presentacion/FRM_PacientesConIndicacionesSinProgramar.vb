Public Class FRM_PacientesConIndicacionesSinProgramar

    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        controlador = _controlador

    End Sub
    Private Sub btnCerrarFrmPacientesIndicacionesSinProgramar_Click(sender As Object, e As EventArgs) Handles btnCerrarFrmPacientesIndicacionesSinProgramar.Click
        Me.Dispose()
    End Sub

    Private Sub FRM_PacientesConIndicacionesSinProgramar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarPacientesConIndicacionesSinProgramar(dgPacientesIndicacionesSinProgramar)
    End Sub

    Private Sub cargarPacientesConIndicacionesSinProgramar(dgv As DataGridView)
        Dim lista As List(Of CLS_PacienteIndicacionSinProgramar) = controlador.getPacientesIndicacionSinProgramar()
        If (lista.Count > 0) Then
            Dim indice As Integer = 0
            lista.ForEach(
                Sub(p)
                    dgv.Rows.Add()
                    dgv.Item(0, indice).Value = p.obtNumForDau
                    dgv.Item(1, indice).Value = p.obtNombrePaciente
                    dgv.Item(2, indice).Value = p.obtNombreBox
                    dgv.Item(3, indice).Value = p.obtNombreSala
                    dgv.Item(4, indice).Value = p.obtNumeroCamilla
                    indice += 1
                End Sub)
        Else
            Me.Dispose()
            MsgBox("No se encontraron pacientes con indicaciones sin programar", MsgBoxStyle.Information)
        End If
    End Sub
End Class