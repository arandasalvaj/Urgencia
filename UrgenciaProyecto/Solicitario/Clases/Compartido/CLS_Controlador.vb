Imports System.Data.SqlClient
Imports System.Globalization
Imports Solicitario.Clases.Banco_sangre
Imports Solicitario.Clases_Generales
Imports Solicitario.solicitud_laboratorio

Namespace Clases.Compartido
    Public Class ClsControlador
        Private ReadOnly _conec As New ClsConexionBd

        Protected function GetConexion As ClsConexionBd
            Return New ClsConexionBd(_conec)
        End function

        Public Function Conectar(ByVal usuario As String, ByVal password As String, ByVal servidor As String) As Boolean
            Dim retorno As Boolean = _conec.Conectar(usuario, password, servidor, "BD_ENTI_CORPORATIVA")
            Try
                _conec.Cerrar_Conexion()
            Catch ex As Exception

            End Try
            Return retorno

        End Function

        ''' <summary>
        ''' recupera plantilla con examenes de laboratorio
        ''' </summary>
        ''' <param name="codigoEspecialidad"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function GetPlantillaExamenLaboratorio(ByVal codigoEspecialidad As String) As List(Of KeyValuePair(Of String, String))
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..PRO_HCE_Plantilla_Examen_Laboratorio_Sel")
            comando.Parameters.Add(New SqlParameter("HCE_CodigServi", codigoEspecialidad))

            Dim lista As New List(Of KeyValuePair(Of String, String))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(New KeyValuePair(Of String, String)(reader("HCE_PRE_Codigo"), reader("PRE_PRE_Descripcio")))
                End While
                _conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetIdEvalNutriIniMeta(ByVal numPac As Double, ByVal tipoSolicitud As Integer) As List(Of String)
            Dim retorno As New List(Of String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            comando = _conec.CrearComando("BD_HCE..HCE_GetCorrelativosEvalNutriIniMeta")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@paciente", numPac))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0).ToString)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetIdeSolicitudCentroApoyoAmbulatorio(ByVal numPac As Double, ByVal tipoSolicitud As Integer, ByVal fechaSolicitud As DateTime, ByVal subTipo As Integer) As List(Of String)
            Dim retorno As New List(Of String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            comando = _conec.CrearComando("BD_HCE..HCE_GetSolicitudCorrelativosAmbulatorio")
            comando.Parameters.Add(New SqlParameter("@fechaSolicitud", fechaSolicitud))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@paciente", numPac))
            comando.Parameters.Add(New SqlParameter("@tipoExamen", subTipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0).ToString)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetIdeSolicitudCentroApoyo(ByVal ambito As String, ByVal referencia As String, ByVal tipoSolicitud As String, ByVal numPaciente As Double, ByVal subTipo As Integer) As List(Of String)
            Dim retorno As New List(Of String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            comando = _conec.CrearComando("BD_HCE..HCE_GetSolicitudCorrelativos")
            comando.Parameters.Add(New SqlParameter("@ambito", ambito))
            comando.Parameters.Add(New SqlParameter("@referencia", referencia))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@paciente", numPaciente))
            comando.Parameters.Add(New SqlParameter("@tipoExamen", subTipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0).ToString)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetPlanillaExamenesLaboratorio() As DataTable
            Dim retorno As DataTable = New DataTable
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetPlanillaExamenesLaboratorio")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                retorno.Load(reader)
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetExamenesPorNombre(ByVal nombre As String) As List(Of ClsExamenes)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..LAB_GetExamenLabClinico")
            comando.Parameters.Add(New SqlParameter("PRE_PRE_Descripcio", nombre))
            Dim listaEx As New List(Of ClsExamenes)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    Dim examenBd As ClsExamenesBd = New ClsExamenesBd(reader, "")
                    Dim examen As ClsExamenes = New ClsExamenes(examenBd)
                    listaEx.Add(examen)
                End While
                _conec.Cerrar_Conexion()
                Return listaEx
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetExamenesPorNombreBancoSangre(ByVal nombre As String) As List(Of ClsExamenes)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetExamenBancoSangre")
            comando.Parameters.Add(New SqlParameter("PRE_PRE_Descripcio", nombre))
            Dim listaEx As New List(Of ClsExamenes)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    Dim examenBd As ClsExamenesBd = New ClsExamenesBd(reader, "")
                    Dim examen As ClsExamenes = New ClsExamenes(examenBd)
                    listaEx.Add(examen)
                End While
                _conec.Cerrar_Conexion()
                Return listaEx
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetPrioridadSolicitudCentroApoyoAmbulatorio() As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetPrioridadSolicitud")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetPrioridadSolicitudCentroApoyoAmbulatorioAjustada(tipoSolicitud As String) As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetPrioridadesPersonalizadas")
            comando.Parameters.Add(New SqlParameter("@tipo", tipoSolicitud))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetTratamientosBancoSangre() As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetTratamientosBancoSangre")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetUnidadMedidaBolsa() As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..LAB_UnidadMedida")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetComponenteBolsa() As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..INTGR_GetComponenteBolsa")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetSolicitudCentroApoyo(ByVal ide As String, ByVal tipo As String, Optional subtipo As Integer? = Nothing) As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo))
            Dim retorno As New List(Of ClsItemSolicitudDeApoyo)
            Dim retornoTipo As String = ""
            _conec.Conectar_Sin_Datos()

            Dim comando As SqlCommand
            Select Case tipo
                Case 1
                    comando = _conec.CrearComando("BD_HCE..HCE_GetDetalleSolicitudCentroApoyoMicro")
                Case 2, 3, 5
                    comando = _conec.CrearComando("BD_HCE..HCE_GetDetalleSolicitudCentroApoyo")
                Case 4
                    comando = _conec.CrearComando("BD_HCE..HCE_GetBolsaSolicitudCentroApoyo")
                Case 19
                    comando = _conec.CrearComando("BD_HCE..HCE_GetIniMetaSolicitudCentroApoyo")
                Case Else
                    Throw New Exception("Solicitud no definida")
            End Select

            comando.Parameters.Add(New SqlParameter("@correlativo", ide))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(New ClsItemSolicitudDeApoyo(reader))
                    retornoTipo = reader("Prioridad")
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return New KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo))(retornoTipo, retorno)
        End Function

        Public Function GetSolicitudHemocomponente(ByVal ide As String, ByVal tipo As String, Optional subtipo As Integer? = Nothing) As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo))
                
        End Function

        Public Function GetEvalNutriIniMeta(ByVal ide As String, ByVal tipo As String) As ClsItemSolicitudDeApoyo
            Dim retorno As ClsItemSolicitudDeApoyo
            'Dim retornoTipo As String = ""
            _conec.Conectar_Sin_Datos()

            Dim comando As SqlCommand
            Select Case tipo
                Case 19
                    comando = _conec.CrearComando("BD_HCE..HCE_GetIniMetaSolicitudCentroApoyo")
                Case Else
                    Throw New Exception("Solicitud no definida")
            End Select

            comando.Parameters.Add(New SqlParameter("@correlativo", ide))

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno = New ClsItemSolicitudDeApoyo(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Friend Function ValidaLateralidad(prestacion As String) As String
            Dim Valida As String = ""
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            comando = _conec.CrearComando("BD_PABELLON..MM_PAB_ValidaLateralidad")
            _conec.CrearParametro("PRE_PRE_COdigo", Trim(prestacion), SqlDbType.VarChar, 10, ParameterDirection.Input)

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    Valida = reader("Valida")
                End While
                _conec.Cerrar_Conexion()
                Return Valida
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Valida = ""
            End Try
        End Function

        Friend Sub modificarInterconsulta(idSolicitud As String, detalleAGrabar As CLS_Interconsulta)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_ModificarInterconsulta")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            comando.Parameters.Add(New SqlParameter("@destinoEstablecimiento", detalleAGrabar.establecimiento))
            comando.Parameters.Add(New SqlParameter("@destinoEspecialidad", detalleAGrabar.especialidad))
            comando.Parameters.Add(New SqlParameter("@tipo", detalleAGrabar.tipoInterconsulta))
            comando.Parameters.Add(New SqlParameter("@otrosTipo", detalleAGrabar.descripcionOtro))
            comando.Parameters.Add(New SqlParameter("@fundamento", detalleAGrabar.fundamento))
            comando.Parameters.Add(New SqlParameter("@examenesRealizados", detalleAGrabar.examenRealizado))
            comando.Parameters.Add(New SqlParameter("@diagnostico", detalleAGrabar.diagnostico))
            comando.Parameters.Add(New SqlParameter("@problemaGes", detalleAGrabar.problemaGes))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getPlanoPrestacion(prestacion As String) As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            comando = _conec.CrearComando("BD_PABELLON..MM_PAB_GetPlanoPresta")
            comando.Parameters.Add(New SqlParameter("@Clave", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                reader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader("TAB_Codigo").ToString().Trim(), reader("TAB_Descripcion").ToString().Trim)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Friend Function getUrlImagenes(correlativoSolicitud As String, tipoSolicitud As Integer, correlativoOrden As String) As String
            Dim retorno = ""
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetLinksIma")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@correlativo", correlativoOrden))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    dim rut as String = reader("PAC_PAC_Rut")
                    dim rutSinDigito = rut.Split("-")(0)
                    rut = CInt(rutSinDigito).ToString("00,000,000", CultureInfo.GetCultureInfoByIetfLanguageTag("es-CL")) + "-" + rut.Split("-")(1)
                    retorno = reader("ruta")
                    retorno = retorno.Replace("@AquiVaRutPaciente@", rut)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Public Function GetSolicitudCentroApoyoCompraServicio(ByVal ide As String, ByVal tipo As String) As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo))
            Dim retorno As New List(Of ClsItemSolicitudDeApoyo)
            Dim retornoTipo As String = ""
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetDetalleSolicitudCentroApoyoCompraServicio")
            comando.Parameters.Add(New SqlParameter("@correlativo", ide))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno.Add(New ClsItemSolicitudDeApoyo(reader))
                    retornoTipo = reader("Prioridad")
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return New KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo))(retornoTipo, retorno)
        End Function

        Public Function GrabarConsentimientoBancoSangre(ByVal solicitud As ClsSolicitudDeApoyo, ByVal tipo As Integer, acepta as Boolean) As String
            Dim retorno As String = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_SolicitarCentroApoyo")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", solicitud.TipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@ambito", solicitud.Ambito))
            comando.Parameters.Add(New SqlParameter("@referencia", solicitud.Referencia))
            comando.Parameters.Add(New SqlParameter("@codUbicacion", solicitud.Ubicacion))
            comando.Parameters.Add(New SqlParameter("@tipoUbicacion", solicitud.TipoUbicacion))
            comando.Parameters.Add(New SqlParameter("@prioridad", IIf(solicitud.Prioridad Is Nothing, "R", solicitud.Prioridad)))
            If solicitud.Cama IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@codCama", solicitud.Cama))
            Else
                comando.Parameters.Add(New SqlParameter("@codCama", DBNull.Value))
            End If
            Dim otros As String = solicitud.GenerarXml()
            If (otros IsNot Nothing) Then
                comando.Parameters.Add(New SqlParameter("@obs", otros))
            End If
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", solicitud.NumPaciente))
            comando.Parameters.Add(New SqlParameter("@subtipo", tipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno = reader(0).ToString
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try

            _conec.Conectar_Sin_Datos()
            comando = _conec.CrearComando("BD_HCE..HCE_SolicitarCentroApoyo")
            comando.Parameters.Add(New SqlParameter("@correlativo", solicitud.TipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@firma", solicitud.Ambito))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            return retorno
        End Function

        Public Function GrabarSolicitudCentroApoyoAmbulatorio(ByVal solicitud As ClsSolicitudDeApoyo, ByVal tipo As Integer, Optional diagnostico As String = "", Optional datosClinicos As String = "", Optional integrado As Boolean = True) As String
            Dim retorno As String = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_SolicitarCentroApoyo")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", solicitud.TipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@ambito", solicitud.Ambito))
            comando.Parameters.Add(New SqlParameter("@referencia", solicitud.Referencia))
            comando.Parameters.Add(New SqlParameter("@codUbicacion", solicitud.Ubicacion))
            comando.Parameters.Add(New SqlParameter("@tipoUbicacion", solicitud.TipoUbicacion))
            comando.Parameters.Add(New SqlParameter("@prioridad", IIf(solicitud.Prioridad Is Nothing, "R", solicitud.Prioridad)))
            If solicitud.Cama IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@codCama", solicitud.Cama))
            Else
                comando.Parameters.Add(New SqlParameter("@codCama", DBNull.Value))
            End If
            Dim otros As String = solicitud.GenerarXml()
            If (otros IsNot Nothing) Then
                comando.Parameters.Add(New SqlParameter("@obs", otros))
            End If
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", solicitud.NumPaciente))
            comando.Parameters.Add(New SqlParameter("@subtipo", tipo))
            comando.Parameters.Add(New SqlParameter("@rut", solicitud.RutMedico))
            
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno = reader(0).ToString
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try

            If (solicitud.ListaElementos.Count = 0) Then

                For Each item As ClsItemSolicitudDeApoyo In solicitud.ListaSolicitudDeApoyos
                    Dim pivote As Integer = solicitud.TipoSolicitud
                    If (tipo = 4) Then
                        pivote = -1 * pivote
                    End If
                    GrabarItemSolicitudCentroApoyoAmbulatorio(pivote, retorno, item)
                Next
            Else
                For Each item As KeyValuePair(Of String, IDetalleSolicitud) In solicitud.ListaElementos
                    GrabarItemSolicitudCentroApoyoAmbulatorio(
                        tipoSolicitud:=solicitud.TipoSolicitud,
                        idSolicitud:=retorno,
                        codigoPrestacion:=item.Key,
                        itemSolicitud:=item.Value)
                Next
            End If

            Dim parametros As String = ""
            Dim tipoEvento As String = ""

            Select Case solicitud.TipoSolicitud
                Case 1
                    tipoEvento = "O21"
                    parametros = generarXML(
                        idFormulario:=retorno,
                        tipo:=solicitud.TipoSolicitud)
                Case 2
                    tipoEvento = "O19"
                    parametros = GenerarXML(
                        idFormulario:=retorno,
                        tipo:=solicitud.TipoSolicitud,
                        subTipo:=Nothing,
                        diagnostico:=diagnostico,
                        datosClinicos:=datosClinicos)
                Case 4
                    tipoEvento = "O27"
                    If tipo = 4 Then
                        tipoEvento = "O21"
                        parametros = GenerarXML(
                            idFormulario:=retorno,
                            tipo:=solicitud.TipoSolicitud,
                            subTipo:=tipo)
                    Else
                        parametros = GenerarXML(
                            idFormulario:=retorno,
                            tipo:=solicitud.TipoSolicitud)
                    End If
                Case Else
                    'Throw New Exception("Solicitud no puede existir")
                    ' Simplemente no se genera una solicitud a sistemas de apoyo
                    Return retorno
            End Select

            if(solicitud.TipoSolicitud = 1 and integrado = False)
                Return retorno
            End If

            _conec.Conectar_Sin_Datos()
            comando = _conec.CrearComando("BD_ENTI_CORPORATIVA..MSG_GENERAR_EVENTO")
            comando.Parameters.Add(New SqlParameter("@evento", tipoEvento))
            comando.Parameters.Add(New SqlParameter("@parametros", parametros))
            Try
                comando.ExecuteScalar()
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
            Return retorno
        End Function

        Private Function generarXML(ByVal lista As List(Of KeyValuePair(Of String, String))) As String
            Dim xml As New System.Text.StringBuilder
            For Each item In lista
                xml.Append("<item>")
                xml.Append("<key>")
                xml.Append(item.Key)
                xml.Append("</key>")
                xml.Append("<val>")
                xml.Append(item.Value)
                xml.Append("</val>")
                xml.Append("</item>")
            Next
            Return xml.ToString
        End Function
        Private Function GenerarXML(idFormulario As String, ByVal tipo As String, Optional subTipo As String = Nothing, Optional diagnostico As String = "", Optional datosClinicos As String = "")
            Dim addString As New System.Text.StringBuilder
            addString.Append("<param>")
            addString.Append("<nombre>")
            addString.Append("idFormulario")
            addString.Append("</nombre>")
            addString.Append("<valor>")
            addString.Append(idFormulario)
            addString.Append("</valor>")
            addString.Append("</param>")
            addString.Append("<param>")
            addString.Append("<nombre>")
            addString.Append("tipoFormulario")
            addString.Append("</nombre>")
            addString.Append("<valor>")
            addString.Append(tipo)
            addString.Append("</valor>")
            addString.Append("</param>")

            addString.Append("<param>")
            addString.Append("<nombre>")
            addString.Append("Diagnostico")
            addString.Append("</nombre>")
            addString.Append("<valor>")
            addString.Append(diagnostico)
            addString.Append("</valor>")
            addString.Append("</param>")

            addString.Append("<param>")
            addString.Append("<nombre>")
            addString.Append("Datos Clinicos")
            addString.Append("</nombre>")
            addString.Append("<valor>")
            addString.Append(datosClinicos)
            addString.Append("</valor>")
            addString.Append("</param>")

            If subTipo IsNot Nothing Then
                addString.Append("<param>")
                addString.Append("<nombre>")
                addString.Append("subTipoFormulario")
                addString.Append("</nombre>")
                addString.Append("<valor>")
                addString.Append(subTipo)
                addString.Append("</valor>")
                addString.Append("</param>")
            End If

            Return addString.ToString
        End Function

        Public Sub GrabarItemSolicitudCentroApoyoAmbulatorio(ByVal tipoSolicitud As Integer, ByVal idSolicitud As String, codigoPrestacion As String, itemSolicitud As IDetalleSolicitud)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            Select Case tipoSolicitud
                Case 1, 2, 3
                    comando = _conec.CrearComando("BD_HCE..HCE_AdjuntarItemSolicitud")
                    comando.Parameters.Add(New SqlParameter("@codPrestacion", codigoPrestacion))
                    comando.Parameters.Add(New SqlParameter("@cantidad", 1))
                    comando.Parameters.Add(New SqlParameter("@obs", itemSolicitud.ToString()))
                    comando.Parameters.Add(New SqlParameter("@obs_xml", itemSolicitud.ToXml()))
                case 4
                    Dim _itemSolicitud AS Solicitario.Clases.Banco_sangre.Item = itemSolicitud
                    comando = _conec.CrearComando("BD_HCE..HCE_InsertarBolsaBancoSangreV2")
                    comando.Parameters.Add(New SqlParameter("@correlativo", _itemSolicitud.Posicion))
                    comando.Parameters.Add(New SqlParameter("@volumen", _itemSolicitud.Cantidad))
                    comando.Parameters.Add(New SqlParameter("@uMedida", _itemSolicitud.IdUnidadMedida))
                    comando.Parameters.Add(New SqlParameter("@prioridadAjustada", _itemSolicitud.PrioridadAjustada))
                    comando.Parameters.Add(New SqlParameter("@idComponente", _itemSolicitud.IdComponente))
                    comando.Parameters.Add(New SqlParameter("@observacion", _itemSolicitud.Observacion.LlenadoPorClinico))
                    comando.Parameters.Add(New SqlParameter("@estado", 1))
                    comando.Parameters.Add(New SqlParameter("@tratamiento", ""))
                    comando.Parameters.Add(New SqlParameter("@cantidadBolsa", 1))
                    comando.Parameters.Add(New SqlParameter("@idIndicacion", _itemSolicitud.Observacion.Id))
                    comando.Parameters.Add(New SqlParameter("@otraFecha", _itemSolicitud.FechaAUsar))
                    if(_itemSolicitud.Observacion.Val1 IsNot Nothing)
                        comando.Parameters.Add(New SqlParameter("@val1", _itemSolicitud.Observacion.Val1))
                    End If
                    if(_itemSolicitud.Observacion.Val2 IsNot Nothing)
                        comando.Parameters.Add(New SqlParameter("@val2", _itemSolicitud.Observacion.Val2))
                    End If
                Case Else
                    Throw New Exception("Solicitud no definida")
            End Select
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
        End Sub

        Public Sub GrabarItemSolicitudCentroApoyoAmbulatorio(ByVal tipoSolicitud As Integer, ByVal idSolicitud As String, ByVal itemSolicitud As ClsItemSolicitudDeApoyo)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand
            Select Case tipoSolicitud
                Case 1, 2, 3, -4
                    comando = _conec.CrearComando("BD_HCE..HCE_AdjuntarItemSolicitud")
                    comando.Parameters.Add(New SqlParameter("@codPrestacion", itemSolicitud.CodigoPrestacion))
                    comando.Parameters.Add(New SqlParameter("@cantidad", itemSolicitud.Cantidad))
                    comando.Parameters.Add(New SqlParameter("@obs", itemSolicitud.Observacion))
                    If itemSolicitud.listadoObservaciones.Count > 0 Then
                        comando.Parameters.Add(New SqlParameter("@obs_xml", generarXML(itemSolicitud.listadoObservaciones)))
                    End If
                Case 4
                    comando = _conec.CrearComando("BD_HCE..HCE_AdjuntarBolsaSolicitud")
                    comando.Parameters.Add(New SqlParameter("@volumen", itemSolicitud.Volumen))
                    comando.Parameters.Add(New SqlParameter("@uMedida", itemSolicitud.UMedida))
                    comando.Parameters.Add(New SqlParameter("@fechaAUsar", itemSolicitud.FechaSol))
                    comando.Parameters.Add(New SqlParameter("@idComponente", itemSolicitud.Componente))
                    comando.Parameters.Add(New SqlParameter("@tratamiento", itemSolicitud.listadoObservaciones.First().Value))
                Case 15
                    comando = _conec.CrearComando("BD_HCE..HCE_GuardarSolHistopatologico")
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_FechaMuestra", itemSolicitud.fechaMuestra))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_Organo", itemSolicitud.organ))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_NumFrascos", itemSolicitud.numFrascos))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_HoraExtraccion", itemSolicitud.horaExtract))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_HoraFijacion", itemSolicitud.horaFijacion))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_Detalle", itemSolicitud.detMuestra))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_AntClinicos", itemSolicitud.antClinicos))
                    comando.Parameters.Add(New SqlParameter("@HCE_PHP_Diagnostico", itemSolicitud.diag))


                Case 16
                    If itemSolicitud.tipoEstCromos = 1 Then
                        comando = _conec.CrearComando("BD_HCE..HCE_GuardarEstCromosomico")
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TipoSolicitud", "01"))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_Antecedentes", itemSolicitud.antecedentes))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_MedSolicitante", itemSolicitud.medSolicitante))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_FechaMuestra", itemSolicitud.fechaMuestra))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_HoraMuestra", itemSolicitud.horaMuestra))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_Unidad", itemSolicitud.unidad))
                    Else
                        comando = _conec.CrearComando("BD_HCE..HCE_GuardarEstCromosomico")
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TipoSolicitud", "02"))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_MedSolicitante", itemSolicitud.medSolicitante))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_FechaMuestra", itemSolicitud.fechaMuestra))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_HoraMuestra", itemSolicitud.horaMuestra))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_PesoTalla", itemSolicitud.PesoTalla))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomFetOMat", itemSolicitud.AnomFetOMat))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomCabCara", itemSolicitud.AnomCabCara))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomCuello", itemSolicitud.AnomCuello))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomTorax", itemSolicitud.AnomTorax))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomAbdomen", itemSolicitud.AnomAbdomen))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomExtrem", itemSolicitud.AnomExtrem))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AnomGenitales", itemSolicitud.AnomGenitales))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_OtrasAnom", itemSolicitud.OtrasAnom))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_RM", itemSolicitud.RM))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_RDSM", itemSolicitud.RDSM))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomFetOMat", itemSolicitud.TxtAnomFetOMat))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomCabCara", itemSolicitud.TxtAnomCabCara))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomCuello", itemSolicitud.TxtAnomCuello))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomTorax", itemSolicitud.TxtAnomTorax))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomAbdomen", itemSolicitud.TxtAnomAbdomen))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomExtrem", itemSolicitud.TxtAnomExtrem))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtAnomGenitales", itemSolicitud.TxtAnomGenitales))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtOtrasAnom", itemSolicitud.TxtOtrasAnom))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_EdadMadre", itemSolicitud.EdadMadre))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_EdadPadre", itemSolicitud.EdadPadre))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_CIMadre", itemSolicitud.CIMadre))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_NumEmbarazos", itemSolicitud.numEmbarazos))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_AbortosEspontaneos", itemSolicitud.AbortosEspontaneos))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_NumAbortosEsp", itemSolicitud.NumAbortosEsp))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_MortinatosPMF", itemSolicitud.MortinatosPMF))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_DiagCromosomico", itemSolicitud.DiagCromosomico))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtDiagCromosomico", itemSolicitud.TxtDiagCromosomico))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_FamiliaresRM", itemSolicitud.FamiliaresRM))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_TxtFamiliaresRM", itemSolicitud.TxtFamiliaresRM))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_DiagClinico", itemSolicitud.DiagClinico))
                        comando.Parameters.Add(New SqlParameter("@HCE_SEC_Unidad", itemSolicitud.unidad))

                    End If

                Case 17
                    comando = _conec.CrearComando("BD_HCE..HCE_InsertarEvaluacionNutricional")
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_Fecha", itemSolicitud.Fecha))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AntMorbidos", itemSolicitud.aMor))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagIngreso", itemSolicitud.dIngr))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagMedico", itemSolicitud.dMed))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoReal", itemSolicitud.pReal))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoIdeal", itemSolicitud.pIdeal))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoAjustado", itemSolicitud.pAjust))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_Talla", itemSolicitud.talla))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_CC", itemSolicitud.cc))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PE", itemSolicitud.PE))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_TE", itemSolicitud.TE))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PT", itemSolicitud.PT))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagNutriIntgr", itemSolicitud.dNutri))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GEB", itemSolicitud.GEB))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_FACT11", itemSolicitud.FACT11))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_FACT12", itemSolicitud.FACT12))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_FACT21", itemSolicitud.FACT21))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_FACT22", itemSolicitud.FACT22))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GET", itemSolicitud.reqGET))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCProte", itemSolicitud.MCProte))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCLipidos", itemSolicitud.MCLipi))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCGlucidos", itemSolicitud.MCGluci))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotProte", itemSolicitud.grsTotProte))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotLipidos", itemSolicitud.grsTotLipi))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotGlucidos", itemSolicitud.grsTotGluci))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgProte", itemSolicitud.grKgProte))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgLipidos", itemSolicitud.grKgLipi))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgGlucidos", itemSolicitud.grKgGluci))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AporteActual", itemSolicitud.apActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqCaloriasActual", itemSolicitud.reqCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqProteActual", itemSolicitud.reqProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqLipidosActual", itemSolicitud.reqLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqGlucidosActual", itemSolicitud.reqGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreCaloriasActual", itemSolicitud.preCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreProteinasActual", itemSolicitud.preProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreLipidosActual", itemSolicitud.preLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreGlucidosActual", itemSolicitud.preGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecCaloriasActual", itemSolicitud.adecCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecProteActual", itemSolicitud.adecProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecLipidosActual", itemSolicitud.adecLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecGlucidosActual", itemSolicitud.adecGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreDiet", itemSolicitud.sugPreDiet))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqCaloriasSug", itemSolicitud.reqCaloriasSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqProteSug", itemSolicitud.reqProteSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqLipidosSug", itemSolicitud.reqLipiSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqGlucidosSug", itemSolicitud.reqGluciSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreCaloriasSug", itemSolicitud.preCaloriasSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreProteSug", itemSolicitud.preProteSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreLipidosSug", itemSolicitud.preLipiSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreGlucidosSug", itemSolicitud.preGluciSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecCaloriasSug", itemSolicitud.adecCaloriasSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecProteSug", itemSolicitud.adecProteSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecLipidosSug", itemSolicitud.adecLipiSugPre))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecGlucidosSug", itemSolicitud.adecGluciSugPre))
                Case 18
                    comando = _conec.CrearComando("BD_HCE..HCE_InsertarControlIngesta")
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraDesayuno", itemSolicitud.horaDesayuno))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraColacion1", itemSolicitud.horaColacion1))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraAlmuerzo", itemSolicitud.horaAlmuerzo))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraOnce", itemSolicitud.horaOnce))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraCena", itemSolicitud.horaCena))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_HoraColacion2", itemSolicitud.horaColacion2))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimDesayuno", itemSolicitud.alimDesayuno))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimColacion1", itemSolicitud.alimColacion1))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimAlmuerzo", itemSolicitud.alimAlmuerzo))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimOnce", itemSolicitud.alimOnce))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimCena", itemSolicitud.alimCena))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_AlimColacion2", itemSolicitud.alimColacion2))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantDesayuno", itemSolicitud.cantDesayuno))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantColacion1", itemSolicitud.cantColacion1))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantAlmuerzo", itemSolicitud.cantAlmuerzo))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantOnce", itemSolicitud.cantOnce))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantCena", itemSolicitud.cantCena))
                    comando.Parameters.Add(New SqlParameter("@HCE_CTI_CantColacion2", itemSolicitud.cantColacion2))

                Case 19
                    comando = _conec.CrearComando("BD_HCE..HCE_InsertarEvalNutriIniMeta")
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_Fecha", itemSolicitud.Fecha))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AntMorbidos", itemSolicitud.aMor))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagIngreso", itemSolicitud.dIngr))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagMedico", itemSolicitud.dMed))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoReal", itemSolicitud.pReal))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoIdeal", itemSolicitud.pIdeal))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PesoAjustado", itemSolicitud.pAjust))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_Talla", itemSolicitud.talla))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_CC", itemSolicitud.cc))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PE", itemSolicitud.PE))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_TE", itemSolicitud.TE))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_PT", itemSolicitud.PT))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_DiagNutriIntgr", itemSolicitud.dNutri))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GETIni", itemSolicitud.GETIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GETMeta", itemSolicitud.GETMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCProteIni", itemSolicitud.MCProteIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCProteMeta", itemSolicitud.MCProteMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCLipidosIni", itemSolicitud.MCLipiIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCLipidosMeta", itemSolicitud.MCLipiMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCGlucidosIni", itemSolicitud.MCGluciIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_MCGlucidosMeta", itemSolicitud.MCGluciMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotProteIni", itemSolicitud.grsTotProteIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotProteMeta", itemSolicitud.grsTotProteMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotLipidosIni", itemSolicitud.grsTotLipiIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotLipidosMeta", itemSolicitud.grsTotLipiMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotGlucidosIni", itemSolicitud.grsTotGluciIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrsTotGlucidosMeta", itemSolicitud.grsTotGluciMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgProteIni", itemSolicitud.grKgProteIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgProteMeta", itemSolicitud.grKgProteMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgLipidosIni", itemSolicitud.grKgLipiIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgLipidosMeta", itemSolicitud.grKgLipiMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgGlucidosIni", itemSolicitud.grKgGluciIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_GrKgGlucidosMeta", itemSolicitud.grKgGluciMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AporteActual", itemSolicitud.apActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqCaloriasActual", itemSolicitud.reqCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqProteActual", itemSolicitud.reqProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqLipidosActual", itemSolicitud.reqLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqGlucidosActual", itemSolicitud.reqGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreCaloriasActual", itemSolicitud.preCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreProteinasActual", itemSolicitud.preProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreLipidosActual", itemSolicitud.preLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreGlucidosActual", itemSolicitud.preGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecCaloriasActual", itemSolicitud.adecCaloriasActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecProteActual", itemSolicitud.adecProteActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecLipidosActual", itemSolicitud.adecLipiActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecGlucidosActual", itemSolicitud.adecGluciActual))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreDietIni", itemSolicitud.sugPreDietIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqCaloriasSugIni", itemSolicitud.reqCaloriasSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqProteSugIni", itemSolicitud.reqProteSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqLipidosSugIni", itemSolicitud.reqLipiSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqGlucidosSugIni", itemSolicitud.reqGluciSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreCaloriasSugIni", itemSolicitud.preCaloriasSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreProteSugIni", itemSolicitud.preProteSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreLipidosSugIni", itemSolicitud.preLipiSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreGlucidosSugIni", itemSolicitud.preGluciSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecCaloriasSugIni", itemSolicitud.adecCaloriasSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecProteSugIni", itemSolicitud.adecProteSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecLipidosSugIni", itemSolicitud.adecLipiSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecGlucidosSugIni", itemSolicitud.adecGluciSugPreIni))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreDietMeta", itemSolicitud.sugPreDietMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqCaloriasSugMeta", itemSolicitud.reqCaloriasSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqProteSugMeta", itemSolicitud.reqProteSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqLipidosSugMeta", itemSolicitud.reqLipiSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_ReqGlucidosSugMeta", itemSolicitud.reqGluciSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreCaloriasSugMeta", itemSolicitud.preCaloriasSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreProteSugMeta", itemSolicitud.preProteSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreLipidosSugMeta", itemSolicitud.preLipiSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_SugPreGlucidosSugMeta", itemSolicitud.preGluciSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecCaloriasSugMeta", itemSolicitud.adecCaloriasSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecProteSugMeta", itemSolicitud.adecProteSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecLipidosSugMeta", itemSolicitud.adecLipiSugPreMeta))
                    comando.Parameters.Add(New SqlParameter("@HCE_EVN_AdecGlucidosSugMeta", itemSolicitud.adecGluciSugPreMeta))
                Case Else
                    Throw New Exception("Solicitud no definida")
            End Select
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", Math.Abs(CInt(tipoSolicitud))))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw New Exception("Vea el error interno para mayor información", ex)
            End Try
        End Sub

        Public Function GetRutProfesional() As String
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_PrivilegioUsuario")
            comando.Parameters.Add(New SqlParameter("Sistema", "40"))
            comando.Parameters.Add(New SqlParameter("Usuario", _conec.Usuario))
            Dim rutProfesional As String = ""
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    rutProfesional = reader("Segu_Usr_RUT")
                End If
                _conec.Cerrar_Conexion()
                Return rutProfesional
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                'MessageBox.Show(ex.Message, "Información del sistema", _
                '            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return "-"
            End Try
        End Function

        Public Function GetUsuario() As String
            Return _conec.Usuario
        End Function

        Public Function GetClave() As String
            Return _conec.Password
        End Function

        Public Function GetServer() As String
            Return _conec.Servidor
        End Function

        Public Function GetNow() As DateTime
            Dim retorno As DateTime
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..getNow")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader(0)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetMereceTimbre(ByVal numeroPaciente As Double, ByVal ahora As DateTime) As Boolean
            Dim seudoRetorno As String = ""
            Try
                _conec.Conectar_Sin_Datos()
                Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarPrevisionDelVerificador")
                comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numeroPaciente))
                comando.Parameters.Add(New SqlParameter("@FechaCitacion", ahora.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)))
                comando.Parameters.Add(New SqlParameter("@SER_ESP_Codigo", ""))
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    seudoRetorno = reader(1)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return (seudoRetorno = "S")
        End Function

        Public Sub SaveTimbreRecau(ByVal img As Bitmap)
            Dim bitmapBytes As Byte() = Nothing
            Try
                Using stream As New IO.MemoryStream

                    img.Save(stream, Imaging.ImageFormat.Png)
                    bitmapBytes = stream.ToArray

                End Using
            Catch ex As Exception

            End Try
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GuardarTimbre")
            Try
                comando.Parameters.Add(New SqlParameter("@HCE_Img", bitmapBytes))
            Catch ex As Exception

            End Try
            comando.Parameters.Add(New SqlParameter("@HCE_Tipo", "1"))
            comando.Parameters.Add(New SqlParameter("@HCE_Login", GetUsuario))
            Try
                comando.ExecuteScalar()
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
            End Try
        End Sub

        Public Function GetGruposLab(ByVal idGrupo As Integer, ByVal llenadoVacio As Boolean) As List(Of KeyValuePair(Of String, String))
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            If llenadoVacio Then
                retorno.Add(New KeyValuePair(Of String, String)("%", "Todos los Grupos"))
            End If
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..LAB_GetSubGrupos")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(New KeyValuePair(Of String, String)(reader(0), reader(1)))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetMuestrasMicro(ByVal llenadoVacio As Boolean) As List(Of KeyValuePair(Of String, String))
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            If llenadoVacio Then
                retorno.Add(New KeyValuePair(Of String, String)("%", "Todas las Muestras"))
            End If
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_LABORATORIO..LAB_GetMuestrasMicro")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(New KeyValuePair(Of String, String)(reader(0), reader(1)))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetSeccionesCompraServicio(ByVal llenadoVacio As Boolean, ByVal tipo As String) As List(Of KeyValuePair(Of String, String))
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            If llenadoVacio Then
                retorno.Add(New KeyValuePair(Of String, String)("%", "Todas las Muestras"))
            End If
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_LABORATORIO..LAB_GetSeccionesCarteraLicitada")
            comando.Parameters.Add(New SqlParameter("@tipo", tipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(New KeyValuePair(Of String, String)(reader(0), reader(0)))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetExamenesDeCarteraMicro(ByVal idGrupo As String, ByVal idMuestra As String, ByVal texto As String) As List(Of Dictionary(Of String, String))
            Dim retorno As New List(Of Dictionary(Of String, String))
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..LAB_GetExamenMicro")
            comando.Parameters.Add(New SqlParameter("@idGrupo", idGrupo))
            comando.Parameters.Add(New SqlParameter("@texto", texto.Trim()))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    Dim item As New Dictionary(Of String, String)
                    item.Add("codExamen", reader(0))
                    item.Add("codMuestra", reader(1))
                    item.Add("examen", reader(2))
                    item.Add("Muestra", reader(3))
                    item.Add("observaciones", reader(4))
                    retorno.Add(item)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Sub GrabarDetalleSolicitudMicrobiologica(ByVal id As String, ByVal tipo As String, ByVal tratamiento As String, ByVal tipoExamen As String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GrabarDetalleSolicitudMicrobiologico")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            comando.Parameters.Add(New SqlParameter("@tipo", tipo))
            If tratamiento IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@tratamiento", tratamiento))
            End If
            comando.Parameters.Add(New SqlParameter("@tipoExamen", tipoExamen))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Public Function GetDetalleSolicitudMicrobiologica(ByVal id As String, ByVal tipo As String) As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetDetalleSolicitudCentroApoyoMicrobiologico")
            comando.Parameters.Add(New SqlParameter("@correlativo", id))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add("tipoExamen", reader("tipoExamen"))
                    retorno.Add("tratamiento", reader("tratamiento"))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetExamenesDeCarteraLicenciada(ByVal idGrupo As String, ByVal idMuestra As String, ByVal texto As String) As List(Of Dictionary(Of String, String))
            Dim retorno As New List(Of Dictionary(Of String, String))
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_LABORATORIO..LAB_GetExamenesCarteraLicitada")
            comando.Parameters.Add(New SqlParameter("@tipo", idGrupo))
            comando.Parameters.Add(New SqlParameter("@seccion", idMuestra))
            comando.Parameters.Add(New SqlParameter("@texto", texto))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    Dim item As New Dictionary(Of String, String)
                    item.Add("id", reader(0))
                    item.Add("examen", reader(1))
                    item.Add("Muestra", reader(2))
                    retorno.Add(item)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function llenarComboRegiones() As Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..ATAAGE_LeerRegiones")
            Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
            diccionario.Add("-1", "Todos los Hospitales")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    diccionario.Add(reader("DVP_REG_Codigo"), reader("DVP_REG_Glosa"))
                End While
                _conec.Cerrar_Conexion()
                Return diccionario
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try

        End Function

        Public Function getHospitales(ByVal codRegion As String) As Dictionary(Of Integer, String)
            Dim retorno As New Dictionary(Of Integer, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetAllHospitales")
            If codRegion IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@region", codRegion))
            End If
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getServicios() As Dictionary(Of String, String)
            Dim retorno As New Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetServiciosV2")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarInterconsulta(ByVal idSolicitud As String, ByVal interconsulta As CLS_Interconsulta)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_IngresarInterconsulta")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            comando.Parameters.Add(New SqlParameter("@destinoEstablecimento", interconsulta.establecimiento))
            comando.Parameters.Add(New SqlParameter("@destinoEspecialidad", interconsulta.especialidad))
            comando.Parameters.Add(New SqlParameter("@tipo", interconsulta.tipoInterconsulta))
            comando.Parameters.Add(New SqlParameter("@otrosTipo", interconsulta.descripcionOtro))
            comando.Parameters.Add(New SqlParameter("@fundamento", interconsulta.fundamento))
            comando.Parameters.Add(New SqlParameter("@examenesRealizados", interconsulta.examenRealizado))
            comando.Parameters.Add(New SqlParameter("@diagnostico", interconsulta.diagnostico))
            comando.Parameters.Add(New SqlParameter("@problemaGes", interconsulta.problemaGes))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getInterconsulta(ByVal idSolicitud As String) As CLS_Interconsulta
            Dim retorno As CLS_Interconsulta = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetInterconsulta")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_Interconsulta(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarSolProtesis(ByVal idSolicitud As String, ByVal solicitud As CLS_SolicitudProtesis)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertarSolicitudProtesis")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            comando.Parameters.Add(New SqlParameter("@HCE_TipoProtesis", solicitud.tipoProtesis))
            comando.Parameters.Add(New SqlParameter("@HCE_Diagnostico", solicitud.diagnostico))
            comando.Parameters.Add(New SqlParameter("@HCE_InformeSocial", solicitud.informeSocial))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getSolProtesis(ByVal idSolicitud As String) As CLS_SolicitudProtesis
            Dim retorno As CLS_SolicitudProtesis = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetSolicitudProtesisV2")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", idSolicitud))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_SolicitudProtesis(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getProcedimientosPorNombre(ByVal Nombre As String) As Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..PRO_HCE_BuscarProcedPorNombre")
            comando.Parameters.Add(New SqlParameter("ATC_Descripcion", Nombre))
            Dim retorno As New Dictionary(Of String, String)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    Try
                        retorno.Add(reader("CODIGO"), reader("DESCRIPCION"))
                    Catch ex As Exception

                    End Try
                End While
                _conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try

        End Function

        Public Sub grabarSolicitudFarmacoOcasional(ByVal farmaco As CLS_FarmacoNoProgramado, ByVal solicitud As ClsSolicitudDeApoyo)
            Dim retorno As String = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_SolicitarCentroApoyo")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", solicitud.tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@ambito", solicitud.ambito))
            comando.Parameters.Add(New SqlParameter("@referencia", solicitud.referencia))
            comando.Parameters.Add(New SqlParameter("@codUbicacion", solicitud.ubicacion))
            comando.Parameters.Add(New SqlParameter("@tipoUbicacion", solicitud.tipoUbicacion))
            comando.Parameters.Add(New SqlParameter("@prioridad", solicitud.Prioridad))
            comando.Parameters.Add(New SqlParameter("@subtipo", 1))
            If solicitud.cama IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@codCama", solicitud.cama))
            Else
                comando.Parameters.Add(New SqlParameter("@codCama", DBNull.Value))
            End If
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", solicitud.numPaciente))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                    retorno = reader(0).ToString
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try

            _conec.Conectar_Sin_Datos()
            comando = _conec.CrearComando("BD_HCE..HCE_GrabarFarmacoOcasional")
            comando.Parameters.Add(New SqlParameter("@correlativo", retorno))
            comando.Parameters.Add(New SqlParameter("@nombreFarmaco", farmaco.nombreFarmaco))
            comando.Parameters.Add(New SqlParameter("@formaFarmaceutica", farmaco.formaFarmaceutica))
            comando.Parameters.Add(New SqlParameter("@presentacion", farmaco.presentacion))
            comando.Parameters.Add(New SqlParameter("@dosisUnitaria", farmaco.dosisDiaria))
            comando.Parameters.Add(New SqlParameter("@dias", farmaco.dias))
            comando.Parameters.Add(New SqlParameter("@costoUnitario", farmaco.costoUnitario))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getFarmacoNoProgramado(ByVal id As String) As CLS_FarmacoNoProgramado
            Dim retorno As CLS_FarmacoNoProgramado = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetFarmacoOcasional")
            comando.Parameters.Add(New SqlParameter("@correlativo", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_FarmacoNoProgramado(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getProblemasGes() As Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_CargarProblemasGES")

            Dim lista As New Dictionary(Of String, String)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(reader("GES_Codigo"), reader("GES_Problema"))
                End While
                _conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Sub grabarConstanciaGes(ByVal constancia As CLS_GesConstancia)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_IngresarConstaciaGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", constancia.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@codigoGes", constancia.codigoGes))
            comando.Parameters.Add(New SqlParameter("@rutResponsable", constancia.rutResponsable))
            comando.Parameters.Add(New SqlParameter("@nombreResponsable", constancia.nombreResponsable))
            comando.Parameters.Add(New SqlParameter("@celResponsable", constancia.celResponsable))
            comando.Parameters.Add(New SqlParameter("@fonoResponsable", constancia.fonoResponsable))
            comando.Parameters.Add(New SqlParameter("@mailResponsable", constancia.mailResponsable))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getConstanciaGes(ByVal id As String) As CLS_GesConstancia
            Dim retorno As CLS_GesConstancia = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetConstaciaGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_GesConstancia(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarIPD(ByVal ipd As CLS_IPD)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertInformeGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", ipd.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@rutPadre", ipd.rutPadre))
            comando.Parameters.Add(New SqlParameter("@gesCodigo", ipd.gesCodigo))
            comando.Parameters.Add(New SqlParameter("@subproblemaGes", ipd.subproblemaGes))
            comando.Parameters.Add(New SqlParameter("@diagnostico", ipd.diagnostico))
            comando.Parameters.Add(New SqlParameter("@fundamento", ipd.fundamento))
            comando.Parameters.Add(New SqlParameter("@tratamiento", ipd.tratamiento))
            comando.Parameters.Add(New SqlParameter("@fechaInicioTrat", ipd.fechaInicioTrat))
            comando.Parameters.Add(New SqlParameter("@esGes", ipd.esGes))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getIPD(ByVal id As String) As CLS_IPD
            Dim retorno As CLS_IPD = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetInformeGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_IPD(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarExcepcionGarantia(ByVal excepcion As CLS_GesExcepcion)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertExcepcionGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", excepcion.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@gesCodigo", excepcion.gesCodigo))
            comando.Parameters.Add(New SqlParameter("@subproblemaGes", excepcion.subproblemaGes))
            comando.Parameters.Add(New SqlParameter("@diagnostico", excepcion.diagnostico))
            comando.Parameters.Add(New SqlParameter("@causaExcepcion", excepcion.causaExcepcion))
            comando.Parameters.Add(New SqlParameter("@diasInasistencia", excepcion.diasInasistencia))
            comando.Parameters.Add(New SqlParameter("@fechaInasistencia", excepcion.fechaInasistencia))
            comando.Parameters.Add(New SqlParameter("@otraCausa", excepcion.otraCausa))
            comando.Parameters.Add(New SqlParameter("@codPrestacion", excepcion.codPrestacion))
            comando.Parameters.Add(New SqlParameter("@glosaPrestacion", excepcion.glosaPrestacion))
            comando.Parameters.Add(New SqlParameter("@observaciones", excepcion.observaciones))
            comando.Parameters.Add(New SqlParameter("@firmaOtro", excepcion.firmaOtro))
            comando.Parameters.Add(New SqlParameter("@nombreResponsable", excepcion.nombreResponsable))
            comando.Parameters.Add(New SqlParameter("@apellPatResponsable", excepcion.apellPatResponsable))
            comando.Parameters.Add(New SqlParameter("@apellMatResponsable", excepcion.apellMatResponsable))
            comando.Parameters.Add(New SqlParameter("@rutResponsable", excepcion.rutResponsable))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getExcepcionGarantia(ByVal id As String) As CLS_GesExcepcion
            Dim retorno As CLS_GesExcepcion = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetExcepcionGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_GesExcepcion(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getCausasExcep(ByVal tipo As String) As Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..PRO_HCE_GesGetCausaExcepCiere")
            comando.Parameters.Add(New SqlParameter("Tipo", tipo))
            Dim lista As New Dictionary(Of String, String)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(CStr(reader("HCE_CodCausa")), reader("HCE_DescripcionCausa"))
                End While
                _conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Sub grabarCierreGes(ByVal cierre As CLS_CierreGes)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertCierreGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", cierre.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@rutPadre", cierre.rutPadre))
            comando.Parameters.Add(New SqlParameter("@gesCodigo", cierre.gesCodigo))
            comando.Parameters.Add(New SqlParameter("@subproblemaGes", cierre.subproblemaGes))
            comando.Parameters.Add(New SqlParameter("@diagnostico", cierre.diagnostico))
            comando.Parameters.Add(New SqlParameter("@causaCierre", cierre.causaCierre))
            comando.Parameters.Add(New SqlParameter("@fechaCausa", cierre.fechaCausa))
            comando.Parameters.Add(New SqlParameter("@semanasGestacion", cierre.semanasGestacion))
            comando.Parameters.Add(New SqlParameter("@causaAcompañaDoc", cierre.causaAcompañaDoc))
            comando.Parameters.Add(New SqlParameter("@observaciones", cierre.observaciones))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getCierreGes(ByVal id As String) As CLS_CierreGes
            Dim retorno As CLS_CierreGes = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetCierreGes")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_CierreGes(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarTraslado(ByVal traslado As CLS_Traslado)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertTrasladoV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", traslado.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@hospital", traslado.hospital))
            comando.Parameters.Add(New SqlParameter("@servicioDestino", traslado.servicioDestino))
            comando.Parameters.Add(New SqlParameter("@urgente", traslado.urgente))
            comando.Parameters.Add(New SqlParameter("@acompaniante", traslado.acompaniante))
            comando.Parameters.Add(New SqlParameter("@rutAcompaniante", traslado.rutAcompaniante))
            comando.Parameters.Add(New SqlParameter("@motivoAcompaniante", traslado.motivoAcompaniante))
            comando.Parameters.Add(New SqlParameter("@fechaIda", traslado.fechaIda))
            comando.Parameters.Add(New SqlParameter("@fechaVuelta", traslado.fechaVuelta))
            comando.Parameters.Add(New SqlParameter("@horarioIda", traslado.horarioIda))
            comando.Parameters.Add(New SqlParameter("@horarioVuelta", traslado.horarioVuelta))
            comando.Parameters.Add(New SqlParameter("@tipoMovil", traslado.tipoMovil))
            comando.Parameters.Add(New SqlParameter("@motivoTipoMovil", traslado.motivoTipoMovil))
            comando.Parameters.Add(New SqlParameter("@ambitoDerivacion", traslado.ambitoDerivacion))
            comando.Parameters.Add(New SqlParameter("@centroAcogida", traslado.centroAcogida))
            comando.Parameters.Add(New SqlParameter("@diagnostico", traslado.diagnostico))
            comando.Parameters.Add(New SqlParameter("@rutFirma", traslado.rutFirma))
            comando.Parameters.Add(New SqlParameter("@nombreFirma", traslado.nombreFirma))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try

            If (traslado.aLaRed IsNot Nothing) Then
                grabarTrasladoALaRed(traslado.correlativoSolicitud, traslado.aLaRed)
            End If
            If (traslado.aControl IsNot Nothing) Then
                grabarTrasladoControl(traslado.correlativoSolicitud, traslado.aControl)
            End If
        End Sub

        Public Function getTraslado(ByVal id As String) As CLS_Traslado
            Dim retorno As CLS_Traslado = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetTrasladoV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_Traslado(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            retorno.aLaRed = getTrasladoALaRed(id)
            retorno.aControl = getTrasladoAControl(id)
            Return retorno
        End Function

        Private Sub grabarTrasladoALaRed(ByVal id As String, ByVal traslado As CLS_TrasladoALaRed)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertTrasladosALaRedV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            comando.Parameters.Add(New SqlParameter("@sintomatologia", traslado.sintomatologia))
            comando.Parameters.Add(New SqlParameter("@examenGeneral", traslado.examenGeneral))
            comando.Parameters.Add(New SqlParameter("@examenApoyo", traslado.examenApoyo))
            comando.Parameters.Add(New SqlParameter("@tratamientos", traslado.tratamientos))
            comando.Parameters.Add(New SqlParameter("@motivo", traslado.motivo))

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Private Sub grabarTrasladoControl(ByVal id As String, ByVal traslado As CLS_TrasladoControl)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertTrasladosControlV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            If (traslado.fechaControl IsNot Nothing) Then
                comando.Parameters.Add(New SqlParameter("@fechaControl", traslado.fechaControl))
            End If
            If (traslado.fechaTomaExamen IsNot Nothing) Then
                comando.Parameters.Add(New SqlParameter("@fechaTomaExamen", traslado.fechaTomaExamen))
            End If
            If traslado.fechaQuimio IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@fechaQuimio", traslado.fechaQuimio))
            End If
            If (traslado.fechaOtros IsNot Nothing) Then
                comando.Parameters.Add(New SqlParameter("@fechaOtros", traslado.fechaOtros))
            End If
            comando.Parameters.Add(New SqlParameter("@txtOtroMotivo", traslado.txtOtros))


            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getTrasladoALaRed(ByVal id As String) As CLS_TrasladoALaRed
            Dim retorno As CLS_TrasladoALaRed = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetTrasladosALaRedV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_TrasladoALaRed(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getTrasladoAControl(ByVal id As String) As CLS_TrasladoControl
            Dim retorno As CLS_TrasladoControl = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetTrasladosControlV3")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_TrasladoControl(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getTransportesTraslado() As Dictionary(Of Integer, String)
            Dim retorno As New Dictionary(Of Integer, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..TAB_GetTransporteTraslado")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader(0), reader(1))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Sub grabarConsentimientoInformado(ByVal consentimiento As CLS_ConsentimientoInformado)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_InsertarConsentimientoInformado")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", consentimiento.correlativoSolicitud))
            comando.Parameters.Add(New SqlParameter("@idCausa", consentimiento.idCausa))
            comando.Parameters.Add(New SqlParameter("@intervencionProced", consentimiento.intervencionProced))
            comando.Parameters.Add(New SqlParameter("@diagnostico", consentimiento.diagnostico))
            comando.Parameters.Add(New SqlParameter("@quienFirma", consentimiento.quienFirma))
            comando.Parameters.Add(New SqlParameter("@causaReqRepresent", consentimiento.causaReqRepresent))
            comando.Parameters.Add(New SqlParameter("@nombreRep", consentimiento.nombreRep))
            comando.Parameters.Add(New SqlParameter("@apellPaternoRep", consentimiento.apellPaternoRep))
            comando.Parameters.Add(New SqlParameter("@apellMaternoRep", consentimiento.apellMaternoRep))
            comando.Parameters.Add(New SqlParameter("@rutRep", consentimiento.rutRep))
            comando.Parameters.Add(New SqlParameter("@relacionPacRep", consentimiento.relacionPacRep))
            comando.Parameters.Add(New SqlParameter("@urgenciaVital", consentimiento.urgenciaVital))
            comando.Parameters.Add(New SqlParameter("@rutTestigoUrgVit", consentimiento.rutTestigoUrgVit))
            comando.Parameters.Add(New SqlParameter("@nombreTestigoUrgVit", consentimiento.nombreTestigoUrgVit))
            comando.Parameters.Add(New SqlParameter("@aceptaProc", consentimiento.aceptaProc))
            comando.Parameters.Add(New SqlParameter("@rechazaProc", consentimiento.rechazaProc))
            comando.Parameters.Add(New SqlParameter("@revocacionAcepta", consentimiento.revocacionAcepta))
            comando.Parameters.Add(New SqlParameter("@revocacionRechaza", consentimiento.revocacionRechaza))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader()
                While reader.Read
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
        End Sub

        Public Function getConsentimientoInformado(ByVal id As String) As CLS_ConsentimientoInformado
            Dim retorno As CLS_ConsentimientoInformado = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetConsentimientoInformado")
            comando.Parameters.Add(New SqlParameter("@correlativoSolicitud", id))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CLS_ConsentimientoInformado(reader)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getAbreviaturas() As Dictionary(Of String, String)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetAbreviaturas")
            Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    diccionario.Add(reader("HCE_Abreviatura"), reader("HCE_TEXT"))
                End While
                _conec.Cerrar_Conexion()
                Return diccionario
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function getCausaConsentimientoInformado(ByVal usuario As String) As List(Of String)
            Dim retorno As New List(Of String)
            Try
                _conec.Conectar_Sin_Datos()
                Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetCausasConsentimientoInformadoV2")
                comando.Parameters.Add(New SqlParameter("@usuario", usuario))
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader(0))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function getSolicitudes(ByVal tipo As Integer, ByVal subtipo As Integer?) As List(Of CLS_SolicitudAMostrar)
            Dim retorno As New List(Of CLS_SolicitudAMostrar)
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetSolicitudes")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipo))
            comando.Parameters.Add(New SqlParameter("@subtipo", subtipo))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(New CLS_SolicitudAMostrar(reader))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getSolicitudesPaciente(ByVal tipo As Integer, ByVal numPaciente As Double, Optional subtipo As Integer? = Nothing) As DataTable
            Dim retorno As New DataTable
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetSolicitudesPacienteTipo")
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipo))
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPaciente))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                retorno.Load(reader)
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function checkIfIsFamily(codigoFamilia As String, codigoPrestacion As String) As Boolean
            Dim retorno As Boolean = False
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_CheckIfFamilia")
            comando.Parameters.Add(New SqlParameter("@familia", codigoFamilia))
            comando.Parameters.Add(New SqlParameter("@codigo", codigoPrestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader("retorno")
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getSeccionesExamenes() As DataTable
            Dim retorno As New DataTable
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_LABORATORIO..LAB_GetSeccionesExamenes")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                retorno.Load(reader)
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                Throw ex
            End Try
            Return retorno
        End Function

        Public Function getMuestrasExamenes(ByVal seccion As String) As DataTable
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetMuestrasExamenes")
            comando.Parameters.Add(New SqlParameter("@Seccion", seccion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                dt.Load(reader)
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return dt
        End Function

        Public Function getExamenesLaboratorio(ByVal seccion As String, ByVal muestra As String, ByVal texto As String) As DataTable
            Dim retorno As New List(Of KeyValuePair(Of String, String))
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..e")
            comando.Parameters.Add(New SqlParameter("@Seccion", seccion))
            comando.Parameters.Add(New SqlParameter("@Muestra", muestra))
            comando.Parameters.Add(New SqlParameter("@Texto", texto))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                dt.Load(reader)
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return dt
        End Function

        Public Function GetPrioridadAjustada(tipoSolicitud As String, idePrioridad As Integer) As String
            Dim retorno As String = ""
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetPrioridadAjustada")
            comando.Parameters.Add(New SqlParameter("@tipo", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@id", idePrioridad))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader(0)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetTratamientoBolsaSangrePorDefault() As String
            Dim retorno As String = ""
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetTratamientoBolsaSangrePorDefault")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader(0)
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetObservacionesBancoSangre(idComponente As String, _
                                                    tipoSolicitud As String, _
                                                    numeroPaciente As Double) As List(Of ObservacionBancoSangre)
            Dim retorno As new List(Of ObservacionBancoSangre)
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetIndicacionesBancoSangre")
            comando.Parameters.Add(New SqlParameter("@idComponente", idComponente))
            comando.Parameters.Add(New SqlParameter("@tipoSolicitud", tipoSolicitud))
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", numeroPaciente))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(new ObservacionBancoSangre(reader))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetConfiguracionBB(idComponente As Object, tipoSolicitud As String) As Dictionary(Of String,String)
            dim retorno as New Dictionary(Of String,String)
            _conec.Conectar_Sin_Datos()

            Dim dt As DataTable = New DataTable
            Dim comando As SqlCommand = _conec.CrearComando("BD_HCE..HCE_GetConfiguracionBB")
            comando.Parameters.Add(New SqlParameter("@tipoHemocomponente", idComponente))
            comando.Parameters.Add(New SqlParameter("@grupoEtareo", tipoSolicitud))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add("val1", reader("nombreVal1"))
                    Try
                        retorno.Add("val2", reader("nombreVal2"))
                    Catch ex As Exception
                        retorno.Add("val2", Nothing)
                    End Try
                    retorno.Add("obs", reader("obs"))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Function buscarCodigoUsuario(codigouser As String) As ClsCombo
            buscarCodigoUsuario = Nothing
            _conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = _conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarCodigoUsuario")
            _conec.CrearParametro("Fld_Cod_Usuario", codigouser, SqlDbType.VarChar, -1, ParameterDirection.Input)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    buscarCodigoUsuario = New ClsCombo(CStr(reader("Fld_CodUsuario")), CStr(reader("Tipo")), CStr(reader("Rut")))
                End While
                _conec.Cerrar_Conexion()
            Catch ex As Exception
                _conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

    End Class
End Namespace
