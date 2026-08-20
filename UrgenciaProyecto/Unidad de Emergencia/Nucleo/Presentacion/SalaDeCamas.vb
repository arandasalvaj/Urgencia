Public Class SalaDeCamas
    Private fondoPorDefecto As Color = ColorTranslator.FromOle(RGB(192, 192, 255))
    Private fondoCriticas As Color = ColorTranslator.FromOle(RGB(255, 255, 192))
    Private fondoEspeciales As Color = ColorTranslator.FromOle(RGB(255, 224, 192))
    Private fondoBasicas As Color = ColorTranslator.FromOle(RGB(255, 255, 255))


    Private Sub SalaDeCamas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub cargarData(ByVal nombreSala As String, ByVal tipoSala As String, _
                          ByVal bloque As String, ByVal piso As String)
        Dim _nombreSala As String
        Select Case nombreSala
            Case "ZAISL"
                _nombreSala = "AISL"
            Case "Z_AISL"
                _nombreSala = "AISLA"
            Case Else
                _nombreSala = nombreSala
        End Select
        _nombreSala = _nombreSala.Trim
        gboxComboSala.Text = "SALA: " + _nombreSala

        Select Case tipoSala
            Case "001" ' criticas
                Me.BackColor = fondoCriticas
            Case "002" ' especiales
                Me.BackColor = fondoEspeciales
            Case "003" ' basicas
                Me.BackColor = fondoBasicas
            Case Else
                Me.BackColor = fondoPorDefecto
        End Select

        Dim camas As List(Of CLS_MapaCamaCamas) = interfaz.getCamas(bloque, piso, _nombreSala)
        For Each cama As CLS_MapaCamaCamas In camas
            Dim _cama As New IconoCama(cama.codigo)
            fpnlSala.Controls.Add(_cama)
        Next
    End Sub
End Class
