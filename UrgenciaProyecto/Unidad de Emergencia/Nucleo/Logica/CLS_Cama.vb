Public Class CLS_Cama
    Private _descripcion As String
    Private _codigo As String
    Private _estado As String
    Private _folio As String
    Private _eshosp As String
    Private _HoursDifference As Integer

    Sub New(registro As SqlClient.SqlDataReader)
        Try
            _descripcion = registro("SER_OBJ_Descripcio")
            _codigo = registro("SER_OBJ_Codigo")
            _estado = registro("SER_OBJ_Estado")
            _eshosp = registro("URG_Hospitalizado")
            _HoursDifference = registro("HoursDifference")
        Catch ex As Exception

        End Try
    End Sub
    Property get_folio()
        Get
            Return _folio
        End Get
        Set(value)
            _folio = value
        End Set
    End Property
    Property get_estado()
        Get
            Return _estado
        End Get
        Set(value)
            _estado = value
        End Set
    End Property
    Property get_codigo()
        Get
            Return _codigo
        End Get
        Set(value)
            _codigo = value
        End Set
    End Property
    Property get_descripcion()
        Get
            Return _descripcion
        End Get
        Set(value)
            _descripcion = value
        End Set
    End Property
    Property get_eshosp()
        Get
            Return _eshosp
        End Get
        Set(value)
            _eshosp = value
        End Set
    End Property
    Property get_hoursDifference()
        Get
            Return _HoursDifference
        End Get
        Set(value)
            _HoursDifference = value
        End Set
    End Property
End Class
