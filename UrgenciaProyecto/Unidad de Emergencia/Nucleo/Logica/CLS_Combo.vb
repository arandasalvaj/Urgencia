Public Class CLS_Combo
    Private id As String
    Private descripcion As String
    Property obtId()
        Get
            obtId = id
        End Get
        Set(value)
            id = value
        End Set
    End Property
    Property obtDescripcion()
        Get
            obtDescripcion = disp
        End Get
        Set(value)
            descripcion = value
        End Set
    End Property
    Public Property Tipo As tipoCombo
    Public Enum tipoCombo
        estadoCancelacion
        formaPago
        tipoAtencion
        tipoAtencionAdmision
        motivoConsulta
        busquedamotivoConsulta
        motivoUbicacion
        transporte
        procedencia
        derivador
        institucional
        tipoBeneficio
        claseAccidente
        causaAnulacion
        causaAnulacionRegistro
        causaAnulacionEgreso
        consultorios
        agenteCausal
        diasSemana
        mecanismos
        colegios
        tipoEstablecimiento
        establecimiento
        curso
        jornada
        region
        ciudad
        comuna
        ocupaciones
        involucrados
        tipoAccidente
        tipoVehiculo
        seguro
        rayos
        discapacidad

        boxAtencion
        notificacionObligatoria
        destinoPaciente
        destinoPacienteHosp
        profesionalesMedUE
        profesionalesMedUEBox
        tipoProfesional
        medicosAlta
        tipoCamaIndicacion
        motivoTraslado

        grupoSanguineo
        diagnosticos
        turnos

        patGes
        lugarCamillas
        camillas
        camillasDisponibilidad
        boxAtencionTraslado

        atencionPaciente

        sala
        bloqueo

        '--alcoholemia
        condicion
        apreciacion
        observacion
        medico
        policial
        juzgado

        '--hospitalizacion
        NivelesCuidados
        areasFuncionales

        '--indicador
        tiempoIndicador

        '---Convergente URG_Minsal
        clasificacionConsulta
    End Enum



    Public Sub New(_val As String, _disp As String)
        val = _val
        disp = _disp
    End Sub

    Private val As String
    Public Property value() As String
        Get
            Return val
        End Get
        Set(value As String)
            val = value
        End Set
    End Property

    Private disp As String
    Public Property display() As String
        Get
            Return disp
        End Get
        Set(value As String)
            disp = value
        End Set
    End Property

    Public Shared Function obtProcedimiento(Tipo As tipoCombo) As String

        Select Case Tipo
            Case tipoCombo.sala
                Return "BD_ENTI_CORPORATIVA..URG_CargaSalas"
            Case tipoCombo.estadoCancelacion
                Return "BD_ENTI_CORPORATIVA..URG_CargaEstadoCance"
            Case tipoCombo.formaPago
                Return "BD_ENTI_CORPORATIVA..URG_CargaFormaPago"
            Case tipoCombo.tipoAtencion
                Return "BD_ENTI_CORPORATIVA..URG_TipoAtencion"
            Case tipoCombo.tipoAtencionAdmision
                Return "BD_ENTI_CORPORATIVA..URG_TipoAtencionAdmision"
            Case tipoCombo.motivoConsulta
                Return "BD_ENTI_CORPORATIVA..URG_MotivoConsul"
            Case tipoCombo.busquedamotivoConsulta
                Return "BD_ENTI_CORPORATIVA..URG_BuscaMotivoConsul"
            Case tipoCombo.motivoUbicacion
                Return "BD_ENTI_CORPORATIVA..URG_MotivoUbicacion"
            Case tipoCombo.transporte
                Return "BD_ENTI_CORPORATIVA..URG_Transporte"
            Case tipoCombo.procedencia
                Return "BD_ENTI_CORPORATIVA..URG_Procedencia"
            Case tipoCombo.derivador
                Return "BD_ENTI_CORPORATIVA..URG_CargaDeriv"
            Case tipoCombo.institucional
                Return "BD_ENTI_CORPORATIVA..URG_CargaInsti"
            Case tipoCombo.tipoBeneficio
                Return "BD_ENTI_CORPORATIVA..URG_TipoBenef"
            Case tipoCombo.claseAccidente
                Return "BD_ENTI_CORPORATIVA..ACC_LoadClaseAccid"
            Case tipoCombo.causaAnulacion
                Return "BD_ENTI_CORPORATIVA..URG_LoadMotivAnulacion"
            Case tipoCombo.causaAnulacionRegistro
                Return "BD_ENTI_CORPORATIVA..URG_LoadMotivAnulacionRegistro"
            Case tipoCombo.causaAnulacionEgreso
                Return "BD_ENTI_CORPORATIVA..URG_LoadMotivAnulacionEgreso"
            Case tipoCombo.consultorios
                Return "BD_ENTI_CORPORATIVA..ATC_CargaDerivador"
            Case tipoCombo.agenteCausal
                Return "BD_ENTI_CORPORATIVA..ACC_LoadAgeCausa"
            Case tipoCombo.diasSemana
                Return "BD_ENTI_CORPORATIVA..DCH_LLenarCbDiaHorarios"
            Case tipoCombo.mecanismos
                Return "BD_ENTI_CORPORATIVA..ACC_LoadMecanismos"
            Case tipoCombo.colegios
                Return "BD_ENTI_CORPORATIVA..ACC_CargaColegio"
            Case tipoCombo.tipoEstablecimiento
                Return "BD_ENTI_CORPORATIVA..ACC_Carga_TipoEstablecimiento"
            Case tipoCombo.establecimiento
                Return "BD_ENTI_CORPORATIVA..ACC_Carga_Establecimiento"
            Case tipoCombo.curso
                Return "BD_ENTI_CORPORATIVA..ACC_LoadCurso"
            Case tipoCombo.jornada
                Return "BD_ENTI_CORPORATIVA..ACC_LoadJornada"
            Case tipoCombo.region
                Return "BD_ENTI_CORPORATIVA..ATAPAC_BuscarRegion"
            Case tipoCombo.ciudad
                Return "BD_ENTI_CORPORATIVA..ATAPAC_BuscarCiudad"
            Case tipoCombo.comuna
                Return "BD_ENTI_CORPORATIVA..ATAPAC_BuscarComuna"
            Case tipoCombo.ocupaciones
                Return "BD_ENTI_CORPORATIVA..ACC_LoadOcupaciones"
            Case tipoCombo.involucrados
                Return "BD_ENTI_CORPORATIVA..ACC_LoadInvolucrados"
            Case tipoCombo.tipoAccidente
                Return "BD_ENTI_CORPORATIVA..ACC_LoadTipoAccidentes"
            Case tipoCombo.tipoVehiculo
                Return "BD_ENTI_CORPORATIVA..ACC_LoadTipoVehiculos"
            Case tipoCombo.seguro
                Return "BD_ENTI_CORPORATIVA..ACC_ComSegurosCombo"
            Case tipoCombo.boxAtencion
                Return "BD_ENTI_CORPORATIVA..URG_CargaBoxUrgencia"
            Case tipoCombo.notificacionObligatoria
                Return "BD_ENTI_CORPORATIVA..URG_CargaEnferNot"
            Case tipoCombo.destinoPaciente
                Return "BD_ENTI_CORPORATIVA..URG_CargaDestinoPac"
            Case tipoCombo.destinoPacienteHosp
                Return "BD_ENTI_CORPORATIVA..URG_CargaDestinoPacHosp"
            Case tipoCombo.profesionalesMedUE
                Return "BD_ENTI_CORPORATIVA..PRO_ObtieneMedicosTipo"
            Case tipoCombo.profesionalesMedUEBox
                Return "BD_ENTI_CORPORATIVA..PRO_ObtieneMedicosTipoUrgencia"
            Case tipoCombo.tipoProfesional
                Return "BD_ENTI_CORPORATIVA..URG_CargaTipoProf"
            Case tipoCombo.grupoSanguineo
                Return "BD_ENTI_CORPORATIVA..ATAPAC_LlenarCbGrSang"
            Case tipoCombo.diagnosticos
                Return "BD_ENTI_CORPORATIVA..ObtenerDiagnosticos"
            Case tipoCombo.turnos
                Return "BD_ENTI_CORPORATIVA..ATAAGE_LlenarTurnoUnidadEmergencia"
            Case tipoCombo.patGes
                Return "BD_HCE..PRO_HCE_TipoGes_Sel"
            Case tipoCombo.lugarCamillas
                Return "BD_ENTI_CORPORATIVA..URG_TAB_URG_SALAS_SEL"
            Case tipoCombo.camillas
                Return "BD_ENTI_CORPORATIVA..URG_BuscarCamillas"
            Case tipoCombo.camillasDisponibilidad
                Return "BD_ENTI_CORPORATIVA..URG_BuscarCamillasDisponibilidad"
            Case tipoCombo.boxAtencionTraslado
                Return "BD_ENTI_CORPORATIVA..URG_CargaBoxUrgenciaTraslado"
            Case tipoCombo.bloqueo
                Return "BD_ENTI_CORPORATIVA..ATC_CausaNoDisp"
            Case tipoCombo.rayos
                Return "BD_ENTI_CORPORATIVA..URG_TipoClasiRayos"
            Case tipoCombo.condicion
                Return "BD_ENTI_CORPORATIVA..URG_CBX_CondAlcoholemia"
            Case tipoCombo.observacion
                Return "BD_ENTI_CORPORATIVA..URG_CBX_Observacion"
            Case tipoCombo.apreciacion
                Return "BD_ENTI_CORPORATIVA..URG_CBX_ApreciacionClinica"
            Case tipoCombo.medico
                Return ("BD_ENTI_CORPORATIVA..URG_ObtieneMedicosUrgencia")
            Case tipoCombo.juzgado
                Return "BD_ENTI_CORPORATIVA..URG_CBX_JuzgadosFiscalia"
            Case tipoCombo.policial
                Return "BD_ENTI_CORPORATIVA..URG_CBX_UnidadPolicial"
            Case tipoCombo.medicosAlta
                Return "BD_ENTI_CORPORATIVA..URG_CBX_UnidadPolicial"
            Case tipoCombo.NivelesCuidados
                Return "BD_ENTI_CORPORATIVA..URG_GetNivelesCuidado"
            Case tipoCombo.areasFuncionales
                Return "BD_ENTI_CORPORATIVA..ATC_GetAreasFuncionales"
            Case tipoCombo.atencionPaciente
                Return "BD_ENTI_CORPORATIVA..URG_PacientesNoRut"
            Case tipoCombo.discapacidad
                Return "BD_ENTI_CORPORATIVA..URG_ListarDiscapacidad"
            Case tipoCombo.tipoCamaIndicacion
                Return "BD_ENTI_CORPORATIVA..URG_ObtenerTipoCamaIndicacion"
            Case tipoCombo.tiempoIndicador
                Return "BD_ENTI_CORPORATIVA..URG_CbxTiempoIndicador"
            Case tipoCombo.motivoTraslado
                Return "BD_ENTI_CORPORATIVA..URG_CbxMotivoTraslado"
            Case tipoCombo.clasificacionConsulta
                Return "BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetClasificacionConsulta"
            Case Else
                Return ""
        End Select
    End Function

    Public Shared Function obtNomCodigo(Tipo As tipoCombo) As String

        Select Case Tipo
            Case tipoCombo.estadoCancelacion
                Return "TAB_EstadCanceCodigo"
            Case tipoCombo.formaPago
                Return "TAB_FormaPagoCodigo"
            Case tipoCombo.tipoAtencion
                Return "TAB_TipoUrgenciaCodigo"
            Case tipoCombo.tipoAtencionAdmision
                Return "TAB_TipoUrgenciaCodigo"
            Case tipoCombo.busquedamotivoConsulta
                Return "TAB_MotConCodigo"
            Case tipoCombo.motivoConsulta
                Return "TAB_MotConCodigo"
            Case tipoCombo.motivoUbicacion
                Return "TAB_MotUbicacionCodigo"
            Case tipoCombo.transporte
                Return "TAB_Codigo"
            Case tipoCombo.procedencia
                Return "SER_PRO_Codigo"
            Case tipoCombo.derivador
                Return "SER_DER_Codigo"
            Case tipoCombo.institucional
                Return "CON_CON_Codigo"
            Case tipoCombo.tipoBeneficio
                Return "TAB_TipoBenefCodigo"
            Case tipoCombo.claseAccidente
                Return "ACC_ClaseAccCodigo"
            Case tipoCombo.causaAnulacion
                Return "TAB_CodigoElimina"
            Case tipoCombo.causaAnulacionRegistro
                Return "TAB_CodigoElimina"
            Case tipoCombo.causaAnulacionEgreso
                Return "TAB_CodigoElimina"
            Case tipoCombo.consultorios
                Return "SER_DER_Codigo"
            Case tipoCombo.agenteCausal
                Return "ACC_AgeCausa"
            Case tipoCombo.diasSemana
                Return "TAB_Codigo"
            Case tipoCombo.mecanismos
                Return "ACC_Mecanismo"
            Case tipoCombo.colegios
                Return "TAB_ColegioCodigo"
            Case tipoCombo.tipoEstablecimiento
                Return "Codigo"
            Case tipoCombo.establecimiento
                Return "Codigo"
            Case tipoCombo.curso
                Return "TAB_CursoCodigo"
            Case tipoCombo.jornada
                Return "TAB_JornadaCodigo"
            Case tipoCombo.region
                Return "DVP_REG_Codigo"
            Case tipoCombo.ciudad
                Return "TAB_Ciudad_Codigo"
            Case tipoCombo.comuna
                Return "DVP_COM_Codigo"
            Case tipoCombo.ocupaciones
                Return "ACC_Ocupacion"
            Case tipoCombo.involucrados
                Return "ACC_Involucrado"
            Case tipoCombo.tipoAccidente
                Return "ACC_TipoAccidente"
            Case tipoCombo.tipoVehiculo
                Return "ACC_TipoVehiculo"
            Case tipoCombo.seguro
                Return "ACC_ComSegurosCodigo"
            Case tipoCombo.boxAtencion
                Return "TAB_BoxCodigo"
            Case tipoCombo.notificacionObligatoria
                Return "TAB_EnferNotCodigo"
            Case tipoCombo.destinoPaciente
                Return "TAB_Cod_DestinoPac"
            Case tipoCombo.destinoPacienteHosp
                Return "TAB_Cod_DestinoPacHosp"
            Case tipoCombo.profesionalesMedUE
                Return "RutMedico"
            Case tipoCombo.profesionalesMedUEBox
                Return "RutMedico"
            Case tipoCombo.grupoSanguineo
                Return "TAB_Codigo"
            Case tipoCombo.diagnosticos
                Return "CODIGO"
            Case tipoCombo.turnos
                Return "TAB_CodTurno"
            Case tipoCombo.patGes
                Return "HCE_CodGes"
            Case tipoCombo.lugarCamillas
                Return "TAB_URG_ID_Sala"
            Case tipoCombo.camillas
                Return "SER_OBJ_Codigo"
            Case tipoCombo.camillasDisponibilidad
                Return "SER_OBJ_Codigo"
            Case tipoCombo.boxAtencionTraslado
                Return "TAB_BoxCodigo"
            Case tipoCombo.bloqueo
                Return "TAB_Codigo"
            Case tipoCombo.tipoProfesional
                Return "TAB_PRO_Codigo"
            Case tipoCombo.rayos
                Return "TAB_CodRayos"
            Case tipoCombo.apreciacion
                Return "TAB_Codigo"
            Case tipoCombo.observacion
                Return "TAB_Codigo"
            Case tipoCombo.condicion
                Return "TAB_Codigo"
            Case tipoCombo.medico
                Return "rut"
            Case tipoCombo.juzgado
                Return "TAB_Codigo"
            Case tipoCombo.policial
                Return "TAB_Codigo"
            Case tipoCombo.medicosAlta
                Return "TAB_Codigo"
            Case tipoCombo.NivelesCuidados
                Return "ID_NivelCuidado"
            Case tipoCombo.areasFuncionales
                Return "TAB_Codigo"
            Case tipoCombo.atencionPaciente
                Return "PACNumero"
            Case tipoCombo.discapacidad
                Return "Codigo"
            Case tipoCombo.tipoCamaIndicacion
                Return "TAB_Codigo"
            Case tipoCombo.tiempoIndicador
                Return "TAB_Codigo"
            Case tipoCombo.motivoTraslado
                Return "TAB_Codigo"
            Case tipoCombo.clasificacionConsulta
                Return "Codigo"
            Case Else
                Return ""
        End Select
    End Function

    Public Shared Function obtNomDescripcion(Tipo As tipoCombo) As String

        Select Case Tipo
            Case tipoCombo.estadoCancelacion
                Return "TAB_EstadCanceGlosa"
            Case tipoCombo.formaPago
                Return "TAB_FormaPagoGlosa"
            Case tipoCombo.tipoAtencion
                Return "TAB_TipoUrgenciaGlosa"
            Case tipoCombo.tipoAtencionAdmision
                Return "TAB_TipoUrgenciaGlosa"
            Case tipoCombo.busquedamotivoConsulta
                Return "TAB_MotConGlosa"
            Case tipoCombo.motivoConsulta
                Return "TAB_MotConGlosa"
            Case tipoCombo.motivoUbicacion
                Return "TAB_MotUbicacion"
            Case tipoCombo.transporte
                Return "TAB_Text"
            Case tipoCombo.procedencia
                Return "SER_PRO_Descripcio"
            Case tipoCombo.derivador
                Return "SER_DER_Descripcio"
            Case tipoCombo.institucional
                Return "CON_CON_Descripcio"
            Case tipoCombo.tipoBeneficio
                Return "TAB_TipoBenefGlosa"
            Case tipoCombo.claseAccidente
                Return "TAB_ClaseAccidenteGlosa"
            Case tipoCombo.causaAnulacion
                Return "TAB_GlosaElimina"
            Case tipoCombo.causaAnulacionRegistro
                Return "TAB_GlosaElimina"
            Case tipoCombo.causaAnulacionEgreso
                Return "TAB_GlosaElimina"
            Case tipoCombo.consultorios
                Return "SER_DER_Descripcio"
            Case tipoCombo.agenteCausal
                Return "TAB_AgeCausaGlosa"
            Case tipoCombo.diasSemana
                Return "TAB_Text"
            Case tipoCombo.mecanismos
                Return "TAB_MecanismoGlosa"
            Case tipoCombo.colegios
                Return "TAB_ColegioGlosa"
            Case tipoCombo.tipoEstablecimiento
                Return "Descripcion"
            Case tipoCombo.establecimiento
                Return "Descripcion"
            Case tipoCombo.curso
                Return "TAB_CursoGlosa"
            Case tipoCombo.jornada
                Return "TAB_JornadaGlosa"
            Case tipoCombo.region
                Return "DVP_REG_Glosa"
            Case tipoCombo.ciudad
                Return "TAB_Ciudad_Glosa"
            Case tipoCombo.comuna
                Return "DVP_COM_Glosa"
            Case tipoCombo.ocupaciones
                Return "TAB_OcupacionGlosa"
            Case tipoCombo.involucrados
                Return "ACC_InvolucradoGlosa"
            Case tipoCombo.tipoAccidente
                Return "TAB_TipoAccidenteGlosa"
            Case tipoCombo.tipoVehiculo
                Return "TAB_TipoVehiculoGlosa"
            Case tipoCombo.seguro
                Return "ACC_ComSeguros"
            Case tipoCombo.boxAtencion
                Return "TAB_BoxText"
            Case tipoCombo.notificacionObligatoria
                Return "TAB_EnferNotGlosa"
            Case tipoCombo.destinoPaciente
                Return "TAB_Text_DestinoPac"
            Case tipoCombo.destinoPacienteHosp
                Return "TAB_Text_DestinoPacHosp"
            Case tipoCombo.profesionalesMedUE
                Return "MedResponsGlosa"
            Case tipoCombo.profesionalesMedUEBox
                Return "MedResponsGlosa"
            Case tipoCombo.grupoSanguineo
                Return "TAB_Text"
            Case tipoCombo.diagnosticos
                Return "NOMBRE"
            Case tipoCombo.turnos
                Return "TAB_GlsTurno"
            Case tipoCombo.patGes
                Return "HCE_DescripcionGes"
            Case tipoCombo.lugarCamillas
                Return "TAB_URG_Sala_Descripcion"
            Case tipoCombo.camillas
                Return "RPA_FOR_NumerFormu"
            Case tipoCombo.camillasDisponibilidad
                Return "SER_OBJ_Descripcio"
            Case tipoCombo.boxAtencionTraslado
                Return "TAB_BoxText"
            Case tipoCombo.bloqueo
                Return "TAB_Text"
            Case tipoCombo.tipoProfesional
                Return "TAB_PRO_Nombres"
            Case tipoCombo.rayos
                Return "TAB_DescripcionRayos"
            Case tipoCombo.condicion
                Return "TAB_Descripcion"
            Case tipoCombo.observacion
                Return "TAB_Descripcion"
            Case tipoCombo.apreciacion
                Return "TAB_Descripcion"
            Case tipoCombo.medico
                Return "nombre"
            Case tipoCombo.juzgado
                Return "TAB_Descripcion"
            Case tipoCombo.policial
                Return "TAB_Descripcion"
            Case tipoCombo.medicosAlta
                Return "TAB_Descripcion"
            Case tipoCombo.NivelesCuidados
                Return "TAB_Descripcion"
            Case tipoCombo.areasFuncionales
                Return "TAB_Descripcion"
            Case tipoCombo.atencionPaciente
                Return "Detalle"
            Case tipoCombo.discapacidad
                Return "Descripcion"
            Case tipoCombo.tipoCamaIndicacion
                Return "TAB_Descripcion"
            Case tipoCombo.tiempoIndicador
                Return "TAB_Tex"
            Case tipoCombo.motivoTraslado
                Return "TAB_Text"
            Case tipoCombo.clasificacionConsulta
                Return "Descripcion"
            Case Else
                Return ""
        End Select
    End Function

    Shared Function obtNomParametros(Tipo As tipoCombo) As List(Of String)
        obtNomParametros = New List(Of String)
        Select Case Tipo
            Case tipoCombo.profesionalesMedUE
                obtNomParametros.Add("Tipo")
            Case tipoCombo.profesionalesMedUEBox
                obtNomParametros.Add("box")
            Case tipoCombo.motivoUbicacion
                obtNomParametros.Add("TAB_MotConCodigo")
            Case tipoCombo.derivador
                obtNomParametros.Add("SER_PRO_Codigo")
            Case tipoCombo.institucional
                obtNomParametros.Add("TAB_FormaPagoCodigo")
            Case tipoCombo.causaAnulacion
                obtNomParametros.Add("Estado")
            Case tipoCombo.causaAnulacionRegistro
                obtNomParametros.Add("Estado")
            Case tipoCombo.consultorios
                obtNomParametros.Add("SER_PRO_Codigo")
            Case tipoCombo.establecimiento
                obtNomParametros.Add("TAB_TipoEstablecimiento")
            Case tipoCombo.ciudad
                obtNomParametros.Add("TAB_Region_Codigo")
            Case tipoCombo.comuna
                obtNomParametros.Add("Region")
                obtNomParametros.Add("Provincia")
            Case tipoCombo.camillas
                obtNomParametros.Add("SER_OBJ_Codigo")
            Case tipoCombo.camillasDisponibilidad
                obtNomParametros.Add("TAB_URG_ID_Sala")
                obtNomParametros.Add("Disponibilidad")
                obtNomParametros.Add("RPA_FOR_NumerFormu")
            Case tipoCombo.boxAtencionTraslado
                obtNomParametros.Add("TAB_BoxCodigo")
            Case tipoCombo.destinoPacienteHosp
                obtNomParametros.Add("box")
            Case tipoCombo.areasFuncionales
                obtNomParametros.Add("idNivelCuidado")
            Case Else

        End Select
    End Function
End Class
