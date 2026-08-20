Public Class CLS_TiempoBD
    Private _fecha As Date
    Private _hora As Date
    Sub New(ByVal registro As SqlClient.SqlDataReader)
        Try
            _fecha = registro("Fld_FechaHoy")
            _hora = registro("Fld_HoraHoy")
        Catch ex As Exception

        End Try
    End Sub
    Property getFechaBD()
        Get
            Return _fecha
        End Get
        Set(ByVal value)

        End Set
    End Property
    Property getHoraBD()
        Get
            Return _hora
        End Get
        Set(ByVal value)

        End Set
    End Property
End Class
