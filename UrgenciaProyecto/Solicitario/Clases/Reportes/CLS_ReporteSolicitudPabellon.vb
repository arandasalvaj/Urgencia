Public Class CLS_ReporteSolicitudPabellon
    Inherits CLS_Reporte
    Private _numeroPaciente As Double
    Private _especialidad As String
    Private _rutMedico As String
    Private _fechaSolicitud As String
    Private _diagnostico As String

    Public Sub New(ByVal var_nombre As String, ByVal var_numeropaciente As Double, ByVal var_especialidad As String, ByVal var_rutMedico As String, ByVal var_fechaSolicitud As String, ByVal var_diagnostico As String) ', ByVal var_Ges As String)
        MyBase.New(var_nombre, "", "", "")
        _numeroPaciente = var_numeropaciente
        _especialidad = var_especialidad
        _rutMedico = var_rutMedico
        _fechaSolicitud = var_fechaSolicitud
        _diagnostico = var_diagnostico
    End Sub
    ReadOnly Property getdiagnostico() As String
        Get
            Return _diagnostico
        End Get
    End Property

    ReadOnly Property getnumeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
    End Property
    ReadOnly Property getespecialidad() As String
        Get
            Return _especialidad
        End Get
    End Property
    ReadOnly Property getrutMedico() As String
        Get
            Return _rutMedico
        End Get
    End Property
    ReadOnly Property getfechaSolicitud() As String
        Get
            Return _fechaSolicitud
        End Get
    End Property
End Class
