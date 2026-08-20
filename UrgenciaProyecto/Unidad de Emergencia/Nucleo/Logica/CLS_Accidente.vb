Public Class CLS_Accidente
    Private nroAccidente As Long
    'Private claseAccidente As String
    Private fechaAccidente As String
    Private horaAccidente As String

    Sub New(accidenteBD As CLS_AccidenteBD)
        nroAccidente = accidenteBD.obtNroAccidenteBD
        'claseAccidente = accidenteBD.obtClaseAccidenteBD
        fechaAccidente = accidenteBD.obtFechaAccidenteBD
        horaAccidente = accidenteBD.obtHoraAccidenteBD
    End Sub

    Public Property obtNroAccidente() As Long
        Get
            Return nroAccidente
        End Get
        Set(value As Long)
            nroAccidente = value
        End Set
    End Property

    'Public Property obtClaseAccidente() As String
    'Get
    'Return claseAccidente
    'End Get
    'Set(ByVal value As String)
    'claseAccidente = value
    'End Set
    'End Property

    Public Property obtFechaAccidente() As String
        Get
            Return fechaAccidente
        End Get
        Set(value As String)
            fechaAccidente = value
        End Set
    End Property

    Public Property obtHoraAccidente() As String
        Get
            Return horaAccidente
        End Get
        Set(value As String)
            horaAccidente = value
        End Set
    End Property
End Class
