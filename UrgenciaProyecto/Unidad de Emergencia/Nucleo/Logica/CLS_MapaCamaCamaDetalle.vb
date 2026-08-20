Public Class CLS_MapaCamaCamaDetalle

    Private _ocupada As String
    Public Property ocupada() As String
        Get
            Return _ocupada
        End Get
        Set(value As String)
            _ocupada = value
        End Set
    End Property

    Private _categoria As String
    Public Property categoria() As String
        Get
            Return _categoria
        End Get
        Set(value As String)
            _categoria = value
        End Set
    End Property

    Private _especialidad As String
    Public Property especialidad() As String
        Get
            Return _especialidad
        End Get
        Set(value As String)
            _especialidad = value
        End Set
    End Property

    Private _especialidadTexto As String
    Public Property especialidadTexto() As String
        Get
            Return _especialidadTexto
        End Get
        Set(value As String)
            _especialidadTexto = value
        End Set
    End Property

    Private _objUbicacion As String
    Public Property objUbicacion() As String
        Get
            Return _objUbicacion
        End Get
        Set(value As String)
            _objUbicacion = value
        End Set
    End Property

    Private _lugUbicacion As String
    Public Property lugUbicacion() As String
        Get
            Return _lugUbicacion
        End Get
        Set(value As String)
            _lugUbicacion = value
        End Set
    End Property

    Private _codigoServicio As String
    Public Property codigoServicio() As String
        Get
            Return _codigoServicio
        End Get
        Set(value As String)
            _codigoServicio = value
        End Set
    End Property

    Private _codigoServicioTexto As String
    Public Property codigoServicioTexto() As String
        Get
            Return _codigoServicioTexto
        End Get
        Set(value As String)
            _codigoServicioTexto = value
        End Set
    End Property

    Private _codigo As String
    Public Property codigo() As String
        Get
            Return _codigo
        End Get
        Set(value As String)
            _codigo = value
        End Set
    End Property

    Private _descripcion As String
    Public Property descripcion() As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Private _superNumerada As String
    Public Property superNumerada() As String
        Get
            Return _superNumerada
        End Get
        Set(value As String)
            _superNumerada = value
        End Set
    End Property

    Private _sexo As String
    Public Property sexo() As String
        Get
            Return _sexo
        End Get
        Set(value As String)
            _sexo = value
        End Set
    End Property

    Private _categorizacionIngreso As String
    Public Property categorizacionIngreso() As String
        Get
            Return _categorizacionIngreso
        End Get
        Set(value As String)
            _categorizacionIngreso = value
        End Set
    End Property

    Public Sub New(ocupada As String, categoria As String, especialidad As String, _
        especialidadTexto As String, objUbicacion As String, _
        lugUbicacion As String, codigoServicio As String, codigoServicioTexto As String, _
        codigo As String, descripcion As String, superNumerada As String, _
        sexo As String, categorizacionIngreso As String)

        Me._ocupada = ocupada
        Me.categoria = categoria
        Me.especialidad = especialidad
        Me.especialidadTexto = especialidadTexto
        Me.objUbicacion = objUbicacion
        Me.lugUbicacion = lugUbicacion
        Me.codigoServicio = codigoServicio
        Me.codigoServicioTexto = codigoServicioTexto
        Me.codigo = codigo
        Me.descripcion = descripcion
        Me.superNumerada = superNumerada
        Me.sexo = sexo
        Me.categorizacionIngreso = categorizacionIngreso
    End Sub
End Class
