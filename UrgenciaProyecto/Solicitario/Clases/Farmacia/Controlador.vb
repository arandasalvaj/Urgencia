Imports System.Data.SqlClient
Imports Solicitario.Clases_Generales

Namespace Clases.Farmacia
    Public Class Controlador
        Inherits Compartido.ClsControlador

        Public Function GetUnidadMedida(codigoMaterial As String) As String
            Dim retorno As String = ""
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Try
                Dim comando As SqlCommand = conec.CrearComando("BD_ABASTECIMIENTO..TB_GetUnidadMedida")
                comando.Parameters.Add(New SqlParameter("@matCodigo", codigoMaterial))
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader(0)
                End While
                conec.Cerrar_Conexion()
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Function GetDatosFarmOfNombre(nombre As String) As String()
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_ABASTECIMIENTO..ABA_GetDatosProductoSeleccionadoFarV2")
            comando.Parameters.Add(New SqlParameter("@nombre", nombre))
            Dim retorno(2) As String
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    retorno(0) = reader(0).ToString()
                    retorno(1) = reader(1).ToString()
                    retorno(2) = reader(2).ToString()
                Else
                    retorno = Nothing
                End If
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetBuscarTiposRecetas() As List(Of TipoReceta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_BuscaMes")
            Dim lista As New List(Of TipoReceta)
            lista.Add(
                New TipoReceta(
                    "N",
                    "1",
                    "Normal"
                    )
                )
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(
                        New TipoReceta(
                            "F",
                            reader("TAB_Codigo"),
                            "Fraccionada, " + reader("TAB_Descripcion")
                            )
                        )
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetCabeceraReceta2(numeroReceta As Double, tipoReceta As Integer) As CabeceraReceta
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim retorno As CabeceraReceta = Nothing
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMExisteReceta_M1RH")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", numeroReceta))
            comando.Parameters.Add(New SqlParameter("Fld_TipoRecet", tipoReceta))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = New CabeceraReceta(reader)
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetMaterialPorTipoProfesional(
                                                     nombreProducto As String,
                                                     bodegaProducto As String,
                                                     tipoProfesional As String) As List(Of Farmaco)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_BuscarMaterialXDesc_Bod_Prof")
            comando.Parameters.Add(New SqlParameter("DescMaterial", nombreProducto))
            comando.Parameters.Add(New SqlParameter("Bodega", bodegaProducto))
            comando.Parameters.Add(New SqlParameter("TipoProf", tipoProfesional))

            Dim lista As New List(Of Farmaco)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(
                        New Farmaco(
                            codigo:=reader("INS_INS_CodigInsum"),
                            nombre:=reader("INS_INS_Descripcio"),
                            unidad:=reader("INS_INS_UniMedPaci"))
                    )
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetMaterialPorNombreBodega(
                                                  nombreProducto As String,
                                                  bodegaProducto As String,
                                                  buscarPorCodigo As String,
                                                  codigoProducto As String,
                                                  Optional ByVal enfermedadCronica As String = Nothing) _
                                                  As List(Of Farmaco)
            Dim lista As New List(Of Farmaco)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMDatFarNom_M")
            comando.Parameters.Add(New SqlParameter("Fld_DescFarmaco", nombreProducto))
            comando.Parameters.Add(New SqlParameter("Fld_Char_1", bodegaProducto))
            comando.Parameters.Add(New SqlParameter("INS_INS_CodigInsum", buscarPorCodigo))
            comando.Parameters.Add(New SqlParameter("GBL_Bodega", codigoProducto))
            comando.Parameters.Add(New SqlParameter("esSiclope", True))
            If enfermedadCronica IsNot Nothing Then
                comando.Parameters.Add(New SqlParameter("@enfCronica", enfermedadCronica))
            End If

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(
                        New Farmaco(
                            codigo:=reader("INS_INS_CodigInsum"),
                            nombre:=reader("INS_INS_Descripcio"),
                            unidad:=reader("INS_INS_UniMedPaci"))
                    )
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetVia() As List(Of ClsCombo)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim lista As New List(Of ClsCombo)
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..PRO_HCE_GetVia")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(
                        New ClsCombo(
                            CStr(reader("Id")),
                            reader("Abreviacion")
                        )
                    )
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Friend Function calcularEgreso(referenciaEpisodio As Object) As Integer
            Throw New NotImplementedException()
        End Function

        Public Function GetFraccionFarmacos() As List(Of ClsCombo)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMDefFracciona_M")

            Dim lista As New List(Of ClsCombo)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(
                        New ClsCombo(
                            CStr(reader("TAB_FAR_Factor")),
                            reader("TAB_FAR_Text")
                        )
                    )
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetRecetas(
                                  numeroPaciente As Double,
                                  fechaInicio As Date,
                                  fechaTermino As Date,
                                  tipoHospiAmbul As String) As List(Of Receta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_LoadRecetasPac_M2")
            comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numeroPaciente))
            comando.Parameters.Add(New SqlParameter("Fld_Fecha", CStr(fechaInicio)))
            comando.Parameters.Add(New SqlParameter("Fld_FechaFin", CStr(fechaTermino)))
            comando.Parameters.Add(New SqlParameter("Fld_HospiAmbul", tipoHospiAmbul))
            comando.Parameters.Add(New SqlParameter("siclope", 1))
            Dim lista As New List(Of Receta)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(New Receta(reader))
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetNombresFarmacos(ByVal tipoProf As String, ByVal bodega As String) As List(Of String)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            'comando = conec.CrearComando("BD_ABASTECIMIENTO..ABA_GetNombresProducto")
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_GetNombresProducto")
            comando.Parameters.Add(New SqlParameter("TipoProf", tipoProf))
            comando.Parameters.Add(New SqlParameter("Bodega", bodega))
            Dim lista As New List(Of String)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(reader(0).ToString())
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetCabeceraReceta(numeroReceta As Double, tipoReceta As Integer, dosisUnitaria As String) As CabeceraReceta
            Dim retorno As CabeceraReceta = Nothing
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMExisteReceta_SICLOPE")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", numeroReceta))
            comando.Parameters.Add(New SqlParameter("Fld_TipoRecet", tipoReceta))
            comando.Parameters.Add(New SqlParameter("DosisUnitaria", dosisUnitaria))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    If reader("Existe") = "S" Then retorno = New CabeceraReceta(reader)
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetTiempo() As Tiempo
            Dim retorno As Tiempo = Nothing
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..FechaActual")
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    retorno = New Tiempo(reader)
                End If
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetRecetaXNumero(
                                        numeroReceta As Double,
                                        tipoReceta As Integer,
                                        dosisUnitaria As String,
                                        tipoDato As String) As List(Of Receta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMBusDetEnDespacho_M")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", numeroReceta))
            comando.Parameters.Add(New SqlParameter("Fld_TipoRecet", tipoReceta))
            comando.Parameters.Add(New SqlParameter("Fld_DosisUnitaria", dosisUnitaria))
            comando.Parameters.Add(New SqlParameter("Fld_TipoDatoPM", tipoDato))
            comando.Parameters.Add(New SqlParameter("unidadesVirtuales", 1))
            Dim lista As New List(Of Receta)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(New Receta(reader, numeroReceta, tipoReceta))
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function GetObservacion(numeroReceta As Double, tipoReceta As Integer) As ObservacionReceta
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..HCE_BuscaObservacionReceta")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", numeroReceta))
            comando.Parameters.Add(New SqlParameter("Fld_TipoReceta", tipoReceta))
            Dim retorno As ObservacionReceta = Nothing

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    retorno = New ObservacionReceta(reader)
                End If
                conec.Cerrar_Conexion()

            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try
            Return retorno
        End Function

        Public Function GetCronico(ByVal numeroPaciente As Double) As String
            Dim retorno As String = "N"
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMBusPAC_PAC_Numero_M1")
            comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numeroPaciente))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    retorno = reader("PAC_NormalCronico")
                End If
                conec.Cerrar_Conexion()
                If retorno = "S" Then
                    conec.Cerrar_Conexion()
                    Return "C"
                Else
                    conec.Cerrar_Conexion()
                    Return "N"
                End If

            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return "N"
            End Try
        End Function

        Public Function GetSalaHospitalizadoActual(numPaciente As Double, Optional ByVal tipo As Integer = 1) As String
            Dim retorno As String = ""
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand
            If tipo = 1 Then
                comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_BuscarHospitalizacion")
            Else
                comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_BuscarHospitalizacionSiclope")
            End If
            comando.Parameters.Add(New SqlParameter("NumeroPac", numPaciente))

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader("SalaActua")
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try

        End Function

        Public Function SetCabeceraReceta(
                                         numeroReceta As Double,
                                         correlativo As String,
                                         tipoReceta As Integer,
                                         fechaDigitiacion As Date,
                                         loginUsuario As String,
                                         rutProfesional As String,
                                         numeroPaciente As Double,
                                         atcEstadia As Double,
                                         hospitalizadoAmbulario As String,
                                         pacienteCronico As String,
                                         tipoMedicamento As String,
                                         tabFarCod As String,
                                         tabCodigo As String,
                                         urgente As String,
                                         servicio As String,
                                         unidad As String,
                                         sala As String,
                                         cama As String,
                                         derivador As String,
                                         estReceta As Integer,
                                         externo As String,
                                         prograCodigo As String,
                                         dosisUni As String,
                                         patronCodigo As String,
                                         siclope As String,
                                         claseReceta As String,
                                         cantidadMeses As String,
                                         pase As Integer,
                                         fechaEmision As DateTime,
                                         primeraReceta As Integer) As Double
            Dim correlativoReceta As Double = 0
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMGrabarRecetaPM1_M")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", numeroReceta))
            comando.Parameters.Add(New SqlParameter("Fld_CorrelReceta", correlativo))
            comando.Parameters.Add(New SqlParameter("Fld_TipoRecet", tipoReceta))
            comando.Parameters.Add(New SqlParameter("Fld_FechaDigit", CStr(fechaDigitiacion)))
            comando.Parameters.Add(New SqlParameter("Fld_UsuarDigit", loginUsuario))
            comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", rutProfesional))
            comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numeroPaciente))
            comando.Parameters.Add(New SqlParameter("ATC_EST_Numero", atcEstadia))
            comando.Parameters.Add(New SqlParameter("Fld_HospiAmbul", hospitalizadoAmbulario))
            comando.Parameters.Add(New SqlParameter("Fld_NormaCroni", pacienteCronico))
            comando.Parameters.Add(New SqlParameter("Fld_TipoDatoPM", tipoMedicamento))
            comando.Parameters.Add(New SqlParameter("Fld_CodUsuario", loginUsuario))
            comando.Parameters.Add(New SqlParameter("TAB_FAR_Codigo", tabFarCod))
            comando.Parameters.Add(New SqlParameter("TAB_Codigo1", tabCodigo))
            comando.Parameters.Add(New SqlParameter("Fld_Urgente", urgente))
            comando.Parameters.Add(New SqlParameter("Fld_FechaEmision", CStr(fechaEmision)))
            comando.Parameters.Add(New SqlParameter("SER_ESP_Codigo", servicio))
            comando.Parameters.Add(New SqlParameter("SER_SER_Codigo", unidad))
            comando.Parameters.Add(New SqlParameter("SER_OBJ_NumPieza", sala))
            comando.Parameters.Add(New SqlParameter("ATC_EST_CamaActua", cama))
            comando.Parameters.Add(New SqlParameter("SER_PRO_Derivador", derivador))
            comando.Parameters.Add(New SqlParameter("Fld_EstReceta", estReceta))
            comando.Parameters.Add(New SqlParameter("Fld_Externo", externo))
            comando.Parameters.Add(New SqlParameter("Fld_ProgramaCod", prograCodigo))
            comando.Parameters.Add(New SqlParameter("Fld_DosisUni", dosisUni))
            comando.Parameters.Add(New SqlParameter("Fld_PatCronCod", patronCodigo))
            'comando.Parameters.Add(New SqlParameter("Fld_Pase", ""))
            comando.Parameters.Add(New SqlParameter("DosisUnitaria", dosisUni))
            comando.Parameters.Add(New SqlParameter("Siclope", siclope))
            comando.Parameters.Add(New SqlParameter("CAUSA_RECH", DBNull.Value))

            comando.Parameters.Add(New SqlParameter("Fld_ClaseReceta", claseReceta))
            comando.Parameters.Add(New SqlParameter("Fld_CantMeses", cantidadMeses))
            comando.Parameters.Add(New SqlParameter("Fld_EstadoReceta", "I"))
            comando.Parameters.Add(New SqlParameter("Fld_TipoDoc", DBNull.Value))

            comando.Parameters.Add(New SqlParameter("Fld_Pase", pase))

            If primeraReceta <> -1 Then
                comando.Parameters.Add(New SqlParameter("@Fld_RecetaOrigen", primeraReceta))
            End If

            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                If reader.Read Then
                    correlativoReceta = reader("Fld_CorrelReceta")
                End If
                conec.Cerrar_Conexion()
                Return correlativoReceta
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End Try
        End Function

        Public Function FarmacoNecesitaConversion(ByVal codigo As String) As Boolean
            Dim retorno As Boolean = False
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_NecesitaConversionSiclope")
            comando.Parameters.Add(New SqlParameter("@matCodigo", codigo))
            Try
                retorno = comando.ExecuteScalar()
                conec.Cerrar_Conexion()
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return retorno
        End Function

        Public Sub SetDetalleReceta(ByVal detalleReceta As DetalleReceta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_CMGrabarRecetaPM2_M")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", detalleReceta.numero))
            comando.Parameters.Add(New SqlParameter("Fld_CorrelReceta", detalleReceta.correlativo))
            comando.Parameters.Add(New SqlParameter("Fld_TipoRecet", detalleReceta.tipoEmision))
            comando.Parameters.Add(New SqlParameter("Fld_CodFarmaco", detalleReceta.codigoFarmaco))
            comando.Parameters.Add(New SqlParameter("Fld_BodegaCodigo", detalleReceta.codigoBodega))
            comando.Parameters.Add(New SqlParameter("Fld_Dias", detalleReceta.dias))
            comando.Parameters.Add(New SqlParameter("Fld_Dosis", detalleReceta.dosis))
            comando.Parameters.Add(New SqlParameter("Fld_CantDias", detalleReceta.fraccion))
            comando.Parameters.Add(New SqlParameter("Fld_CantSol", detalleReceta.cantidadSolicitada))
            comando.Parameters.Add(New SqlParameter("Fld_CantPendiente", detalleReceta.cantidadPendiente))
            comando.Parameters.Add(New SqlParameter("Fld_CantPorDespachar", detalleReceta.cantidadPorDespachar))
            comando.Parameters.Add(New SqlParameter("Fld_CantDespachada", detalleReceta.cantidadDespachada))
            comando.Parameters.Add(New SqlParameter("Fld_UnidadDesp", detalleReceta.unidadFarmaco))
            comando.Parameters.Add(New SqlParameter("Fld_IzqDer", detalleReceta.izquierdaDerecha))
            comando.Parameters.Add(New SqlParameter("Fld_FechaEmision", detalleReceta.fechaEmision))
            comando.Parameters.Add(New SqlParameter("Fld_Char_1", detalleReceta.varchar))
            comando.Parameters.Add(New SqlParameter("Fld_Observacion", detalleReceta.observacion))
            comando.Parameters.Add(New SqlParameter("DspSnStckStma", detalleReceta.dspsnStckStma))
            comando.Parameters.Add(New SqlParameter("DosisUnitaria", detalleReceta.dosisUnitaria))
            comando.Parameters.Add(New SqlParameter("OrdenSiclope", detalleReceta.orden))
            comando.Parameters.Add(New SqlParameter("via", detalleReceta.via))
            comando.Parameters.Add(New SqlParameter("Fld_Indicacion", detalleReceta.comentario))

            comando.Parameters.Add(New SqlParameter("Fld_EstadoFarmaco", ""))
            comando.Parameters.Add(New SqlParameter("Fld_Existencia", 0))
            comando.Parameters.Add(New SqlParameter("unidadesVirtuales", 1))
            Try
                comando.ExecuteScalar()
                conec.Cerrar_Conexion()
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Public Sub GuardarDetalleRecetaVirtualizado(ByVal detalleReceta As DetalleReceta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_VirtualizarReceta")
            comando.Parameters.Add(New SqlParameter("@Fld_NroReceta", detalleReceta.numero))
            comando.Parameters.Add(New SqlParameter("@Fld_TipoRecet", detalleReceta.tipoEmision))
            comando.Parameters.Add(New SqlParameter("@Fld_CodFarmaco", detalleReceta.codigoFarmaco))
            comando.Parameters.Add(New SqlParameter("@Fld_Dias", detalleReceta.dias))
            comando.Parameters.Add(New SqlParameter("@Fld_Dosis", detalleReceta.dosis))
            comando.Parameters.Add(New SqlParameter("@Fld_CantDias", detalleReceta.fraccion))
            comando.Parameters.Add(New SqlParameter("@obs", detalleReceta.comentario))
            Try
                comando.ExecuteScalar()
                conec.Cerrar_Conexion()
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Public Function GrabaObservaciones(
                                          receta As Double,
                                          numeroPaciente As Double,
                                          tipoReceta As Integer,
                                          reposo As String,
                                          regimen As String,
                                          ventilacion As String) As Boolean
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..HCE_GrabaObservacionReceta")
            comando.Parameters.Add(New SqlParameter("Fld_NroReceta", receta))
            comando.Parameters.Add(New SqlParameter("Fld_Pac_Numero", numeroPaciente))
            comando.Parameters.Add(New SqlParameter("Fld_TipoReceta", tipoReceta))
            comando.Parameters.Add(New SqlParameter("Fld_Reposo", reposo))
            comando.Parameters.Add(New SqlParameter("Fld_Regimen", regimen))
            comando.Parameters.Add(New SqlParameter("Fld_Ventilacion", ventilacion))
            Try
                comando.ExecuteScalar()
                conec.Cerrar_Conexion()
                Return True
            Catch ex As Exception
                conec.Cerrar_Conexion()
                Return False
            End Try
        End Function

        Public Function GetRecetasDelPaciente(
                                             numPaciente As Double,
                                             fechaInicio As Date,
                                             fechaTermino As Date,
                                             tipoHospiAmbul As String) As List(Of Receta)
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Abrir_Conexion()
            Dim comando As SqlCommand = conec.CrearComando("BD_FARMACIA..FAR_LoadRecetasPac_M2")
            comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numPaciente))
            comando.Parameters.Add(New SqlParameter("Fld_Fecha", CStr(fechaInicio)))
            comando.Parameters.Add(New SqlParameter("Fld_FechaFin", CStr(fechaTermino)))
            comando.Parameters.Add(New SqlParameter("Fld_HospiAmbul", tipoHospiAmbul))
            comando.Parameters.Add(New SqlParameter("siclope", 1))
            Dim lista As New List(Of Receta)
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    lista.Add(New Receta(reader))
                End While
                conec.Cerrar_Conexion()
                Return lista
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function
    End Class

End NameSpace