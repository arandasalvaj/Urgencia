Public Class CLS_TiempoAtencionMedica
    Private horaAtencion As String
    Private fechaAtencion As String
    Private fechaDigit As String
    Private usuarioDigit As String
    Sub New(tiempo As CLS_TiempoAtencionMedicaBD)
        horaAtencion = tiempo.obtHoraAtencionBD
        fechaAtencion = tiempo.obtFechaAtencionBD
        fechaDigit = tiempo.obtFechaDigitBD
        usuarioDigit = tiempo.obtUsuarioDigitBD
    End Sub
    Public Property obtHoraAtencion() As String
        Get
            Return horaAtencion
        End Get
        Set(value As String)
            horaAtencion = value
        End Set
    End Property
    Public Property obtFechaAtencion() As String
        Get
            Return fechaAtencion
        End Get
        Set(value As String)
            fechaAtencion = value
        End Set
    End Property
    Public Property obtFechaDigit() As String
        Get
            Return fechaDigit
        End Get
        Set(value As String)
            fechaDigit = value
        End Set
    End Property
    Public Property obtUsuarioDigit() As String
        Get
            Return usuarioDigit
        End Get
        Set(value As String)
            usuarioDigit = value
        End Set
    End Property
    
End Class
