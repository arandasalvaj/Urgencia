Namespace Clases.Compartido
    Public Class Util
        Public Shared Function StrToDbl(ByVal doublestring As String) As Double
            Dim retval As Double
            Dim sep As String = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator

            If Double.TryParse(Replace(Replace(doublestring, ".", sep), ",", sep), retval) Then
                Return retval
            Else
                Throw New Exception("ERROR AL CONVERTIR NÚMERO")
            End If
        End Function
    End Class
End NameSpace