Option Strict Off
Option Explicit On
Public Class CLS_Paciente
    '   *****************************************************
    '   *  Creado           :   19 de Enero del 2004        *
    '   *  Modificado       :    Mayo del 2004              *
    '   *  Autor            :   Claudio Salvatierra         *
    '   *                                                   *
    '   *****************************************************
    'declaracion de variables
    Public numero As Double
    Public ficha As Double
    Public rut As String
    Public paterno As String
    Public materno As String
    Public nombre As String
    Public tipoNC As String
    Public fDigitacion As String
    Public fAsignacion As String
    Public diasEspera As Short
    Public observacion As String
    Public FNacim As Date
    Public calle As String
    Public fono As String
    Public sexo As String
    Public prevision As String
    Public estadCivil As String
    Public tramo As String
    Private ClsRegion As String
    Private comuna As String
    Private ClsCiudad As String
    Private celular As String
    Public edad As Double
    Private montoata As Double
    Private montoatc As Double
    Private cotizante As String
    Private uedad As String
    Private _ambito As String
    Private _rutProfInterno As String
    Private _codServicio As String
    Private _codProcedencia As String
    Private _numeroCuenta As Double
    Private _numeroEstadia As Double
    Private _fechaRecepcion As String
    Private _conItemPresu As String
    Private _direccion As String
    Private _nombreRegion As String
    Private _nombreComuna As String
    Private _nombreCiudad As String
    Private _numeroFormulario As String
    Private _antecedentesClinicos As CLS_AntecedenteClinicos
    Private _diagnostico As CLS_Diagnostico
    Public muerto As Boolean
    ' Agregado por SSP 30-06-2015
    Public nombreCompleto As String
    Property NombreSocial As String
    Property EsTransexual As Boolean

    'Agregado constructor vacio para instanciar clase
    Public Sub New()
    End Sub

    Public Function mereceTimbre() As Integer
        If interfaz.getMereceTimbre(Me.numero, interfaz.getNow) Then
            Return 1
        Else
            Return 0
        End If
    End Function

    'constructor
    Public Sub New(ByVal pacBD As CLS_PacienteBD)
        numero = pacBD.obtNumeroPacienteBD
        ficha = pacBD.obtNumeroFichaBD
        rut = pacBD.obtRutPacienteBD
        paterno = pacBD.obtApellidoPaternoBD
        materno = pacBD.obtApellidoMaternoBD
        nombre = pacBD.obtNombrePacienteBD
        FNacim = pacBD.obtFechaNacimientoBD
        calle = pacBD.obtDireccionPacienteBD
        fono = pacBD.obtTelefonoPacienteBD
        sexo = pacBD.obtSexoPacienteBD
        prevision = pacBD.obtPrevisionPacienteBD
        estadCivil = pacBD.obtEstadoCivilPacienteBD
        tramo = pacBD.obtTramoPacienteBD
        ClsRegion = pacBD.obtRegionBD
        comuna = pacBD.obtComunaBD
        ClsCiudad = pacBD.obtCiudadBD
        celular = pacBD.obtCelularBD
        edad = pacBD.obtEdadBD
        montoata = pacBD.obtMontoataBD
        montoatc = pacBD.obtMontoatcBD
        'uedad = pacBD.getUnidadEdad
        _ambito = pacBD.getAmbitoBD
        _rutProfInterno = pacBD.getRutProfesionalInternoBD
        _codServicio = pacBD.getCodigoServicioBD
        _codProcedencia = pacBD.getCodigoProcedenciaBD
        _numeroCuenta = pacBD.getNumeroCuentaBD
        _numeroEstadia = pacBD.getNumeroEstadiaBD
        _fechaRecepcion = pacBD.getfechaRecepcionBD
        _conItemPresu = pacBD.getConItemPresuBD
        _direccion = pacBD.getDireccionBD
        _nombreRegion = pacBD.getNombreRegionBD
        _nombreComuna = pacBD.getNombreComunaBD
        _nombreCiudad = pacBD.getNombreCiudadBD
        muerto = pacBD.muerto
        If (pacBD.EsTransexual) Then
            nombre = pacBD.NombreSocial
        End If
    End Sub

    'Agregado por SSP 30-06-2015
    Public Property Property_NombrePaciente() As String
        Get
            Return Me.nombreCompleto
        End Get
        Set(ByVal value As String)
            Me.nombreCompleto = value
        End Set
    End Property

    Public Property Property_Rut() As String
        Get
            Return Me.rut
        End Get
        Set(ByVal value As String)
            Me.rut = value
        End Set
    End Property

    Public ReadOnly Property obtEstadoCivilPaciente() As String
        Get
            obtEstadoCivilPaciente = estadCivil
        End Get
    End Property
    Public Property obtNumeroPaciente() As Double
        Get
            Return numero
        End Get
        Set(ByVal value As Double)
            numero = value
        End Set
    End Property
    Public ReadOnly Property obtNumeroFicha() As Double
        Get
            obtNumeroFicha = ficha
        End Get
    End Property

    Public ReadOnly Property obtRutPaciente() As String
        Get
            obtRutPaciente = rut
        End Get
    End Property

    Public ReadOnly Property obtApellidoPaterno() As String
        Get
            obtApellidoPaterno = paterno
        End Get
    End Property

    Public ReadOnly Property obtApellidoMaterno() As String
        Get
            obtApellidoMaterno = materno
        End Get
    End Property
    Public ReadOnly Property obtNombrePaciente() As String
        Get
            obtNombrePaciente = nombre
        End Get
    End Property
    Public ReadOnly Property getNombreCompleto() As String
        Get
            Return nombre + " " + paterno + " " + materno
        End Get
    End Property

    Public ReadOnly Property obtFechaNacimiento() As Date
        Get
            obtFechaNacimiento = FNacim
        End Get
    End Property
    Public ReadOnly Property obtDireccionPaciente() As String
        Get
            obtDireccionPaciente = calle
        End Get
    End Property
    Public ReadOnly Property obtTelefonoPaciente() As String
        Get
            obtTelefonoPaciente = fono
        End Get
    End Property
    ReadOnly Property obtSexoPaciente() As String
        Get
            Return sexo
        End Get
    End Property
    Public ReadOnly Property obtPrevisionPaciente() As String
        Get
            obtPrevisionPaciente = prevision
        End Get
    End Property
    Public ReadOnly Property obtTramoPaciente() As String
        Get
            Return tramo
        End Get
    End Property
    Public ReadOnly Property obtCiudad() As String
        Get
            obtCiudad = ClsCiudad
        End Get
    End Property
    Public ReadOnly Property obtRegion() As String
        Get
            obtRegion = ClsRegion
        End Get
    End Property
    Public ReadOnly Property obtComuna() As String
        Get
            obtComuna = comuna
        End Get
    End Property
    Public ReadOnly Property obtCelular() As String
        Get
            obtCelular = celular
        End Get
    End Property
    Public ReadOnly Property obtEdad() As Double
        Get
            obtEdad = edad
        End Get
    End Property
    ReadOnly Property getEdadUnidad() As String
        Get
            Return uedad
        End Get
    End Property
    Public ReadOnly Property obtMontoata() As Double
        Get
            obtMontoata = montoata
        End Get
    End Property
    Public ReadOnly Property obtMontoatc() As Double
        Get
            obtMontoatc = montoatc
        End Get
    End Property
    Public ReadOnly Property obtCotizante() As String
        Get
            obtCotizante = cotizante
        End Get
    End Property
    ReadOnly Property getAmbito()
        Get
            Return _ambito
        End Get
    End Property
    ReadOnly Property getRutPrfesionalInterno()
        Get
            Return _rutProfInterno
        End Get
    End Property
    ReadOnly Property getCodigoServicio()
        Get
            Return _codServicio
        End Get
    End Property
    ReadOnly Property getCodigoProcedencia()
        Get
            Return _codProcedencia
        End Get
    End Property
    Property getNumeroCuenta() As Double
        Get
            Return _numeroCuenta
        End Get
        Set(ByVal value As Double)
            _numeroCuenta = value
        End Set
    End Property
    Property getNumeroEstadia() As Double
        Get
            Return _numeroEstadia
        End Get
        Set(ByVal value As Double)
            _numeroEstadia = value
        End Set
    End Property
    ReadOnly Property getFechaRecepcion() As String
        Get
            Return _fechaRecepcion
        End Get
    End Property
    ReadOnly Property getConItemPresu() As String
        Get
            Return _conItemPresu
        End Get
    End Property
    ReadOnly Property getDireccion() As String
        Get
            Return _direccion
        End Get
    End Property
    ReadOnly Property getNombreRegion() As String
        Get
            Return _nombreRegion
        End Get
    End Property
    ReadOnly Property getNombreComuna() As String
        Get
            Return _nombreComuna
        End Get
    End Property
    ReadOnly Property getNombreCiudad() As String
        Get
            Return _nombreCiudad
        End Get
    End Property
    Property antecedentesClinicos() As CLS_AntecedenteClinicos
        Get
            Return _antecedentesClinicos
        End Get
        Set(ByVal value As CLS_AntecedenteClinicos)
            _antecedentesClinicos = value
        End Set
    End Property

    Property getNumeroFormulario() As String
        Get
            Return _numeroFormulario
        End Get
        Set(ByVal value As String)
            _numeroFormulario = value
        End Set
    End Property
    ReadOnly Property getPrevisionCompleta() As String
        Get
            Select Case prevision
                Case "F"
                    Return "FONASA " + tramo
                Case "I"
                    Return "ISAPRE " + tramo
                Case "P"
                    Return "PARTICULAR"
                Case Else
                    Return prevision + " " + tramo
            End Select

        End Get
    End Property

    Public Function getDiagnostico() As String
        _diagnostico = interfaz.getDiagnosticoAsociado(Me.obtNumeroPaciente, _rutProfInterno, _codServicio)
        Return _diagnostico.getDes_diagnos
    End Function
End Class