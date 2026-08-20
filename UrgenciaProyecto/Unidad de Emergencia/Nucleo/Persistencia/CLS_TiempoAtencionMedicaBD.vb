Public Class CLS_TiempoAtencionMedicaBD
    Private horaAtencionBD As String
    Private fechaAtencionBD As String
    Private fechaDigitBD As String
    Private usuarioDigitBD As String
  
    Sub New(registro As SqlClient.SqlDataReader)
        horaAtencionBD = registro("HoraAtencion")
        fechaAtencionBD = registro("FechaAtencion")
        fechaDigitBD = registro("FechaDigitacion")
        usuarioDigitBD = registro("UsuarioDigitacion")
    End Sub
    Public Property obtHoraAtencionBD() As String
        Get
            Return horaAtencionBD
        End Get
        Set(value As String)
            horaAtencionBD = value
        End Set
    End Property
    Public Property obtFechaAtencionBD() As String
        Get
            Return fechaAtencionBD
        End Get
        Set(value As String)
            fechaAtencionBD = value
        End Set
    End Property
    Public Property obtFechaDigitBD() As String
        Get
            Return fechaDigitBD
        End Get
        Set(value As String)
            fechaDigitBD = value
        End Set
    End Property
    Public Property obtUsuarioDigitBD() As String
        Get
            Return usuarioDigitBD
        End Get
        Set(value As String)
            usuarioDigitBD = value
        End Set
    End Property
   
End Class
