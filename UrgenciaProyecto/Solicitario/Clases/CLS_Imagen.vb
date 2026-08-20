Public Class CLS_Imagen


    Private _tipo As String
    Public Property tipo() As String
        Get
            Return _tipo
        End Get
        Set(ByVal value As String)
            _tipo = value
        End Set
    End Property


    Private _numeroPaciente As Double
    Public Property numeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    Private _codigoServicio As String
    Public Property codigoServicio() As String
        Get
            Return _codigoServicio
        End Get
        Set(ByVal value As String)
            _codigoServicio = value
        End Set
    End Property

    Private _rutProfesional As String
    Public Property rutProfesional() As String
        Get
            Return _rutProfesional
        End Get
        Set(ByVal value As String)
            _rutProfesional = value
        End Set
    End Property

    Private _fecha As DateTime
    Public Property fecha() As DateTime
        Get
            Return _fecha
        End Get
        Set(ByVal value As DateTime)
            _fecha = value
        End Set
    End Property

    Private _nombreProfesional As String
    Public Property nombreProfesional() As String
        Get
            Return _nombreProfesional
        End Get
        Set(ByVal value As String)
            _nombreProfesional = value
        End Set
    End Property

    Private _archivo As String
    Public Property archivo() As String
        Get
            Return _archivo
        End Get
        Set(ByVal value As String)
            _archivo = value
        End Set
    End Property

    Private _nombreServicio As String
    Public Property nombreServicio() As String
        Get
            Return _nombreServicio
        End Get
        Set(ByVal value As String)
            _nombreServicio = value
        End Set
    End Property

    Private _nombreArchivo As String
    Public Property nombreArchivo() As String
        Get
            Return _nombreArchivo
        End Get
        Set(ByVal value As String)
            _nombreArchivo = value
        End Set
    End Property

    Public Sub New(ByVal numeroPaciente As Double, ByVal codigoServicio As String, ByVal rutProfesional As String, _
                   ByVal fecha As DateTime, ByVal archivo As String, ByVal nombreProfesional As String, _
                   ByVal nombreServicio As String, ByVal nombreArchivo As String)
        Me.numeroPaciente = numeroPaciente
        Me.codigoServicio = codigoServicio
        Me.rutProfesional = rutProfesional
        Me.fecha = fecha
        Me.archivo = archivo
        Me.nombreProfesional = nombreProfesional
        Me.nombreServicio = nombreServicio
        Me.nombreArchivo = nombreArchivo
    End Sub

    Public Sub New(ByVal lector As SqlClient.SqlDataReader)
        Me.numeroPaciente = lector("numeroPaciente")
        Me.codigoServicio = lector("servicio")
        Me.rutProfesional = lector("profesional")
        Me.fecha = lector("fecha")
        Me.archivo = lector("archivo")
        Me.nombreProfesional = lector("NombreProf")
        Me.nombreServicio = lector("NombreServicio")
        Me.nombreArchivo = lector("nombreArchivo")
    End Sub

    Public Sub New(ByVal imagen As CLS_Imagen)
        Me.numeroPaciente = imagen.numeroPaciente
        Me.codigoServicio = imagen.codigoServicio
        Me.rutProfesional = imagen.rutProfesional
        Me.fecha = imagen.fecha
        Me.archivo = imagen.archivo
        Me.nombreProfesional = imagen.nombreProfesional
        Me.nombreServicio = imagen.nombreServicio
        Me.nombreArchivo = imagen.nombreArchivo
    End Sub
End Class
