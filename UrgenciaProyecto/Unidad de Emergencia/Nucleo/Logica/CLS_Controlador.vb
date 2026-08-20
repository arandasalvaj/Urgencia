'Controlador de logica, es el encargado de recibir las 
'solicitudes provenientes de la capa de interfaz de usuario.
' @author Patricio Marín Tapia
Imports System.IO '.MemoryStream
Imports System.Drawing.Imaging
Imports Unidad_de_Emergencia.Logica.DireccionFtp
Imports Unidad_de_Emergencia

Public Class CLS_Controlador

    Public a As String
    Dim b As String
    Dim c As String
    Dim d As String
    Dim e As String


    Private dau_Controlador As CLS_Dau
    Private Usuario_Controlador As CLS_Usuario

    Public Sub New()
        Usuario_Controlador = Nothing
    End Sub

    Public Function obtnerUrgenciasActivas() As Integer
        obtnerUrgenciasActivas = CLS_ControladorBD.Instancia.obtnerUrgenciasActivas
    End Function

    Public Sub Cerrar_Formulario(Obj_Formulario As Form)
        Obj_Formulario.Dispose()
    End Sub

    Public Sub Llenar_ComboServidores(combo As ComboBox)
        Dim Datos As List(Of CLS_Combo) = CLS_ControladorBD.Instancia.Llenar_ComboServidores
        combo.DataSource = Datos
        combo.DisplayMember = "display"
        If combo.Items.Count = 0 Then
            'combo.Items.Add("SOCOMPA")
            'combo.Items.Add("MEJILLONES")
            'combo.Items.Add("TALTAL")
            'combo.Items.Add("TOCOPILLA")
            combo.Items.Add("CALAMA")
            'combo.Items.Add("CALAMA_TEST")
            'combo.Items.Add("CON")
            combo.Items.Add("DESARROLLO")
        End If
        combo.SelectedIndex = 0
    End Sub

    Public Function obtenerNombreProfesional(rutProf As String) As String
        obtenerNombreProfesional = CLS_ControladorBD.Instancia.obtenerNombreProfesional(rutProf)
    End Function

    Public Sub Terminar_Aplicacion(Obj_Formulario As Form)
        Obj_Formulario.Hide()
        End
    End Sub

    Public Function SaveFavorito(newFavorito As Favorito) As Boolean
        Return CLS_ControladorBD.Instancia.SaveFavorito(newFavorito)
    End Function
    Public Function DeleteFavorito(id As Integer) As Boolean
        Return CLS_ControladorBD.Instancia.DeleteFavorito(id)
    End Function
    Public Function ingresarIndicacionTipoCama(numForm As String, usuario As String, tipocama As String, tipoIndicacion As String) As String
        ingresarIndicacionTipoCama = CLS_ControladorBD.Instancia.ingresarIndicacionTipoCama(numForm, usuario, tipocama, tipoIndicacion)
    End Function

    Public Shared Sub Abrir_Formulario(Obj_Formulario As Form, modal As Boolean)
        Obj_Formulario.Activate()
        Obj_Formulario.BringToFront()
        If modal Then
            Obj_Formulario.ShowDialog()
        Else
            Obj_Formulario.Show()
        End If

    End Sub

    Public Function autentificarUsuario(usuario As String, contraseña As String, servidor As String) As CLS_Usuario
        Dim objUsuarioBD As CLS_UsuarioBD = CLS_ControladorBD.Instancia.autentificarUsuario(usuario, contraseña, servidor)
        If objUsuarioBD IsNot Nothing Then
            Usuario_Controlador = New CLS_Usuario(CLS_ControladorBD.Instancia.autentificarUsuario(usuario, contraseña, servidor))


        End If
        Return Usuario_Controlador
    End Function

    Public Property get_Usuario() As CLS_Usuario
        Get
            Return Usuario_Controlador
        End Get
        Set(value As CLS_Usuario)
            Usuario_Controlador = value
        End Set
    End Property

    Public Function buscarConexionFonasa() As Boolean
        buscarConexionFonasa = CLS_ControladorBD.Instancia.buscarConexionFonasa()
    End Function

    Public Function getPacienteAct() As CLS_Paciente
        getPacienteAct = dau_Controlador.obtPaciente
    End Function

    Public Function grabarDatos(ByVal indicardorUser As CLS_IndicadorStatistics) As String
        grabarDatos = CLS_ControladorBD.Instancia.grabarDatos(indicardorUser)
    End Function


    Public Function getDau() As CLS_Dau
        Return dau_Controlador
    End Function

    Public Function buscarAbandono(numForm As String) As String
        buscarAbandono = CLS_ControladorBD.Instancia.buscarAbandono(numForm)
    End Function

    Public Sub NuevaColumna(obj_Grilla As DataGridView)
        obj_Grilla.Rows.Add()
    End Sub
    Public Function BuscarFecha() As String
        Return CLS_ControladorBD.Instancia.BuscarFecha
    End Function
    Public Function getTiempo() As CLS_Tiempo
        Return CLS_ControladorBD.Instancia.getTiempo
    End Function
    Public Sub LlenarComboClave(Var_tipo As CLS_Combo.tipoCombo, Var_Clave As String, combo As ComboBox, Edificio As String)
        Dim Datos As List(Of CLS_Combo) = CLS_ControladorBD.Instancia.llenarComboClave(Var_tipo, Var_Clave, Edificio)
        combo.DataSource = Datos
        combo.DisplayMember = "obtDescripcion"

    End Sub
    Public Sub LlenarCombo(Var_Tipo As CLS_Combo.tipoCombo, parametros As List(Of String), combo As ComboBox)
        Dim Datos As List(Of CLS_Combo) = CLS_ControladorBD.Instancia.llenarCombo(Var_Tipo, parametros)
        combo.DataSource = Datos
        combo.DisplayMember = "display"
        combo.ValueMember = "value"
        combo.SelectedIndex = -1
        combo.DropDownStyle = ComboBoxStyle.DropDownList
        combo.AutoCompleteSource = AutoCompleteSource.ListItems
        combo.AutoCompleteMode = AutoCompleteMode.Suggest
    End Sub

    Public Function obtenerLugarAtencion(numForm As String) As CLS_LugarAtencion
        obtenerLugarAtencion = New CLS_LugarAtencion(CLS_ControladorBD.Instancia.obtenerLugarAtencion(numForm))
    End Function

    Public Function LlenarCombo(Var_Tipo As CLS_Combo.tipoCombo, parametros As List(Of String)) As List(Of CLS_Combo)
        Return CLS_ControladorBD.Instancia.llenarCombo(Var_Tipo, parametros)
    End Function

    Public Sub guardarCie10(codCie10 As Object, userFav As String)
        CLS_ControladorBD.Instancia.guardarCie10(codCie10, userFav)
    End Sub


    'Módulo de Ingreso de Datos de Urgencia

    Public Function verificarRut(rut As String) As Boolean
        Dim varDigito, rtu As String
        Dim varDigitoEnt, VarRutEnt As Long
        Dim varSuma2, varDigCalculado As Long
        Dim cantrut, varContRut As Integer

        If (Len(Trim(rut)) <> 0) Then

            cantrut = Len(Trim(rut))
            rtu = Mid(rut, cantrut)
            varDigito = rtu

            If (varDigito = "k") Or (varDigito = "K") Then
                varDigitoEnt = 10
            Else
                If (varDigito = "0") Then
                    varDigitoEnt = 11
                Else
                    varDigitoEnt = Val(varDigito)
                End If
            End If
            VarRutEnt = Val(rut)
            varSuma2 = 0
            varContRut = 2
            While (varContRut <= 7)
                varSuma2 = varSuma2 + (VarRutEnt Mod 10) * varContRut
                VarRutEnt = Int(VarRutEnt / 10)
                varContRut = varContRut + 1
            End While
            varSuma2 = varSuma2 + (VarRutEnt Mod 10) * 2
            VarRutEnt = Int(VarRutEnt / 10)
            varSuma2 = varSuma2 + (VarRutEnt Mod 10) * 3
            VarRutEnt = Int(VarRutEnt / 10)
            varDigCalculado = 11 - (varSuma2 Mod 11)

            If (varDigCalculado = varDigitoEnt) Then
                verificarRut = True
            Else
                verificarRut = False
            End If
        Else
            verificarRut = False
        End If

    End Function

    Public Function completaRut(rut As String) As String
        Dim tam, tamA, tamB As Integer
        Dim i As Integer
        Dim a, b As String

        tam = InStr(1, rut, "-", 1) - 1
        'x = Len(RUT) - 2
        a = Mid(rut, 1, tam)
        b = Mid(rut, tam + 2, 5)

        tamA = Len(a)
        tamB = Len(b)

        If (tamA < 8) Then
            tam = 8 - tamA
            For i = 1 To tam
                a = "0" + a
            Next i
        End If

        If (tamB < 1) Then b = "0"

        completaRut = a + "-" + b
    End Function
    Public Function agregaCeros(Rut As String) As String
        Dim largo As Integer
        Dim CanCeros As Integer
        Dim j As Integer
        largo = Len(Rut)
        If largo < 10 Then
            CanCeros = 10 - largo
            For j = 1 To CanCeros
                Rut = "0" + Rut
            Next
        End If
        agregaCeros = Rut
    End Function
    Public Function buscaPacientePorRut(rut As String) As CLS_Paciente
        buscaPacientePorRut = New CLS_Paciente(CLS_ControladorBD.Instancia.buscaPacientePorRut(rut))
    End Function
    Public Function generarIndicadorSaturacion(userType As String) As CLS_NedocsCedocs
        generarIndicadorSaturacion = New CLS_NedocsCedocs(CLS_ControladorBD.Instancia.generarIndSaturacion(userType))
    End Function
    Public Function buscaPacientePorNumPac(numPaciente As Integer) As CLS_Paciente
        buscaPacientePorNumPac = New CLS_Paciente(CLS_ControladorBD.Instancia.buscaPacientePorNumPac(numPaciente))
    End Function

    Public Function buscaPacientePorNumFicha(nFicha As Integer) As CLS_Paciente
        buscaPacientePorNumFicha = New CLS_Paciente(CLS_ControladorBD.Instancia.buscaPacientePorNumFicha(nFicha))
    End Function

    Public Function cargarFotografia(numPac As Integer) As Byte()
        cargarFotografia = CLS_ControladorBD.Instancia.cargarFotografia(numPac)
    End Function

    'PROCEDIMIENTO NUEVO PARA TRAER FECHA DEL SERVIDOR
    Public Function VBG_SC_VB_URG_TraeFecha_Exec() As String
        VBG_SC_VB_URG_TraeFecha_Exec = CLS_ControladorBD.Instancia.VBG_SC_VB_URG_TraeFecha_Exec()
    End Function

    Public Function existeArchivoCI(obtNumPaciente As Integer) As String
        existeArchivoCI = CLS_ControladorBD.Instancia.existeArchivoCI(obtNumPaciente)
    End Function

    Public Function obtenerDatosCI(obtNumPaciente As Integer) As CLS_Carnet
        obtenerDatosCI = New CLS_Carnet(CLS_ControladorBD.Instancia.obtenerDatosCI(obtNumPaciente))
    End Function

    Public Function SC_URG_URG_AnulaDAU_Exec(numForm As String) As String
        SC_URG_URG_AnulaDAU_Exec = CLS_ControladorBD.Instancia.SC_URG_URG_AnulaDAU_Exec(numForm)
    End Function

    Public Function VBG_SC_URG_DesAnulaDAU_Exec(numForm As String) As String
        VBG_SC_URG_DesAnulaDAU_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_DesAnulaDAU_Exec(numForm)
    End Function


    Public Function GrabarEstadoFormulario(numForm As String, fecha As String, estado As String, causa As String, usuario As String,
                                           observacion As String) As String
        GrabarEstadoFormulario = CLS_ControladorBD.Instancia.GrabarEstadoFormulario(numForm, fecha, estado, causa, usuario, observacion)
    End Function
    Public Function BuscarUsuario(login As String)
        BuscarUsuario = CLS_ControladorBD.Instancia.BuscarUsuario(login)
    End Function
    '************
    Public Function readini() As String
        Dim fso, f
        Dim paso As Integer
        Dim i As Integer
        Dim pos As Integer
        Dim msg As String

        Const ParaLeer = 1, ParaEscribir = 2

        On Error GoTo err

        Dim res As String = ""
        fso = CreateObject("Scripting.FileSystemObject")
        i = 1
        f = fso.OpenTextFile("C:\windows\emergencia.ini", ParaLeer, False)
        i = 2
        Do While res <> "[" + "Graba" + "]"
            res = f.ReadLine
        Loop

        i = 3
        If res = "[" + "Graba" + "]" Then
            res = ""
            Do While res = ""
                res = f.ReadLine
                pos = InStr(1, res, "genera_dau")
                If pos <> 0 Then
                    pos = InStr(pos, res, "=")
                    res = Mid(res, pos + 1)
                Else
                    res = ""
                End If
            Loop
        Else
            msg = "Error: En lectura de archivo " & "C:\windows\emergencia.ini" & Chr(10)
            msg = msg & "Grupo  : " & Left("Graba", 20) & Chr(10)
            msg = msg & "key    : " & Left("genera_dau", 20) & Chr(10)
            MsgBox(msg)
        End If

        If res = "" Then
            msg = "Error: En lectura de archivo " & "C:\windows\emergencia.ini" & Chr(10)
            msg = msg & "Grupo  : " & Left("Graba", 20) & Chr(10)
            msg = msg & "key    : " & Left("genera_dau", 20) & Chr(10)
            MsgBox(msg)
        End If

        readini = Trim(res)
        f.Close()

        GoTo salir

err:
        If i = 1 Then
            MsgBox("Error # " & CStr(Err.Number) & " " & Err.Description & ": " & "C:\windows\emergencia.ini")
        End If
        If i = 2 Then
            msg = "Error: En lectura de archivo " & "C:\windows\emergencia.ini" & Chr(10)
            msg = msg & "no se encuentra Grupo : " & Left("Graba", 20) & Chr(10)
            MsgBox(msg)
            f.Close()
        End If
        If i = 3 Then
            msg = "Error: En lectura de archivo " & "C:\windows\emergencia.ini" & Chr(10)
            msg = msg & "no se encuentra key : " & Left("genera_dau", 20) & Chr(10)
            MsgBox(msg)
            f.Close()
        End If

        Err.Clear()    ' Limpia el error.

salir:
    End Function



    Public Function VBG_SC_URG_ValidaExisteDAU_Exec(numForm As String) As String
        VBG_SC_URG_ValidaExisteDAU_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
    End Function

    Public Function VBG_SC_URG_GeneraCorrelaSemi_Exec() As String
        VBG_SC_URG_GeneraCorrelaSemi_Exec = Mid(CLS_ControladorBD.Instancia.VBG_SC_URG_GeneraCorrelaSemi_Exec(), 1, 4)
    End Function

    Public Function VBG_SC_URG_GeneraCorrelaDia_Exec() As String
        VBG_SC_URG_GeneraCorrelaDia_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_GeneraCorrelaDia_Exec()
    End Function


    Public Function obtenerCorrelaYearMesDia() As String
        obtenerCorrelaYearMesDia = CLS_ControladorBD.Instancia.obtenerCorrelaYearMesDia()
    End Function
    Public Function VBG_SC_URG_GrabaForm_Exec(numFormu As String, fechaSolic As String, codProcedencia As String, codDerivador As String,
                                              estadoCancelacion As String, codTipoPrevision As String, codPrevision As String, tipoUrgenciaCodigo As String,
                                              motivConsulta As String, codClaseAccidente As String, textoEnfermedad As String, codMedioTransporte As String,
                                              numAmbulancia As String, codMotivoConsulta As String, codMotivoUbicacionCons As String, nomAcomp As String,
                                              rutAcomp As String, telAcomp As String, modalidad As String, numPaciente As Integer, edad As Integer,
                                              salaEspera As String, qtc As Integer, edificio As Integer, admision As Integer, pacDiscapacidad As String,
                                              lugaracc As String) As String
        VBG_SC_URG_GrabaForm_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_GrabaForm_Exec(numFormu, fechaSolic, codProcedencia, codDerivador, estadoCancelacion, codTipoPrevision, codPrevision,
                                                                           tipoUrgenciaCodigo, motivConsulta, codClaseAccidente, textoEnfermedad, codMedioTransporte, numAmbulancia,
                                                                           codMotivoConsulta, codMotivoUbicacionCons, nomAcomp, rutAcomp, telAcomp, modalidad, numPaciente, edad,
                                                                           salaEspera, qtc, edificio, admision, pacDiscapacidad, lugaracc)
    End Function

    Public Sub GrabaMotivoSinRut(numForm As String, motivo As String)
        CLS_ControladorBD.Instancia.GrabaMotivoSinRut(numForm, motivo)
    End Sub

    Public Sub EjecutarAtencionDirecta(numForm As String)
        CLS_ControladorBD.Instancia.EjecutarAtencionDirecta(numForm)
    End Sub

    Public Sub MarcaAtencionDirecta(numForm As String, atencionDirecta As String)
        CLS_ControladorBD.Instancia.MarcaAtencionDirecta(numForm, atencionDirecta)
    End Sub

    Public Function valorizarPrestacion(numForm As String, tipoUrgenciaCodigo As String, modalidad As String, medioTransCodigo As String,
                                        codPrevision As String, codTipoPrevision As String, tipoLlamada As Integer, tipoAtencionCodigo As String,
                                        numPaciente As Integer) As String
        valorizarPrestacion = CLS_ControladorBD.Instancia.valorizarPrestacion(numForm, tipoUrgenciaCodigo, modalidad, medioTransCodigo, codPrevision, codTipoPrevision, tipoLlamada,
                                                               tipoAtencionCodigo, numPaciente)
    End Function

    Public Function valorizarPrestacionProced(numForm As String, modalidad As String, codPrevision As String, codTipoPrevision As String,
                                              tipoAtencionCodigo As String, numPaciente As Integer, codMaterial As String, cantidad As Integer,
                                              lugarCall As Integer, tipoMovim As String, corrIns As Integer) As String
        valorizarPrestacionProced = CLS_ControladorBD.Instancia.valorizarPrestacionProced(numForm, modalidad, codPrevision, codTipoPrevision,
                                              tipoAtencionCodigo, numPaciente, codMaterial, cantidad, lugarCall, tipoMovim, corrIns)
    End Function

    Public Function VBG_SC_RECAUD_CambiarProgramaAmb_Exec(numForm As String, codPrevisionPaciente As String, codPrevisionDau As String,
                                                          codTipoPrevisionDau As String) As String
        VBG_SC_RECAUD_CambiarProgramaAmb_Exec = CLS_ControladorBD.Instancia.VBG_SC_RECAUD_CambiarProgramaAmb_Exec(numForm, codPrevisionPaciente, codPrevisionDau, codTipoPrevisionDau)
    End Function

    Public Function ingresarDatosTraslado(numForm As String, detalle As String, motivo As String, cambioEdificio As String) As String
        ingresarDatosTraslado = CLS_ControladorBD.Instancia.ingreDatosTraslado(numForm, detalle, motivo, cambioEdificio)
    End Function

    Public Function cargaRecepcion(numForm As String) As CLS_Dau
        cargaRecepcion = New CLS_Dau(CLS_ControladorBD.Instancia.cargaRecepcion(numForm))
        dau_Controlador = cargaRecepcion
    End Function

    Public Function VBG_SC_URG_CambiarPrevision_Exec(numPaciente As Integer, codPrevision As String, codTipoPrevision As String) As String
        VBG_SC_URG_CambiarPrevision_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_CambiarPrevision_Exec(numPaciente, codPrevision, codTipoPrevision)
    End Function

    '***** PERCAPITA

    Public Function ATAPAC_RecuperaPercapita_Exec(numPaciente As Integer) As Hashtable
        ATAPAC_RecuperaPercapita_Exec = CLS_ControladorBD.Instancia.ATAPAC_RecuperaPercapita_Exec(numPaciente)
    End Function

    Public Function GrabarPercapita(numPaciente As Integer, percapita As String, procedencia As String, detProc As String) As String
        GrabarPercapita = CLS_ControladorBD.Instancia.GrabarPercapita(numPaciente, percapita, procedencia, detProc)
    End Function

    '***** ACCIDENTE

    Public Function generaNuevoNumeroAccidente() As Long
        generaNuevoNumeroAccidente = CLS_ControladorBD.Instancia.generaNuevoNumeroAccidente()
    End Function

    Public Function cargaDetalleAccidenteEscolar(numPaciente As Integer, numForm As String) As CLS_AccidenteEscolar
        cargaDetalleAccidenteEscolar = New CLS_AccidenteEscolar(CLS_ControladorBD.Instancia.cargaDetalleAccidenteEscolar(numPaciente, numForm))
    End Function

    Public Function grabaDetalleAccidenteEscolar(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, ocasion As String, rutEmp As String, nombreEmp As String,
                                                 mecanismo As String, dia As String, codRegion As String, codCiudad As String, codComuna As String,
                                                 ubicacion As String, observacion As String, agenteCausal As String, fechaAccidente As String,
                                                 horaAccidente As String, codColegio As String, codCurso As String, codJornada As String,
                                                 codEstablecimiento As String) As String
        grabaDetalleAccidenteEscolar = CLS_ControladorBD.Instancia.grabaDetalleAccidenteEscolar(numPaciente, numForm, asociaAcc, claseAccidente, nroAccidente, ocasion, rutEmp, nombreEmp, mecanismo,
                                                                                 dia, codRegion, codCiudad, codComuna, ubicacion, observacion, agenteCausal, fechaAccidente, horaAccidente,
                                                                                 codColegio, codCurso, codJornada, codEstablecimiento)
    End Function

    Public Function grabarEstablecimiento(tipoEstablecimiento As String, nuevoEstablecimiento As String) As String
        grabarEstablecimiento = CLS_ControladorBD.Instancia.grabarEstablecimiento(tipoEstablecimiento, nuevoEstablecimiento)
    End Function

    Public Function cargaDetalleAccidenteHogar(numPaciente As Integer, numForm As String) As CLS_AccidenteHogar
        cargaDetalleAccidenteHogar = New CLS_AccidenteHogar(CLS_ControladorBD.Instancia.cargaDetalleAccidenteHogar(numPaciente, numForm))
    End Function

    Public Function grabaDetalleAccidenteHogar(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, fechaAccidente As String, horaAccidente As String, descripcion As String,
                                                 lugar As String, tipoAgresion As String) As String
        grabaDetalleAccidenteHogar = CLS_ControladorBD.Instancia.grabaDetalleAccidenteHogar(numPaciente, numForm, asociaAcc, claseAccidente,
                                                 nroAccidente, fechaAccidente, horaAccidente, descripcion,
                                                 lugar, tipoAgresion)
    End Function

    Public Function cargaDetalleAccidenteTrabajo(numPaciente As Integer, numForm As String) As CLS_AccidenteTrabajo
        cargaDetalleAccidenteTrabajo = New CLS_AccidenteTrabajo(CLS_ControladorBD.Instancia.cargaDetalleAccidenteTrabajo(numPaciente, numForm))
    End Function
    Public Function cargaWebServiceFonasa() As CLS_WebService
        cargaWebServiceFonasa = New CLS_WebService(CLS_ControladorBD.Instancia.cargaWebServiceFonasa())
    End Function
    Public Function grabaDetalleAccidenteTrabajo(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, fechaAccidente As String, horaAccidente As String, ocasion As String,
                                                 ocupacion As String, rutEmp As String, nombreEmp As String, mecanismo As String, dia As String,
                                                 codRegion As String, codCiudad As String, codComuna As String, ubicacion As String, agenteCausal As String,
                                                 fono As String, direccion As String, giro As String, observacion As String) As String
        grabaDetalleAccidenteTrabajo = CLS_ControladorBD.Instancia.grabaDetalleAccidenteTrabajo(numPaciente, numForm, asociaAcc, claseAccidente,
                                                 nroAccidente, fechaAccidente, horaAccidente, ocasion,
                                                 ocupacion, rutEmp, nombreEmp, mecanismo, dia,
                                                 codRegion, codCiudad, codComuna, ubicacion, agenteCausal,
                                                 fono, direccion, giro, observacion)
    End Function

    Public Function cargaDetalleAccidenteTransito(numPaciente As Integer, numForm As String) As CLS_AccidenteTransito
        cargaDetalleAccidenteTransito = New CLS_AccidenteTransito(CLS_ControladorBD.Instancia.cargaDetalleAccidenteTransito(numPaciente, numForm))
    End Function

    Public Function grabaDetalleAccidenteTransito(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, nroPatente As String, rutConductor As String, nombreConductor As String,
                                                 apellPaterConductor As String, apellMaterConductor As String, involucrado As String, fechaAccidente As String,
                                                 horaAccidente As String, rutPropietario As String, nombrePropietario As String, apellPaterPropietario As String,
                                                 apellMaterPropietario As String, tipoAccidente As String, nroParte As String, fechaParte As String,
                                                 comisaria As String, seguro As String, tipoVehiculo As String, nroPoliza As String, vigenciaPoliza As String,
                                                 ubicacion As String) As String
        grabaDetalleAccidenteTransito = CLS_ControladorBD.Instancia.grabaDetalleAccidenteTransito(numPaciente, numForm, asociaAcc, claseAccidente,
                                                 nroAccidente, nroPatente, rutConductor, nombreConductor,
                                                 apellPaterConductor, apellMaterConductor, involucrado, fechaAccidente,
                                                 horaAccidente, rutPropietario, nombrePropietario, apellPaterPropietario,
                                                 apellMaterPropietario, tipoAccidente, nroParte, fechaParte,
                                                 comisaria, seguro, tipoVehiculo, nroPoliza, vigenciaPoliza,
                                                 ubicacion)
    End Function

    Public Function buscaFoliosPaciente(numPaciente As Integer) As List(Of Hashtable)
        buscaFoliosPaciente = CLS_ControladorBD.Instancia.buscaFoliosPaciente(numPaciente)
    End Function

    Public Function consultarEstadosFormulario(numForm As String) As List(Of Hashtable)
        consultarEstadosFormulario = CLS_ControladorBD.Instancia.consultarEstadosFormulario(numForm)
    End Function

    Public Function buscarOpcionHo(NumForm As String) As String
        buscarOpcionHo = CLS_ControladorBD.Instancia.buscarOpcionHo(NumForm)
    End Function

    Public Function buscarDiagnostico(_nombre As String) As List(Of CLS_DiagnosticoNew)
        Dim Lista As List(Of CLS_DiagnosticoNew) = CLS_ControladorBD.Instancia.buscarDiagnostico(_nombre)
        If Lista Is Nothing Then
            Return Nothing
        Else
            Return Lista
        End If
    End Function
    Public Function getDiagnosticoCie10(_nombre As String) As List(Of CLS_Cie10)
        Dim Lista As List(Of CLS_Cie10) = CLS_ControladorBD.Instancia.getDiagnosticoCie10(_nombre)
        If Lista Is Nothing Then
            Return Nothing
        Else
            Return Lista
        End If
    End Function
    Public Function buscarDiagnosticoHijoCie10(id As Integer) As List(Of CLS_Diagnostico)
        Dim Lista As List(Of CLS_Diagnostico) = CLS_ControladorBD.Instancia.buscarDiagnosticoHijoCie10(id)
        If Lista Is Nothing Then
            Return Nothing
        Else
            Return Lista
        End If
    End Function


    '***** REGISTRO ATENCION

    Public Function validarFecha(fecha As String) As Boolean
        validarFecha = True
        Dim cadena As Date
        Try
            cadena = CDate(fecha)
            cadena = Format(cadena, "dd/MM/yyyy")
            If Not IsDate(cadena) Then
                MsgBox("Compruebe que ha registrado bien la fecha.", 16, "Registro Clinico")
                validarFecha = False
            End If
        Catch ex As Exception
            MsgBox("Compruebe que ha registrado bien la fecha.", 16, "Registro Clinico")
            validarFecha = False
        End Try
    End Function

    Public Function validarHora(hora As String) As Boolean
        validarHora = True
        Dim cadena As Date
        Try
            cadena = CDate(hora)
            cadena = Format(cadena, "HH:mm")
            If Not IsDate(cadena) Then
                MsgBox("Compruebe que ha registrado bien la hora.", 16, "Registro Clinico")
                validarHora = False
            End If
        Catch ex As Exception
            MsgBox("Compruebe que ha registrado bien la hora.", 16, "Registro Clinico")
            validarHora = False
        End Try
    End Function

    Public Function getTienePermisoDau(obtUsuario As String) As String
        getTienePermisoDau = CLS_ControladorBD.Instancia.getTienePermisoDau(obtUsuario)
    End Function

    Public Sub guardarRegistro(numForm As String, correlativo As Integer, fecha As String, hora As String, codRegistro As String,
                               usuario As String, tipoRegistro As CLS_Registro.tipoRegistro)
        CLS_ControladorBD.Instancia.guardarRegistro(numForm, correlativo, fecha, hora, codRegistro, usuario, tipoRegistro)
    End Sub

    Public Sub guardarRegistroSignosVitales(numerFormu As String, presion As String, pulso As String, respiracion As String, temperatura As String,
                                            tempRectal As String, tempGlicemia As String, glasgow As String, sat02 As String, eva As String,
                                            fio2 As String, pam As String, correlativo As Integer, fecha As String, hora As String, usuario As String,
                                            tipoRegistro As CLS_Registro.tipoRegistro)
        CLS_ControladorBD.Instancia.guardarRegistroSignosVitales(numerFormu, presion, pulso, respiracion, temperatura, tempRectal, tempGlicemia, glasgow, sat02, eva,
                                                                 fio2, pam, correlativo, fecha, hora, usuario, tipoRegistro)
    End Sub
    Public Sub guardarRegistroSignosVitalesESI(numerFormu As String, presion As String, pulso As String, respiracion As String,
                                               temperatura As String, tempRectal As String, tempGlicemia As String, glasgow As String,
                                               sat02 As String, eva As String, fecha As String, hora As String, usuario As String,
                                               tipoRegistro As CLS_Registro.tipoRegistro)
        CLS_ControladorBD.Instancia.guardarRegistroSignosVitalesESI(numerFormu, presion, pulso, respiracion, temperatura, tempRectal, tempGlicemia, glasgow,
                                                                 sat02, eva, fecha, hora, usuario, tipoRegistro)

    End Sub
    Public Function grabaDiagnostico(numForm As String, diagnostico As String, usuario As String, fecha As String, hora As String) As String
        grabaDiagnostico = CLS_ControladorBD.Instancia.grabaDiagnostico(numForm, diagnostico, usuario, fecha, hora)
    End Function

    Public Function grabaTratamiento(numForm As String, tratamiento As String, usuario As String, fecha As String, hora As String, tipo As String) As String
        grabaTratamiento = CLS_ControladorBD.Instancia.grabaTratamiento(numForm, tratamiento, usuario, fecha, hora, tipo)
    End Function

    'uso para nueva tabla de indicaciones
    Public Function grabaIndicaciones(numForm As String, tratamiento As String, usuario As String, fecha As String, hora As String) As String
        grabaIndicaciones = CLS_ControladorBD.Instancia.grabaIndicaciones(numForm, tratamiento, usuario, fecha, hora)
    End Function
    Public Function grabaCuidadoEnfermeria(numForm As String, tratamiento As String, fecha As String, hora As String, tipo As String, numeroUsuario As String) As String
        grabaCuidadoEnfermeria = CLS_ControladorBD.Instancia.grabaCuidadoEnfermeria(numForm, tratamiento, fecha, hora, tipo, numeroUsuario)
    End Function

    Public Function updateFechaHoraIndicacionMedica(numForm As String, correlativo As String, fecha As String, hora As String) As String
        updateFechaHoraIndicacionMedica = CLS_ControladorBD.Instancia.updateFechaHoraIndicacionMedica(numForm, correlativo, fecha, hora)
    End Function

    Public Function buscarRegistro(texto As String, tipoRegistro As CLS_Registro.tipoRegistro) As List(Of Hashtable)
        buscarRegistro = CLS_ControladorBD.Instancia.buscarRegistro(texto, tipoRegistro)
    End Function
    Public Function BuscarRegistros(texto As String, tipo As CLS_Registro.tipoRegistro) As DataTable
        Return CLS_ControladorBD.Instancia.BuscarRegistros(texto, tipo)
    End Function
    Public Function buscarTratamiento(texto As String, tipoRegistro As CLS_Registro.tipoRegistro) As List(Of Hashtable)
        buscarTratamiento = CLS_ControladorBD.Instancia.buscarTratamiento(texto, tipoRegistro)
    End Function
    Public Function buscarRegistroCie10(texto As String) As List(Of Hashtable)
        buscarRegistroCie10 = CLS_ControladorBD.Instancia.buscarRegistroCie10(texto)
    End Function
    Public Function buscarRegistroRayos(texto As String, tipoRegistro As String) As List(Of Hashtable)
        buscarRegistroRayos = CLS_ControladorBD.Instancia.buscarRegistroRayos(texto, tipoRegistro)
    End Function
    Public Sub eliminarRegistro(numerFormu As Long, correlativo As Integer)
        CLS_ControladorBD.Instancia.eliminarRegistro(numerFormu, correlativo)
    End Sub
    Public Sub eliminarDiagnostico(numerFormu As String, correlativo As Integer)
        CLS_ControladorBD.Instancia.eliminarDiagnostico(numerFormu, correlativo)
    End Sub
    Public Sub eliminarIndicacion(numerFormu As String, correlativo As Integer, tipo As String)
        CLS_ControladorBD.Instancia.eliminarIndicacion(numerFormu, correlativo, tipo)
    End Sub
    Public Sub eliminarRegistroExamen(numerFormu As String, tiporegistro As String)
        CLS_ControladorBD.Instancia.eliminarRegistroExamen(numerFormu, tiporegistro)

    End Sub

    Public Sub eliminarIndicacionMedicaSos(numerFormu As String, correlativo As Integer)
        CLS_ControladorBD.Instancia.eliminarIndicacionMedicaSos(numerFormu, correlativo)
    End Sub

    Public Function cargaDatosRegistro(numFormu As String, tipoProcedimiento As CLS_Registro.tipoRegistro) As List(Of CLS_Registro)
        cargaDatosRegistro = New List(Of CLS_Registro)
        Dim lista As List(Of CLS_RegistroBD) = CLS_ControladorBD.Instancia.cargaDatosRegistro(numFormu, tipoProcedimiento)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_Registro
            procedimiento = New CLS_Registro(lista.Item(i))
            If tipoProcedimiento = CLS_Registro.tipoRegistro.signosvitales Then
                procedimiento = New CLS_SignosVitales(lista.Item(i))
            End If
            cargaDatosRegistro.Add(procedimiento)
        Next
    End Function
    Public Function cargarIndicacion(numFormu As String, tipoProcedimiento As String) As List(Of CLS_Indicacion)
        cargarIndicacion = New List(Of CLS_Indicacion)
        Dim lista As List(Of CLS_IndicacionBD) = CLS_ControladorBD.Instancia.cargarIndicacion(numFormu, tipoProcedimiento)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_Indicacion
            procedimiento = New CLS_Indicacion(lista.Item(i))
            cargarIndicacion.Add(procedimiento)
        Next
    End Function
    Public Function cargaDatosIndicaciones(numFormu As String, tipo As String) As List(Of CLS_Registro)
        cargaDatosIndicaciones = New List(Of CLS_Registro)
        Dim lista As List(Of CLS_RegistroBD) = CLS_ControladorBD.Instancia.cargaDatosIndicaciones(numFormu, tipo)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_Registro
            procedimiento = New CLS_Registro(lista.Item(i))
            cargaDatosIndicaciones.Add(procedimiento)
        Next
    End Function
    Public Function cargaDatosRecaudInsumos(numformu As String) As List(Of Hashtable)
        cargaDatosRecaudInsumos = CLS_ControladorBD.Instancia.cargaDatosRecaudInsumos(numformu)
    End Function

    Public Function cargaDatosRecaudProced(numformu As String) As List(Of Hashtable)
        cargaDatosRecaudProced = CLS_ControladorBD.Instancia.cargaDatosRecaudProced(numformu)
    End Function

    '***** Llamado Box

    Public Function listadoPacientesDemanda(fechaBusqueda As String, ordenamiento As String, codBox As String, criterio As String,
                                            codigoHospital As String, edificio As Integer) As List(Of Hashtable)
        ' EJEMPLO CON DATOS FIJOS listadoPacientesDemanda(04/07/2025,B,01,A,101,2)
        If criterio = "A" And codBox <> "03" Then ' Mientras el criterio sea (A)TENCION y codBox sea Sector (Adulto (01), Dental (), Pediatria (02)) y NO Maternal(03)
            listadoPacientesDemanda = CLS_ControladorBD.Instancia.listadoPacientesAtendidosDemanda(fechaBusqueda, ordenamiento, codBox, criterio, codigoHospital, edificio)
        ElseIf criterio = "E" Then ' Mientras el criterio sea en (E)SPERA, No importa el CodBox
            listadoPacientesDemanda = CLS_ControladorBD.Instancia.listadoPacientesDemanda(fechaBusqueda, ordenamiento, codBox, criterio, codigoHospital, edificio)
        Else
            listadoPacientesDemanda = CLS_ControladorBD.Instancia.listadoPacientesISD(codBox, criterio, edificio)
            'SIN CATEGORIZACION o ATENCION (?)
        End If
    End Function
    Public Function listadoPacientesDemandaEspera(fechaBusqueda As String, edificio As Integer) As List(Of Hashtable) ' edificio As Integer
        listadoPacientesDemandaEspera = CLS_ControladorBD.Instancia.listadoPacientesDemandaEspera(fechaBusqueda, edificio)
    End Function
    Public Sub VBG_SC_SacaPaciList_Exec(numForm As String)
        CLS_ControladorBD.Instancia.VBG_SC_SacaPaciList_Exec(numForm)
    End Sub
    Function GetListaFavorito(codigo As String) As List(Of Hashtable)
        GetListaFavorito = CLS_ControladorBD.Instancia.getListaFavorito(codigo)
    End Function
    Function GetListaFavoritoCie10(codigo As String) As List(Of Hashtable)
        GetListaFavoritoCie10 = CLS_ControladorBD.Instancia.getListaFavoritoCie10(codigo)
    End Function
    Public Function cargaDatosQR(numForm As String) As String
        Return CLS_ControladorBD.Instancia.cargaDatosQR(numForm)
    End Function
    Public Function calcularEgreso(numForm As String) As Integer
        Return CLS_ControladorBD.Instancia.calcularEgreso(numForm)
    End Function
    Public Function generarCorrelativoDAU(numForm As String) As String
        Return CLS_ControladorBD.Instancia.generarCorrelativoDAU(numForm)
    End Function
    Public Function cargaRegAtencionUrgencia(numForm As String) As CLS_Dau
        cargaRegAtencionUrgencia = New CLS_Dau(CLS_ControladorBD.Instancia.cargaRegAtencionUrgencia(numForm))
        dau_Controlador = cargaRegAtencionUrgencia
    End Function

    Public Function grabaIngresoRegistroAtencion(numForm As String, horaIngreso As String, box As String,
                                                 rutMedico As String, rutMatrona As String, notifObligatoria As String,
                                                 alcoholemia As String, gradoAlcoholemia As String, turno As String, Permeabilidad As String,
                                                 conciencia As String, medLegal As String, motivoLegal As String, numUsuario As String) As String
        grabaIngresoRegistroAtencion = CLS_ControladorBD.Instancia.grabaIngresoRegistroAtencion(numForm, horaIngreso, box, rutMedico,
                                                                                                rutMatrona, notifObligatoria, alcoholemia,
                                                                                                gradoAlcoholemia, turno, Permeabilidad,
                                                                                                conciencia, medLegal, motivoLegal, numUsuario)
    End Function

    Public Function grabaInfMedicaRegistroAtencion(numForm As String, anamnesis As String, numUsuario As String, tipo As String) As String
        grabaInfMedicaRegistroAtencion = CLS_ControladorBD.Instancia.grabaInfMedicaRegistroAtencion(numForm, anamnesis, numUsuario, tipo)
    End Function

    Public Function grabaEvolucionEnfermera(numForm As String, anamnesis As String, numUsuario As String, tipo As Integer) As String
        grabaEvolucionEnfermera = CLS_ControladorBD.Instancia.grabaEvolucionEnfermera(numForm, anamnesis, numUsuario, tipo)
    End Function
    Public Function grabaRegEnfermeriaRegistroAtencion(numForm As String, registroEnfermeria As String) As String
        grabaRegEnfermeriaRegistroAtencion = CLS_ControladorBD.Instancia.grabaRegEnfermeriaRegistroAtencion(numForm, registroEnfermeria)
    End Function

    Public Function grabaRegAsistenteSocial(numForm As String, registroEnfermeria As String) As String
        grabaRegAsistenteSocial = CLS_ControladorBD.Instancia.grabaRegAsistenteSocial(numForm, registroEnfermeria)
    End Function

    Public Function BuscarDescripcionGes(Var_Clave As String) As String
        BuscarDescripcionGes = CLS_ControladorBD.Instancia.BuscarDescripcionGes(Var_Clave)
    End Function

    Public Function BuscarDescripcion(Var_Clave As String) As String
        BuscarDescripcion = CLS_ControladorBD.Instancia.BuscarDescripcion(Var_Clave)
    End Function
    Public Function grabaEgresoRegistroAtencion(numForm As String, pronostico As String, destPaciente As String, observacion As String, destiotro As String,
                                                  pronostObs As String, estadoAtencion As String, pertinente As String, fechaEgreso As String,
                                                  caracterizacion As String, patologiaGes As String, indicacionesAlta As String, recetaMedicamentos As String,
                                                  reposo As String, controlPac As String, controlLugar As String, controlDetalle As String,
                                                  destinoPacHosp As String, diagCie10 As String, PatGes As String,
                                                  dcie10 As List(Of CLS_Cie10), numUsuario As String, medAlta As String, Optional txtDiagnosticoEgresoComges11 As String = "") As String

        grabaEgresoRegistroAtencion = CLS_ControladorBD.Instancia.grabaEgresoRegistroAtencion(numForm, pronostico, destPaciente, observacion, destiotro,
        pronostObs, estadoAtencion, pertinente, fechaEgreso, caracterizacion, patologiaGes, indicacionesAlta, recetaMedicamentos,
        reposo, controlPac, controlLugar, controlDetalle, destinoPacHosp, diagCie10, PatGes, dcie10, numUsuario, medAlta, txtDiagnosticoEgresoComges11)
    End Function

    Public Function buscarCodigoGes(numForm As String) As String
        buscarCodigoGes = CLS_ControladorBD.Instancia.buscarCodigoGes(numForm)
    End Function

    Public Sub ingresarCountDown(numForm As String, timeCountDown As String, timerCount As String)
        CLS_ControladorBD.Instancia.ingresarCountDown(numForm, timeCountDown, timerCount)
    End Sub

    Public Function grabaCategorizacion(categorizacion As String, numForm As String, categManual As String,
                                        quienCategroriza As String, salaEspera As String) As String
        grabaCategorizacion = CLS_ControladorBD.Instancia.grabaCategorizacion(categorizacion, numForm, categManual, quienCategroriza, salaEspera)
    End Function
    Public Function grabaCategorizacionESI(categorizacion As String, numForm As String, categManual As String,
                                       quienCategroriza As String, salaEspera As String, consulta1 As String,
                                       consulta2 As String, consulta3 As String, consulta4 As String, varibleAVDI As String,
                                       varDistresado As String, varDolorEva As String) As String
        grabaCategorizacionESI = CLS_ControladorBD.Instancia.grabaCategorizacionESI(categorizacion, numForm, categManual, quienCategroriza, salaEspera,
                                                                              consulta1, consulta2, consulta3, consulta4, varibleAVDI, varDistresado, varDolorEva)
    End Function

    Public Function buscarAntecedentesClinicos(numPaciente As Integer) As CLS_AntecedentesClinicos
        buscarAntecedentesClinicos = CLS_ControladorBD.Instancia.buscarAntecedentesClinicos(numPaciente)
    End Function
    Public Function buscarSala(numForm As String) As CLS_Sala
        buscarSala = CLS_ControladorBD.Instancia.buscarSala(numForm)
    End Function


    Public Sub ActualizarPesoAlturaClinicos(numPaciente, _peso, _altura, _cardiopatia, _onco, _dm2)
        CLS_ControladorBD.Instancia.ActualizarPesoAlturaClinicos(numPaciente, _peso, _altura, _cardiopatia, _onco, _dm2)
    End Sub

    Public Function ActualizarAntecedentesClinicos(numPaciente As Integer, antClinicos As CLS_AntecedentesClinicos) As Boolean
        ActualizarAntecedentesClinicos = CLS_ControladorBD.Instancia.ActualizarAntecedentesClinicos(numPaciente, antClinicos)
    End Function

    Public Function buscarNumeroEstadia(ByVal NumPaciente As Integer) As Double
        buscarNumeroEstadia = CLS_ControladorBD.Instancia.buscarNumeroEstadia(NumPaciente)
    End Function

    Public Function VBG_SC_URG_TraeDatosDau_Exec(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String,
                                                 numFormu As String) As List(Of Hashtable)
        VBG_SC_URG_TraeDatosDau_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_TraeDatosDau_Exec(fechaIni, fechaFin, motConsu, tipoUrg, estadoCance, numFormu)
    End Function

    Public Function VBG_SC_URG_TraeTotal_Exec(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String) As String
        VBG_SC_URG_TraeTotal_Exec = CLS_ControladorBD.Instancia.VBG_SC_URG_TraeTotal_Exec(fechaIni, fechaFin, motConsu, tipoUrg, estadoCance)
    End Function
    Public Function cargaDatosPyxis(numformu As String, numPaciente As Integer, nombrecompleto As String) As String
        cargaDatosPyxis = CLS_ControladorBD.Instancia.cargaDatosPyxis(numformu, numPaciente, nombrecompleto)
    End Function
    Public Sub VBG_SC_URG_TraeDatosDau_Excel(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String,
                                                 numFormu As String)
        CLS_ControladorBD.Instancia.VBG_SC_URG_TraeDatosDau_Excel(fechaIni, fechaFin, motConsu, tipoUrg, estadoCance, numFormu)
    End Sub

    Public Sub ReporteGecaExcel(fechaIni As String, fechaFin As String)
        CLS_ControladorBD.Instancia.ReporteGecaExcel(fechaIni, fechaFin)
    End Sub

    Public Sub ReporteInsumosDauExcel(fechaIni As String, fechaFin As String)
        CLS_ControladorBD.Instancia.ReporteInsumosDauExcel(fechaIni, fechaFin)
    End Sub
    Public Sub imprimirGes(var_nombre As String, nroDau As String, patGes As String)
        Genera_Reporte(New CLS_RptGes(var_nombre, nroDau, patGes))
    End Sub
    Public Sub imprimirIpdGes(var_nombre As String, banner As Integer, correlativo As String)
        Genera_Reporte(New CLS_RptGesIPD(var_nombre, banner, correlativo))
    End Sub
    Public Sub imprimirBrazalete(var_nombre As String, nroDau As String)
        Genera_Reporte(New CLS_RptBrazalete(var_nombre, nroDau))
    End Sub
    Public Function obtNameHospital() As String
        obtNameHospital = CLS_ControladorBD.Instancia.ObtNameHospital()
    End Function

    Public Function buscarCategorizacionDAU(numForm As String) As String
        buscarCategorizacionDAU = CLS_ControladorBD.Instancia.buscarCategorizacionDAU(numForm)
    End Function
    '******************* REPORTES

    Public Sub Genera_Reporte(Obj_Reporte As CLS_Reporte)
        Call Solicitud_Datos(Obj_Reporte)
    End Sub
    Public Sub Solicitud_Datos(Obj_Reporte As CLS_Reporte)
        Dim Reporte As CLS_Reporte
        Reporte = New CLS_Reporte("")
        Reporte.UsuarioConectado = Usuario_Controlador
        Reporte.MostrarReporte(Obj_Reporte)
    End Sub

    Public Sub levantarReporteDauTotal(var_nombre As String, nroDau As String, tipo As String, tipoFuente As String)
        '("DauRegional.rpt", numForm, 1, " ")
        Genera_Reporte(New CLS_RptSolicitudes(var_nombre, nroDau, tipo, tipoFuente))
    End Sub

    Public Sub levantarReporteDau(var_nombre As String, nroDau As String)
        Genera_Reporte(New CLS_RptDau(var_nombre, nroDau))
    End Sub

    Public Sub levantarReporteCitacion(var_nombre As String)
        Genera_Reporte(New CLS_RptCitacion("Citacion.rpt", 499237, 15))
    End Sub

    Public Sub levantarReporteAccidentePeriodo(var_nombre As String, fechaIni As String, fechaFin As String)
        Dim Reporte As CLS_Reporte = New CLS_Reporte(var_nombre)
        Reporte.get_fechaInicio = fechaIni
        Reporte.get_fechaFin = fechaFin
        Genera_Reporte(Reporte)
    End Sub
    Public Sub levantarReporteCatUrgenciaEdad(var_nombre As String, mes As String, anio As String)
        Genera_Reporte(New CLS_RptMesyAnio(var_nombre, mes, anio))
    End Sub

    Public Sub levantarReporteMesyAnio(var_nombre As String, mes As Integer, anio As String)
        Genera_Reporte(New CLS_RptMesyAnio(var_nombre, mes, anio))
    End Sub

    Public Sub ReporteAccEscolarExcel(mes As Integer, anio As String, periodo As String, tipo As String, titulo As String)
        CLS_ControladorBD.Instancia.ReporteAccEscolarExcel(mes, anio, periodo, tipo, titulo)
    End Sub

    Public Sub ReporteAccTrabajoExcel(mes As Integer, anio As String, periodo As String, tipo As String, titulo As String)
        CLS_ControladorBD.Instancia.ReporteAccTrabajoExcel(mes, anio, periodo, tipo, titulo)
    End Sub
    Public Sub ReporteInsumosDau(periodo As String, fini As Date)
        CLS_ControladorBD.Instancia.ReporteInsumosDau(periodo, fini)
    End Sub
    Public Sub ReportePrestacionesRegDau(periodo As String)
        CLS_ControladorBD.Instancia.ReportePrestacionRegDau(periodo)
    End Sub
    Public Sub ReporteCategorizacionExcel(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteCategorizacionExcel(mes, anio, periodo)
    End Sub

    Public Sub ReporteCategorizacionPediatricaExcel(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteCategorizacionPediatricaExcel(mes, anio, periodo)
    End Sub

    Public Sub ReporteTiemposCategExcel(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteTiemposCategExcel(mes, anio, periodo)
    End Sub

    Public Sub ReporteTiemposCategPediatricaExcel(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteTiemposCategPediatricaExcel(mes, anio, periodo)
    End Sub

    Public Sub ReporteREMExcel(mes As Integer, anio As String, periodo As String, tipoProc As String)
        Dim mes_string As String

        If mes < 10 Then
            mes_string = "0" + CStr(mes)
        Else
            mes_string = CStr(mes)
        End If
        CLS_ControladorBD.Instancia.ReporteREMExcel(mes_string, anio, periodo, tipoProc)
    End Sub

    Public Sub ReporteIngresoMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteIngresoMaternal(mes, anio, periodo)
    End Sub

    Public Sub ReporteDiu(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteDiu(mes, anio, periodo)
    End Sub

    Public Sub reporteC1C2(inicio As Date, fin As Date, procedimiento As String)
        CLS_ControladorBD.Instancia.reporteC1C2(inicio, fin, procedimiento)
    End Sub

    Public Sub reporteTotalDAU(inicio As Date, fin As Date, procedimiento As String)
        CLS_ControladorBD.Instancia.reporteTotalDAU(inicio, fin, procedimiento)
    End Sub
    Public Sub reporteFallecidos(inicio As Date, fin As Date, procedimiento As String)
        CLS_ControladorBD.Instancia.reporteFallecidos(inicio, fin, procedimiento)
    End Sub
    Public Sub reporteGestion(inicio As Date, fin As Date, procedimiento As String)
        CLS_ControladorBD.Instancia.reporteGestion(inicio, fin, procedimiento)
    End Sub

    Public Sub ReporteInterconsultaMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteInterconsultaMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteDerivadorMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteDerivadorMaternal(mes, anio, periodo)
    End Sub

    Public Sub ReporteExamenesMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteExamenesMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteTratamientosMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteTratamientosMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteEstadisticasDiarias(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteEstadisticasDiarias(mes, anio, periodo)
    End Sub
    Public Sub ReporteDiagnosticosMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteDiagnosticosMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteProcedimientoMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteProcedimientoMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteMedLegalMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteMedLegalMaternal(mes, anio, periodo)
    End Sub

    Public Sub ReportePostinorMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReportePostinorMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteMedicoEcoMaternal(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteMedicoEcoMaternal(mes, anio, periodo)
    End Sub
    Public Sub ReporteResumenUrgencia(mes As Integer, anio As String, periodo As String)
        CLS_ControladorBD.Instancia.ReporteResumenUrgencia(mes, anio, periodo)
    End Sub

    Public Function ObtrutaIndPac() As String
        ObtrutaIndPac = CLS_ControladorBD.Instancia.ObtrutaIndPac()
    End Function

    Public Function ObtCodigoHospital() As String
        ObtCodigoHospital = CLS_ControladorBD.Instancia.ObtCodigoHospital()
    End Function

    Public Function ActualizarDerivador(numForm As String, codProcedencia As String, codDerivador As String) As String
        ActualizarDerivador = CLS_ControladorBD.Instancia.ActualizarDerivador(numForm, codProcedencia, codDerivador)
    End Function
    Public Sub AltaCamilla(_idCamilla As String)
        CLS_ControladorBD.Instancia.AltaCamilla(_idCamilla)
    End Sub
    Public Sub AltaCamillaXFormulario(_numerFormulario As String)
        CLS_ControladorBD.Instancia.AltaCamillaXFormulario(_numerFormulario)
    End Sub


    Public Function ExisteDauEnCamilla(numform As String) As String
        Return CLS_ControladorBD.Instancia.ExisteDauEnCamilla(numform)
    End Function
    Public Sub AsignarDauEnCamilla(numform As String, _idCamilla As Integer)
        CLS_ControladorBD.Instancia.AsignarDauEnCamilla(numform, _idCamilla)
    End Sub
    Public Sub AsignarActualizarDauEnCamilla(numform As String, _idCamilla As String, esHospi As String)
        CLS_ControladorBD.Instancia.AsignarActualizarDauEnCamilla(numform, _idCamilla, esHospi)
    End Sub
    Public Sub bloquearDesCamilla(numform As String, _idCamilla As String, esHospi As String)
        CLS_ControladorBD.Instancia.bloquearDesCamilla(numform, _idCamilla, esHospi)
    End Sub
    Public Sub SetLogCamilla(_idCamilla As String, numform As String, _log As String, tmovimiento As String)
        CLS_ControladorBD.Instancia.SetLogCamilla(_idCamilla, numform, _log, tmovimiento)
    End Sub
    Public Function GetDauDeCamilla(_idCamilla As Integer) As String
        Return CLS_ControladorBD.Instancia.GetDauDeCamilla(_idCamilla)
    End Function
    Public Sub TrasladarCamilla(_idSala As String, _idCamilla As Integer)
        CLS_ControladorBD.Instancia.TrasladarCamilla(_idSala, _idCamilla)
    End Sub


    '***** BEGIN PRESTACIONES REALIZADAS
    Public Sub CopiarFilaGrilla(grilla1 As DataGridView, grilla2 As DataGridView)
        If grilla1.Rows.Count > 0 Then
            a = grilla1(0, grilla1.CurrentRow.Index).Value
            b = grilla1(1, grilla1.CurrentRow.Index).Value
            c = grilla1(2, grilla1.CurrentRow.Index).Value
            d = grilla1(3, grilla1.CurrentRow.Index).Value
            e = grilla1(4, grilla1.CurrentRow.Index).Value
        End If
    End Sub

    Public Sub AgregarFilaGrilla(grilla1 As DataGridView, grilla2 As DataGridView)
        If grilla1.Rows.Count > 0 Then
            grilla2.Rows.Add(a, b, c, d, e)
        End If
    End Sub

    Public Sub ValidarFilaGrilla(grilla As DataGridView)
        Dim Fila As Integer = Obtener(grilla, a)
        grilla.Rows(Fila).Cells(5).Value = True

    End Sub

    Public Sub EliminarFilaGrilla(grilla As DataGridView)
        If grilla.SelectedCells.Count > 0 Then
            grilla.Rows.Remove(grilla.CurrentRow)
        End If
    End Sub

    Public Function Obtener(grilla As DataGridView, buscar As String) As Integer
        Dim numero As String
        Dim fila As Integer = 0
        For f As Integer = 0 To grilla.Rows.Count - 1
            If (grilla.Rows(f).Cells(0).Value.ToString()) = buscar Then
                numero = (grilla.Rows(f).Cells(0).Value.ToString())
                fila = f
                Exit For
            End If

        Next
        Obtener = fila
    End Function
    '
    Public Function buscarPrestacion(descripcion As String)
        buscarPrestacion = CLS_ControladorBD.Instancia.buscarRegistroPrestacion(descripcion)
    End Function
    '
    Public Function buscarIndicacion(descripcion As String)
        buscarIndicacion = CLS_ControladorBD.Instancia.buscarIndicacion(descripcion)
    End Function
    '
    Public Sub actualizarRegistro(numForm As String, codPresta As String, valPresta As String, usuario As String, tipoIndicacion As String)
        CLS_ControladorBD.Instancia.actualizarRegistro(numForm, codPresta, valPresta, usuario, tipoIndicacion)
    End Sub
    '
    Public Function cargaDatosRegistroPrestaciones(numFormu As String, op As String) As List(Of CLS_Registro)
        cargaDatosRegistroPrestaciones = New List(Of CLS_Registro)
        Dim lista As List(Of CLS_RegistroBD) = CLS_ControladorBD.Instancia.cargaDatosRegistros(numFormu, op)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_Registro
            procedimiento = New CLS_Registro(lista.Item(i))
            'If tipoProcedimiento = CLS_Registro.tipoRegistro.signosvitales Then
            '    procedimiento = New CLS_SignosVitales(lista.Item(i))
            'End If
            cargaDatosRegistroPrestaciones.Add(procedimiento)
        Next
    End Function
    '
    Public Function cargaDatosRegistroTotalPrestaciones(numFormu As String, op As String, busqueda As String, tipo As String) As List(Of CLS_RegistroTotal)
        cargaDatosRegistroTotalPrestaciones = New List(Of CLS_RegistroTotal)
        Dim lista As List(Of CLS_RegistroTotalBD) = CLS_ControladorBD.Instancia.cargaDatosTotalRegistros(numFormu, op, busqueda, tipo)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_RegistroTotal
            procedimiento = New CLS_RegistroTotal(lista.Item(i))
            'If tipoProcedimiento = CLS_Registro.tipoRegistro.signosvitales Then
            '    procedimiento = New CLS_SignosVitales(lista.Item(i))
            'End If
            cargaDatosRegistroTotalPrestaciones.Add(procedimiento)
        Next
    End Function

    Public Function getValorDiccionario() As Integer
        getValorDiccionario = CLS_ControladorBD.Instancia.getValorDiccionario()
    End Function
    '
    Public Sub levantarReporteListadoPacientesDau(var_nombre As String, nroDau As String)
        Genera_Reporte(New CLS_RptDau(var_nombre, nroDau))
    End Sub
    Public Sub levantarEntregaTurno(var_nombre As String, tipoUser As String, tipoBox As String)
        'Genera_Reporte(New CLS_RptEntregaTurno(var_nombre, tipoUser, tipoBox))
        Genera_Reporte(New CLS_RptSolicitudes(var_nombre, tipoUser, tipoBox, ""))
    End Sub

    Public Sub grabaQR(numForm As String, QR As Byte())
        CLS_ControladorBD.Instancia.grabaQR(numForm, QR)
    End Sub
    Public Function ByteArrayToImage(byteArrayIn As Byte()) As Image
        Dim ms As New MemoryStream(byteArrayIn)
        Return Image.FromStream(ms)
    End Function
    Public Function ImageToByteArray(imageIn As Image) As Byte()
        Dim ms As New MemoryStream()
        imageIn.Save(ms, ImageFormat.Jpeg)
        Return ms.ToArray()
    End Function
    Public Function Buscar_DesCama(codigo As String) As String
        Return CLS_ControladorBD.Instancia.Buscar_DesCama(codigo)
    End Function
    Public Function buscarCamillaDau(numForm As String) As String
        Return CLS_ControladorBD.Instancia.buscarCamillaDau(numForm)
    End Function
    Public Function Buscar_FolioEnCama(codigo As String) As String
        Return CLS_ControladorBD.Instancia.Buscar_FolioEnCama(codigo)
    End Function
    Public Function Buscar_SiCamasOcupada(codigo As String) As String
        Return CLS_ControladorBD.Instancia.Buscar_SiCamasOcupada(codigo)
    End Function

    Public Function buscarCamas(var_lugar As String, tipo_aten As String) As List(Of CLS_Cama)
        Dim Lista As List(Of CLS_Cama) = CLS_ControladorBD.Instancia.buscarCamas(var_lugar, tipo_aten)
        If Lista Is Nothing Then
            Return Nothing
        Else
            Return Lista
        End If
    End Function


    'Public Function ImageToByte(ByVal pImagen As Image) As Byte()
    '    Dim mImage() As Byte = Nothing
    '    Try
    '        If Not IsNothing(pImagen) Then
    '            Dim ms As New System.IO.MemoryStream
    '            pImagen.Save(ms, pImagen.RawFormat)
    '            mImage = ms.GetBuffer
    '            ms.Close()
    '            Return mImage
    '        End If
    '    Catch

    '    End Try
    'End Function

    '***** END PRESTACIONES REALIZADAS
    Public Function grabarMedicoFavorito(rutmedico As String, boxatencion As String) As String
        grabarMedicoFavorito = CLS_ControladorBD.Instancia.grabarMedicoFavorito(rutmedico, boxatencion)
    End Function
    Public Function cambiarUsuarioSolicitud(solicitud As String, userMedico As String) As String
        cambiarUsuarioSolicitud = CLS_ControladorBD.Instancia.cambiarUsuarioSolicitud(solicitud, userMedico)
    End Function

    Public Function buscarHistorialAnamnesis(numFormulario As String, tipo As String) As List(Of CLS_Anamnesis)
        Return CLS_ControladorBD.Instancia.buscarHistorialAnamnesis(numFormulario, tipo)
    End Function
    Public Function buscarEvolucionEnfermera(numFormulario As String) As List(Of CLS_Anamnesis)
        Return CLS_ControladorBD.Instancia.buscarEvolucionEnfermera(numFormulario)
    End Function
    Public Function buscarEvolucionOtrosProfesionales(numFormulario As String) As List(Of CLS_Anamnesis)
        Return CLS_ControladorBD.Instancia.buscarEvolucionOtrosProfesionales(numFormulario)
    End Function
    Public Function buscarEvoluciontTens(numFormulario As String) As List(Of CLS_Anamnesis)
        Return CLS_ControladorBD.Instancia.buscarEvolucionTens(numFormulario)
    End Function
    Public Function buscarDatosCie10Paciente(numformulario As String) As List(Of CLS_Cie10)
        Return CLS_ControladorBD.Instancia.buscarDatosCie10Paciente(numformulario)
    End Function
    Public Function obtenerCie10Fav(userFav As String) As List(Of CLS_Cie10)
        Return CLS_ControladorBD.Instancia.obtenerCie10Fav(userFav)
    End Function
    Public Sub eliminarDeHistorialAnamnesis(numeroFicha As String, correlativo As Integer, usuarioElim As String, log_evento As String, tipoEvento As String, tipoIngreso As String)
        CLS_ControladorBD.Instancia.eliminarDeHistorialAnamnesis(numeroFicha, correlativo, usuarioElim, log_evento, tipoEvento, tipoIngreso)
    End Sub

    Public Function getCausaConsentimientoInformado(rutProfesional As String) As List(Of String)
        Return CLS_ControladorBD.Instancia.getCausaConsentimientoInformado(rutProfesional)
    End Function

    Public Sub GrabarCausaConsentimientoInformado(consentimiento As CLS_ConsentimientoInformado)
        CLS_ControladorBD.Instancia.GrabarCausaConsentimientoInformado(consentimiento)
    End Sub

    Public Sub generaReporteConsentimiento(nroDau As String, tipoDau As String, fecha As DateTime?,
                                           rutProfesional As String)
        Genera_Reporte(New CLS_RptConsentimiento("RPT_Consentimiento.rpt", nroDau, tipoDau, fecha, rutProfesional))
    End Sub

    Public Function getAllMedicos() As Dictionary(Of String, String)
        Return CLS_ControladorBD.Instancia.getAllMedicos
    End Function

    Public Function getAnestesias() As Dictionary(Of String, String)
        Return CLS_ControladorBD.Instancia.getAnestesias
    End Function

    Public Function getPrestacionFonasa(codigoPrestacion As String) As String
        Return CLS_ControladorBD.Instancia.getPrestacionFonasa(codigoPrestacion)
    End Function

    Public Function getTipoSangre() As Dictionary(Of String, String)
        Return CLS_ControladorBD.Instancia.getTipoSangre
    End Function

    Public Function getPaciente(numeroFormulario As String) As Integer
        Return CLS_ControladorBD.Instancia.getPaciente(numeroFormulario)
    End Function

    Public Sub eliminarCie10(codCie10 As String, numForm As String)
        CLS_ControladorBD.Instancia.eliminarCie10(codCie10, numForm)
    End Sub
    Public Sub eliminarCie10Fav(codCie10 As String, userfav As String)
        CLS_ControladorBD.Instancia.eliminarCie10Fav(codCie10, userfav)
    End Sub

    Public Function Buscar_esHospitalizado(NumForm As String) As String
        Return CLS_ControladorBD.Instancia.Buscar_esHospitalizado(NumForm)
    End Function
    Public Function existeEnCamilla(NumForm As String) As String
        Return CLS_ControladorBD.Instancia.existeEnCamilla(NumForm)
    End Function
    Public Sub actualizarObservacion(numForm As String, obs As String)
        CLS_ControladorBD.Instancia.actualizarObservacion(numForm, obs)
    End Sub

    Friend Function guardarDetalleCategorizacion(numForm As String, detalleCategorizadora As String, salaEspera As String) As String
        guardarDetalleCategorizacion = CLS_ControladorBD.Instancia.guardarDetalleCategorizacion(numForm, detalleCategorizadora, salaEspera)
    End Function

    Public Function BloqDesbloqCama(codcama As String, causa As String, estadoCam As String) As String
        Return CLS_ControladorBD.Instancia.BloqDesbloqCama(codcama, causa, estadoCam)
    End Function

    Public Function guardarFechaHospiUE(numForm As String, fecha As String) As String
        Return CLS_ControladorBD.Instancia.guardarFechaHospiUE(numForm, fecha)
    End Function

    Public Function buscarCodigoUsuario(codigouser As String, marcaSupervisor As Integer) As CLS_CodigoUser
        buscarCodigoUsuario = New CLS_CodigoUser(CLS_ControladorBD.Instancia.buscarCodigoUsuario(codigouser, marcaSupervisor))
    End Function

    Public Function obtenerTiempos(numform As String, tipoTiempo As String) As CLS_TiempoAtencionMedica
        obtenerTiempos = New CLS_TiempoAtencionMedica(CLS_ControladorBD.Instancia.obtenerTiempos(numform, tipoTiempo))
    End Function
    Public Function cargarDatosAlcoholemia(numform As String) As CLS_Alcoholemia
        cargarDatosAlcoholemia = New CLS_Alcoholemia(CLS_ControladorBD.Instancia.cargarDatosAlcoholemia(numform))
    End Function
    Public Function existeIngresoTiempos(NumForm As String, tipoTiempo As String) As String
        Return CLS_ControladorBD.Instancia.existeIngresoTiempos(NumForm, tipoTiempo)
    End Function
    Public Function existeIngresoAlcoholemia(NumForm As String) As String
        Return CLS_ControladorBD.Instancia.existeIngresoAlcoholemia(NumForm)
    End Function
    Public Function validarFechaT(ByVal NumForm As String) As String
        Return CLS_ControladorBD.Instancia.validarFechaT(NumForm)
    End Function
    Public Function ingresarFechaObservacion(numForm As String, fechaIngreso As String, numUsuario As String) As String
        ingresarFechaObservacion = CLS_ControladorBD.Instancia.ingresarFechaObservacion(numForm, fechaIngreso, numUsuario)
    End Function
    Public Function registroTiempo(numForm As String, fechaIngreso As String, numUsuario As String, tipo As String) As String
        registroTiempo = CLS_ControladorBD.Instancia.registroTiempo(numForm, fechaIngreso, numUsuario, tipo)
    End Function
    Public Function ingresarFechasIndAtenMed(numForm As String, fechaAtenMed As String, fechaIndMed As String, numUsuario As String) As String
        ingresarFechasIndAtenMed = CLS_ControladorBD.Instancia.ingresarFechasIndAtenMed(numForm, fechaAtenMed, fechaIndMed, numUsuario)
    End Function
    Public Function ingresarIndPabellon(numForm As String, fechaIngreso As String, numUsuario As String) As String
        ingresarIndPabellon = CLS_ControladorBD.Instancia.ingresarIndPabellon(numForm, fechaIngreso, numUsuario)
    End Function

    Public Function listadoPacientesRecategorizar() As List(Of Hashtable)
        listadoPacientesRecategorizar = CLS_ControladorBD.Instancia.listadoPacientesRecategorizar()
    End Function
    Public Function registroAlcoholemia(numForm As String, numUsuario As String, fechaIngreso As String, numfrasco As String,
                                        condicion As String, apreciacion As String, obs As String, medico As String,
                                        placa As String, numparte As String, fechaSuceso As String, unidadPolicial As String,
                                        juzgado As String) As String
        registroAlcoholemia = CLS_ControladorBD.Instancia.registroAlcoholemia(numForm, numUsuario, fechaIngreso, numfrasco,
                                                                              condicion, apreciacion, obs, medico, placa,
                                                                              numparte, fechaSuceso, unidadPolicial, juzgado)
    End Function
    Public Function existeFamiliaDau(NumForm As String) As String
        Return CLS_ControladorBD.Instancia.existeFamiliaDau(NumForm)
    End Function

    Public Sub levantarReporteCategorizacion()
        CLS_ControladorBD.Instancia.levantarReporteCategorizacion()
    End Sub
    Public Sub levantarEntregaTurno(ByVal boxAtencion As String)
        CLS_ControladorBD.Instancia.levantarEntregaTurno(boxAtencion)
    End Sub
    Public Sub levantarDetallePacientes(ByVal box As String, ByVal criterio As String)
        CLS_ControladorBD.Instancia.levantarDetallePacientes(box, criterio)
    End Sub
    Public Sub levantarExcellPacientesAtendidos(fechaBusqueda As String, ByVal box As String)
        CLS_ControladorBD.Instancia.levantarExcellPacientesAtendidos(box)
    End Sub
    Public Sub levantarExcellPacientesEspera(fechaBusqueda As String, ByVal box As String)
        CLS_ControladorBD.Instancia.levantarExcellPacientesEspera(fechaBusqueda, box)
    End Sub
    Public Sub actualizarUsuarioExamen(numForm As String, tiporegistro As String, numUsuario As String)
        CLS_ControladorBD.Instancia.actualizarUsuarioExamen(numForm, tiporegistro, numUsuario)
    End Sub
    Public Sub actualizarUsuarioProgramacionIndicacion(numForm As String, correlativo As String, numUsuario As String)
        CLS_ControladorBD.Instancia.actualizarUsuarioProgramacionIndicacion(numForm, correlativo, numUsuario)
    End Sub

    Public Sub cambiarEstadoExamen(numForm As String, tiporegistro As String, numUsuario As String)
        CLS_ControladorBD.Instancia.cambiarEstadoExamen(numForm, tiporegistro, numUsuario)
    End Sub

    ' Nuevo, Tomás para cargar los registros realizados 15/01/2017.
    Public Function cargaDatosRegistroLAB(numFormu As String) As List(Of CLS_Registro)
        cargaDatosRegistroLAB = New List(Of CLS_Registro)
        Dim lista As List(Of CLS_RegistroBD) = CLS_ControladorBD.Instancia.cargaDatosRegistroLAB(numFormu)
        For i = 0 To lista.Count - 1
            Dim procedimiento As CLS_Registro
            procedimiento = New CLS_Registro(lista.Item(i))
            cargaDatosRegistroLAB.Add(procedimiento)
        Next
    End Function

    Public Function buscarCodigoActual(usuario As String) As String
        buscarCodigoActual = CLS_ControladorBD.Instancia.buscarCodigoActual(usuario)
    End Function

    Public Function generarCodigoUsuario(usuario As String, codant As String) As String
        generarCodigoUsuario = CLS_ControladorBD.Instancia.generarCodigoUsuario(usuario, codant)
    End Function

    Public Sub cambiarClaveSistemas(usuario As String, newpass As String)
        CLS_ControladorBD.Instancia.cambiarClaveSistemas(usuario, newpass)
    End Sub

    Public Function buscarNea(numForm As String) As String
        buscarNea = CLS_ControladorBD.Instancia.buscarNea(numForm)
    End Function

    Function calcularEdadMeses(numForm As String) As Integer
        calcularEdadMeses = CLS_ControladorBD.Instancia.calcularEdadMeses(numForm)

    End Function

    Public Function buscarIndicacionHospitalizacionMedico(numForm As String) As String
        buscarIndicacionHospitalizacionMedico = CLS_ControladorBD.Instancia.buscarIndicacionHospitalizacionMedico(numForm)
    End Function

    Public Function esEnfermeraESI(quienCategroriza As String) As String
        esEnfermeraESI = CLS_ControladorBD.Instancia.esEnfermeraESI(quienCategroriza)
    End Function

    Public Function buscarEdad(numPaciente As Integer) As Integer
        buscarEdad = CLS_ControladorBD.Instancia.buscarEdad(numPaciente)
    End Function

    Public Function generarTablasDauESI(numForm As String, numPaciente As Integer, fechaSolic As String, usuarioESI As String, edad As Integer,
                                        tipoAtencion As String, edificio As String, admision As Integer) As String
        generarTablasDauESI = CLS_ControladorBD.Instancia.generarTablasDauESI(numForm, numPaciente, fechaSolic, usuarioESI, edad, tipoAtencion, edificio, admision)
    End Function

    Public Function validaExisteCategorizacion(numForm As String) As String
        validaExisteCategorizacion = CLS_ControladorBD.Instancia.validaExisteCategorizacion(numForm)
    End Function

    Public Function buscarDatosConIdentificacion(numForm As String) As CLS_DatosPacienteEsi
        buscarDatosConIdentificacion = New CLS_DatosPacienteEsi(CLS_ControladorBD.Instancia.buscarDatosConIdentificacion(numForm))
    End Function

    Public Function buscarDatosSinIdentificacion(numForm As String) As CLS_DatosPacEsiSinRut
        buscarDatosSinIdentificacion = New CLS_DatosPacEsiSinRut(CLS_ControladorBD.Instancia.buscarDatosSinIdentificacion(numForm))
    End Function

    Public Function crearPacienteNuevo(rut As String, detalle As String, sexo As String) As Integer
        crearPacienteNuevo = CLS_ControladorBD.Instancia.crearPacienteNuevo(rut, detalle, sexo)
    End Function

    Public Function buscarDiagnosticoInter(numForm As String) As String
        buscarDiagnosticoInter = CLS_ControladorBD.Instancia.buscarDiagnosticoInter(numForm)
    End Function

    Public Function buscarNombreCategorizador(rutCategoriza As String) As String
        buscarNombreCategorizador = CLS_ControladorBD.Instancia.buscarNombreCategorizador(rutCategoriza)
    End Function

    Public Function desbloquearCamillaTomada(numFormulario As String) As String
        desbloquearCamillaTomada = CLS_ControladorBD.Instancia.desbloquearCamillaTomada(numFormulario)
    End Function

    Public Function UsuarioPuedeRealizarTrasladoEntreUrgencias(usuario As String) As String
        Return CLS_ControladorBD.Instancia.UsuarioPuedeRealizarTrasladoEntreUrgencias(usuario)
    End Function

    Public Function obtenerSupervisor(usuario As String) As String
        obtenerSupervisor = CLS_ControladorBD.Instancia.obtenerSupervisor(usuario)
    End Function

    Public Function anularEgresoUrgencias(numForm As String, usuario As String, causa As String) As String
        anularEgresoUrgencias = CLS_ControladorBD.Instancia.anularEgresoUrgencias(numForm, usuario, causa)
    End Function

    Public Function buscarTipoDiscapacidad(numPaciente As Integer) As String
        buscarTipoDiscapacidad = CLS_ControladorBD.Instancia.buscarTipoDiscapacidad(numPaciente)
    End Function

    Public Function buscarDetalleDiscapacidad(numPaciente As Integer) As String
        buscarDetalleDiscapacidad = CLS_ControladorBD.Instancia.buscarDetalleDiscapacidad(numPaciente)
    End Function

    Public Function obtenerTiempoLLamadoAtencion(numForm As String) As String
        obtenerTiempoLLamadoAtencion = CLS_ControladorBD.Instancia.obtenerTiempoLLamadoAtencion(numForm)
    End Function

    Friend Function ingresarAbandonoUE(numform As String, numUsuario As String) As String
        ingresarAbandonoUE = CLS_ControladorBD.Instancia.ingresarAbandonoUE(numform, numUsuario)
    End Function

    Public Function validarCategorizacion(numForm As String) As String
        validarCategorizacion = CLS_ControladorBD.Instancia.validarCategorizacion(numForm)
    End Function

    Public Sub UpdateRequestPetitionCenter(correlativo As String, tipoSolicitud As Integer, usuario As String)
        CLS_ControladorBD.Instancia.UpdateRequestPetitionCenter(correlativo, tipoSolicitud, usuario)
    End Sub

    Public Sub guardarEnferNotGlosa(numForm As String, enfNotglosa As String)
        CLS_ControladorBD.Instancia.guardarEnferNotGlosa(numForm, enfNotglosa)
    End Sub

    Public Function ObtenerPercapitaPaciente(numForm As String) As String
        ObtenerPercapitaPaciente = CLS_ControladorBD.Instancia.obtenerPercapitaPaciente(numForm)
    End Function
    Public Function getNow() As DateTime
        getNow = CLS_ControladorBD.Instancia.getNow()
    End Function
    Public Sub grabarArchivoSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                  ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String,
                                    ByVal numeroFormulario As String, ByVal fechaAdmision As String, ByVal fechaEgreso As String)
        CLS_ControladorBD.Instancia.grabarArchivoSiclope(numPac, servicio, rutProfesional, nombreArchivo, tipo, nombre, numeroFormulario, fechaAdmision, fechaEgreso)
    End Sub
    Public Sub grabarIdentidadPaciente(ByVal numPac As Double, ByVal servicio As String, ByVal nombreArchivo As String, ByVal nombre As String)
        CLS_ControladorBD.Instancia.grabarIdentidadPaciente(numPac, servicio, nombreArchivo, nombre)
    End Sub
    Public Function DescubrirConexionesFtp() As Dictionary(Of String, Logica.DireccionFtp)
        DescubrirConexionesFtp = CLS_ControladorBD.Instancia.DescubrirConexionesFtp()
    End Function
    Public Function listadoDauRechazados(dateInicio As Date, dateFin As Date) As List(Of Hashtable)
        listadoDauRechazados = CLS_ControladorBD.Instancia.listadoDauRechazados(dateInicio, dateFin)
    End Function

    Public Function ObtenerTratamientoCompleto(obtNumForm As String) As String
        ObtenerTratamientoCompleto = CLS_ControladorBD.Instancia.ObtenerTratamientoCompleto(obtNumForm)
    End Function

    Public Function obtenerDiagnosticoCompleto(obtNumForm As String) As String
        obtenerDiagnosticoCompleto = CLS_ControladorBD.Instancia.obtenerDiagnosticoCompleto(obtNumForm)
    End Function
    Public Function BuscarCorrelativoIPD(codges As String, numForm As String, numUsuario As String) As String
        BuscarCorrelativoIPD = CLS_ControladorBD.Instancia.BuscarCorrelativoIPD(codges, numForm, numUsuario)
    End Function

    Public Sub guardarRechazoHo(numForm As String, tieneRechazoHo As String)
        CLS_ControladorBD.Instancia.guardarRechazoHo(numForm, tieneRechazoHo)
    End Sub
    Public Sub ingresarFallecimiento(numForm As String, deceso As String)
        CLS_ControladorBD.Instancia.ingresarFallecimiento(numForm, deceso)
    End Sub

    Public Function guardarFuturoDonante(pac_num As String, numForm As String) As String
        guardarFuturoDonante = CLS_ControladorBD.Instancia.guardarFuturoDonante(pac_num, numForm)
    End Function

    Public Sub cambiarEstadoEditable(numeroFicha As String, correlativo As Integer, tipoIngreso As String, esEditable As Boolean)
        CLS_ControladorBD.Instancia.cambiarEstadoEditable(numeroFicha, correlativo, tipoIngreso, esEditable)
    End Sub

    Friend Sub ingresarTiempoViaVenosa(numForm As String, fechaIngreso As String)
        CLS_ControladorBD.Instancia.ingresarTiempoViaVenosa(numForm, fechaIngreso)
    End Sub

    Public Function buscarAntecedentesClinicosRegistroAtencion(numPaciente As Integer) As CLS_SubAntecedentesClinicos
        buscarAntecedentesClinicosRegistroAtencion = CLS_ControladorBD.Instancia.buscarAntecedentesClinicosRegistroAtencion(numPaciente)
    End Function

    Public Function obtenerDiagnosticosCIE10() As Dictionary(Of String, String)
        obtenerDiagnosticosCIE10 = CLS_ControladorBD.Instancia.obtenerDiagnosticosCIE10()
    End Function

    Public Function obtenerDiagnosticoCIE10Ingresado(numForm As String) As String
        obtenerDiagnosticoCIE10Ingresado = CLS_ControladorBD.Instancia.obtenerDiagnosticoCIE10Ingresado(numForm)
    End Function

    Public Function guardarDiagnosticoCIE10Paciente(numForm As String, tipoForm As String, codigoDiag As String) As String
        guardarDiagnosticoCIE10Paciente = CLS_ControladorBD.Instancia.guardarDiagnosticoCIE10Paciente(numForm, tipoForm, codigoDiag)
    End Function

    Public Sub cambiarEstadoEditableEvolucion(numeroFicha As String, correlativo As Integer, esEditable As Boolean, tipo As Integer)
        CLS_ControladorBD.Instancia.cambiarEstadoEditableEvolucion(numeroFicha, correlativo, esEditable, tipo)
    End Sub

    Public Function GetResultadosBectonDickinson(ByVal numeroPaciente As Double) As List(Of ResultadoBectonDickinson)
        Return CLS_ControladorBD.Instancia.GetResultadosBectonDickinson(numeroPaciente)
    End Function

    Public Function getDiagnosticosCOMGES11() As List(Of String)
        Return CLS_ControladorBD.Instancia.getDiagnosticosCOMGES11()
    End Function

    Public Function getExcluyenteGes() As List(Of String)
        Return CLS_ControladorBD.Instancia.getExcluyenteGes()
    End Function
    Public Function GetItemFromDictionary(ByVal ide As Integer) As String
        Return CLS_ControladorBD.Instancia.GetItemFromDictionary(ide)
    End Function

    Public Function obtenerAlergia(ByVal formulario As String) As String
        Return CLS_ControladorBD.Instancia.obtenerAlergia(formulario)
    End Function

    Public Sub generarNumeroFicha(numForm As String)
        CLS_ControladorBD.Instancia.generarNumeroFicha(numForm)
    End Sub
    Public Sub actualizarGesNo(numForm As String, valor As String)
        CLS_ControladorBD.Instancia.actualizarGesNo(numForm, valor)
    End Sub
    Public Function GetExisteGes(numForm As String) As String
        GetExisteGes = CLS_ControladorBD.Instancia.GetExisteGes(numForm)
    End Function

    Public Function actualizarGes(numForm As String) As Integer
        actualizarGes = CLS_ControladorBD.Instancia.actualizarGes(numForm)
    End Function

    Public Sub actualizarLPP(numForm As String, var_LPP As String)
        CLS_ControladorBD.Instancia.actualizarLPP(numForm, var_LPP)
    End Sub
    Public Function getListaBacteriasResistentes(ByVal numeroPaciente As Integer) As List(Of CLS_BacteriaResistente)
        Return CLS_ControladorBD.Instancia.getListaBacteriasResistentes(numeroPaciente)
    End Function
    Public Function EnviarMensajeDietTool(ByVal numeroPaciente As Integer, ByVal numeroFormulario As String)
        Return CLS_ControladorBD.Instancia.EnviarMensajeDietTool(numeroPaciente, numeroFormulario)
    End Function
    Public Function getPacientesIndicacionSinProgramar() As List(Of CLS_PacienteIndicacionSinProgramar)

        Return CLS_ControladorBD.Instancia.getPacientesIndicacionSinProgramar()
    End Function
    Public Sub SetCuidadoNoRealizado(numForm As String, correlativo As String, usuario As String)
        CLS_ControladorBD.Instancia.setCuidadoNoRealizado(numForm, correlativo, usuario)
    End Sub

    Public Function getCodigoTipoUsuario(ByVal usuario As String) As String
        Return CLS_ControladorBD.Instancia.getCodigoTipoUsuario(usuario)
    End Function

    Public Function GetAcceptedUser(tipoUser As String) As String
        GetAcceptedUser = CLS_ControladorBD.Instancia.GetAcceptedUser(tipoUser)
    End Function
End Class
