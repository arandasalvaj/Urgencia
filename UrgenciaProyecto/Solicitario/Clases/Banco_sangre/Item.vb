Imports Solicitario.Clases.Compartido

Namespace Clases.Banco_sangre
    Public Class Item
        Implements IDetalleSolicitud
        Property Posicion() As Integer
        Property IdComponente() As String
        Property IdUnidadMedida() As String
        Property Cantidad() As Double
        Property FechaAUsar() As DateTime
        Property Observacion() As ObservacionBancoSangre
        Property PrioridadAjustada() As Integer

        Public Sub New(idComponente As String, idUnidadMedida As String, cantidad As Double, observacion As ObservacionBancoSangre, posicion As Integer, FechaAUsar As DateTime, prioridadAjustada As Integer)
            Me.IdComponente = idComponente
            Me.IdUnidadMedida = idUnidadMedida
            Me.Cantidad = cantidad
            Me.Observacion = observacion
            Me.Posicion = posicion
            Me.FechaAUsar = fechaAUsar
            Me.PrioridadAjustada = prioridadAjustada
        End Sub

        Public Function ToString() As String Implements IDetalleSolicitud.ToString
            Throw New NotImplementedException
        End Function

        Public Function ToXml() As String Implements IDetalleSolicitud.ToXml
            Throw New NotImplementedException
        End Function

        Public Function SoyEditable() As Boolean Implements IDetalleSolicitud.SoyEditable
            Return False
        End Function

        Public Function Equals(comparando As IDetalleSolicitud) As Boolean Implements IDetalleSolicitud.Equals
            If(TypeOf(comparando) Is Item)
                Dim _comparando as Item = comparando
                Return IdComponente = _comparando.IdComponente
            End If
            Return false
        End Function
    End Class
End NameSpace