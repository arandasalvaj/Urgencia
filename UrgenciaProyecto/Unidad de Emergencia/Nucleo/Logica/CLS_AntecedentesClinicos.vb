Public Class CLS_AntecedentesClinicos
    Private FactRH As String
    Private FactDU As String
    Private Coombs As String
    Private GSang As String
    Private Alerg As String
    Private Observacion As String
    Private Diabetico As String
    Private Hipertenso As String
    Private Esquizofrenico As String
    Private HIV As String
    Private Anticoagulante As String
    Private Fiebre As String
    Private Epileptico As String
    Private Embarazada As String
    Private Identifica As String
    Private Peso As String
    Private Altura As String

    Sub New(_FactRH As String, _FactDU As String, _Coombs As String, _GSang As String, _Alerg As String, _Observacion As String,
            _Diabetico As String, _Hipertenso As String, _Esquizofrenico As String, _HIV As String, _Anticoagulante As String,
            _Fiebre As String, _Epileptico As String, _Embarazada As String, _Identifica As String, _Peso As String, _Altura As String)
        FactRH = _FactRH
        FactDU = _FactDU
        Coombs = _Coombs
        GSang = _GSang
        Alerg = _Alerg
        Observacion = _Observacion
        Diabetico = _Diabetico
        Hipertenso = _Hipertenso
        Esquizofrenico = _Esquizofrenico
        HIV = _HIV
        Anticoagulante = _Anticoagulante
        Fiebre = _Fiebre
        Epileptico = _Epileptico
        Embarazada = _Embarazada
        Identifica = _Identifica
        Peso = _Peso
        Altura = _Altura
    End Sub

    Sub New()

    End Sub

    Property obtFactRH()
        Get
            Return FactRH
        End Get
        Set(value)
            FactRH = value
        End Set
    End Property

    Property obtFactDU()
        Get
            Return FactDU
        End Get
        Set(value)
            FactDU = value
        End Set
    End Property

    Property obtCoombs()
        Get
            Return Coombs
        End Get
        Set(value)
            Coombs = value
        End Set
    End Property

    Property obtGSang()
        Get
            Return GSang
        End Get
        Set(value)
            GSang = value
        End Set
    End Property

    Property obtAlerg()
        Get
            Return Alerg
        End Get
        Set(value)
            Alerg = value
        End Set
    End Property

    Property obtObservacion()
        Get
            Return Observacion
        End Get
        Set(value)
            Observacion = value
        End Set
    End Property

    Property obtDiabetico()
        Get
            Return Diabetico
        End Get
        Set(value)
            Diabetico = value
        End Set
    End Property

    Property obtHipertenso()
        Get
            Return Hipertenso
        End Get
        Set(value)
            Hipertenso = value
        End Set
    End Property

    Property obtEsquizofrenico()
        Get
            Return Esquizofrenico
        End Get
        Set(value)
            Esquizofrenico = value
        End Set
    End Property

    Property obtHIV()
        Get
            Return HIV
        End Get
        Set(value)
            HIV = value
        End Set
    End Property

    Property obtAnticoagulante()
        Get
            Return Anticoagulante
        End Get
        Set(value)
            Anticoagulante = value
        End Set
    End Property

    Property obtFiebre()
        Get
            Return Fiebre
        End Get
        Set(value)
            Fiebre = value
        End Set
    End Property

    Property obtEpileptico()
        Get
            Return Epileptico
        End Get
        Set(value)
            Epileptico = value
        End Set
    End Property

    Property obtEmbarazada()
        Get
            Return Embarazada
        End Get
        Set(value)
            Embarazada = value
        End Set
    End Property

    Property obtIdentifica()
        Get
            Return Identifica
        End Get
        Set(value)
            Identifica = value
        End Set
    End Property
    Property obtPeso()
        Get
            Return Peso
        End Get
        Set(value)
            Peso = value
        End Set
    End Property
    Property obtAltura()
        Get
            Return Altura
        End Get
        Set(value)
            Altura = value
        End Set
    End Property
End Class
