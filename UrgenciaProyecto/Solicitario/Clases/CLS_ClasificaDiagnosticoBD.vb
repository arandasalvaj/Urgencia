Public Class CLS_ClasificaDiagnosticoBD
    Private _codDiagnostico As String
    Private _descripcionDiagnos As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _codDiagnostico = registro("HCE_Codigo")
        _descripcionDiagnos = registro("HCE_Descrip")
    End Sub
    ReadOnly Property getCodDiagnosticoBD() As Integer
        Get
            Return _codDiagnostico
        End Get
    End Property
    ReadOnly Property getDescripcionDiagnosticoBD() As String
        Get
            Return _descripcionDiagnos
        End Get
    End Property
End Class
