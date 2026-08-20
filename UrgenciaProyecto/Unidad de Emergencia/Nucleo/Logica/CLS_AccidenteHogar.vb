Public Class CLS_AccidenteHogar
    Inherits CLS_Accidente
    Private descripcionAcc As String
    Private lugarAcc As String
    Private tipoAgresionAcc As String

    Sub New(accidenteHogarBD As CLS_AccidenteHogarBD)
        MyBase.New(accidenteHogarBD)
        descripcionAcc = accidenteHogarBD.obtDescripcionAcc
        lugarAcc = accidenteHogarBD.obtLugarAccBD
        tipoAgresionAcc = accidenteHogarBD.obtTipoAgresionAccBD
    End Sub

    Public Property obtDescripcionAcc() As String
        Get
            Return descripcionAcc
        End Get
        Set(value As String)
            descripcionAcc = value
        End Set
    End Property

    Public Property obtLugarAcc() As String
        Get
            Return lugarAcc
        End Get
        Set(value As String)
            lugarAcc = value
        End Set
    End Property

    Public Property obtTipoAgresionAcc() As String
        Get
            Return tipoAgresionAcc
        End Get
        Set(value As String)
            tipoAgresionAcc = value
        End Set
    End Property
End Class
