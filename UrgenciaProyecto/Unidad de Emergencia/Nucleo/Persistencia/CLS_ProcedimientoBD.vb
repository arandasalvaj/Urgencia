Public Class CLS_ProcedimientoBD
    Private numeroBD As Integer
    Private fechaBD As String
    Private horaBD As String
    Private codProcedimientoBD As String
    Private procedimientoBD As String
    Private rutProfesionalBD As String
    Private profesionalBD As String
    Private cantidadBD As Integer
    Private observacionBD As String

    Public Enum tipoProcedimientoBD
        signosvitales
        diagnostico
        examenlab
        examenrad
        tratamiento
        procedimiento
        farmaco
    End Enum

    Public Sub New(registro As SqlClient.SqlDataReader)
        numeroBD = registro("RPA_PRO_Numero")
        fechaBD = registro("RPA_PRO_Fecha")
        horaBD = registro("RPA_PRO_Hora")
        codProcedimientoBD = registro("RPA_PRO_CodProcedimiento")
        procedimientoBD = registro("RPA_PRO_Procedimiento")
        rutProfesionalBD = registro("RPA_PRO_RutProfesional")
        profesionalBD = registro("RPA_PRO_Profesional")
        cantidadBD = registro("RPA_PRO_Cantidad")
        observacionBD = registro("RPA_PRO_Observacion")
    End Sub

    Public Property obtNumeroBD() As Integer
        Get
            Return numeroBD
        End Get
        Set(value As Integer)
            numeroBD = value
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

    Public Property obtCodProcedimientoBD() As String
        Get
            Return codProcedimientoBD
        End Get
        Set(value As String)
            codProcedimientoBD = value
        End Set
    End Property

    Public Property obtProcedimientoBD() As String
        Get
            Return procedimientoBD
        End Get
        Set(value As String)
            procedimientoBD = value
        End Set
    End Property

    Public Property obtRutProfesionalBD() As String
        Get
            Return rutProfesionalBD
        End Get
        Set(value As String)
            rutProfesionalBD = value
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

    Public Property obtCantidadBD() As Integer
        Get
            Return cantidadBD
        End Get
        Set(value As Integer)
            cantidadBD = value
        End Set
    End Property

    Public Property obtObservacionBD() As String
        Get
            Return observacionBD
        End Get
        Set(value As String)
            observacionBD = value
        End Set
    End Property

    Public Property tipoProcBD As tipoProcedimientoBD
End Class
