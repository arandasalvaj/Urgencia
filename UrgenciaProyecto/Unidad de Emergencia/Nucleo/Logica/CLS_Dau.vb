Public Class CLS_Dau

    Private numForm As String
    Private fechaSolic As String
    Private codProcedencia As String
    Private codDerivador As String
    Private estadCanceCodigo As String
    Private previsionCodigo As String
    Private tipoPrevisionCodigo As String
    Private tipoUrgenciaCodigo As String
    Private motivConsu As Integer
    Private claseAccCodigo As String
    Private claseAccGlosa As String
    Private enferText As String
    Private medioTransCodigo As String
    Private numerAmbu As String
    Private motConCodigo As String
    Private motUbicacionCodigo As String
    Private motConGlosa As String
    Private motUbicacionGlosa As String
    Private nombAcomp As String
    Private rutAcomp As String
    Private telAcomp As String
    Private modalidad As String

    Private fechaDigit As String
    Private vigencia As String
    Private horaDigit As String
    Private valorPagar As Integer
    Private tipoAtencion As String
    Private glosaMedTratante As String
    Private codigRecep As String
    Private salaEspera As String
    Private qtc As Integer
    Private LugarAcc As String

    Private paciente As CLS_Paciente
    Private atencionUrgencia As CLS_AtencionUrgencia
    Private accidente As CLS_Accidente
    Private listaProced As List(Of CLS_Registro)

    Sub New(dauBD As CLS_DauBD)

        numForm = dauBD.obtNumFormBD
        fechaSolic = dauBD.obtFechaSolicBD
        codProcedencia = dauBD.obtCodProcedenciaBD
        codDerivador = dauBD.obtCodDerivadorBD
        estadCanceCodigo = dauBD.obtEstadCanceCodigoBD
        previsionCodigo = dauBD.obtPrevisionCodigoBD
        tipoPrevisionCodigo = dauBD.obtTipoPrevisionCodigoBD
        tipoUrgenciaCodigo = dauBD.obtTipoUrgenciaCodigoBD
        motivConsu = dauBD.obtMotivConsuBD
        claseAccCodigo = dauBD.obtClaseAccCodigoBD
        claseAccGlosa = dauBD.obtClaseAccGlosaBD
        enferText = dauBD.obtEnferTextBD
        medioTransCodigo = dauBD.obtMedioTransCodigoBD
        numerAmbu = dauBD.obtNumerAmbuBD
        motConCodigo = dauBD.obtMotConCodigoBD
        motUbicacionCodigo = dauBD.obtMotUbicacionCodigoBD
        motConGlosa = dauBD.obtMotConGlosaBD
        motUbicacionGlosa = dauBD.obtMotUbicacionGlosaBD
        nombAcomp = dauBD.obtNombAcompBD
        rutAcomp = dauBD.obtRutAcompBD
        telAcomp = dauBD.obtTelAcompBD
        modalidad = dauBD.obtModalidadBD
        salaEspera = dauBD.obtSalaEsperaBD
        fechaDigit = dauBD.obtFechaDigitBD
        vigencia = dauBD.obtVigenciaBD
        horaDigit = dauBD.obtHoraDigitBD
        valorPagar = dauBD.obtValorPagarBD
        tipoAtencion = dauBD.obtTipoAtencionBD
        glosaMedTratante = dauBD.obtGlosaMedTratanteBD
        codigRecep = dauBD.obtCodigRecepBD
        qtc = dauBD.obtQtcBD
        LugarAcc = dauBD.obtLugarAccBD



        If dauBD.obtPacienteBD IsNot Nothing Then
            paciente = New CLS_Paciente(dauBD.obtPacienteBD)
        End If
        If dauBD.obtAtencionUrgenciaBD IsNot Nothing Then
            atencionUrgencia = New CLS_AtencionUrgencia(dauBD.obtAtencionUrgenciaBD)
        End If
    End Sub

    Public Property obtCodProcedencia() As String
        Get
            Return codProcedencia
        End Get
        Set(value As String)
            codProcedencia = value
        End Set
    End Property

    Public Property obtCodDerivador() As String
        Get
            Return codDerivador
        End Get
        Set(value As String)
            codDerivador = value
        End Set
    End Property

    Public Property obtEstadCanceCodigo() As String
        Get
            Return estadCanceCodigo
        End Get
        Set(value As String)
            estadCanceCodigo = value
        End Set
    End Property
    Public Property obtSalaEspera() As String
        Get
            Return salaEspera
        End Get
        Set(value As String)
            salaEspera = value
        End Set
    End Property
    Public Property obtQtc() As Integer
        Get
            Return qtc
        End Get
        Set(value As Integer)
            qtc = value
        End Set
    End Property
    Public Property obtNumForm() As String
        Get
            Return numForm
        End Get
        Set(value As String)
            numForm = value
        End Set
    End Property

    Public Property obtFechaSolic() As String
        Get
            Return fechaSolic
        End Get
        Set(value As String)
            fechaSolic = value
        End Set
    End Property

    Public Property obtPrevisionCodigo() As String
        Get
            Return previsionCodigo
        End Get
        Set(value As String)
            previsionCodigo = value
        End Set
    End Property

    Public Property obtTipoPrevisionCodigo() As String
        Get
            Return tipoPrevisionCodigo
        End Get
        Set(value As String)
            tipoPrevisionCodigo = value
        End Set
    End Property

    Public Property obtTipoUrgenciaCodigo() As String
        Get
            Return tipoUrgenciaCodigo
        End Get
        Set(value As String)
            tipoUrgenciaCodigo = value
        End Set
    End Property

    Public Property obtMotivConsu() As Integer
        Get
            Return motivConsu
        End Get
        Set(value As Integer)
            motivConsu = value
        End Set
    End Property

    Public Property obtClaseAccCodigo() As String
        Get
            Return claseAccCodigo
        End Get
        Set(value As String)
            claseAccCodigo = value
        End Set
    End Property

    Public Property obtClaseAccGlosa() As String
        Get
            Return claseAccGlosa
        End Get
        Set(value As String)
            claseAccGlosa = value
        End Set
    End Property

    Public Property obtEnferText() As String
        Get
            Return enferText
        End Get
        Set(value As String)
            enferText = value
        End Set
    End Property

    Public Property obtMedioTransCodigo() As String
        Get
            Return medioTransCodigo
        End Get
        Set(value As String)
            medioTransCodigo = value
        End Set
    End Property

    Public Property obtNumerAmbu() As String
        Get
            Return numerAmbu
        End Get
        Set(value As String)
            numerAmbu = value
        End Set
    End Property

    Public Property obtMotConCodigo() As String
        Get
            Return motConCodigo
        End Get
        Set(value As String)
            motConCodigo = value
        End Set
    End Property

    Public Property obtMotConGlosa() As String
        Get
            Return motConGlosa
        End Get
        Set(value As String)
            motConGlosa = value
        End Set
    End Property

    Public Property obtMotUbicacionCodigo() As String
        Get
            Return motUbicacionCodigo
        End Get
        Set(value As String)
            motUbicacionCodigo = value
        End Set
    End Property

    Public Property obtMotUbicacionGlosa() As String
        Get
            Return motUbicacionGlosa
        End Get
        Set(value As String)
            motUbicacionGlosa = value
        End Set
    End Property

    Public Property obtNombAcomp() As String
        Get
            Return nombAcomp
        End Get
        Set(value As String)
            nombAcomp = value
        End Set
    End Property

    Public Property obtRutAcomp() As String
        Get
            Return rutAcomp
        End Get
        Set(value As String)
            rutAcomp = value
        End Set
    End Property

    Public Property obtTelAcomp() As String
        Get
            Return telAcomp
        End Get
        Set(value As String)
            telAcomp = value
        End Set
    End Property

    Public Property obtModalidad() As String
        Get
            Return modalidad
        End Get
        Set(value As String)
            modalidad = value
        End Set
    End Property

    Public Property obtPaciente() As CLS_Paciente
        Get
            Return paciente
        End Get
        Set(value As CLS_Paciente)
            paciente = value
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

    Public Property obtVigencia() As String
        Get
            Return vigencia
        End Get
        Set(value As String)
            vigencia = value
        End Set
    End Property

    Public Property obtHoraDigit() As String
        Get
            Return horaDigit
        End Get
        Set(value As String)
            horaDigit = value
        End Set
    End Property

    Public Property obtValorPagar() As Integer
        Get
            Return valorPagar
        End Get
        Set(value As Integer)
            valorPagar = value
        End Set
    End Property

    Public Property obtTipoAtencion() As String
        Get
            Return tipoAtencion
        End Get
        Set(value As String)
            tipoAtencion = value
        End Set
    End Property

    Public Property obtGlosaMedTratante() As String
        Get
            Return glosaMedTratante
        End Get
        Set(value As String)
            glosaMedTratante = value
        End Set
    End Property

    Public Property obtCodigRecep() As String
        Get
            Return codigRecep
        End Get
        Set(value As String)
            codigRecep = value
        End Set
    End Property
    Public Property obtLugarAcc() As String
        Get
            Return LugarAcc
        End Get
        Set(value As String)
            LugarAcc = value
        End Set
    End Property
    Public Property obtAtencionUrgencia() As CLS_AtencionUrgencia
        Get
            Return atencionUrgencia
        End Get
        Set(value As CLS_AtencionUrgencia)
            atencionUrgencia = value
        End Set
    End Property

    Public Property obtAccidente() As CLS_Accidente
        Get
            Return accidente
        End Get
        Set(value As CLS_Accidente)
            accidente = value
        End Set
    End Property

    Public ReadOnly Property obtListaProced() As List(Of CLS_Registro)
        Get
            Return listaProced
        End Get
    End Property

    Public Sub inicializarListaProced()
        listaProced = New List(Of CLS_Registro)
    End Sub

    Public Sub agregarProcedimiento(proced As CLS_Registro)
        listaProced.Add(proced)
    End Sub

End Class
