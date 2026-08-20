Imports System.Text
Imports Solicitario.Clases.Compartido

Namespace Clases.Imagenes
    Public Class DetalleGenerico
        Implements IDetalleSolicitud

        Property Detalle() As String

        Public Sub New (detalle as String)
            me.Detalle = detalle
        End Sub

        Public Function ToXml() As String Implements IDetalleSolicitud.ToXml
            dim retorno as new StringBuilder()
            
            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("Observaciones")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(Detalle)
            retorno.Append("</val>")
            retorno.Append("</item>")

            return retorno.ToString()
        End Function

        Public Function SoyEditable() As Boolean Implements IDetalleSolicitud.SoyEditable
            Return True
        End Function

        Public Overloads Function Equals(comparando As IDetalleSolicitud) As Boolean Implements IDetalleSolicitud.Equals
            Return true
        End Function

        Private Function IDetalleExamenRayo_ToString() As String Implements IDetalleSolicitud.ToString
            Return Detalle
        End Function
    End Class
End NameSpace