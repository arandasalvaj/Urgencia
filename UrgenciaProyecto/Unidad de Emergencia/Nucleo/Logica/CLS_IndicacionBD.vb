Public Class CLS_IndicacionBD
    Private correlativoBD As Integer
    Private descripcionBD As String
    Private nroFormularioBD As String
    Private profesionalBD As String
    Private estadoIndicacionBD As String
    Private fechaBD As String
    Private horaBD As String

    Public Sub New(registro As SqlClient.SqlDataReader)
        correlativoBD = registro("Correlativo")
        descripcionBD = registro("Descripcion")
        nroFormularioBD = registro("NroForDau")
        profesionalBD = registro("Profesional")
        estadoIndicacionBD = registro("Estado")
        fechaBD = registro("FechaIndicacion")
        horaBD = registro("HoraIndicacion")
    End Sub

    Public Property getCorrelativoBD As Integer
        Get
            Return correlativoBD
        End Get
        Set(value As Integer)
            correlativoBD = value
        End Set
    End Property

    Public Property getDescripcionBD As String
        Get
            Return descripcionBD
        End Get
        Set(value As String)
            descripcionBD = value
        End Set
    End Property

    Public Property getNroFormularioBD As String
        Get
            Return nroFormularioBD
        End Get
        Set(value As String)
            nroFormularioBD = value
        End Set
    End Property

    Public Property getProfesionalBD As String
        Get
            Return profesionalBD
        End Get
        Set(value As String)
            profesionalBD = value
        End Set
    End Property

    Public Property getEstadoIndicacionBD As String
        Get
            Return estadoIndicacionBD
        End Get
        Set(value As String)
            estadoIndicacionBD = value
        End Set
    End Property

    Public Property getFechaIndicacionBD As String
        Get
            Return fechaBD
        End Get
        Set(value As String)
            fechaBD = value
        End Set
    End Property

    Public Property getHoraIndicacionBD As String
        Get
            Return horaBD
        End Get
        Set(value As String)
            horaBD = value
        End Set
    End Property
End Class
