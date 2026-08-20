Public Class CLS_Tiempo
    Private _fecha As Date
    Private _hora As Date
    Private _fecompleta As DateTime
    Sub New(registro As SqlClient.SqlDataReader)
        Try
            _fecha = registro("Fld_FechaHoy")
            _hora = registro("Fld_HoraHoy")
            _fecompleta = registro("Fld_Fecha")
        Catch ex As Exception

        End Try
    End Sub

    Sub New(fecha As Date, hora As Date)
        Try
            _fecha = fecha
            _hora = hora
        Catch ex As Exception

        End Try
    End Sub
    ReadOnly Property getFecha()
        Get
            Return _fecha
        End Get

    End Property
    ReadOnly Property getHora()
        Get
            Return _hora
        End Get

    End Property

    Public Property getFeCompleta As Date
        Get
            Return _fecompleta
        End Get
        Set(value As Date)
            _fecompleta = value
        End Set
    End Property
End Class
