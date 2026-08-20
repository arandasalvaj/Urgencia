Public Class CLS_RegistroBD
    Private correlativoBD As Long
    Private fechaBD As String
    Private horaBD As String
    Private registroBD As String
    Private profesionalBD As String
    Private profesionalProgramacionBD As String

    Public Enum tipoRegistroBD
        signosvitales
        diagnostico
        examenlab
        examenrad
        tratamiento
        procedimiento
        farmaco
    End Enum

    Public Sub New(registro As SqlClient.SqlDataReader)
        correlativoBD = Convert.ToInt64(registro("RPA_REG_Numero"))
        fechaBD = registro("RPA_REG_Fecha")
        horaBD = registro("RPA_REG_Hora")
        registroBD = registro("RPA_REG_Registro")
        profesionalBD = registro("RPA_REG_Profesional")
        profesionalProgramacionBD = If(existeNombreColumna(registro, "RPA_REG_ProfesionalProgramacion"), registro("RPA_REG_ProfesionalProgramacion"), "")
    End Sub

    Public Property obtCorrelativoBD() As Long
        Get
            Return correlativoBD
        End Get
        Set(value As Long)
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

    Public Property obtProfesionalProgramacion() As String
        Get
            Return profesionalProgramacionBD
        End Get
        Set(ByVal value As String)
            profesionalProgramacionBD = value
        End Set
    End Property

    Public Property tipoRegBD As tipoRegistroBD

    Private Function existeNombreColumna(data As SqlClient.SqlDataReader, nombreColumna As String) As Boolean
        Dim existeColumna As Boolean = False
        If (data.FieldCount > 0) Then
            For i = 1 To data.FieldCount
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
