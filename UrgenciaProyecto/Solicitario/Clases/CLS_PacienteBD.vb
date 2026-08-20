Option Strict Off
Option Explicit On
Public Class CLS_PacienteBD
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
    Public FNacim As Date
    Public calle As String
    Public fono As String
    Public sexo As String
    Public prevision As String
    Public estadCivil As String
    Public tramo As String
    Public ClsRegion As String
    Public comuna As String
    Public ClsCiudad As String
    Public celular As String
    Public edad As Double
    Private uedad As String
    Public montoata As Double
    Public montoatc As Double
    Public cotizante As String
    Public fDigitacion As Date
    Private hDigitacion As String
    Private codigoRecepcionista As String
    Private formaPago As String
    Private covenio As String
    Private estadoCancelado As String
    Private descripcion As String
    Private _fRecepcion As String
    Private hRecepcion As Date
    Private _ambito As String
    Private _rutProfInterno As String
    Private _codServicio As String
    Private _codProcedencia As String
    Private _numeroCuenta As Double
    Private _numeroEstadia As Double
    Private _conItemPresu As String
    Private _direccion As String
    Private _nombreRegion As String
    Private _nombreComuna As String
    Private _nombreCiudad As String
    Private _numeroFormulario As String
    Public muerto As Boolean
    Property NombreSocial As String
    Property EsTransexual As Boolean
    'constructor
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        Try
            ficha = registro("PAC_CAR_NumerFicha")
            rut = registro("PAC_PAC_Rut")
            paterno = registro("PAC_PAC_ApellPater")
            materno = registro("PAC_PAC_ApellMater")
            nombre = registro("PAC_PAC_Nombre")
            FNacim = registro("PAC_PAC_FechaNacim")
            calle = registro("PAC_PAC_DireccionGralHabit")
            fono = registro("PAC_PAC_Fono")
            sexo = registro("PAC_PAC_Sexo")
            prevision = Trim(registro("PAC_PAC_Prevision"))
            estadCivil = Trim(registro("PAC_PAC_EstadCivil"))
            tramo = registro("PAC_PAC_TipoBenef")
            ClsRegion = registro("PAC_PAC_RegioHabit")
            comuna = registro("PAC_PAC_ComunHabit")
            ClsCiudad = registro("PAC_PAC_CiudaHabit")
            celular = registro("PAC_PAC_FonoMovil")
            edad = CDbl(registro("Edad"))
            'numero = registro("PAC_PAC_Numero")
            '_numeroCuenta = registro("ATC_CTA_Correlativo")
            '_numeroEstadia = registro("ATC_EST_Numero")
            '_conItemPresu = registro("RCA_ConItemPresu")
            _direccion = registro("PAC_PAC_DireccionGralHabit")
            Try
                muerto = registro("muerto")
            Catch ex As Exception
                muerto = False
            End Try
            Try
                EsTransexual = registro("PAC_PAC_PacTrans")
            Catch ex As Exception
                EsTransexual = False
            End Try
            Try
                NombreSocial = registro("PAC_PAC_NombreSocial")
            Catch ex As Exception
                NombreSocial = ""
            End Try
        Catch ex As Exception

        End Try
    End Sub
    'Public Sub New(ByVal registro As SqlClient.SqlDataReader, ByVal constructor2 As String)
    '    rut = registro("PAC_PAC_Rut")
    '    ficha = registro("PAC_CAR_NumerFicha")
    '    paterno = registro("PAC_PAC_ApellPater")
    '    materno = registro("PAC_PAC_ApellMater")
    '    nombre = registro("PAC_PAC_Nombre")
    '    numero = registro("PAC_PAC_Numero")
    '    sexo = registro("PAC_PAC_Sexo")
    '    edad = registro("PAC_PAC_Edad")
    '    uedad = registro("PAC_PAC_UEdad")
    '    fDigitacion = registro("RPA_FOR_FechaDigit")
    '    hDigitacion = registro("RPA_FOR_HoraDigit")
    '    codigoRecepcionista = registro("RPA_FOR_CodigRecep")
    '    formaPago = registro("TAB_FormaPagoCodigo")
    '    covenio = registro("CON_CON_Codigo")
    '    tramo = registro("PAC_PAC_TipoBenef")
    '    FNacim = registro("PAC_PAC_FechaNacim")
    '    prevision = Trim(registro("PAC_PAC_Prevision"))
    '    _ambito = Trim(registro("RPA_FIM_Ambito"))
    '    _rutProfInterno = Trim(registro("SER_PRO_Rut"))
    '    _codServicio = Trim(registro("SER_SER_Codigo"))
    '    _codProcedencia = Trim(registro("SER_ESP_Codigo"))
    '    _numeroCuenta = registro("ATC_CTA_Correlativo")
    '    _numeroEstadia = registro("ATC_EST_Numero")
    '    _fRecepcion = registro("RPA_FIM_FechaRecep")
    '    _conItemPresu = registro("RCA_ConItemPresu")
    'End Sub


    Public ReadOnly Property obtEstadoCivilPacienteBD() As String
        Get
            obtEstadoCivilPacienteBD = estadCivil
        End Get
    End Property
    Public ReadOnly Property obtNumeroPacienteBD() As Double
        Get
            obtNumeroPacienteBD = numero
        End Get
    End Property
    Public ReadOnly Property obtNumeroFichaBD() As Double
        Get
            obtNumeroFichaBD = ficha
        End Get
    End Property

    Public ReadOnly Property obtRutPacienteBD() As String
        Get
            obtRutPacienteBD = rut
        End Get
    End Property

    Public ReadOnly Property obtApellidoPaternoBD() As String
        Get
            obtApellidoPaternoBD = paterno
        End Get
    End Property

    Public ReadOnly Property obtApellidoMaternoBD() As String
        Get
            obtApellidoMaternoBD = materno
        End Get
    End Property
    Public ReadOnly Property obtNombrePacienteBD() As String
        Get
            obtNombrePacienteBD = nombre
        End Get
    End Property
    Public ReadOnly Property obtFechaNacimientoBD() As Date
        Get
            obtFechaNacimientoBD = FNacim
        End Get
    End Property
    Public ReadOnly Property obtDireccionPacienteBD() As String
        Get
            obtDireccionPacienteBD = calle
        End Get
    End Property
    Public ReadOnly Property obtTelefonoPacienteBD() As String
        Get
            obtTelefonoPacienteBD = fono
        End Get
    End Property
    Public ReadOnly Property obtSexoPacienteBD() As String
        Get
            obtSexoPacienteBD = sexo
        End Get
    End Property
    Public ReadOnly Property obtPrevisionPacienteBD() As String
        Get
            obtPrevisionPacienteBD = prevision
        End Get
    End Property
    Public ReadOnly Property obtTramoPacienteBD() As String
        Get
            obtTramoPacienteBD = tramo
        End Get
    End Property
    Public ReadOnly Property obtCiudadBD() As String
        Get
            obtCiudadBD = ClsCiudad
        End Get
    End Property
    Public ReadOnly Property obtRegionBD() As String
        Get
            obtRegionBD = ClsRegion
        End Get
    End Property
    Public ReadOnly Property obtComunaBD() As String
        Get
            obtComunaBD = comuna
        End Get
    End Property
    Public ReadOnly Property obtCelularBD() As String
        Get
            obtCelularBD = celular
        End Get
    End Property
    Public ReadOnly Property obtEdadBD() As Double
        Get
            obtEdadBD = edad
        End Get
    End Property
    ReadOnly Property getUnidadEdad() As String
        Get
            Return uedad
        End Get
    End Property
    Public Property obtMontoataBD() As Double
        Get
            obtMontoataBD = montoata
        End Get
        Set(ByVal Value As Double)
            montoata = Value
        End Set
    End Property
    Public Property obtMontoatcBD() As Double
        Get
            obtMontoatcBD = montoatc
        End Get
        Set(ByVal Value As Double)
            montoatc = Value
        End Set
    End Property
    Public ReadOnly Property obtCotizanteBD() As String
        Get
            obtCotizanteBD = cotizante
        End Get
    End Property
    ReadOnly Property getAmbitoBD()
        Get
            Return _ambito
        End Get
    End Property
    ReadOnly Property getRutProfesionalInternoBD()
        Get
            Return _rutProfInterno
        End Get
    End Property
    ReadOnly Property getCodigoServicioBD()
        Get
            Return _codServicio
        End Get
    End Property
    ReadOnly Property getCodigoProcedenciaBD()
        Get
            Return _codProcedencia
        End Get
    End Property
    Property getNumeroCuentaBD() As Double
        Get
            Return _numeroCuenta
        End Get
        Set(ByVal value As Double)
            _numeroCuenta = value
        End Set
    End Property
    Property getNumeroEstadiaBD() As Double
        Get
            Return _numeroEstadia
        End Get
        Set(ByVal value As Double)
            _numeroEstadia = value
        End Set
    End Property
    ReadOnly Property getfechaRecepcionBD() As String
        Get
            Return Me._fRecepcion
        End Get
    End Property
    ReadOnly Property getConItemPresuBD() As String
        Get
            Return _conItemPresu
        End Get
    End Property
    ReadOnly Property getDireccionBD() As String
        Get
            Return _direccion
        End Get
    End Property
    Property getNombreRegionBD() As String
        Get
            Return _nombreRegion
        End Get
        Set(ByVal value As String)
            _nombreRegion = value
        End Set
    End Property
    Property getNombreComunaBD() As String
        Get
            Return _nombreComuna
        End Get
        Set(ByVal value As String)
            _nombreComuna = value
        End Set
    End Property
    Property getNombreCiudadBD() As String
        Get
            Return _nombreCiudad
        End Get
        Set(ByVal value As String)
            _nombreCiudad = value
        End Set
    End Property
    Property getNumeroFormularioBD() As String
        Get
            Return _numeroFormulario
        End Get
        Set(ByVal value As String)
            _numeroFormulario = value
        End Set
    End Property

End Class