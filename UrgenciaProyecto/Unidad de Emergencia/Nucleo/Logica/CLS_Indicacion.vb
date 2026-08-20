Public Class CLS_Indicacion
    Private correlativo As Integer
    Private descripcion As String
    Private nroFormulario As String
    Private profesional As String
    Private estadoIndicacion As String
    Private fecha As String
    Private hora As String
    Public Sub New(registroBD As CLS_IndicacionBD)
        correlativo = registroBD.getCorrelativoBD
        descripcion = registroBD.getDescripcionBD
        nroFormulario = registroBD.getNroFormularioBD
        profesional = registroBD.getProfesionalBD
        estadoIndicacion = registroBD.getEstadoIndicacionBD
        fecha = registroBD.getFechaIndicacionBD
        hora = registroBD.getHoraIndicacionBD
    End Sub
    Public Property getCorrelativo As Integer
        Get
            Return correlativo
        End Get
        Set(value As Integer)
            correlativo = value
        End Set
    End Property

    Public Property getDescripcion As String
        Get
            Return descripcion
        End Get
        Set(value As String)
            descripcion = value
        End Set
    End Property

    Public Property getNroFormulario As String
        Get
            Return nroFormulario
        End Get
        Set(value As String)
            nroFormulario = value
        End Set
    End Property

    Public Property getProfesional As String
        Get
            Return profesional
        End Get
        Set(value As String)
            profesional = value
        End Set
    End Property

    Public Property getEstadoIndicacion As String
        Get
            Return estadoIndicacion
        End Get
        Set(value As String)
            estadoIndicacion = value
        End Set
    End Property

    Public Property getFechaIndicacion As String
        Get
            Return fecha
        End Get
        Set(value As String)
            fecha = value
        End Set
    End Property

    Public Property getHoraIndicacion As String
        Get
            Return hora
        End Get
        Set(value As String)
            hora = value
        End Set
    End Property
End Class
