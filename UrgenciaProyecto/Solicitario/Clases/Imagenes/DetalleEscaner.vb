Imports System.Text
Imports Solicitario.Clases.Compartido

Namespace Clases.Imagenes
    Public Class DetalleEscaner
        Implements IDetalleSolicitud
        Private Property Contraste() As Boolean
        Private Property NoSe() As String
        Private Property Reconstruccion3D() As Boolean
        Private Property Detalle() As String

        Public sub New(gbContraste As GroupBox, gbNoSe As GroupBox, reconstruccion3D As Boolean, detalle As String)
            Dim boleanoTemporal as Boolean?
            boleanoTemporal = GetValueGroupBox(gbContraste)
            If(boleanoTemporal Is Nothing)
                Throw New ArgumentOutOfRangeException("Debe Indicar Contraste")
            End If
            Contraste = boleanoTemporal
            
            If(GetValueGroupBoxString(gbNoSe) Is Nothing)
                Throw New ArgumentOutOfRangeException("Debe Indicar No Se")
            End If
            NoSe = GetValueGroupBoxString(gbNoSe)

            Me.Reconstruccion3D = reconstruccion3D

            Me.Detalle = detalle
        End sub

        Public Sub New(contraste As Boolean, noSe As Boolean, reconstruccion3D As Boolean, detalle As String)
            Me.Contraste = contraste
            Me.NoSe = noSe
            Me.Reconstruccion3D = reconstruccion3D
            Me.Detalle = detalle
        End Sub

        Public Sub New(copia As DetalleEscaner)
            Contraste = copia.Contraste
            NoSe = copia.NoSe
            Reconstruccion3D = copia.Reconstruccion3D
            Detalle = copia.Detalle
        End Sub

        Private Function GetValueGroupBox(ByVal gb as GroupBox) As Boolean?
            For Each control As Control In gb.Controls
                Dim radioButton  = TryCast(control, RadioButton)
                If (radioButton IsNot Nothing)
                    If(radioButton.Checked)
                        Return radioButton.Tag = 1
                    End If
                End If
            Next
            Return Nothing
        End Function

        Private Function GetValueGroupBoxString(ByVal gb as GroupBox) As String
            For Each control As Control In gb.Controls
                Dim radioButton  = TryCast(control, RadioButton)
                If (radioButton IsNot Nothing)
                    If(radioButton.Checked)
                        Return radioButton.Text
                    End If
                End If
            Next
            Return Nothing
        End Function

        Public Function ToXml() As String Implements IDetalleSolicitud.ToXml
            dim retorno as new StringBuilder()
            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("Carga")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(contraste)
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("lateralidad")
            retorno.Append("</key>")
            retorno.Append("<val>")
            if(Contraste)
                retorno.Append("Sí")
            Else 
                retorno.Append("No")
            End If
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("tipoImagen")
            retorno.Append("</key>")
            retorno.Append("<val>")
            retorno.Append(NoSe)
            retorno.Append("</val>")
            retorno.Append("</item>")

            retorno.Append("<item>")
            retorno.Append("<key>")
            retorno.Append("reconstruccion")
            retorno.Append("</key>")
            retorno.Append("<val>")
            If(Reconstruccion3D)
                retorno.Append("Sí")
            Else 
                retorno.Append("No")
            End If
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
        
        Public Overloads Function Equals(comparando As IDetalleSolicitud) As Boolean Implements IDetalleSolicitud.Equals
            If (Not TypeOf comparando Is DetalleEscaner) Then
                Return False
            End If
            dim aComparar As DetalleEscaner = comparando
            If(Contraste = aComparar.Contraste)
                Return False
            End If
            Return True
        End Function

        Public Overrides Function ToString() As String Implements IDetalleSolicitud.ToString
            dim retorno as New StringBuilder
            If(Contraste)
                retorno.AppendLine("Con contraste")
            End If

            retorno.AppendLine(NoSe)

            If(Reconstruccion3D)
                retorno.AppendLine("Reconstrución 3D")
            End If

            If(not Detalle.Trim().Equals(""))
                retorno.AppendLine("Observacion: " + Detalle)
            End If
            Return retorno.ToString()
        End Function
    End Class
End NameSpace