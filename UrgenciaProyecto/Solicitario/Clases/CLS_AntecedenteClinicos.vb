Public Class CLS_AntecedenteClinicos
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
    Public Sub New(ByVal _clsAntecedenteClinicos As CLS_AntecedenteClinicosBD)
        _grupoSanguineo = _clsAntecedenteClinicos.getGrupoSanguineoBD
        _factorRH = _clsAntecedenteClinicos.getFactorRHBD
        _factorDU = _clsAntecedenteClinicos.getFactorDUBD
        _esAlergico = _clsAntecedenteClinicos.getEsAlergicoBD
        _observacion = _clsAntecedenteClinicos.getObservacionBD
        _esHIV = _clsAntecedenteClinicos.getEsHIVBD
        _esEmbarazada = _clsAntecedenteClinicos.getEsEmbarazadaBD
        _esDiabetico = _clsAntecedenteClinicos.getEsDiabeticoBD
        _esHipertenso = _clsAntecedenteClinicos.getEsHipertensoBD
        _esEpileptico = _clsAntecedenteClinicos.getEsEpilepticoBD
        _esEsquizofrenico = _clsAntecedenteClinicos.getEsEsquizofrenicoBD
        _fiebre = _clsAntecedenteClinicos.getFiebreBD
        _anticoagulante = _clsAntecedenteClinicos.getAnticoagulanteBD
        _identificacionSanguinea = _clsAntecedenteClinicos.getIdentificacionSanguineaBD
        _esMedioAmbiental = _clsAntecedenteClinicos.esMedioAmbiental
        _descAlergia = _clsAntecedenteClinicos.getDescAlergia
        _MedicRegular = _clsAntecedenteClinicos.getMedicRegular
        _descMedRegular = _clsAntecedenteClinicos.getDescMedRegular
        _histCirugia = _clsAntecedenteClinicos.getHistCirugia
        _esDialisis = _clsAntecedenteClinicos.getEsDialisisBD
        _esHemofilico = _clsAntecedenteClinicos.getEsHemofilicoBD
        _esOncoInf = _clsAntecedenteClinicos.getEsOncoInfBD
    End Sub
    ReadOnly Property getGrupoSanguineo() As String
        Get
            Return _grupoSanguineo
        End Get
    End Property
    ReadOnly Property getFactorRH() As String
        Get
            Return _factorRH
        End Get
    End Property
    ReadOnly Property getFactorDU() As String
        Get
            Return _factorDU
        End Get
    End Property
    ReadOnly Property getEsAlergico() As String
        Get
            Return _esAlergico
        End Get
    End Property
    ReadOnly Property getObservacion() As String
        Get
            Return _observacion
        End Get
    End Property
    ReadOnly Property getEsHIV() As String
        Get
            Return _esHIV
        End Get
    End Property
    ReadOnly Property getEsEmbarazada() As String
        Get
            Return _esEmbarazada
        End Get
    End Property
    ReadOnly Property getEsDiabetico() As String
        Get
            Return _esDiabetico
        End Get
    End Property
    ReadOnly Property getEsHipertenso() As String
        Get
            Return _esHipertenso
        End Get
    End Property
    ReadOnly Property getEsEpileptico() As String
        Get
            Return _esEpileptico
        End Get
    End Property
    ReadOnly Property getEsEsquizofrenico() As String
        Get
            Return _esEsquizofrenico
        End Get
    End Property
    ReadOnly Property getFiebre() As String
        Get
            Return _fiebre
        End Get
    End Property
    ReadOnly Property getAnticoagulante() As String
        Get
            Return _anticoagulante
        End Get
    End Property
    ReadOnly Property getIdentificacionSanguinea() As String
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
    ReadOnly Property getDialisis() As String
        Get
            Return _esDialisis
        End Get
    End Property
    ReadOnly Property getHemofilico() As String
        Get
            Return _esHemofilico
        End Get
    End Property
    ReadOnly Property getOncoInf() As String
        Get
            Return _esOncoInf
        End Get
    End Property
End Class
