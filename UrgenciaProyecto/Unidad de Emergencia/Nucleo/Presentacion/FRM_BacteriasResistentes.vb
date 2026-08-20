Public Class FRM_BacteriasResistentes
    Private Sub FRM_BacteriasResistentes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnBacterias.Focus()
    End Sub
    Public Sub cargaInfo(ByVal ListaBacterias As List(Of CLS_BacteriaResistente))
        btnBacterias.Focus()
        txtBacterias.Text = ""
        Dim tiposCarba As String
        Dim sb = New Text.StringBuilder()
        For Each item As CLS_BacteriaResistente In ListaBacterias
            tiposCarba = IIf(item.BacteriaTipo <> "", "  *" & item.BacteriaTipo & " : ", "")
            sb.Append("- " & item.Bacteria & ":" & tiposCarba & Environment.NewLine)
            sb.Append("Mantener aislamiento de contacto hasta el ")
            sb.Append(item.FechaDeteccion.AddYears(1).ToShortDateString & "." & Environment.NewLine & Environment.NewLine)
        Next
        txtBacterias.Text = sb.ToString
    End Sub

    Private Sub btnBacterias_Click(sender As Object, e As EventArgs) Handles btnBacterias.Click
        Me.Close()
    End Sub
End Class