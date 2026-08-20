Imports System.Data.SqlClient

Namespace Clases.Imagenes
    Public Class Controlador
        Inherits Compartido.ClsControlador

        Public Function GetExamenRayoPorNombre(ByVal opcion As String, _
                                               ByVal descripcion As String) As Dictionary(Of String, String)
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            Dim retorno As New Dictionary(Of String, String)
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..PRO_HCE_BuscarExamenRayoPorNombreV2")
            comando.Parameters.Add(New SqlParameter("ATC_Descripcion", Trim(opcion)))
            comando.Parameters.Add(New SqlParameter("ATC_Nombre", Trim(descripcion)))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(reader("CODIGO"), reader("DESCRIPCION"))
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function PrestacionNecesitaContraste(prestacion As String) As Boolean?
            Dim retorno as Boolean? = Nothing
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionNecesitaContraste")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    If(reader(0) = 1)
                        retorno = True
                    Else 
                        retorno = False
                    End If
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function PrestacionNecesitaLateralidad(prestacion As String) As Boolean
            Dim retorno as Boolean = False
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionNecesitaLateralidad")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = True
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function PrestacionNecesitaCarga(prestacion As String) As Boolean
            Dim retorno as Boolean = False
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionRequiereCarga")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = True
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function PrestacionNecesitaReconstruccion3D(prestacion As String) As Boolean
            Dim retorno as Boolean = False
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionRequiereReconstruccion3D")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = True
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function PrestacionNecesitaTipoImagen(prestacion As String) As Boolean
            Dim retorno as Boolean = False
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionRequiereTipoDeImagen")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = True
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Friend Function GetSegmentos(prestacion As String) As List(Of KeyValuePair(Of String,String))
            Dim retorno as new List(Of KeyValuePair(Of String,String))
            Dim conec as Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_PrestacionSegmentos")
            comando.Parameters.Add(New SqlParameter("@idPrestacion", prestacion))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno.Add(New KeyValuePair(Of String,String)(reader(0).ToString(),reader(1).ToString()))
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Function

        Public Function EsElDetalleImagenologiaCorrecto(codigoPrestacion As string, detalle As DetalleV2) As Boolean
            If(GetSegmentos(codigoPrestacion).Count<>0 and detalle.Segmento Is Nothing)
                Return False
            End If
            If(PrestacionNecesitaTipoImagen(codigoPrestacion) and detalle.tipoImagen Is Nothing)
                Return False
            End If
            If(PrestacionNecesitaReconstruccion3D(codigoPrestacion) and detalle.Reconstruccion3D Is Nothing)
                Return False
            End If
            If(PrestacionNecesitaCarga(codigoPrestacion) and detalle.Carga Is Nothing)
                Return False
            End If
            If(PrestacionNecesitaLateralidad(codigoPrestacion) and detalle.Lateralidad Is Nothing)
                Return False
            End If
            If(PrestacionNecesitaContraste(codigoPrestacion) IsNot Nothing and detalle.Contraste Is Nothing)
                Return False
            End If
            Return True
        End Function

        Public Function calcularEgreso(referenciaEpisodio As String) As Integer
            Dim retorno As Integer = -1
            Dim conec As Compartido.ClsConexionBd = GetConexion()
            conec.Conectar_Sin_Datos()
            Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CalcularEgreso")
            comando.Parameters.Add(New SqlParameter("@RPA_FOR_NumerFormu", referenciaEpisodio))
            Try
                Dim reader As SqlDataReader = comando.ExecuteReader
                While reader.Read
                    retorno = reader("Dato")
                End While
                conec.Cerrar_Conexion()
                Return retorno
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            End Try
        End Function
    End Class
End NameSpace