Public Class CLS_RptCitacion
    Inherits CLS_Reporte
    Private _numPaciente As Integer
    Private _numEstadia As Integer

    Public Sub New(var_nombre As String, numPaciente As Integer, numEstadia As Integer)
        MyBase.New(var_nombre)
        _numPaciente = numPaciente
        _numEstadia = numEstadia
    End Sub
    ReadOnly Property getNumPaciente() As Integer
        Get
            Return _numPaciente
        End Get
    End Property
    ReadOnly Property getNumEstadia() As Integer
        Get
            Return _numEstadia
        End Get
    End Property
End Class
