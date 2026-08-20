Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public NotInheritable Class FrmTimbre
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _interfaz As New ClsControlador
    Private Sub pbTimbre_Paint_1(ByVal sender As System.Object, ByVal e As Windows.Forms.PaintEventArgs) Handles pbTimbre.Paint
        Dim drawString As [String] = _interfaz.GetNow.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)

        ' Create font and brush.
        Dim drawFont As New Font("Arial", 16)
        Dim drawBrush As New SolidBrush(Color.Black)
        ' Create point for upper-left corner of drawing.
        Dim x As Single = 110.0F ' 150.0F
        Dim y As Single = 40.0F '150.0F
        e.Graphics.RotateTransform(15)
        ' Draw string to screen.
        e.Graphics.DrawString(drawString, drawFont, drawBrush, x, y)
    End Sub

    Public Function Record(ByVal numPaciente As Double) As Boolean
        Dim img As Bitmap = Nothing
        If _interfaz.GetMereceTimbre(numPaciente, _interfaz.GetNow) Then
            pnlTimbre.Refresh()
            img = New Bitmap(pnlTimbre.Width, pnlTimbre.Height)
            pnlTimbre.DrawToBitmap(img, New Rectangle(0, 0, img.Width, img.Height))
        End If

        _interfaz.SaveTimbreRecau(img)

        Return img IsNot Nothing
    End Function
End Class
