Public Class CLS_AtencionUrgencia
    Private alcoholemia As String
    Private medLegal As String
    Private motivoLegal As String
    Private gradoAlco As String
    Private glasgow As String
    Private glastot As String
    Private pronostico As String
    Private destPaciente As String
    Private observacion As String
    Private destiOtro As String
    Private hipotDiagn As String
    Private enferNotOblig As String
    Private pronostObs As String
    Private estadoAtencion As String
    Private boxAtencion As String
    Private pertinente As String
    Private categorizacion As String
    Private horaIngreso As String
    Private horaEgreso As String
    Private turnoProfe As String
    Private tipoProfe As String
    Private registroEnfermeria As String
    Private anamnesis As String
    Private examenFisico As String
    Private evolucion As String
    Private caracterizacion As String
    Private patologiaGes As String
    Private indicacionesAlta As String
    Private recetaMedicamentos As String
    Private reposo As String
    Private controlPac As String
    Private controlLugar As String
    Private controlDetalle As String
    Private categManual As String
    Private destinoPacHosp As String
    Private rutMatrona As String
    Private diagCie10 As String
    Private turno As String
    Private FechaIngreso As String
    Private FechaEgreso As String
    Private NombreCategorizador As String
    Private RPA_FDA_FechaCategorizacion As String
    Private Permeabilidad As String
    Private Conciencia As String
    Private PatGes As String
    Private NombreIngresoBox As String
    Private NombreEgresoBox As String
    Private tipoMedAlta As String
    Private medicoAlta As String
    Private lpp As String
    Sub New(atencionUrgencia As CLS_AtencionUrgenciaBD)
        alcoholemia = atencionUrgencia.obtAlcoholemiaBD
        gradoAlco = atencionUrgencia.obtGradoAlcoBD
        glasgow = atencionUrgencia.obtGlasgowBD
        glastot = atencionUrgencia.obtGlastotBD
        pronostico = atencionUrgencia.obtPronosticoBD
        destPaciente = atencionUrgencia.obtDestPacienteBD
        observacion = atencionUrgencia.obtObservacionBD
        destiOtro = atencionUrgencia.obtDestiOtroBD
        hipotDiagn = atencionUrgencia.obtHipotDiagnBD
        enferNotOblig = atencionUrgencia.obtEnferNotObligBD
        pronostObs = atencionUrgencia.obtPronostObsBD
        estadoAtencion = atencionUrgencia.obtEstadoAtencionBD
        boxAtencion = atencionUrgencia.obtBoxAtencionBD
        pertinente = atencionUrgencia.obtPertinenteBD
        categorizacion = atencionUrgencia.obtCategorizacionBD
        horaIngreso = atencionUrgencia.obtHoraIngresoBD
        horaEgreso = atencionUrgencia.obtHoraEgresoBD
        turnoProfe = atencionUrgencia.obtTurnoProfeBD
        tipoProfe = atencionUrgencia.obtTipoProfeBD
        registroEnfermeria = atencionUrgencia.obtRegistroEnfermeriaBD
        anamnesis = atencionUrgencia.obtAnamnesisBD
        examenFisico = atencionUrgencia.obtExamenFisicoBD
        evolucion = atencionUrgencia.obtEvolucionBD
        caracterizacion = atencionUrgencia.obtCaracterizacionBD
        patologiaGes = atencionUrgencia.obtPatologiaGesBD
        indicacionesAlta = atencionUrgencia.obtIndicacionesAltaBD
        recetaMedicamentos = atencionUrgencia.obtRecetaMedicamentosBD
        reposo = atencionUrgencia.obtReposoBD
        controlPac = atencionUrgencia.obtControlPacBD
        controlLugar = atencionUrgencia.obtControlLugarBD
        controlDetalle = atencionUrgencia.obtControlDetalleBD
        categManual = atencionUrgencia.obtCategManualBD
        destinoPacHosp = atencionUrgencia.obtDestinoPacHospBD
        rutMatrona = atencionUrgencia.obtRutMatronaBD
        diagCie10 = atencionUrgencia.obtDiagCie10BD
        turno = atencionUrgencia.obtTurnoBD
        medLegal = atencionUrgencia.obtMedLegalBD
        motivoLegal = atencionUrgencia.obtMotivoLegalBD
        FechaIngreso = atencionUrgencia.obtFechaIngresoBD
        FechaEgreso = atencionUrgencia.obtFechaEgresoBD
        NombreCategorizador = atencionUrgencia.obtNombreCategorizadorBD
        RPA_FDA_FechaCategorizacion = atencionUrgencia.obtRPA_FDA_FechaCategorizacionBD
        Permeabilidad = atencionUrgencia.obtPermeabilidadBD
        Conciencia = atencionUrgencia.obtConcienciaBD
        PatGes = atencionUrgencia.obtPatGesBD
        NombreIngresoBox = atencionUrgencia.obtNombreIngresoBoxBD
        NombreEgresoBox = atencionUrgencia.obtNombreEgresoBoxBD
        tipoMedAlta = atencionUrgencia.obtTipoMedAltaBD
        medicoAlta = atencionUrgencia.obtMedicoAltaBD
        lpp = atencionUrgencia.obtLPPBD
    End Sub

    Public Property obtPatGes() As String
        Get
            Return PatGes
        End Get
        Set(value As String)
            PatGes = value
        End Set
    End Property
    Public Property obtPermeabilidad() As String
        Get
            Return Permeabilidad
        End Get
        Set(value As String)
            Permeabilidad = value
        End Set
    End Property
    Public Property obtConciencia() As String
        Get
            Return Conciencia
        End Get
        Set(value As String)
            Conciencia = value
        End Set
    End Property
    Public Property obtRPA_FDA_FechaCategorizacion() As String
        Get
            Return RPA_FDA_FechaCategorizacion
        End Get
        Set(value As String)
            RPA_FDA_FechaCategorizacion = value
        End Set
    End Property
    Public Property obtNombreCategorizador() As String
        Get
            Return NombreCategorizador
        End Get
        Set(value As String)
            NombreCategorizador = value
        End Set
    End Property
    Public Property obtNombreIngresoBox() As String
        Get
            Return NombreIngresoBox
        End Get
        Set(value As String)
            NombreIngresoBox = value
        End Set
    End Property
    Public Property obtNombreEgresoBox() As String
        Get
            Return NombreEgresoBox
        End Get
        Set(value As String)
            NombreEgresoBox = value
        End Set
    End Property
    Public Property obtFechaIngreso() As String
        Get
            Return FechaIngreso
        End Get
        Set(value As String)
            FechaIngreso = value
        End Set
    End Property
    Public Property obtFechaEgreso() As String
        Get
            Return FechaEgreso
        End Get
        Set(value As String)
            FechaEgreso = value
        End Set
    End Property
    Public Property obtRutMatrona() As String
        Get
            Return rutMatrona
        End Get
        Set(value As String)
            rutMatrona = value
        End Set
    End Property

    Public Property obtDestinoPacHosp() As String
        Get
            Return destinoPacHosp
        End Get
        Set(value As String)
            destinoPacHosp = value
        End Set
    End Property

    Public Property obtCategManual() As String
        Get
            Return categManual
        End Get
        Set(value As String)
            categManual = value
        End Set
    End Property

    Public Property obtAlcoholemia() As String
        Get
            Return alcoholemia
        End Get
        Set(value As String)
            alcoholemia = value
        End Set
    End Property

    Public Property obtGradoAlco() As String
        Get
            Return gradoAlco
        End Get
        Set(value As String)
            gradoAlco = value
        End Set
    End Property

    Public Property obtGlasgow() As String
        Get
            Return glasgow
        End Get
        Set(value As String)
            glasgow = value
        End Set
    End Property

    Public Property obtGlastot() As String
        Get
            Return glastot
        End Get
        Set(value As String)
            glastot = value
        End Set
    End Property

    Public Property obtPronostico() As String
        Get
            Return pronostico
        End Get
        Set(value As String)
            pronostico = value
        End Set
    End Property

    Public Property obtDestPaciente() As String
        Get
            Return destPaciente
        End Get
        Set(value As String)
            destPaciente = value
        End Set
    End Property

    Public Property obtObservacion() As String
        Get
            Return observacion
        End Get
        Set(value As String)
            observacion = value
        End Set
    End Property

    Public Property obtDestiOtro() As String
        Get
            Return destiOtro
        End Get
        Set(value As String)
            destiOtro = value
        End Set
    End Property

    Public Property obtHipotDiagn() As String
        Get
            Return hipotDiagn
        End Get
        Set(value As String)
            hipotDiagn = value
        End Set
    End Property

    Public Property obtEnferNotOblig() As String
        Get
            Return enferNotOblig
        End Get
        Set(value As String)
            enferNotOblig = value
        End Set
    End Property

    Public Property obtPronostObs() As String
        Get
            Return pronostObs
        End Get
        Set(value As String)
            pronostObs = value
        End Set
    End Property

    Public Property obtEstadoAtencion() As String
        Get
            Return estadoAtencion
        End Get
        Set(value As String)
            estadoAtencion = value
        End Set
    End Property

    Public Property obtBoxAtencion() As String
        Get
            Return boxAtencion
        End Get
        Set(value As String)
            boxAtencion = value
        End Set
    End Property

    Public Property obtPertinente() As String
        Get
            Return pertinente
        End Get
        Set(value As String)
            pertinente = value
        End Set
    End Property

    Public Property obtCategorizacion() As String
        Get
            Return categorizacion
        End Get
        Set(value As String)
            categorizacion = value
        End Set
    End Property

    Public Property obtHoraIngreso() As String
        Get
            Return horaIngreso
        End Get
        Set(value As String)
            horaIngreso = value
        End Set
    End Property

    Public Property obtHoraEgreso() As String
        Get
            Return horaEgreso
        End Get
        Set(value As String)
            horaEgreso = value
        End Set
    End Property

    Public Property obtTurnoProfe() As String
        Get
            Return turnoProfe
        End Get
        Set(value As String)
            turnoProfe = value
        End Set
    End Property
    Public Property obtTipoProfe() As String
        Get
            Return tipoProfe
        End Get
        Set(value As String)
            tipoProfe = value
        End Set
    End Property
    Public Property obtRegistroEnfermeria() As String
        Get
            Return registroEnfermeria
        End Get
        Set(value As String)
            registroEnfermeria = value
        End Set
    End Property

    Public Property obtAnamnesis() As String
        Get
            Return anamnesis
        End Get
        Set(value As String)
            anamnesis = value
        End Set
    End Property

    Public Property obtExamenFisico() As String
        Get
            Return examenFisico
        End Get
        Set(value As String)
            examenFisico = value
        End Set
    End Property

    Public Property obtEvolucion() As String
        Get
            Return evolucion
        End Get
        Set(value As String)
            evolucion = value
        End Set
    End Property

    Public Property obtCaracterizacion() As String
        Get
            Return caracterizacion
        End Get
        Set(value As String)
            caracterizacion = value
        End Set
    End Property

    Public Property obtPatologiaGes() As String
        Get
            Return patologiaGes
        End Get
        Set(value As String)
            patologiaGes = value
        End Set
    End Property

    Public Property obtIndicacionesAlta() As String
        Get
            Return indicacionesAlta
        End Get
        Set(value As String)
            indicacionesAlta = value
        End Set
    End Property

    Public Property obtRecetaMedicamentos() As String
        Get
            Return recetaMedicamentos
        End Get
        Set(value As String)
            recetaMedicamentos = value
        End Set
    End Property

    Public Property obtReposo() As String
        Get
            Return reposo
        End Get
        Set(value As String)
            reposo = value
        End Set
    End Property

    Public Property obtControlPac() As String
        Get
            Return controlPac
        End Get
        Set(value As String)
            controlPac = value
        End Set
    End Property

    Public Property obtControlLugar() As String
        Get
            Return controlLugar
        End Get
        Set(value As String)
            controlLugar = value
        End Set
    End Property

    Public Property obtControlDetalle() As String
        Get
            Return controlDetalle
        End Get
        Set(value As String)
            controlDetalle = value
        End Set
    End Property

    Public Property obtDiagCie10() As String
        Get
            Return diagCie10
        End Get
        Set(value As String)
            diagCie10 = value
        End Set
    End Property

    Public Property obtTurno() As String
        Get
            Return turno
        End Get
        Set(value As String)
            turno = value
        End Set
    End Property
    Public Property obtMedLegal() As String
        Get
            Return medLegal
        End Get
        Set(value As String)
            medLegal = value
        End Set
    End Property
    Public Property obtMotivoLegal() As String
        Get
            Return motivoLegal
        End Get
        Set(value As String)
            motivoLegal = value
        End Set
    End Property
    Public Property obtTipoMedAlta() As String
        Get
            Return tipoMedAlta
        End Get
        Set(value As String)
            tipoMedAlta = value
        End Set
    End Property
    Public Property obtMedicoAlta() As String
        Get
            Return medicoAlta
        End Get
        Set(value As String)
            medicoAlta = value
        End Set
    End Property
    Public Property obtLPP() As String
        Get
            Return lpp
        End Get
        Set(value As String)
            lpp = value
        End Set
    End Property
End Class
