Public Class CLS_AccidenteBD
    Private nroAccidenteBD As Long
    'Private claseAccidenteBD As String
    Private fechaAccidenteBD As String
    Private horaAccidenteBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        nroAccidenteBD = registro("ACC_NroAccidente")
        'claseAccidenteBD = registro("ACC_ClaseAccidente")
        fechaAccidenteBD = registro("ACC_FechaAccidente")
        horaAccidenteBD = registro("ACC_HoraAccidente")
    End Sub

    Public Property obtNroAccidenteBD() As Long
        Get
            Return nroAccidenteBD
        End Get
        Set(value As Long)
            nroAccidenteBD = value
        End Set
    End Property

    'Public Property obtClaseAccidenteBD() As String
    'Get
    ' Return claseAccidenteBD
    'End Get
    'Set(ByVal value As String)
    'claseAccidenteBD = value
    ' End Set
    'End Property

    Public Property obtFechaAccidenteBD() As String
        Get
            Return fechaAccidenteBD
        End Get
        Set(value As String)
            fechaAccidenteBD = value
        End Set
    End Property

    Public Property obtHoraAccidenteBD() As String
        Get
            Return horaAccidenteBD
        End Get
        Set(value As String)
            horaAccidenteBD = value
        End Set
    End Property
End Class
