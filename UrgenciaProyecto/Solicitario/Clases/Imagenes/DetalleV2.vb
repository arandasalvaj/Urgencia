Imports System.Text
Imports Solicitario.Clases.Compartido

Namespace Clases.Imagenes
    Public Class DetalleV2
        Implements IDetalleSolicitud
        Public Property Carga() As String
        Public Property Lateralidad() As String
        Public Property Plano() As String
        Public Property OtroPlano() As String
        Public Property Segmento() As String
        Public Property Contraste() As Boolean?
        Public Property TipoImagen() As String
        Public Property Reconstruccion3D() As Boolean?
        Public Property Detalle() As String

        Public Sub New(carga As String, lateralidad As String, plano As String, otroPlano As String, segmento As String, contraste As Boolean?, tipoImagen As String, reconstruccion3D As Boolean?, detalle As String)
            Me.Carga = carga
            Me.Lateralidad = lateralidad
            Me.Plano = plano
            Me.OtroPlano = otroPlano
            Me.Segmento = segmento
            Me.Contraste = contraste
            Me.TipoImagen = tipoImagen
            Me.Reconstruccion3D = reconstruccion3D
            Me.Detalle = detalle
        End Sub

        Public Sub New(copia as DetalleV2)
            Carga = copia.carga
            Lateralidad = copia.lateralidad
            Plano = copia.plano
            OtroPlano = copia.otroPlano
            Segmento = copia.segmento
            Contraste = copia.contraste
            TipoImagen = copia.tipoImagen
            Reconstruccion3D = copia.reconstruccion3D
            Detalle = copia.detalle
        End Sub

        Public Sub New(listadoExterno As List(Of KeyValuePair(Of string,String)))
            For Each item As KeyValuePair(Of String,String) In listadoExterno
                If(item.Key.Equals("contraste"))
                    Contraste = item.Value.Equals("Sí")
                End If
                If(item.Key.Equals("rec3D"))
                    Reconstruccion3D = item.Value.Equals("Sí")
                End If
                If(item.Key.Equals("carga"))
                    Carga = item.Value
                End If
                If(item.Key.Equals("lateralidad"))
                    Lateralidad = item.Value
                End If
                If(item.Key.Equals("segmento"))
                    Segmento = item.Value
                End If
                If(item.Key.Equals("tipoImagen"))
                    tipoImagen = item.Value
                End If
                If(item.Key.Equals("Observaciones"))
                    Detalle = item.Value
                End If
            Next
        End Sub

        Public Overloads Function ToString() As String Implements IDetalleSolicitud.ToString
            dim retorno as new StringBuilder
            If(Contraste IsNot Nothing)
                If(Contraste)
                    retorno.AppendLine("Con contraste")
                End If
            End If
            If(Reconstruccion3D)
                retorno.AppendLine("Reconstrución 3D")
            End If
            if(Carga IsNot Nothing)
                retorno.AppendLine("Carga: " + Carga)
            End If
            If(Lateralidad IsNot Nothing)
                retorno.AppendLine("Lateralidad: " + Lateralidad)
            End If
            If(Segmento IsNot Nothing)
                retorno.AppendLine("Segmento: " + Segmento)
            End If
            If(TipoImagen IsNot Nothing)
                retorno.AppendLine("Tipo Imagen: " + TipoImagen)
            End If
            If(Detalle IsNot Nothing)
                If(not Detalle.Trim().Equals(""))
                    retorno.AppendLine("Observacion: " + Detalle)
                End If
            End If
            Return retorno.ToString()
        End Function

        Public Function ToXml() As String Implements IDetalleSolicitud.ToXml
            dim retorno as new StringBuilder
            If(Contraste IsNot Nothing)
                If(Contraste)
                    retorno.AppendLine(ToXml("contraste", "Sí"))
                Else 
                    retorno.AppendLine(ToXml("contraste", "No"))
                End If
            End If
            If(Reconstruccion3D Isnot Nothing)
                If(Reconstruccion3D)
                    retorno.AppendLine(ToXml("rec3D", "Sí"))
                Else 
                    retorno.AppendLine(ToXml("rec3D", "No"))
                End If
            End If
            if(Carga IsNot Nothing)
                retorno.AppendLine(ToXml("carga", Carga))
            End If
            If(Lateralidad IsNot Nothing)
                retorno.AppendLine(ToXml("lateralidad", Lateralidad))
            End If
            If(Segmento IsNot Nothing)
                retorno.AppendLine(ToXml("segmento", Segmento))
            End If
            If(Detalle IsNot nothing)
                If(not Detalle.Trim().Equals(""))
                    retorno.AppendLine(ToXml("Observaciones", Detalle))
                End If
            End If
            If(TipoImagen IsNot Nothing)
                retorno.AppendLine(ToXml("tipoImagen", TipoImagen))
            End If
            Return retorno.ToString()
        End Function

        Public Function ToXml(key As String, value As String) As String
            dim retorno as new StringBuilder
            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append(key)
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(value)
            retorno.Append("</val>")
            retorno.Append("</item>")
            Return retorno.ToString()
        End Function

        Public Function SoyEditable() As Boolean Implements IDetalleSolicitud.SoyEditable
            Return false
        End Function

        Public Overloads Function Equals(comparando As IDetalleSolicitud) As Boolean Implements IDetalleSolicitud.Equals
            If (Not TypeOf comparando Is DetalleV2) Then
                Return False
            End If
            dim aComparar As DetalleV2 = comparando
            If(Lateralidad IsNot Nothing)
                If(Lateralidad = aComparar.Lateralidad And Segmento = aComparar.Segmento)
                    Return True
                End If
            End If

            If(Contraste IsNot Nothing)
                If(Contraste = aComparar.Contraste And Segmento = aComparar.Segmento)
                    Return True
                End If
            End If
            Return False
        End Function
    End Class
End NameSpace