Public Class CLS_ClasificaDiagnostico
    Private _codDiagnostico As String
    Private _descripcionDiagnos As String
    Public Sub New(ByVal _clsDiagnost As CLS_ClasificaDiagnosticoBD)
        _codDiagnostico = _clsDiagnost.getCodDiagnosticoBD
        _descripcionDiagnos = _clsDiagnost.getDescripcionDiagnosticoBD
    End Sub
    ReadOnly Property getCodGrupoS() As Integer
        Get
            Return _codDiagnostico
        End Get
    End Property
    ReadOnly Property getDescripcionGrupoS() As String
        Get
            Return _descripcionDiagnos
        End Get
    End Property


    Public Overrides Function ToString() As String
        Return _descripcionDiagnos
    End Function
End Class
