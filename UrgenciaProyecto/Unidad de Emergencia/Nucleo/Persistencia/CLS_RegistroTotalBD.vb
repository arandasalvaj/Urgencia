Public Class CLS_RegistroTotalBD
    Private tiporegBD As String
    Private correlativoBD As Integer
    Private fechaBD As String
    Private horaBD As String
    Private registroBD As String
    Private profesionalBD As String
    Private solicitudBD As String
    Private noRealizadoBD As String

    Public Sub New(registro As SqlClient.SqlDataReader)
        tiporegBD = registro("TIPO")
        correlativoBD = registro("RPA_REG_Numero")
        fechaBD = registro("RPA_REG_Fecha")
        horaBD = registro("RPA_REG_Hora")
        registroBD = registro("RPA_REG_Registro")
        profesionalBD = registro("RPA_REG_Profesional")
        solicitudBD = registro("SOLICITUD")
        noRealizadoBD = If(existeNombreColumna(registro, "RPA_REG_NoRealizado"), registro("RPA_REG_NoRealizado"), "")
    End Sub
    Public Property obtTipoRegBD() As String
        Get
            Return tiporegBD
        End Get
        Set(value As String)
            tiporegBD = value
        End Set
    End Property
    Public Property obtCorrelativoBD() As Integer
        Get
            Return correlativoBD
        End Get
        Set(value As Integer)
            correlativoBD = value
        End Set
    End Property

    Public Property obtFechaBD() As String
        Get
            Return fechaBD
        End Get
        Set(value As String)
            fechaBD = value
        End Set
    End Property

    Public Property obtHoraBD() As String
        Get
            Return horaBD
        End Get
        Set(value As String)
            horaBD = value
        End Set
    End Property

    Public Property obtRegistroBD() As String
        Get
            Return registroBD
        End Get
        Set(value As String)
            registroBD = value
        End Set
    End Property

    Public Property obtProfesionalBD() As String
        Get
            Return profesionalBD
        End Get
        Set(value As String)
            profesionalBD = value
        End Set
    End Property
    Public Property obtSolicitudBD() As String
        Get
            Return solicitudBD
        End Get
        Set(value As String)
            solicitudBD = value
        End Set
    End Property

    Public Property obtNoRealizadoBD() As String
        Get
            Return noRealizadoBD
        End Get
        Set(value As String)
            noRealizadoBD = value
        End Set
    End Property

    Private Function existeNombreColumna(data As SqlClient.SqlDataReader, nombreColumna As String) As Boolean
        Dim existeColumna As Boolean = False
        If (data.FieldCount > 0) Then
            For i = 1 To data.FieldCount
                Debug.Print($" NOMBRE EN BD {data.GetName(i - 1).ToLower()}")
                If (data.GetName(i - 1).ToLower() = nombreColumna.ToLower().Trim()) Then
                    Dim valor As String = data(i - 1).ToString()
                    existeColumna = True
                    Exit For
                End If
            Next
        Else
        End If
        existeNombreColumna = existeColumna
    End Function
End Class
