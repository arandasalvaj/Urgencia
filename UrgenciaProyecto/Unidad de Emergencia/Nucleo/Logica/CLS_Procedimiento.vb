Public Class CLS_Procedimiento
    Private numero As Integer
    Private fecha As String
    Private hora As String
    Private codProcedimiento As String
    Private procedimiento As String
    Private rutProfesional As String
    Private profesional As String
    Private cantidad As Integer
    Private observacion As String

    Public Enum tipoProcedimiento
        signosvitales
        diagnostico
        examenlab
        examenrad
        tratamiento
        procedimiento
        farmaco
    End Enum

    Public Sub New(procedimientoBD As CLS_ProcedimientoBD)
        numero = procedimientoBD.obtNumeroBD
        fecha = procedimientoBD.obtFechaBD
        hora = procedimientoBD.obtHoraBD
        codProcedimiento = procedimientoBD.obtCodProcedimientoBD
        procedimiento = procedimientoBD.obtProcedimientoBD
        rutProfesional = procedimientoBD.obtRutProfesionalBD
        profesional = procedimientoBD.obtProfesionalBD
        cantidad = procedimientoBD.obtCantidadBD
        observacion = procedimientoBD.obtObservacionBD
    End Sub

    Public Property obtNumero() As Integer
        Get
            Return numero
        End Get
        Set(value As Integer)
            numero = value
        End Set
    End Property

    Public Property obtFecha() As String
        Get
            Return fecha
        End Get
        Set(value As String)
            fecha = value
        End Set
    End Property

    Public Property obtHora() As String
        Get
            Return hora
        End Get
        Set(value As String)
            hora = value
        End Set
    End Property

    Public Property obtCodProcedimiento() As String
        Get
            Return codProcedimiento
        End Get
        Set(value As String)
            codProcedimiento = value
        End Set
    End Property

    Public Property obtProcedimiento() As String
        Get
            Return procedimiento
        End Get
        Set(value As String)
            procedimiento = value
        End Set
    End Property

    Public Property obtRutProfesional() As String
        Get
            Return rutProfesional
        End Get
        Set(value As String)
            rutProfesional = value
        End Set
    End Property

    Public Property obtProfesional() As String
        Get
            Return profesional
        End Get
        Set(value As String)
            profesional = value
        End Set
    End Property

    Public Property obtCantidad() As Integer
        Get
            Return cantidad
        End Get
        Set(value As Integer)
            cantidad = value
        End Set
    End Property

    Public Property obtObservacion() As String
        Get
            Return observacion
        End Get
        Set(value As String)
            observacion = value
        End Set
    End Property

    Public Property tipoProc As tipoProcedimiento
End Class
