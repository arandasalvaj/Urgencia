Public Class CLS_ExamenesInterfaz
    Implements IComparable(Of CLS_ExamenesInterfaz)
    Private _codigoPrestacion As String
    Private _descripcionPrestacion As String

    Public Sub New(ByVal var_codigoPrestacion As String, ByVal var_descripcionPrestacion As String)
        _codigoPrestacion = var_codigoPrestacion
        _descripcionPrestacion = var_descripcionPrestacion
    End Sub

    ReadOnly Property getCodigoPrestacion() As String
        Get
            Return _codigoPrestacion
        End Get
    End Property
    ReadOnly Property getDescripcionPrestacion() As String
        Get
            Return _descripcionPrestacion
        End Get
    End Property
    Public Function CompareTo(ByVal lista As CLS_ExamenesInterfaz) As Integer Implements IComparable(Of CLS_ExamenesInterfaz).CompareTo
        Return Me._descripcionPrestacion.CompareTo(lista.getDescripcionPrestacion)
    End Function
End Class
