Public Class CLS_SubAntecedentesClinicos
    Inherits CLS_AntecedentesClinicos

    Public Sub New(_FactRH As String, _FactDU As String, _Coombs As String, _GSang As String, _Alerg As String, _Observacion As String,
            _Diabetico As String, _Hipertenso As String, _Esquizofrenico As String, _HIV As String, _Anticoagulante As String,
            _Fiebre As String, _Epileptico As String, _Embarazada As String, _Identifica As String, _Peso As String, _Altura As String,
             _Cardiopatia As String, _OncoAdulto As String, _dm2 As String)
        MyBase.New(_FactRH, _FactDU, _Coombs, _GSang, _Alerg, _Observacion,
            _Diabetico, _Hipertenso, _Esquizofrenico, _HIV, _Anticoagulante,
            _Fiebre, _Epileptico, _Embarazada, _Identifica, _Peso, _Altura)
        Me.obtPeso = _Peso
        Me.obtAltura = _Altura
        Me.obtCardiopatia = _Cardiopatia
        Me.obtOncoAdulto = _OncoAdulto
        Me.obtDm2 = _dm2

    End Sub


    Public Property obtCardiopatia() As String
    Public Property obtOncoAdulto() As String
    Public Property obtDm2() As String


End Class
