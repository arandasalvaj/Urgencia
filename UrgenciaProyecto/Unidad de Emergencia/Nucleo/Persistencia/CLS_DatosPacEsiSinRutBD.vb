Public Class CLS_DatosPacEsiSinRutBD
    Private numFormBD As String
    Private boxAtencionBD As String
    Private numPacienteBD As Integer
    Private categorizacionBD As String
    Private definicionBD As String
    Private _cLS_DatosPacEsiSinRutBD As CLS_DatosPacEsiSinRutBD

    Sub New(registro As SqlClient.SqlDataReader)
        numFormBD = registro("FORMULARIO")
        numPacienteBD = registro("PACNUMERO")
        categorizacionBD = registro("CATEGORIZACION")
        boxAtencionBD = registro("BOXATENCION")
        definicionBD = registro("DEFINICION")
    End Sub

    Sub New(cLS_DatosPacEsiSinRutBD As CLS_DatosPacEsiSinRutBD)
        ' TODO: Complete member initialization 
        _cLS_DatosPacEsiSinRutBD = cLS_DatosPacEsiSinRutBD
    End Sub

    Public Property obtNumFormBD() As String
        Get
            Return numFormBD
        End Get
        Set(value As String)
            numFormBD = value
        End Set
    End Property
    Public Property obtNumPacienteBD As Integer
        Get
            Return numPacienteBD
        End Get
        Set(value As Integer)
            numPacienteBD = value
        End Set
    End Property
    Public Property obtCategorizacionBD() As String
        Get
            Return categorizacionBD
        End Get
        Set(value As String)
            categorizacionBD = value
        End Set
    End Property
    Public Property obtBoxAtencionBD() As String
        Get
            Return boxAtencionBD
        End Get
        Set(value As String)
            boxAtencionBD = value
        End Set
    End Property
    Public Property obtDefinicionBD As String
        Get
            Return definicionBD
        End Get
        Set(value As String)
            definicionBD = value
        End Set
    End Property
  
End Class
