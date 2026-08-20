Public Class CLS_Alcoholemia
    Private frasco As String
    Private fechaTomaMuestra As String
    Private horaTomaMuestra As String
    Private codCondicion As String
    Private codApClinica As String
    Private codObs As String
    Private rechaza As String
    Private rutMedico As String
    Private placa As String
    Private fechaDigit As String
    Private usuarioDigit As String
    Private parte As String
    Private unidadPolicial As String
    Private juzgado As String
    Private horaSuceso As String
    Sub New(alcoholemia As CLS_AlcoholemiaBD)
        frasco = alcoholemia.obtFrascoBD
        fechaTomaMuestra = alcoholemia.obtFechaTomaMuestraBD
        horaTomaMuestra = alcoholemia.obtHoraTomaMuestraBD
        codCondicion = alcoholemia.obtCodCondicionBD
        codApClinica = alcoholemia.obtCodApClinicaBD
        codObs = alcoholemia.obtCodObsBD
        rechaza = alcoholemia.obtRechazaBD
        rutMedico = alcoholemia.obtRutMedicoBD
        placa = alcoholemia.obtPlacaBD
        fechaDigit = alcoholemia.obtFechaDigitBD
        usuarioDigit = alcoholemia.obtUsuarioDigitBD
        parte = alcoholemia.obtParteBD
        unidadPolicial = alcoholemia.obtUnidadPolicialBD
        juzgado = alcoholemia.obtJuzgadoBD
        horaSuceso = alcoholemia.obtHoraSucesoBD
    End Sub
    Public Property obtFrasco() As String
        Get
            Return frasco
        End Get
        Set(value As String)
            frasco = value
        End Set
    End Property
    Public Property obtFechaTomaMuestra() As String
        Get
            Return fechaTomaMuestra
        End Get
        Set(value As String)
            fechaTomaMuestra = value
        End Set
    End Property
    Public Property obtHoraTomaMuestra() As String
        Get
            Return horaTomaMuestra
        End Get
        Set(value As String)
            horaTomaMuestra = value
        End Set
    End Property
    Public Property obtCodCondicion() As String
        Get
            Return codCondicion
        End Get
        Set(value As String)
            codCondicion = value
        End Set
    End Property
    Public Property obtCodApClinica() As String
        Get
            Return codApClinica
        End Get
        Set(value As String)
            codApClinica = value
        End Set
    End Property
    Public Property obtCodObs() As String
        Get
            Return codObs
        End Get
        Set(value As String)
            codObs = value
        End Set
    End Property
    Public Property obtRechaza() As String
        Get
            Return rechaza
        End Get
        Set(value As String)
            rechaza = value
        End Set
    End Property
    Public Property obtRutMedico() As String
        Get
            Return rutMedico
        End Get
        Set(value As String)
            rutMedico = value
        End Set
    End Property
    Public Property obtPlaca() As String
        Get
            Return placa
        End Get
        Set(value As String)
            placa = value
        End Set
    End Property
    Public Property obtFechaDigit() As String
        Get
            Return fechaDigit
        End Get
        Set(value As String)
            fechaDigit = value
        End Set
    End Property
    Public Property obtUsuarioDigit() As String
        Get
            Return usuarioDigit
        End Get
        Set(value As String)
            usuarioDigit = value
        End Set
    End Property
    Public Property obtParte() As String
        Get
            Return parte
        End Get
        Set(value As String)
            parte = value
        End Set
    End Property
    Public Property obtUnidadPolicial() As String
        Get
            Return unidadPolicial
        End Get
        Set(value As String)
            unidadPolicial = value
        End Set
    End Property
    Public Property obtJuzgado() As String
        Get
            Return juzgado
        End Get
        Set(value As String)
            juzgado = value
        End Set
    End Property
    Public Property obtHoraSuceso() As String
        Get
            Return horaSuceso
        End Get
        Set(value As String)
            horaSuceso = value
        End Set
    End Property
End Class
