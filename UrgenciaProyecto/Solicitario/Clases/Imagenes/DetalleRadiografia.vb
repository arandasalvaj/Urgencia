Imports System.Text
Imports Solicitario.Clases.Compartido

Namespace Clases.Imagenes
    Public Class DetalleRadiografia
        Implements IDetalleSolicitud
        Private Property Carga() As String
        Private Property Lateralidad() As String
        Private Property Plano() As String
        Private Property OtroPlano() As String
        Private Property Segmento() As String
        Private Property Detalle() As String

        Public Sub New(carga As String, lateralidad As String, plano As String, otroPlano As String, segmento As String, detalle As String)
            If(carga Is Nothing)
                Throw New ArgumentNullException("Debe indicar Carga")
            End If
            If(lateralidad Is Nothing)
                Throw New ArgumentNullException("Debe indicar Lateralidad")
            End If
            If(plano Is Nothing)
                Throw New ArgumentNullException("Debe indicar Plano")
            End If
            If(plano.Equals("Otro") And otroPlano.trim.Equals(""))
                Throw New ArgumentNullException("Debe indicar Plano")
            End If
            If(segmento Is Nothing)
                Throw New ArgumentNullException("Debe indicar Segmento")
            End If
            Me.Carga = carga
            Me.Lateralidad = lateralidad
            Me.Plano = plano
            Me.OtroPlano = otroPlano
            Me.Segmento = segmento
            Me.Detalle = detalle
        End Sub

        Public Sub New(copia As DetalleRadiografia)
            Carga = copia.carga
            Lateralidad = copia.lateralidad
            Plano = copia.plano
            OtroPlano = copia.otroPlano
            Segmento = copia.segmento
            Detalle = copia.detalle
        End Sub

        Public Function ToXml() As String Implements IDetalleSolicitud.ToXml
            dim retorno as new StringBuilder()
            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("Carga")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(Carga)
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("lateralidad")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(Lateralidad)
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("Plano")
            retorno.Append("</key>")
            retorno.Append("<val>")
            If(Plano.Equals("Otro"))
                retorno.Append(OtroPlano)
            Else 
                retorno.Append(Plano)
            End If
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("Segmento")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(Segmento)
            retorno.Append("</val>")
            retorno.Append("</item>")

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
            Return False
        End Function

        Public Overrides Function ToString() As String Implements IDetalleSolicitud.ToString
            dim retorno as new StringBuilder
            retorno.AppendLine("Carga: " + Carga)
            retorno.AppendLine("Lateralidad: " + Lateralidad)
            If(Plano.Equals("Otro"))
                retorno.AppendLine("Plano: " + OtroPlano)
            Else 
                retorno.AppendLine("Plano: " + Plano)
            End If
            retorno.AppendLine("Segmento: " + Segmento)
            If(not Detalle.Trim().Equals(""))
                retorno.AppendLine("Observacion: " + Detalle)
            End If
            Return retorno.ToString()
        End Function

        Public Overloads Function Equals(comparando As IDetalleSolicitud) As Boolean Implements IDetalleSolicitud.Equals
            If (Not TypeOf comparando Is DetalleRadiografia) Then
                Return False
            End If
            dim aComparar As DetalleRadiografia = comparando
            If(Lateralidad = aComparar.Lateralidad And Segmento = aComparar.Segmento)
                Return False
            End If
            Return True
        End Function
    End Class
End NameSpace