Public Class CLS_AtencionUrgenciaBD
    Private alcoholemiaBD As String
    Private medLegalBD As String
    Private motivoLegalBD As String
    Private gradoAlcoBD As String
    Private glasgowBD As String
    Private glastotBD As String
    Private pronosticoBD As String
    Private destPacienteBD As String
    Private observacionBD As String
    Private destiOtroBD As String
    Private hipotDiagnBD As String
    Private enferNotObligBD As String
    Private pronostObsBD As String
    Private estadoAtencionBD As String
    Private boxAtencionBD As String
    Private pertinenteBD As String
    Private categorizacionBD As String
    Private horaIngresoBD As String
    Private horaEgresoBD As String
    Private turnoProfeBD As String
    Private tipoProfeBD As String
    Private registroEnfermeriaBD As String
    Private anamnesisBD As String
    Private examenFisicoBD As String
    Private evolucionBD As String
    Private caracterizacionBD As String
    Private patologiaGesBD As String
    Private indicacionesAltaBD As String
    Private recetaMedicamentosBD As String
    Private reposoBD As String
    Private controlPacBD As String
    Private controlLugarBD As String
    Private controlDetalleBD As String
    Private categManualBD As String
    Private destinoPacHospBD As String
    Private rutMatronaBD As String
    Private diagCie10BD As String
    Private turnoBD As String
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

    Sub New(registro As SqlClient.SqlDataReader)
        estadoAtencionBD = SafeGetString(registro, "RPA_FDA_EstadoAtencion")
        pronosticoBD = SafeGetString(registro, "RPA_FDA_Pronostico")
        categorizacionBD = SafeGetString(registro, "RPA_FDA_Categorizacion")
        pertinenteBD = SafeGetString(registro, "RPA_FDA_Pertinente")
        alcoholemiaBD = SafeGetString(registro, "RPA_FDA_Alcoholemia")
        hipotDiagnBD = SafeGetString(registro, "RPA_FDA_HipotDiagn")
        destPacienteBD = SafeGetString(registro, "RPA_FDA_DestPaciente")
        destiOtroBD = SafeGetString(registro, "RPA_FDA_DestiOtro")
        horaIngresoBD = SafeGetString(registro, "RPA_FDA_HoraIngreso")
        horaEgresoBD = SafeGetString(registro, "RPA_FDA_HoraEgreso")
        boxAtencionBD = SafeGetString(registro, "RPA_FDA_Box")
        enferNotObligBD = SafeGetString(registro, "RPA_FDA_EnferNotOblig")
        gradoAlcoBD = SafeGetString(registro, "RPA_FDA_GradoAlco")
        pronostObsBD = SafeGetString(registro, "RPA_FDA_PronostObs")
        turnoProfeBD = SafeGetString(registro, "RPA_FDA_TurnoProfe")
        tipoProfeBD = SafeGetString(registro, "RPA_FDA_TipoProfe")
        registroEnfermeriaBD = SafeGetString(registro, "RPA_FDA_RegistroEnfermeria", trimIt:=False)
        anamnesisBD = SafeGetString(registro, "RPA_FDA_Anamnesis", trimIt:=False)
        examenFisicoBD = SafeGetString(registro, "RPA_FDA_ExamenFisico", trimIt:=False)
        evolucionBD = SafeGetString(registro, "RPA_FDA_Evolucion", trimIt:=False)
        caracterizacionBD = SafeGetString(registro, "RPA_FDA_Caracterizacion")
        patologiaGesBD = SafeGetString(registro, "RPA_FDA_PatologiaGes")
        indicacionesAltaBD = SafeGetString(registro, "RPA_FDA_IndicacionesAlta", trimIt:=False)
        recetaMedicamentosBD = SafeGetString(registro, "RPA_FDA_RecetaMedicamentos", trimIt:=False)
        reposoBD = SafeGetString(registro, "RPA_FDA_Reposo")
        controlPacBD = SafeGetString(registro, "RPA_FDA_ControlPac")
        controlLugarBD = SafeGetString(registro, "RPA_FDA_ControlLugar")
        controlDetalleBD = SafeGetString(registro, "RPA_FDA_ControlDetalle", trimIt:=False)
        categManualBD = SafeGetString(registro, "RPA_FDA_CategManual", trimIt:=False)
        destinoPacHospBD = SafeGetString(registro, "RPA_FDA_DestinoPacHosp")
        rutMatronaBD = SafeGetString(registro, "RPA_FDA_RutMatrona")
        observacionBD = SafeGetString(registro, "RPA_FDA_Observacion", trimIt:=False)
        diagCie10BD = SafeGetString(registro, "RPA_DiagCie10")
        turnoBD = SafeGetString(registro, "RPA_FDA_Turno")
        medLegalBD = SafeGetString(registro, "RPA_FDA_MedLegal")
        motivoLegalBD = SafeGetString(registro, "RPA_FDA_MotMedLegal")
        FechaIngreso = SafeGetString(registro, "RPA_FDA_FechaIngreso")
        FechaEgreso = SafeGetString(registro, "RPA_FDA_FechaEgreso")
        NombreCategorizador = SafeGetString(registro, "NombreCategorizador", trimIt:=False)
        RPA_FDA_FechaCategorizacion = SafeGetString(registro, "RPA_FDA_FechaCategorizacion")
        Permeabilidad = SafeGetString(registro, "RPA_FOR_Permeabilidad")
        Conciencia = SafeGetString(registro, "RPA_FOR_Conciencia")
        PatGes = SafeGetString(registro, "RPA_PatGes")
        NombreIngresoBox = SafeGetString(registro, "NombreIngresoBox", trimIt:=False)
        NombreEgresoBox = SafeGetString(registro, "NombreEgresoBox", trimIt:=False)
        tipoMedAlta = SafeGetString(registro, "RPA_FDA_TipoProfeAlta")
        medicoAlta = SafeGetString(registro, "RPA_FDA_MedicoAlta")
        lpp = SafeGetString(registro, "LPP")
    End Sub

    Private Shared Function SafeGetString(r As SqlClient.SqlDataReader, col As String, Optional trimIt As Boolean = True) As String
        Dim ordinal As Integer = r.GetOrdinal(col)
        If r.IsDBNull(ordinal) Then Return String.Empty
        Dim s As String = Convert.ToString(r.GetValue(ordinal))
        If trimIt Then Return s.Trim() Else Return s
    End Function

    Public Property obtPatGesBD() As String
        Get
            Return PatGes
        End Get
        Set(value As String)
            PatGes = value
        End Set
    End Property
    Public Property obtPermeabilidadBD() As String
        Get
            Return Permeabilidad
        End Get
        Set(value As String)
            Permeabilidad = value
        End Set
    End Property
    Public Property obtConcienciaBD() As String
        Get
            Return Conciencia
        End Get
        Set(value As String)
            Conciencia = value
        End Set
    End Property
    Public Property obtRPA_FDA_FechaCategorizacionBD() As String
        Get
            Return RPA_FDA_FechaCategorizacion
        End Get
        Set(value As String)
            RPA_FDA_FechaCategorizacion = value
        End Set
    End Property
    Public Property obtNombreCategorizadorBD() As String
        Get
            Return NombreCategorizador
        End Get
        Set(value As String)
            NombreCategorizador = value
        End Set
    End Property
    Public Property obtNombreIngresoBoxBD() As String
        Get
            Return NombreIngresoBox
        End Get
        Set(value As String)
            NombreIngresoBox = value
        End Set
    End Property
    Public Property obtNombreEgresoBoxBD() As String
        Get
            Return NombreEgresoBox
        End Get
        Set(value As String)
            NombreEgresoBox = value
        End Set
    End Property
    Public Property obtFechaIngresoBD() As String
        Get
            Return FechaIngreso
        End Get
        Set(value As String)
            FechaIngreso = value
        End Set
    End Property
    Public Property obtFechaEgresoBD() As String
        Get
            Return FechaEgreso
        End Get
        Set(value As String)
            FechaEgreso = value
        End Set
    End Property
    Public Property obtRutMatronaBD() As String
        Get
            Return rutMatronaBD
        End Get
        Set(value As String)
            rutMatronaBD = value
        End Set
    End Property

    Public Property obtDestinoPacHospBD() As String
        Get
            Return destinoPacHospBD
        End Get
        Set(value As String)
            destinoPacHospBD = value
        End Set
    End Property

    Public Property obtCategManualBD() As String
        Get
            Return categManualBD
        End Get
        Set(value As String)
            categManualBD = value
        End Set
    End Property

    Public Property obtAlcoholemiaBD() As String
        Get
            Return alcoholemiaBD
        End Get
        Set(value As String)
            alcoholemiaBD = value
        End Set
    End Property

    Public Property obtGradoAlcoBD() As String
        Get
            Return gradoAlcoBD
        End Get
        Set(value As String)
            gradoAlcoBD = value
        End Set
    End Property

    Public Property obtGlasgowBD() As String
        Get
            Return glasgowBD
        End Get
        Set(value As String)
            glasgowBD = value
        End Set
    End Property

    Public Property obtGlastotBD() As String
        Get
            Return glastotBD
        End Get
        Set(value As String)
            glastotBD = value
        End Set
    End Property

    Public Property obtPronosticoBD() As String
        Get
            Return pronosticoBD
        End Get
        Set(value As String)
            pronosticoBD = value
        End Set
    End Property

    Public Property obtDestPacienteBD() As String
        Get
            Return destPacienteBD
        End Get
        Set(value As String)
            destPacienteBD = value
        End Set
    End Property

    Public Property obtObservacionBD() As String
        Get
            Return observacionBD
        End Get
        Set(value As String)
            observacionBD = value
        End Set
    End Property

    Public Property obtDestiOtroBD() As String
        Get
            Return destiOtroBD
        End Get
        Set(value As String)
            destiOtroBD = value
        End Set
    End Property

    Public Property obtHipotDiagnBD() As String
        Get
            Return hipotDiagnBD
        End Get
        Set(value As String)
            hipotDiagnBD = value
        End Set
    End Property

    Public Property obtEnferNotObligBD() As String
        Get
            Return enferNotObligBD
        End Get
        Set(value As String)
            enferNotObligBD = value
        End Set
    End Property

    Public Property obtPronostObsBD() As String
        Get
            Return pronostObsBD
        End Get
        Set(value As String)
            pronostObsBD = value
        End Set
    End Property

    Public Property obtEstadoAtencionBD() As String
        Get
            Return estadoAtencionBD
        End Get
        Set(value As String)
            estadoAtencionBD = value
        End Set
    End Property

    Public Property obtBoxAtencionBD() As String
        Get
            Return boxAtencionBD
        End Get
        Set(value As String)
            boxAtencionBD = value
        End Set
    End Property

    Public Property obtPertinenteBD() As String
        Get
            Return pertinenteBD
        End Get
        Set(value As String)
            pertinenteBD = value
        End Set
    End Property

    Public Property obtCategorizacionBD() As String
        Get
            Return categorizacionBD
        End Get
        Set(value As String)
            categorizacionBD = value
        End Set
    End Property

    Public Property obtHoraIngresoBD() As String
        Get
            Return horaIngresoBD
        End Get
        Set(value As String)
            horaIngresoBD = value
        End Set
    End Property

    Public Property obtHoraEgresoBD() As String
        Get
            Return horaEgresoBD
        End Get
        Set(value As String)
            horaEgresoBD = value
        End Set
    End Property

    Public Property obtTurnoProfeBD() As String
        Get
            Return turnoProfeBD
        End Get
        Set(value As String)
            turnoProfeBD = value
        End Set
    End Property
    Public Property obtTipoProfeBD() As String
        Get
            Return tipoProfeBD
        End Get
        Set(value As String)
            tipoProfeBD = value
        End Set
    End Property
    Public Property obtRegistroEnfermeriaBD() As String
        Get
            Return registroEnfermeriaBD
        End Get
        Set(value As String)
            registroEnfermeriaBD = value
        End Set
    End Property

    Public Property obtAnamnesisBD() As String
        Get
            Return anamnesisBD
        End Get
        Set(value As String)
            anamnesisBD = value
        End Set
    End Property

    Public Property obtExamenFisicoBD() As String
        Get
            Return examenFisicoBD
        End Get
        Set(value As String)
            examenFisicoBD = value
        End Set
    End Property

    Public Property obtEvolucionBD() As String
        Get
            Return evolucionBD
        End Get
        Set(value As String)
            evolucionBD = value
        End Set
    End Property

    Public Property obtCaracterizacionBD() As String
        Get
            Return caracterizacionBD
        End Get
        Set(value As String)
            caracterizacionBD = value
        End Set
    End Property

    Public Property obtPatologiaGesBD() As String
        Get
            Return patologiaGesBD
        End Get
        Set(value As String)
            patologiaGesBD = value
        End Set
    End Property

    Public Property obtIndicacionesAltaBD() As String
        Get
            Return indicacionesAltaBD
        End Get
        Set(value As String)
            indicacionesAltaBD = value
        End Set
    End Property

    Public Property obtRecetaMedicamentosBD() As String
        Get
            Return recetaMedicamentosBD
        End Get
        Set(value As String)
            recetaMedicamentosBD = value
        End Set
    End Property

    Public Property obtReposoBD() As String
        Get
            Return reposoBD
        End Get
        Set(value As String)
            reposoBD = value
        End Set
    End Property

    Public Property obtControlPacBD() As String
        Get
            Return controlPacBD
        End Get
        Set(value As String)
            controlPacBD = value
        End Set
    End Property

    Public Property obtControlLugarBD() As String
        Get
            Return controlLugarBD
        End Get
        Set(value As String)
            controlLugarBD = value
        End Set
    End Property

    Public Property obtControlDetalleBD() As String
        Get
            Return controlDetalleBD
        End Get
        Set(value As String)
            controlDetalleBD = value
        End Set
    End Property

    Public Property obtDiagCie10BD() As String
        Get
            Return diagCie10BD
        End Get
        Set(value As String)
            diagCie10BD = value
        End Set
    End Property

    Public Property obtTurnoBD() As String
        Get
            Return turnoBD
        End Get
        Set(value As String)
            turnoBD = value
        End Set
    End Property
    Public Property obtMedLegalBD() As String
        Get
            Return medLegalBD
        End Get
        Set(value As String)
            medLegalBD = value
        End Set
    End Property
    Public Property obtMotivoLegalBD() As String
        Get
            Return motivoLegalBD
        End Get
        Set(value As String)
            motivoLegalBD = value
        End Set
    End Property
    Public Property obtTipoMedAltaBD() As String
        Get
            Return tipoMedAlta
        End Get
        Set(value As String)
            tipoMedAlta = value
        End Set
    End Property
    Public Property obtMedicoAltaBD() As String
        Get
            Return medicoAlta
        End Get
        Set(value As String)
            medicoAlta = value
        End Set
    End Property
    Public Property obtLPPBD() As String
        Get
            Return lpp
        End Get
        Set(value As String)
            lpp = value
        End Set
    End Property
End Class
