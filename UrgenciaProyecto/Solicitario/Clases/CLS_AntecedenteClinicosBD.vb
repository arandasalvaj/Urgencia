Public Class CLS_AntecedenteClinicosBD
    Private _grupoSanguineo As String
    Private _factorRH As String
    Private _factorDU As String
    Private _esAlergico As String
    Private _observacion As String
    Private _esHIV As String
    Private _esEmbarazada As String
    Private _esDiabetico As String
    Private _esHipertenso As String
    Private _esEpileptico As String
    Private _esEsquizofrenico As String
    Private _fiebre As String
    Private _anticoagulante As String
    Private _identificacionSanguinea As String
    Private _descAlergia As String
    Private _MedicRegular As String
    Private _descMedRegular As String
    Private _histCirugia As String
    Private _esMedioAmbiental As Boolean
    Private _esDialisis As String
    Private _esHemofilico As String
    Private _esOncoInf As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _grupoSanguineo = registro("GSang")
        _factorRH = registro("FactRH")
        _factorDU = registro("FactDU")
        _esAlergico = registro("Alerg")
        _observacion = registro("Observacion")
        _esHIV = registro("HIV")
        _esEmbarazada = registro("Embarazada")
        _esDiabetico = registro("Diabetico")
        _esHipertenso = registro("Hipertenso")
        _esEpileptico = registro("Epileptico")
        _esEsquizofrenico = registro("Esquizofrenico")
        _fiebre = registro("Fiebre")
        _anticoagulante = registro("Anticoagulante")
        _identificacionSanguinea = registro("Identifica")
        _esDialisis = registro("Dialisis")
        _esHemofilico = registro("Hemofilico")
        _esOncoInf = registro("OncoInfantil")
        Try
            _esMedioAmbiental = registro("medioAmbiental")
            _descAlergia = registro("DescAlergia")
            _MedicRegular = registro("MedicRegular")
            _descMedRegular = registro("DescMedRegular")
            _histCirugia = registro("HistCirugia")
        Catch ex As Exception
            _esMedioAmbiental = False
            _descAlergia = ""
            _MedicRegular = ""
            _descMedRegular = ""
            _histCirugia = ""
        End Try
    End Sub
    ReadOnly Property getGrupoSanguineoBD() As String
        Get
            Return _grupoSanguineo
        End Get
    End Property
    ReadOnly Property getFactorRHBD() As String
        Get
            Return _factorRH
        End Get
    End Property

    ReadOnly Property getFactorDUBD() As String
        Get
            Return _factorDU
        End Get
    End Property
    ReadOnly Property getEsAlergicoBD() As String
        Get
            Return _esAlergico
        End Get
    End Property
    ReadOnly Property getObservacionBD() As String
        Get
            Return _observacion
        End Get
    End Property
    ReadOnly Property getEsHIVBD() As String
        Get
            Return _esHIV
        End Get
    End Property
    ReadOnly Property getEsEmbarazadaBD() As String
        Get
            Return _esEmbarazada
        End Get
    End Property
    ReadOnly Property getEsDiabeticoBD() As String
        Get
            Return _esDiabetico
        End Get
    End Property
    ReadOnly Property getEsHipertensoBD() As String
        Get
            Return _esHipertenso
        End Get
    End Property
    ReadOnly Property getEsEpilepticoBD() As String
        Get
            Return _esEpileptico
        End Get
    End Property
    ReadOnly Property getEsEsquizofrenicoBD() As String
        Get
            Return _esEsquizofrenico
        End Get
    End Property
    ReadOnly Property getFiebreBD() As String
        Get
            Return _fiebre
        End Get
    End Property
    ReadOnly Property getAnticoagulanteBD() As String
        Get
            Return _anticoagulante
        End Get
    End Property
    ReadOnly Property getIdentificacionSanguineaBD() As String
        Get
            Return _identificacionSanguinea
        End Get
    End Property
    Public ReadOnly Property esMedioAmbiental() As Boolean
        Get
            Return _esMedioAmbiental
        End Get
    End Property
    ReadOnly Property getDescAlergia() As String
        Get
            Return _descAlergia
        End Get
    End Property
    ReadOnly Property getMedicRegular() As String
        Get
            Return _MedicRegular
        End Get
    End Property
    ReadOnly Property getDescMedRegular() As String
        Get
            Return _descMedRegular
        End Get
    End Property
    ReadOnly Property getHistCirugia() As String
        Get
            Return _histCirugia
        End Get
    End Property
    ReadOnly Property getEsDialisisBD() As String
        Get
            Return _esDialisis
        End Get
    End Property
    ReadOnly Property getEsHemofilicoBD() As String
        Get
            Return _esHemofilico
        End Get
    End Property

    ReadOnly Property getEsOncoInfBD() As String
        Get
            Return _esOncoInf
        End Get
    End Property
End Class
