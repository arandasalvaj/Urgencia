Public Class CLS_Registro
    Private correlativo As Long
    Private fecha As String
    Private hora As String
    Private registro As String
    Private profesional As String
    Private profesionalProgramacion As String

    Public Enum tipoRegistro
        signosvitales
        diagnostico
        examenlab
        examenrad
        tratamiento
        procedimiento
        farmaco
    End Enum

    Public Sub New(registroBD As CLS_RegistroBD)
        correlativo = registroBD.obtCorrelativoBD
        fecha = registroBD.obtFechaBD
        hora = registroBD.obtHoraBD
        registro = registroBD.obtRegistroBD
        profesional = registroBD.obtProfesionalBD
        profesionalProgramacion = registroBD.obtProfesionalProgramacion
    End Sub

    Public Property obtCorrelativo() As Long
        Get
            Return correlativo
        End Get
        Set(value As Long)
            correlativo = value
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

    Public Property obtRegistro() As String
        Get
            Return registro
        End Get
        Set(value As String)
            registro = value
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

    Public Property obtProfesionalProgramacion() As String
        Get
            Return profesionalProgramacion
        End Get
        Set(value As String)
            profesionalProgramacion = value
        End Set
    End Property

    Public Property tipoReg As tipoRegistro
End Class
