Namespace Clases.Farmacia
    Public Class DetalleReceta
        Property Numero() As Double
        Property Correlativo() As Double
        Property TipoEmision() As String
        Property CodigoFarmaco() As String
        Property CodigoBodega() As String
        Property Dias() As Integer
        Property Dosis() As Double
        Property Fraccion() As Double
        Property CantidadSolicitada() As Double
        Property CantidadPendiente() As Double
        Property CantidadPorDespachar() As Double
        Property CantidadDespachada() As String
        Property UnidadFarmaco() As String
        Property IzquierdaDerecha() As String
        Property FechaEmision() As String
        Property Varchar() As String
        Property Observacion() As String
        Property DspsnStckStma() As String
        Property DosisUnitaria() As String
        Property Orden() As Integer
        Property Via() As Integer
        Property Comentario() As String

        Public Sub New()

        End Sub

        Public Sub New(ByVal copia As DetalleReceta)
            Me.numero = copia.numero
            Me.correlativo = copia.correlativo
            Me.tipoEmision = copia.tipoEmision
            Me.codigoFarmaco = copia.codigoFarmaco
            Me.codigoBodega = copia.codigoBodega
            Me.dias = copia.dias
            Me.dosis = copia.dosis
            Me.fraccion = copia.fraccion
            Me.cantidadSolicitada = copia.cantidadSolicitada
            Me.cantidadPendiente = copia.cantidadPendiente
            Me.cantidadPorDespachar = copia.cantidadPorDespachar
            Me.cantidadDespachada = copia.cantidadDespachada
            Me.unidadFarmaco = copia.unidadFarmaco
            Me.izquierdaDerecha = copia.izquierdaDerecha
            Me.fechaEmision = copia.fechaEmision
            Me.varchar = copia.varchar
            Me.observacion = copia.observacion
            Me.dspsnStckStma = copia.dspsnStckStma
            Me.dosisUnitaria = copia.dosisUnitaria
            Me.orden = copia.orden
            Me.via = copia.via
            Me.comentario = copia.comentario
        End Sub
    End Class
End NameSpace