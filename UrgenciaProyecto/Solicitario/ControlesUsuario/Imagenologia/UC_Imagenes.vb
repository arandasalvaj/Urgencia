Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases.Imagenes
Imports Solicitario.clases_generales
Imports Solicitario.Formularios.Imagenologia

Namespace ControlesUsuario.Imagenologia 

    Public Class SolicitudRayos
        Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
        Public Event Guardar As EventHandler(Of EventArgs)

        Private _cargaItemHistorico as Boolean = false
#Region "Variables"
        ''' <summary>
        ''' Controlador Base de Datos
        ''' </summary>
        ''' <remarks></remarks>
        Private ReadOnly _interfaz As New Clases.Imagenes.Controlador
        Private numUsuario As String
        Private tipoUser As String
        Private rutUser As String

        <System.ComponentModel.Description("Examen físico y/o simil del paciente"), System.ComponentModel.Category("Solicitario_estatico")> _
        Property DatosClinicos() As String

        <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Solicitario_estatico")> _
        Public Property TipoDocumento() As Integer
            Get
                Return 1
            End Get
            Set(ByVal value As Integer)
            End Set
        End Property

        Private _idActual As Integer = 0
        Public Property IdActual() As Integer
            Get
                Return _idActual
            End Get
            Set(ByVal value As Integer)
            End Set
        End Property

        Public Property MereceTimbre As String

        <System.ComponentModel.Description("Tipo de atenición"), System.ComponentModel.Category("Solicitario")> _
        Public Property TipoAtencion As String = Nothing

        <System.ComponentModel.Description("Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia"), System.ComponentModel.Category("Solicitario")> _
        Public Property ReferenciaEpisodio As String = Nothing

        <System.ComponentModel.Description("Indica si el Servicio lo rescata de SER_Servicios (1) o de SER_Especiali (2)"), System.ComponentModel.Category("Solicitario")> _
        Public Property TipoServicio As String = ""

        <System.ComponentModel.Description("Servicio o Especialidad donde se encuentra el paciente"), System.ComponentModel.Category("Solicitario")> _
        Public Property Servicio As String

        <System.ComponentModel.Description("Cama o Camilla donde se encuentra el paciente."), System.ComponentModel.Category("Solicitario")> _
        Public Property Cama As String

        <System.ComponentModel.Description("Ide del Paciente."), System.ComponentModel.Category("Solicitario")> _
        Public Property NumeroPaciente As Double

        <System.ComponentModel.Description("Fecha de la solicitud actual."), System.ComponentModel.Category("Solicitario")> _
        Public Property FechaAtencion As Date

        <System.ComponentModel.Description("Diagnostico del paciente."), System.ComponentModel.Category("Solicitario")> _
        Public Property Diagnostico As String

        <System.ComponentModel.Description("Acción de cargar el UC."), System.ComponentModel.Category("Acciones")> _
        Public Property GatilloInicial() As Boolean
            Get
                Return False
            End Get
            Set(ByVal value As Boolean)
                If value Then
                    IntentarConectar()
                    LimpiarFormulario()
                    CargarData()
                    CargarIndice()
                End If
            End Set
        End Property

        <System.ComponentModel.Description("Gatilla la conexión a la base de datos."), System.ComponentModel.Category("Acciones")> _
        Public Property GatillaConexionBaseDatos() As Boolean
            Get
                Return False
            End Get
            Set(ByVal value As Boolean)
                If value Then
                    IntentarConectar()
                End If
            End Set
        End Property
#End Region

#Region "variables de conexion"

        <System.ComponentModel.Description("Usuario de Base de Datos"), System.ComponentModel.Category("Conexión")> _
        Public Property Usuario As String

        <System.ComponentModel.Description("Contraseña del Usuario"), System.ComponentModel.Category("Conexión")> _
        Public Property Password As String

        <System.ComponentModel.Description("Base de datos a Conectar"), System.ComponentModel.Category("Conexión")> _
        Public Property Servidor As String

        <System.ComponentModel.Description("Indica si estas haciendo pruebas en el controlador"), System.ComponentModel.Category("Accesibilidad")> _
        Public Property Debug As Boolean
            Get
                Return pbDebug.Visible
            End Get
            Set(ByVal value As Boolean)
                pbDebug.Visible = value
            End Set
        End Property
#End Region

        ''' <summary>
        ''' Elimina el exámen de rayos actual seleccionado.
        ''' No elimina en base de datos hasta que el usuario graba la solicitud.
        ''' </summary>
        ''' <remarks></remarks>
        Private Sub EliminarExamenRayoSeleccionado()
            If Not DataGridViewExamenRayo.SelectedCells.Count = 0 Then
                DataGridViewExamenRayo.Rows.RemoveAt(DataGridViewExamenRayo.CurrentCell.RowIndex)
            End If
        End Sub

        ''' <summary>
        ''' Limpia el formulario
        ''' </summary>
        ''' <remarks></remarks>
        Private Sub LimpiarFormulario()
            Try
                clasificacionExamenes.SelectedValue = "%"
            Catch ex As Exception

            End Try
            Txt_DescExamenRayo.Text = ""
            grilla_DescExamenRayo.Rows.Clear()
            DataGridViewExamenRayo.Rows.Clear()
        End Sub

        ''' <summary>
        ''' Valida que el ingreso a la grilla de procedimientos actuales sea valida.
        ''' No deben existir dos exámenes con el mismo código.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="indiceElementoAgregado"></param>
        ''' <remarks></remarks>
        Private Sub ValidarAgregadoExamenRayo(ByVal sender As DataGridView, ByVal indiceElementoAgregado As Integer)
            If(Not _cargaItemHistorico)
                dim codigo = sender(0,indiceElementoAgregado).Value
                dim nombre = sender(1,indiceElementoAgregado).Value
                dim infoDetalle as IDetalleSolicitud = Nothing
                dim ventanaDetalleRayo as IFormularioDetalleSolicitud
                ventanaDetalleRayo = new DatosAnexosImagenologiaV2
                ventanaDetalleRayo.DelegarControlador(_interfaz,codigo)
                If(ventanaDetalleRayo.DeboAparecer())
                    ventanaDetalleRayo.Aparecer(ParentForm)
                    If(Not ventanaDetalleRayo.DeboAgregarEsteRegistro())
                        sender.Rows.RemoveAt(indiceElementoAgregado)
                        Return
                    End If
                    infoDetalle = ventanaDetalleRayo.GetData()
                    sender.Rows(indiceElementoAgregado).Tag = infoDetalle
                    sender(2, indiceElementoAgregado).value = infoDetalle.ToString()
                Else 
                    sender.Rows(indiceElementoAgregado).Tag = new DetalleGenerico("")
                End If

                '------------------------------------------------------------------------------
                ' Valida que el exámen solicitado no este en la lista de exámenes solicitados
                '------------------------------------------------------------------------------
                For Each fila As DataGridViewRow In sender.Rows
                    If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                        If Not fila.Index = indiceElementoAgregado Then
                            Try
                                Dim comparador as IDetalleSolicitud
                                comparador = fila.Tag
                                If(comparador.Equals(infoDetalle))
                                    MsgBox("Este exámen ya fue solicitado")
                                    sender.Rows.RemoveAt(indiceElementoAgregado)
                                    sender.Rows.Add(codigo, nombre)
                                    Return
                                End If
                            Catch ex As Exception
                                MsgBox("Este exámen ya fue solicitado")
                                sender.Rows.RemoveAt(indiceElementoAgregado)
                                sender.Rows.Add(codigo, nombre)
                                Return
                            End Try
                        End If
                    End If
                Next

                If(ventanaDetalleRayo IsNot Nothing)
                    If(ventanaDetalleRayo.DeboAgregarOtroRegistro())
                        sender.Rows.Add(codigo, nombre)
                        Return
                    End If
                End If
            End If
        End Sub

        Private Sub SeleccionarProcedimientoDeBuscador()
            If grilla_DescExamenRayo.Rows.Count > 0 Then
                Dim codigo As String = grilla_DescExamenRayo.Item(0, grilla_DescExamenRayo.CurrentCell.RowIndex).Value
                Dim nombre As String = grilla_DescExamenRayo.Item(1, grilla_DescExamenRayo.CurrentCell.RowIndex).Value
                Try
                    DataGridViewExamenRayo.Rows.Add(codigo, nombre)
                Catch ex As Exception
                    ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
                End Try
            End If

            DataGridViewExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            DataGridViewExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub

        Private Sub BuscarExamen()
            grilla_DescExamenRayo.Rows.Clear()
            Try
                If Txt_DescExamenRayo.Text = "" Then
                    If clasificacionExamenes.SelectedValue.GetType Is GetType(String) Then
                        If Not clasificacionExamenes.SelectedValue.Equals("%") Then
                            realizarBusqueda()
                        End If
                    End If
                Else
                    realizarBusqueda()
                End If
            Catch ex As Exception
                ' No me importa :]
            End Try
            grilla_DescExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            grilla_DescExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub

        Private Sub RealizarBusqueda()
            For Each item As KeyValuePair(Of String, String) In _interfaz.getExamenRayoPorNombre(clasificacionExamenes.SelectedValue, Txt_DescExamenRayo.Text)
                grilla_DescExamenRayo.Rows.Add(item.Key, item.Value)
            Next

            grilla_DescExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            grilla_DescExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            DataGridViewExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            DataGridViewExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub

        Private Sub SolicitudImagenologia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Dim campos As New List(Of KeyValuePair(Of String, String))
            campos.Add(New KeyValuePair(Of String, String)("%", "Todos"))
            campos.Add(New KeyValuePair(Of String, String)("TAC", "Escaner"))
            campos.Add(New KeyValuePair(Of String, String)("ECO", "Ecotomografía"))
            campos.Add(New KeyValuePair(Of String, String)("MAMO", "Mamografía"))
            campos.Add(New KeyValuePair(Of String, String)("RAD", "Radiografía"))
            campos.Add(New KeyValuePair(Of String, String)("RES", "Resonancia"))
            campos.Add(New KeyValuePair(Of String, String)("MNUC", "Medicina Nuclear"))

            clasificacionExamenes.DataSource = Nothing
            clasificacionExamenes.Items.Clear()
            clasificacionExamenes.DataSource = campos
            clasificacionExamenes.ValueMember = "Key"
            clasificacionExamenes.DisplayMember = "Value"
            clasificacionExamenes.SelectedIndex = 0
        End Sub

        ''' <summary>
        ''' Agrega o elimina el procedimiento recurrente a los procedimientos solicitados.
        ''' </summary>
        ''' <param name="combo">Combo al que se le hizo check o uncheck</param>
        ''' <param name="checkeado">Si fue checkeado o uncheked</param>
        ''' <remarks></remarks>
        Private Sub AgregarOQuitarExamenDesdeRecurrentes(ByVal combo As ClsCombo, ByVal checkeado As CheckState)
            '------------------------------------------------------------------------------
            ' En caso de que el combo no este definido, no hace nada.
            '------------------------------------------------------------------------------
            If Not combo Is Nothing Then
                Dim codigo As String = combo.obtId()
                Dim nombre As String = combo.obtDescripcion
                '------------------------------------------------------------------------------
                ' Si desmarco el check, se elimina el procedimiento de los procedimientos actuales.
                ' Si marco el check, se agrega a la lista de procedimientos actuales.
                '------------------------------------------------------------------------------
                If Not codigo Is Nothing Then
                    If checkeado = CheckState.Unchecked Then
                        For Each fila As DataGridViewRow In DataGridViewExamenRayo.Rows
                            If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                                DataGridViewExamenRayo.Rows.Remove(fila)
                                Return
                            End If
                        Next
                    End If
                    If checkeado = CheckState.Checked Then
                        Try
                            DataGridViewExamenRayo.Rows.Add(codigo, nombre)
                        Catch ex As Exception
                            ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
                        End Try
                    End If
                End If

            End If
        End Sub

        Private Sub Txt_DescExamenRayo_TextChanged(sender As Object, e As EventArgs) Handles Txt_DescExamenRayo.TextChanged
            buscarExamen()
        End Sub

        Private Sub clasificacionExamenes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles clasificacionExamenes.SelectedIndexChanged
            buscarExamen()
        End Sub

        Private Sub pib_agregarExamenRayo_Click(sender As Object, e As EventArgs) Handles pib_agregarExamenRayo.Click
            seleccionarProcedimientoDeBuscador()
        End Sub

        Private Sub grilla_DescExamenRayo_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles grilla_DescExamenRayo.CellDoubleClick
            seleccionarProcedimientoDeBuscador()
        End Sub

        Private Sub DataGridViewExamenRayo_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridViewExamenRayo.RowsAdded
            ValidarAgregadoExamenRayo(sender, e.RowIndex)
            grilla_DescExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            grilla_DescExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub

        Private Sub pib_LimpiarExamenRayo_Click(sender As Object, e As EventArgs)
            LimpiarFormulario()
        End Sub

        Private Sub pib_grabarSolPabellon_Click(sender As Object, e As EventArgs) Handles pib_grabarSolPabellon.Click

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            rutUser = buscarCodigo.rutUser

            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                If tipoUser <> "0001" And tipoUser <> "0009" Then
                    MsgBox("Sólo los Médicos pueden solicitar exámenes de laboratorio. ", vbCritical)
                    Exit Sub
                End If
            End If





            RaiseEvent Guardar(Me, Nothing)


            Dim esEgreso As Integer = _interfaz.calcularEgreso(ReferenciaEpisodio)


            If esEgreso > 0 Then
                MsgBox("PACIENTE EGRESADO DE URGENCIA, NO SE PUEDEN SEGUIR AGREGANDO EXAMENES", MsgBoxStyle.Critical, "Aviso de Atención")
                Exit Sub
            End If



            For Each row As DataGridViewRow In DataGridViewExamenRayo.Rows
                If (row.DefaultCellStyle.BackColor = Color.Red) Then
                    MsgBox("Hay examenes con errores. Estan marcados en rojo. Favor revisar")
                    Return
                End If
            Next

            If DataGridViewExamenRayo.Rows.Count = 0 Then
                MsgBox("Debe contener al menos un exámen para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
                Exit Sub
            End If
            Dim aGrabar As New ClsSolicitudDeApoyo(2, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", rutUser)
            For Each fila As DataGridViewRow In DataGridViewExamenRayo.Rows
                Dim codigo as String = fila.Cells(0).Value.ToString().Trim
                dim valor as IDetalleSolicitud = fila.Tag
                dim itemSolicitud as new KeyValuePair(Of String, IDetalleSolicitud)(codigo,valor)
                aGrabar.ListaElementos.Add(itemSolicitud)
            Next
            Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio( _
                solicitud := aGrabar, _
                tipo := 1, _
                diagnostico := Diagnostico, _
                datosClinicos := datosClinicos)
            cargarIndice()
            BindingNavigatorMovePreviousItem.PerformClick()
            MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
        End Sub

        Private Sub pib_imprimirExamenRayo_Click(sender As Object, e As EventArgs) Handles pib_imprimirExamenRayo.Click
            'If BindingSource1.Current = 0 Then
            '    pib_grabarSolPabellon_Click(Nothing, Nothing)
            'End If
            _idActual = BindingSource1.Current
            RaiseEvent Imprimir(Me, New CLS_EventoImprimir(BindingSource1.Current, 2, NumeroPaciente))
        End Sub

        Private Sub clb_ExamenRayo_ItemCheck(ByVal sender As Object, e As ItemCheckEventArgs)
            AgregarOQuitarExamenDesdeRecurrentes(CType(sender, CheckedListBox).Items(e.Index), e.NewValue)
        End Sub

        Private Sub CargarIndice()
            Dim indiceIdSolicitud As List(Of String) = Nothing

            Try
                If TipoAtencion = "O" Then
                    indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "2", FechaAtencion, 1)
                Else
                    indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "2", NumeroPaciente, 1)
                End If
            Catch ex As Exception
            End Try

            If indiceIdSolicitud Is Nothing Then
                indiceIdSolicitud = New List(Of String)
            End If

            indiceIdSolicitud.Add("0")

            BindingSource1 = New BindingSource(indiceIdSolicitud, Nothing)
            BindingNavigator1.BindingSource = Nothing
            BindingNavigator1.BindingSource = BindingSource1
            BindingNavigatorMoveLastItem.PerformClick()
        End Sub

        Private Sub BindingSource1_PositionChanged(sender As Object, e As EventArgs) Handles BindingSource1.PositionChanged
            _cargaItemHistorico = False
            DataGridViewExamenRayo.Rows.Clear()
            Dim idSolicitud As String = BindingSource1.Current
            If idSolicitud = 0 Then
                lblIde.Text = "NUEVO"
                lblNombreMedico.Text = ""
                lblFecha.Text = ""
                Exit Sub
            End If
            Dim solicitud As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo)) = _interfaz.GetSolicitudCentroApoyo(idSolicitud, 2)
            'cmbPrioridad.SelectedValue = solicitud.Key
            For Each item As ClsItemSolicitudDeApoyo In solicitud.Value
                _cargaItemHistorico = True
                Dim idRow = DataGridViewExamenRayo.Rows.Add(item.CodigoPrestacion, item.Prestacion)

                dim ventanaDetalleRayo as IFormularioDetalleSolicitud
                ventanaDetalleRayo = new DatosAnexosImagenologiaV2
                ventanaDetalleRayo.DelegarControlador(_interfaz,item.CodigoPrestacion)
                If(ventanaDetalleRayo.DeboAparecer())
                    Dim detalle as new DetalleV2(item.DetalleObservacion())
                    iF(not _interfaz.EsElDetalleImagenologiaCorrecto(item.CodigoPrestacion, detalle))
                        DataGridViewExamenRayo.Rows(idRow).DefaultCellStyle.BackColor = color.Red
                    End If
                    DataGridViewExamenRayo.Rows(idRow).Tag = detalle
                    Try
                        DataGridViewExamenRayo.Rows(idRow).Cells(2).Value = detalle.tostring
                    Catch ex As Exception
                        DataGridViewExamenRayo.Rows(idRow).Cells(2).Value = ""
                    End Try
                Else
                    dim detalleGenerico as New DetalleGenerico(item.Observacion)
                    DataGridViewExamenRayo.Rows(idRow).Tag = detalleGenerico
                    DataGridViewExamenRayo.Rows(idRow).Cells(2).Value = item.Observacion
                End If

                lblIde.Text = idSolicitud
                lblNombreMedico.Text = item.Profesional
                lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
            Next
            _cargaItemHistorico = False
        End Sub

       

        Private Sub pib_agregarExamenRayo_MouseLeave(sender As Object, e As EventArgs) Handles pib_agregarExamenRayo.MouseLeave
            pib_agregarExamenRayo.Image = iconos.Images("retroceso_off")
        End Sub

        Private Sub pib_agregarExamenRayo_MouseMove(sender As Object, e As MouseEventArgs) Handles pib_agregarExamenRayo.MouseMove
            pib_agregarExamenRayo.Image = iconos.Images("retroceso_on")
        End Sub

        Private Sub pib_grabarSolPabellon_MouseLeave(sender As Object, e As EventArgs) Handles pib_grabarSolPabellon.MouseLeave
            pib_grabarSolPabellon.Image = iconos.Images("grabar_off")
        End Sub

        Private Sub pib_grabarSolPabellon_MouseMove(sender As Object, ByVal e As MouseEventArgs) Handles pib_grabarSolPabellon.MouseMove
            pib_grabarSolPabellon.Image = iconos.Images("grabar_on")
        End Sub

        Private Sub pib_imprimirExamenRayo_MouseLeave(sender As Object, e As EventArgs) Handles pib_imprimirExamenRayo.MouseLeave
            pib_imprimirExamenRayo.Image = iconos.Images("imprimir_off")
        End Sub

        Private Sub pib_imprimirExamenRayo_MouseMove(sender As Object, e As MouseEventArgs) Handles pib_imprimirExamenRayo.MouseMove
            pib_imprimirExamenRayo.Image = iconos.Images("imprimir_on")
        End Sub

        Private Sub IntentarConectar()
            Try
                If _interfaz.Conectar(Usuario, Password, Servidor) Then
                    pbDebug.Image = iconos.Images("debug_ok")
                Else
                    pbDebug.Image = iconos.Images("debug_no_ok")
                End If
            Catch ex As Exception
                pbDebug.Image = iconos.Images("debug_no_ok")
            End Try
        End Sub

        Private Sub CargarData()
            Dim campos As New List(Of KeyValuePair(Of String, String))
            campos.Add(New KeyValuePair(Of String, String)("%", "Todos"))
            campos.Add(New KeyValuePair(Of String, String)("TAC", "Escaner"))
            campos.Add(New KeyValuePair(Of String, String)("ECO", "Ecotomografía"))
            campos.Add(New KeyValuePair(Of String, String)("MAMO", "Mamografía"))
            campos.Add(New KeyValuePair(Of String, String)("RAD", "Radiografía"))
            campos.Add(New KeyValuePair(Of String, String)("RES", "Resonancia"))
            campos.Add(New KeyValuePair(Of String, String)("MNUC", "Medicina Nuclear"))

            clasificacionExamenes.DataSource = Nothing
            clasificacionExamenes.Items.Clear()
            clasificacionExamenes.DataSource = campos
            clasificacionExamenes.ValueMember = "Key"
            clasificacionExamenes.DisplayMember = "Value"
            clasificacionExamenes.SelectedIndex = 0
        End Sub

        Private Sub pib_eliminarExamenPrestacion_Click(sender As Object, e As EventArgs) Handles pib_eliminarExamenPrestacion.Click
            eliminarExamenRayoSeleccionado
        End Sub

        Private Sub DataGridViewExamenRayo_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles DataGridViewExamenRayo.CellBeginEdit
            dim infoDetalle as IDetalleSolicitud = DataGridViewExamenRayo.Rows(e.RowIndex).Tag
            if(infoDetalle.SoyEditable())
                Return
            End If

            e.Cancel = True
            dim codigo as string = DataGridViewExamenRayo(0, e.RowIndex).Value
            dim ventanaDetalleRayo As IFormularioDetalleSolicitud = new DatosAnexosImagenologiaV2
            ventanaDetalleRayo.DelegarControlador(_interfaz,codigo)
            ventanaDetalleRayo.CargarDetalle(infoDetalle)
            ventanaDetalleRayo.SetEditionMode()
            ventanaDetalleRayo.Aparecer(ParentForm)

            If(ventanaDetalleRayo.DeboAgregarEsteRegistro())
                For Each fila As DataGridViewRow In sender.Rows
                    If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                        If Not fila.Index = e.RowIndex Then
                            Try
                                Dim comparador as IDetalleSolicitud
                                comparador = fila.Tag
                                If(comparador.Equals(infoDetalle))
                                    MsgBox("Este exámen ya fue solicitado, solicite otro")
                                    Return
                                End If
                            Catch ex As Exception
                                MsgBox("Este exámen ya fue solicitado, solicite otro")
                                Return
                            End Try
                        End If
                    End If
                Next

                DataGridViewExamenRayo.Rows(e.RowIndex).DefaultCellStyle.BackColor = color.White
                DataGridViewExamenRayo.Rows(e.RowIndex).Tag = ventanaDetalleRayo.GetData()
                DataGridViewExamenRayo(2, e.RowIndex).Value = ventanaDetalleRayo.GetData().Tostring()
                grilla_DescExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                grilla_DescExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            End If
        End Sub

        Private Sub DataGridViewExamenRayo_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewExamenRayo.CellEndEdit
            dim infoDetalle as DetalleGenerico = DataGridViewExamenRayo.Rows(e.RowIndex).Tag
            infoDetalle.Detalle = DataGridViewExamenRayo(e.ColumnIndex, e.RowIndex).Value
            grilla_DescExamenRayo.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            grilla_DescExamenRayo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub
    End Class
End NameSpace