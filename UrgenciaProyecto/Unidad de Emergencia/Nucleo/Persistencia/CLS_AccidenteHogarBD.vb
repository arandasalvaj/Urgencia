Public Class CLS_AccidenteHogarBD
    Inherits CLS_AccidenteBD
    Private descripcionAccBD As String
    Private lugarAccBD As String
    Private tipoAgresionAccBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        MyBase.New(registro)
        descripcionAccBD = registro("ACC_DescripcionAcc")
        lugarAccBD = registro("ACC_LugarAcc")
        tipoAgresionAccBD = registro("ACC_TipoAgresionAcc")
    End Sub

    Public Property obtDescripcionAcc() As String
        Get
            Return descripcionAccBD
        End Get
        Set(value As String)
            descripcionAccBD = value
        End Set
    End Property

    Public Property obtLugarAccBD() As String
        Get
            Return lugarAccBD
        End Get
        Set(value As String)
            lugarAccBD = value
        End Set
    End Property

    Public Property obtTipoAgresionAccBD() As String
        Get
            Return tipoAgresionAccBD
        End Get
        Set(value As String)
            tipoAgresionAccBD = value
        End Set
    End Property
End Class
