Public Class CLS_DatosPacEsiSinRut
    Private numForm As String
    Private boxAtencion As String
    Private numPaciente As Integer
    Private categorizacion As String
    Private definicion As String

    Sub New(datos As CLS_DatosPacEsiSinRutBD)
        numForm = datos.obtNumFormBD
        numPaciente = datos.obtNumPacienteBD
        categorizacion = datos.obtCategorizacionBD
        boxAtencion = datos.obtBoxAtencionBD
        definicion = datos.obtDefinicionBD
    End Sub
    Public Property obtNumForm() As String
        Get
            Return numForm
        End Get
        Set(value As String)
            numForm = value
        End Set
    End Property
    Public Property obtNumPaciente As Integer
        Get
            Return numPaciente
        End Get
        Set(value As Integer)
            numPaciente = value
        End Set
    End Property
    Public Property obtCategorizacion() As String
        Get
            Return categorizacion
        End Get
        Set(value As String)
            categorizacion = value
        End Set
    End Property
    Public Property obtBoxAtencion() As String
        Get
            Return boxAtencion
        End Get
        Set(value As String)
            boxAtencion = value
        End Set
    End Property
    Public Property obtDefinicion As String
        Get
            Return definicion
        End Get
        Set(value As String)
            definicion = value
        End Set
    End Property
End Class
