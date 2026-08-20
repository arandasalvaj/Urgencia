Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases.Farmacia
Imports Solicitario.Clases_Generales

Namespace ControlesUsuario.Farmacia
    Public Class RecetaCerrada
        Public Event Imprimir As EventHandler(Of EventoImprimirReceta)
        Public Event Guardar As EventHandler(Of EventArgs)

        Private _interfaz as Clases.Farmacia.Controlador
        Private numUsuario As String
        Private tipoUser As String
        Private rutUser As String


        Private medicamentos As AutoCompleteStringCollection = New AutoCompleteStringCollection
        ''' <summary>
        ''' Datos correspondiente a los datos principales de una receta.
        ''' </summary>
        ''' <remarks></remarks>
        Private _cabeceraReceta As CabeceraReceta
        ''' <summary>
        ''' Lista de combo de fracciones
        ''' </summary>
        ''' <remarks></remarks>
        
        Private _listaComboFraccion As List(Of ClsCombo)

        Public datosHospitalizacion As DatosHospitalizacion

        Dim cmb_fraccionAuxiliar As New ComboBox
        Public _listaReceta As List(Of Receta) = Nothing
        Private _listaComboVia As List(Of ClsCombo)
        Private _rutMedico As String
        Public Property RutMedico() As String
            Get
                Return _rutMedico
            End Get
            Set(ByVal value As String)
                _rutMedico = value
            End Set
        End Property
        Private _salaBox As String
        Public Property SalaBox As String
            Get
                Return _salaBox
            End Get
            Set(ByVal value As String)
                _salaBox = value
            End Set
        End Property


        Private Sub rbTipoMorbilidad_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTipoMorbilidad.CheckedChanged
            cmbPatologiaCronica.Visible = Not rbTipoMorbilidad.Checked
            Try
                cmbClaseReceta.SelectedIndex = 0
            Catch ex As Exception

            End Try
            cmbClaseReceta.Enabled = Not rbTipoMorbilidad.Checked
        End Sub

        Private Sub rbTipoCronico_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTipoCronico.CheckedChanged
            cmbPatologiaCronica.Visible = rbTipoCronico.Checked
            cmbClaseReceta.Enabled = rbTipoCronico.Checked
        End Sub

        Private Sub DataGridViewFarmacos_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DataGridViewFarmacos.KeyUp
            Dim tabla As DataGridView = sender

            If e.KeyCode = Keys.Return Or e.KeyCode = Keys.Tab Then
                Dim celda As DataGridViewCell = tabla.Item(0, tabla.CurrentCell.RowIndex)

                If Not celda.ReadOnly Then

                    If celda.Value = Nothing Then
                        Return
                    End If

                    Me.cargarGrillaFarmacos(0, 0, DataGridViewFarmacos, 0, 0, celda.Value)
                End If

            End If
        End Sub

        Public Sub CargarData(numeroPaciente As Double, _
                              numeroEstadia As Double, _
                              servicio As String,
                              unidad As String, _
                              cama As String, _
                              rutProfesional As String, _
                              tipoProfesional As String, _
                              usuario As String, _
                              password As String, _
                              servidor As String, _
                              sala As String)
            _interfaz = New Clases.Farmacia.Controlador()

            _interfaz.Conectar(usuario, password, servidor)

            datosHospitalizacion = New DatosHospitalizacion( _
                numeroPaciente:=numeroPaciente, _
                numeroEstadia:=numeroEstadia, _
                servicio:=servicio, _
                unidad:=unidad, _
                cama:=cama, _
                rutProfesional:=rutProfesional, _
                usuario:=usuario, _
                sala:=sala)
            datosHospitalizacion.TipoProfesional = tipoProfesional

            Me.dtpFechaDar.Value = _interfaz.GetNow()
            '------------------------------------------------------------------------------ 
            ' Carga de variables principales de la pantalla
            '------------------------------------------------------------------------------

            Dim _medicamentos As List(Of String) = _interfaz.GetNombresFarmacos(datosHospitalizacion.TipoProfesional, "H")
            For Each input As String In _medicamentos
                medicamentos.Add(input)
            Next

            _listaReceta = Nothing
            _listaComboVia = _interfaz.GetVia
            _listaComboFraccion = _interfaz.GetFraccionFarmacos

            CargarDatosIniciales()
            RefrescarPaginaTab()
            refrescarTabSolicitudReceta()
            'cargarDatosEvolucion()
            'refrescarTab()
            _listaReceta = _interfaz.GetRecetas( _
                numeroPaciente:=datosHospitalizacion.NumeroPaciente, _
                fechaInicio:=CDate("02/01/1900"), _
                fechaTermino:=_interfaz.GetNow(), _
                tipoHospiAmbul:="H")
            Me.DataGridViewRecetas.Rows.Clear()
            If Not IsNothing(_listaReceta) Then
                If _listaReceta.Count <> 0 Then
                    CargarRecetas2(_listaReceta, Me.DataGridViewRecetas, 0, 50)
                End If
            End If
            CargaComboTipoFraccion()
            cmbClaseReceta.SelectedIndex = 0
            rbTipoMorbilidad.Checked = True
            limpiarRecetaActual()
        End Sub

        Private Sub CargarRecetas2(ByVal _listaRecetas As List(Of Receta), ByVal _grilla As DataGridView, ByVal inicio As Integer, ByVal fin As Integer)
            Dim _receta As Receta
            Dim posicion As Integer = 0
            If _listaRecetas.Count > 0 Then
                Dim indice As Integer = 0
                For Each _receta In _listaRecetas
                    If (posicion >= inicio) And (posicion < fin) Then
                        _grilla.Rows.Add()
                        'If _receta.getCantidadDespachada <> 0 Then
                        _grilla.Item(0, indice).Value = Format(_receta.FechaEntrega, "dd/MM/yyyy")
                        _grilla.Item(1, indice).Value = _receta.NumeroReceta
                        _grilla.Item(2, indice).Value = _receta.CodigoFarmaco
                        _grilla.Item(3, indice).Value = _receta.DescripcionFarmaco
                        _grilla.Item(4, indice).Value = _receta.CantidadDespachada
                        _grilla.Item(5, indice).Value = _receta.Dosis
                        _grilla.Item(6, indice).Value = _receta.Fraccion
                        _grilla.Item(7, indice).Value = _receta.Dias
                        _grilla.Item(8, indice).Value = _receta.TipoReceta
                        _grilla.Item(9, indice).Value = _receta.DosisUnitaria
                        '_grilla.Item(10, indice).Value = _receta.getDosisUnitaria
                        indice = indice + 1
                        'End If
                    End If
                    posicion = posicion + 1
                Next _receta
            End If
            _grilla.Columns.Item(0).Width = 100
            _grilla.Columns.Item(1).Width = 90
            _grilla.Columns.Item(2).Width = 90
            _grilla.Columns.Item(3).Width = 300
            _grilla.Columns.Item(4).Width = 70
            _grilla.Columns.Item(4).Visible = False
            _grilla.Columns.Item(5).Width = 40
            _grilla.Columns.Item(6).Width = 40
            _grilla.Columns.Item(7).Width = 45
            _grilla.Columns.Item(8).Visible = False
            _grilla.Columns.Item(9).Visible = 40

        End Sub

        Private Sub CargarVia()
            Dim listaVia As List(Of ClsCombo)
            listaVia = _interfaz.GetVia()

            If listaVia.Count > 1 Then
                listaVia.Add(New ClsCombo("9999", "TODOS"))
            End If

            LlenarCombo(DataGridViewFarmacos.Columns("Vía"), listaVia)
        End Sub

        Private Sub pib_grabarSolPabellon_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimir.Click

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
                If tipoUser <> "0001" And tipoUser <> "0009" And tipoUser <> "0020" Then
                    MsgBox("No tiene permiso para redactar recetas. ", vbCritical)
                    Exit Sub
                End If
            End If




            RaiseEvent Guardar(Me, Nothing)


            Dim _fechaActualReceta As Date
            Dim _cronico As String
            Dim iterador As Integer
            Dim _cantidadReceta As Integer
            Dim _correlativoReceta As Double
            Dim _NumeroReceta As Double
            Dim _CantidadDiasReceta As Integer

            Dim _numeroPaciente As Double = datosHospitalizacion.NumeroPaciente
            Dim _numeroEstadia As Double = datosHospitalizacion.NumeroEstadia
            _NumeroReceta = 0
            _correlativoReceta = 0

            If txt_numeroReceta.Text <> "" And IsNumeric(txt_numeroReceta.Text) Then
                _cabeceraReceta = _interfaz.GetCabeceraReceta(txt_numeroReceta.Text, 5, "S")
                If _cabeceraReceta Is Nothing Then
                    MsgBox("La receta seleccionada NO ES receta. No puede modificarla")
                    Exit Sub
                End If
                If datosHospitalizacion.RutProfesional = _cabeceraReceta.RutProfesional Then
                    If _cabeceraReceta.EstadoExistencia = "N" Then
                        lbl_nombreProfesionalReceta.Text = _cabeceraReceta.NombreProfesional
                    Else
                        MsgBox("Receta ya está ingresada.  No se puede digitar nuevamente")
                        Exit Sub
                    End If
                Else
                    If _cabeceraReceta.EstadoExistencia = "S" Then
                        MsgBox("Receta ya está ingresada.  No se puede digitar nuevamente")
                        Exit Sub
                    End If
                End If
            End If


            If rbTipoCronico.Checked Then

                If cmbPatologiaCronica.SelectedIndex < 0 Then
                    MsgBox("Falta indicar Enfermedad Crónica")
                    Exit Sub
                End If

            End If


            If cmbClaseReceta.SelectedIndex <> 0 And Not txt_numeroReceta.Text.Trim.Equals("") Then
                MsgBox("No se permite generar pases para recetas ya grabadas.")
                Exit Sub
            End If

            'Dim _resultadoImpresion As Integer
            If DataGridViewFarmacos.Rows.Count > 0 Then
                For iterador = 0 To DataGridViewFarmacos.Rows.Count - 1
                    Try
                        DataGridViewFarmacos.Item("col_dosis", iterador).Value = Util.StrToDbl(DataGridViewFarmacos.Item("col_dosis", iterador).Value)
                    Catch ex As Exception
                        MsgBox("Error al convertir una dosis, ¿habrá ingresado una palabra en vez de un número?")
                        Exit Sub
                    End Try
                    Try
                        Me.TxbCantDias.Text = CInt(Util.StrToDbl(Me.TxbCantDias.Text.Trim))
                    Catch ex As Exception
                        MsgBox("Error al convertir la cantidad de días, ¿habrá ingresado una palabra en vez de un número?")
                        Exit Sub
                    End Try

                    Try
                        DataGridViewFarmacos.Item("col_dosis", iterador).Value = Util.StrToDbl(DataGridViewFarmacos.Item("col_dosis", iterador).Value)
                    Catch ex As Exception
                        MsgBox("Error al convertir un número, ¿habrá ingresado una palabra?")
                        Exit Sub
                    End Try

                    If DataGridViewFarmacos.Item("col_dosis", iterador).Value <= 0 Then
                        MsgBox("Falta inidicar Dosis a un Producto")
                        Exit Sub
                    End If
                    If DataGridViewFarmacos.Item("col_fraccionNumero", iterador).Value <= 0 Then
                        MsgBox("Falta indicar la Fracción a un Producto")
                        Exit Sub
                    End If
                    If Me.TxbCantDias.Text.Trim = "" Then
                        MsgBox("Debe ingresar la cantidad de días de la receta.")
                        Exit Sub
                    Else
                        If Me.TxbCantDias.Text.Trim = "0" Then
                            MsgBox("La cantidad de días de la receta no puede ser Cero.")
                            Exit Sub
                        ElseIf CInt(Me.TxbCantDias.Text.Trim) > 30 Then
                            MsgBox("La receta no puede ser mayor a 30 días")
                            Exit Sub
                        Else
                            _CantidadDiasReceta = Me.TxbCantDias.Text
                        End If
                    End If
                    If DataGridViewFarmacos.Item("col_codVia", iterador).Value <= 0 Then
                        MsgBox("Falta indicar la Vía de Administración del Producto")
                        Exit Sub
                    End If
                Next

                _fechaActualReceta = Format(_interfaz.GetTiempo().Fecha, "dd/MM/yyyy HH:mm")
                _cronico = _interfaz.GetCronico(_numeroPaciente)

                If Me.txt_numeroReceta.Text.Trim = "" Then
                    _NumeroReceta = 0
                    _correlativoReceta = 0
                End If

                Dim _codigoPatologia As String = ""
                If rbTipoCronico.Checked Then
                    _codigoPatologia = cmbPatologiaCronica.SelectedValue
                    _cronico = "C"
                Else
                    _cronico = "N"
                End If
                Dim tipoReceta As KeyValuePair(Of String, Integer)
                Try
                    tipoReceta = CType(cmbClaseReceta.Items(cmbClaseReceta.SelectedIndex), TipoReceta).Key
                Catch ex As Exception
                    tipoReceta = New KeyValuePair(Of String, Integer)("", 1)
                End Try


                Dim primeraReceta As Integer = -1
                For i As Integer = 0 To 0
                    Try

                        If tipoReceta.Value <> 0 Then
                            _NumeroReceta = 0
                            _correlativoReceta = 0
                        End If

                        '_correlativoReceta = interfaz.setCabeceraReceta(_NumeroReceta, _correlativoReceta, 5, _fechaActualReceta, _usuarioGlobal.usuario, _
                        '                           _usuarioGlobal.rutUsuario, _numeroPaciente, _numeroEstadia, _
                        '                           "H", _cronico, "M", "02", "", "NO", _codigoEspecialidad, _unidadActual, _sala, _codigoCama, _
                        '                           _usuarioGlobal.rutUsuario, 4, "N", 0, "S", "00", "S")
                        '_correlativoReceta = interfaz.setCabeceraReceta(_NumeroReceta, _correlativoReceta, 5, _fechaActualReceta, _usuarioGlobal.usuario, _
                        '                   _usuarioGlobal.rutUsuario, _numeroPaciente, _numeroEstadia, _
                        '                   "H", _cronico, "M", "02", "", "NO", _codigoEspecialidad, _unidadActual, _sala, _codigoCama, _
                        '                   _usuarioGlobal.rutUsuario, 4, "N", 0, "S", "00", "S", tipoReceta.Key, tipoReceta.Value, i)
                        Dim salaActua As String
                        Try
                            salaActua = _interfaz.GetSalaHospitalizadoActual(datosHospitalizacion.NumeroPaciente)
                        Catch ex As Exception
                            Try
                                salaActua = _interfaz.GetSalaHospitalizadoActual(datosHospitalizacion.NumeroPaciente, 1)
                            Catch ex1 As Exception
                                salaActua = "-"
                            End Try
                        End Try

                        If (datosHospitalizacion.Servicio = "0022-002") Then
                            salaActua = datosHospitalizacion.Sala
                        End If

                        _correlativoReceta = _interfaz.SetCabeceraReceta(_NumeroReceta, _correlativoReceta, 5, _fechaActualReceta, datosHospitalizacion.Usuario, _
                                                   rutUser, _numeroPaciente, _numeroEstadia, _
                                                   "H", _cronico, "M", "02", "", "NO", datosHospitalizacion.Servicio, datosHospitalizacion.Unidad, salaActua, datosHospitalizacion.Cama, _
                                                   rutUser, 4, "N", 0, "S", "00", "S", tipoReceta.Key, tipoReceta.Value, i, Me.dtpFechaDar.Value, primeraReceta)
                        _NumeroReceta = _correlativoReceta

                        If i = 0 Then
                            primeraReceta = _NumeroReceta
                        End If
                        Me.txt_numeroReceta.Text = _NumeroReceta
                        If _NumeroReceta <> 0 And IsNumeric(_NumeroReceta) Then
                            _cabeceraReceta = _interfaz.GetCabeceraReceta(txt_numeroReceta.Text, 5, "S")

                            Dim prescripcionesAGrabar As New Dictionary(Of String, DetalleReceta)
                            Dim prescripcionesEspeciales As New Dictionary(Of String, List(Of DetalleReceta))

                            For iterador = 0 To DataGridViewFarmacos.Rows.Count - 1
                                _cantidadReceta = _CantidadDiasReceta * DataGridViewFarmacos.Item("col_dosis", iterador).Value * DataGridViewFarmacos.Item("col_fraccionNumero", iterador).Value 'DataGridViewFarmacos.Item("col_dias", iterador).Value
                                Dim itemNuevo As New DetalleReceta
                                itemNuevo.Numero = _NumeroReceta
                                itemNuevo.Correlativo = _correlativoReceta
                                itemNuevo.TipoEmision = 5
                                itemNuevo.CodigoFarmaco = DataGridViewFarmacos.Item("col_codFarmaco", iterador).Value.trim
                                itemNuevo.CodigoBodega = "02"
                                itemNuevo.Dias = _CantidadDiasReceta
                                itemNuevo.Dosis = DataGridViewFarmacos.Item("col_dosis", iterador).Value
                                itemNuevo.Fraccion = DataGridViewFarmacos.Item("col_fraccionNumero", iterador).Value
                                itemNuevo.CantidadSolicitada = _cantidadReceta
                                itemNuevo.CantidadPendiente = _cantidadReceta
                                itemNuevo.CantidadPorDespachar = _cantidadReceta
                                itemNuevo.CantidadDespachada = 0
                                itemNuevo.UnidadFarmaco = DataGridViewFarmacos.Item("col_codUnidadFarmaco", iterador).Value
                                itemNuevo.IzquierdaDerecha = "D"
                                itemNuevo.FechaEmision = _fechaActualReceta
                                itemNuevo.Varchar = "1"
                                itemNuevo.Observacion = "sin observación"
                                itemNuevo.DspsnStckStma = ""
                                itemNuevo.DosisUnitaria = "S"
                                itemNuevo.Orden = iterador + 1
                                itemNuevo.Via = DataGridViewFarmacos.Item("col_codVia", iterador).Value
                                itemNuevo.Comentario = DataGridViewFarmacos.Item("detalle", iterador).Value
                                If prescripcionesAGrabar.ContainsKey(itemNuevo.CodigoFarmaco) Then
                                    If prescripcionesEspeciales.ContainsKey(itemNuevo.CodigoFarmaco) Then
                                        prescripcionesEspeciales(itemNuevo.CodigoFarmaco).Add(itemNuevo)
                                    Else
                                        Dim pivote As New List(Of DetalleReceta)
                                        pivote.Add(New DetalleReceta(prescripcionesAGrabar(itemNuevo.CodigoFarmaco)))
                                        pivote.Add(itemNuevo)
                                        prescripcionesEspeciales.Add(itemNuevo.CodigoFarmaco, pivote)
                                    End If
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dosis = _
                                        prescripcionesAGrabar(itemNuevo.CodigoFarmaco).CantidadSolicitada
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dias = 1
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Fraccion = 1
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dosis += itemNuevo.CantidadSolicitada
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).CantidadSolicitada = _
                                        prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dosis
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).CantidadPorDespachar = _
                                        prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dosis
                                    prescripcionesAGrabar(itemNuevo.CodigoFarmaco).CantidadPendiente = _
                                        prescripcionesAGrabar(itemNuevo.CodigoFarmaco).Dosis
                                Else
                                    prescripcionesAGrabar.Add(itemNuevo.CodigoFarmaco, itemNuevo)
                                    If _interfaz.FarmacoNecesitaConversion(itemNuevo.CodigoFarmaco) Then
                                        Dim pivote As New List(Of DetalleReceta)
                                        pivote.Add(New DetalleReceta(itemNuevo))
                                        prescripcionesEspeciales.Add(itemNuevo.CodigoFarmaco, pivote)
                                    End If
                                End If

                                'interfaz.setDetalleReceta(_NumeroReceta, _correlativoReceta, 5, DataGridViewFarmacos.Item("col_codFarmaco", iterador).Value, "02", _CantidadDiasReceta, DataGridViewFarmacos.Item("col_dosis", iterador).Value, DataGridViewFarmacos.Item("col_fraccionNumero", iterador).Value, _cantidadReceta, _
                                '_cantidadReceta, _cantidadReceta, 0, DataGridViewFarmacos.Item("col_codUnidadFarmaco", iterador).Value, "D", _fechaActualReceta, "1", "sin observación", "", "S", iterador + 1, DataGridViewFarmacos.Item("col_codVia", iterador).Value, DataGridViewFarmacos.Item("detalle", iterador).Value)
                            Next

                            For Each detReceta As DetalleReceta In prescripcionesAGrabar.Values
                                _interfaz.SetDetalleReceta(detReceta)
                            Next

                            For Each padre As List(Of DetalleReceta) In prescripcionesEspeciales.Values
                                For Each detReceta As DetalleReceta In padre
                                    _interfaz.GuardarDetalleRecetaVirtualizado(detReceta)
                                Next
                            Next

                            'graba reposo, régimen y ventilación

                            Dim observacion As Boolean
                            observacion = _interfaz.GrabaObservaciones(_NumeroReceta, _numeroPaciente, _cabeceraReceta.TipoReceta, Me.TxbReposo.Text, Me.TxbRegimen.Text, Me.TxbVentilacion.Text)

                            If observacion Then
                                _listaReceta = Nothing
                                _listaReceta = _interfaz.GetRecetasDelPaciente(_numeroPaciente, CDate("02/01/1900"), _interfaz.GetNow, "H")
                                If Not IsNothing(_listaReceta) Then
                                    If _listaReceta.Count <> 0 Then
                                        Me.DataGridViewRecetas.Rows.Clear()
                                        CargarRecetas2(_listaReceta, Me.DataGridViewRecetas, 0, 50)
                                    End If
                                End If

                                MsgBox("Receta grabada N° " + _NumeroReceta.ToString, MsgBoxStyle.OkOnly)

                            End If
                        End If
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "La Receta no fue grabada, contáctese con el Departamento de Informática.", _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                Next
                Me.txt_numeroReceta.Text = primeraReceta

                btnImprimir_controlClick(Nothing, Nothing)
            End If
        End Sub

        Private Sub DataGridViewRecetas_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridViewRecetas.CellDoubleClick
            Dim _listaProductosReceta As List(Of Receta)
            Dim _Observacion As ObservacionReceta
            Dim _productoReceta As Receta
            Dim _numeroReceta As String
            Dim _tipoReceta As String
            Dim _fraccion As Integer
            Dim _via As Integer
            Dim _dosisUnitaria As String
            Dim _resultadoYesCancel As Integer
            If DataGridViewFarmacos.Rows.Count > 0 And btnImprimir.Visible = True Then
                _resultadoYesCancel = MsgBox("Advertencia:  Se limpiarán los Datos de la Receta Digitada, ¿Desea Continuar cargando la receta seleccionada?", MsgBoxStyle.YesNo)
            End If
            If _resultadoYesCancel = 7 Then
                Exit Sub
            End If

            If DataGridViewRecetas.Rows.Count >= DataGridViewRecetas.CurrentCell.RowIndex Then
                refrescarTabSolicitudReceta()
                _numeroReceta = DataGridViewRecetas.Item(1, DataGridViewRecetas.CurrentCell.RowIndex).Value
                _tipoReceta = DataGridViewRecetas.Item(8, DataGridViewRecetas.CurrentCell.RowIndex).Value
                _dosisUnitaria = DataGridViewRecetas.Item(9, DataGridViewRecetas.CurrentCell.RowIndex).Value

                txt_numeroReceta.Text = _numeroReceta
                txt_numeroReceta.Enabled = False
                pib_validarReceta.Enabled = False
                _listaProductosReceta = _interfaz.GetRecetaXNumero(_numeroReceta, _tipoReceta, _dosisUnitaria.Trim, "M")
                _Observacion = _interfaz.GetObservacion(_numeroReceta, _tipoReceta)
                If Not _listaProductosReceta Is Nothing Or _listaProductosReceta.Count > 0 Then
                    For Each _productoReceta In _listaProductosReceta
                        _fraccion = _productoReceta.Fraccion
                        _via = _productoReceta.Via
                        Me.cargarGrillaFarmacos(_productoReceta.CodigoFarmaco, _productoReceta.DescripcionFarmaco, cmb_fraccionAuxiliar, _
                                                      _productoReceta.Dosis, _productoReceta.Dias, _productoReceta.Unidad, DataGridViewFarmacos, _fraccion, _via, _productoReceta.Comentario)
                        Try

                            DataGridViewFarmacos.Item("Fracción", DataGridViewFarmacos.Rows.Count - 1).Value = CType(_listaComboFraccion.Item(_fraccion - 1), ClsCombo).ObtDescripcion
                            DataGridViewFarmacos.Item("Vía", DataGridViewFarmacos.Rows.Count - 1).Value = CType(_listaComboVia.Item(_via - 1), ClsCombo).ObtDescripcion
                        Catch ex As Exception

                        End Try

                    Next
                    Me.TxbCantDias.Text = _listaProductosReceta.Item(0).Dias
                End If

                Me.TxbReposo.Text = ""
                Me.TxbRegimen.Text = ""
                Me.TxbVentilacion.Text = ""

                If Not _Observacion Is Nothing Then
                    Me.TxbReposo.Text = _Observacion.Reposo
                    Me.TxbRegimen.Text = _Observacion.Regimen
                    Me.TxbVentilacion.Text = _Observacion.Ventilacion
                Else
                    Me.TxbReposo.Text = ""
                    Me.TxbRegimen.Text = ""
                    Me.TxbVentilacion.Text = ""
                End If
            End If
        End Sub


        Private Sub btnImprimir_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimir.Click
            Dim _tipoReceta As Integer

            If DataGridViewRecetas.Focused Then

                _tipoReceta = DataGridViewRecetas.Item("colTipo", DataGridViewRecetas.CurrentCell.RowIndex).Value
            Else
                _tipoReceta = 5
            End If

            If txt_numeroReceta.Text <> "" And IsNumeric(txt_numeroReceta.Text) Then
                _cabeceraReceta = _interfaz.GetCabeceraReceta(txt_numeroReceta.Text, _tipoReceta, "S")
                Dim respuesta As Integer = MsgBox("¿Desea Imprimir Receta?", MsgBoxStyle.OkCancel)
                If respuesta = MsgBoxResult.Ok Then
                    '_paciente = FichaPaciente._paciente
                    If (datosHospitalizacion IsNot Nothing) Then
                        RaiseEvent Imprimir(Me, New EventoImprimirReceta(datosHospitalizacion, _cabeceraReceta, "M", "S"))
                    End If
                End If

            End If
        End Sub

        Private Sub pib_vademecum_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_vademecum.Click
            Dim url As String = "http://cl.prvademecum.com/productos.php?producto=" + txt_descripcionFarmaco.Text + "&query_submit6=Buscar"
            Process.Start(url)
        End Sub

        Private Sub txt_descripcionFarmaco_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_descripcionFarmaco.TextChanged
            Dim _listaProductos As List(Of Farmaco)
            If dgv_materiales.Rows.Count > 0 Then
                dgv_materiales.Rows.Clear()
            End If
            If txt_descripcionFarmaco.Text <> "" Then
                If datosHospitalizacion.TipoProfesional = "0010" Then
                    _listaProductos = _interfaz.GetMaterialPorTipoProfesional( _
                        nombreProducto:=txt_descripcionFarmaco.Text, _
                        bodegaProducto:="H",
                        tipoProfesional:=datosHospitalizacion.TipoProfesional)
                Else
                    _listaProductos = _interfaz.GetMaterialPorNombreBodega( _
                        nombreProducto:=txt_descripcionFarmaco.Text, _
                        bodegaProducto:="N", _
                        buscarPorCodigo:="", _
                        codigoProducto:="H")
                End If
                CargarGrillaProductos(_listaProductos, dgv_materiales)
            End If
        End Sub

        Private Sub CargarGrillaProductos(ByVal _listaMaterial As List(Of Farmaco), ByVal _grilla As DataGridView)

            If _listaMaterial.Count > 0 Then
                For Each farmaco As Farmaco In _listaMaterial
                    Dim fila As Integer = _grilla.Rows.Add()
                    _grilla.Item(0, fila).Value = farmaco.Codigo
                    _grilla.Item(1, fila).Value = farmaco.Nombre
                    _grilla.Item(2, fila).Value = farmaco.Unidad
                Next
            End If

            _grilla.Columns.Item(1).Width = 306
            _grilla.Columns.Item(1).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End Sub

        Private Sub pib_eliminarReceta_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_eliminarReceta.Click
            If DataGridViewFarmacos.Rows.Count <> DataGridViewFarmacos.CurrentCell.RowIndex Then
                DataGridViewFarmacos.Rows.RemoveAt(DataGridViewFarmacos.CurrentCell.RowIndex)
            End If
        End Sub

        Public Sub index_changed(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim combo As ClsCombo = CType(sender, ComboBox).SelectedValue
            If DataGridViewFarmacos.CurrentCell.ColumnIndex = 2 Then
                DataGridViewFarmacos.Item("col_fraccionNumero", DataGridViewFarmacos.CurrentCell.RowIndex).Value = combo.ObtId
            Else
                If DataGridViewFarmacos.CurrentCell.ColumnIndex = 4 Then
                    DataGridViewFarmacos.Item("col_codVia", DataGridViewFarmacos.CurrentCell.RowIndex).Value = combo.ObtId
                End If
            End If
        End Sub

        Private Sub dgv_materiales_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgv_materiales.CellDoubleClick
            Dim var_nombreProducto, var_codigoProducto, var_unidadProducto As String
            Dim i As Integer
            If dgv_materiales.Rows.Count >= 1 Then
                var_codigoProducto = dgv_materiales.Item(0, dgv_materiales.CurrentCell.RowIndex).Value
                var_nombreProducto = dgv_materiales.Item(1, dgv_materiales.CurrentCell.RowIndex).Value
                var_unidadProducto = dgv_materiales.Item(2, dgv_materiales.CurrentCell.RowIndex).Value
                For i = 0 To DataGridViewFarmacos.Rows.Count - 1
                    If DataGridViewFarmacos.Item("col_codFarmaco", i).Value = var_codigoProducto Then
                        MsgBox("Este producto ya se encuentra ingresado en la receta")
                        Exit Sub
                    End If
                Next
                Me.cargarGrillaFarmacos(var_codigoProducto, var_nombreProducto, cmb_fraccionAuxiliar, 0, 0, var_unidadProducto, DataGridViewFarmacos, 0, 0, "")
            End If
        End Sub

        Private Sub cargarGrillaFarmacos(ByVal var_codProducto As String, ByVal var_desProducto As String, ByVal combo_fraccion As ComboBox, _
                                        ByVal var_dosis As Double, ByVal var_dias As Integer, ByVal var_unidadDespacho As String, ByVal _grilla As DataGridView, _
                                        ByVal var_fraccion As Integer, ByVal var_via As Integer, ByVal comentario As String)
            Dim indice As Integer = _grilla.Rows.Add()
            Dim cmb_fraccion As New DataGridViewComboBoxColumn
            'cmb_fraccion.DataSource = combo_fraccion
            _grilla.Item(0, indice).Value = var_desProducto
            _grilla.Item(1, indice).Value = var_dosis
            '_grilla.Item(2, indice).Value = var_fraccion
            _grilla.Item(3, indice).Value = var_dias
            '_grilla.Item(4, indice).Value = var_fraccion
            _grilla.Item(5, indice).Value = var_fraccion
            _grilla.Item(6, indice).Value = var_codProducto
            _grilla.Item(7, indice).Value = var_unidadDespacho
            _grilla.Item(8, indice).Value = var_via
            _grilla.Item(9, indice).Value = comentario
            _grilla.Item(0, indice).ReadOnly = True
            '_grilla.Columns.Item(0).ReadOnly = False
            _grilla.Columns.Item(1).ReadOnly = False
            _grilla.Columns.Item(2).ReadOnly = False
            _grilla.Columns.Item(3).ReadOnly = False
            _grilla.Columns.Item(4).ReadOnly = False
            _grilla.Columns.Item(9).ReadOnly = False
        End Sub

        Private Sub DataGridViewFarmacos_EditingControlShowing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewEditingControlShowingEventArgs) Handles DataGridViewFarmacos.EditingControlShowing
            If (TypeOf (e.Control) Is ComboBox) Then
                Dim editingComboBox As ComboBox = e.Control
                AddHandler editingComboBox.SelectionChangeCommitted, AddressOf Me.index_changed
                Return
            End If
            Dim llegada As TextBox
            Try
                llegada = e.Control
            Catch ex As Exception
                Return
            End Try
            Dim tec As DataGridViewTextBoxEditingControl = e.Control

            Dim tabla As DataGridView = sender
            If Not (tabla.CurrentCell.ColumnIndex = 0) Then
                Return
            End If

            tec.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            tec.AutoCompleteSource = AutoCompleteSource.CustomSource

            llegada.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            llegada.AutoCompleteSource = AutoCompleteSource.CustomSource
            llegada.AutoCompleteCustomSource = medicamentos
        End Sub

        Private Sub pib_agregarReceta_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_agregarReceta.Click
            dgv_materiales_CellDoubleClick(sender, Nothing)
        End Sub

        Private Sub pib_reutilizarReceta_controlClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_reutilizarReceta.Click
            txt_numeroReceta.Text = ""
            txt_numeroReceta.Enabled = False
        End Sub

        Private Sub refrescarDatosTabSolicitudReceta()
            pib_agregarReceta.Enabled = False
            pib_eliminarReceta.Enabled = False
            btnImprimir.Enabled = False
            pib_validarReceta.Enabled = True
            pib_agregarReceta.Visible = False
            pib_eliminarReceta.Visible = False
            btnImprimir.Visible = False
            txt_numeroReceta.Enabled = True
            Me.lbl_nombreProfesionalReceta.Text = ""
        End Sub

        Private Sub refrescarTabSolicitudReceta()
            'refrescarDatosTabSolicitudReceta()
            _cabeceraReceta = Nothing
            Me.txt_numeroReceta.Text = ""
            Me.txt_numeroReceta.Enabled = False
            Me.TxbReposo.Text = ""
            Me.TxbRegimen.Text = ""
            Me.TxbVentilacion.Text = ""
            Me.TxbCantDias.Text = ""

            If DataGridViewFarmacos.Rows.Count > 0 Then
                DataGridViewFarmacos.Rows.Clear()
                'DataGridViewFarmacos.Rows.Add()
            End If

            Me.limpiarRecetaActual()

        End Sub

        Private Sub HabilitarTabSolicitudReceta()
            pib_agregarReceta.Enabled = True
            pib_eliminarReceta.Enabled = True
            btnImprimir.Enabled = True
            pib_agregarReceta.Visible = True
            pib_eliminarReceta.Visible = True
            btnImprimir.Visible = True
            pib_validarReceta.Enabled = False
            txt_numeroReceta.Enabled = False
        End Sub


        Private Sub Pib_validarReceta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_validarReceta.Click
            If txt_numeroReceta.Text <> "" And IsNumeric(txt_numeroReceta.Text) Then
                _cabeceraReceta = _interfaz.GetCabeceraReceta2(txt_numeroReceta.Text, 2)
                If datosHospitalizacion.RutProfesional = _cabeceraReceta.RutProfesional Then
                    If _cabeceraReceta.EstadoExistencia = "N" Then
                        lbl_nombreProfesionalReceta.Text = _cabeceraReceta.NombreProfesional
                        HabilitarTabSolicitudReceta()
                    Else
                        MsgBox("Receta ya está ingresada.  No puede se digitar nuevamente")
                    End If
                Else
                    MsgBox("N° de Receta no corresponde a su talonario")
                End If
            End If
        End Sub

        Private Sub CargaComboTipoFraccion()
            Dim lista As List(Of TipoReceta) = _interfaz.GetBuscarTiposRecetas
            cmbClaseReceta.DataSource = Nothing
            cmbClaseReceta.DataSource = New BindingSource(lista, Nothing)
            cmbClaseReceta.DisplayMember = "Value"
            cmbClaseReceta.ValueMember = "Key"
        End Sub

        Private Sub limpiarRecetaActual()
            Me.txt_numeroReceta.Text = ""
            _cabeceraReceta = Nothing
            DataGridViewFarmacos.Rows.Clear()
            rbTipoMorbilidad.Checked = True
            txt_descripcionFarmaco.Text = ""
            'DataGridViewFarmacos.Rows.Add()
        End Sub

        Private Sub CargarDatosIniciales()
            LlenarCombo(DataGridViewFarmacos.Columns("Fracción"), _listaComboFraccion)
            LlenarCombo(DataGridViewFarmacos.Columns("Vía"), _listaComboVia)
        End Sub

        Private Sub LlenarCombo(combo As DataGridViewComboBoxColumn, lista As List(Of ClsCombo))
            combo.DataSource = lista
            combo.DisplayMember = "obtDescripcion"
            'combo.ValueMember = "obtId"

        End Sub

        Private Sub RefrescarPaginaTab()
            TxbReposo.Text = ""
            TxbRegimen.Text = ""
            TxbVentilacion.Text = ""
        End Sub

        Private Sub CargarGrillaFarmacos(dosis As Double, dias As Integer, grilla As DataGridView, _
                                        fraccion As Integer, via As Integer, nombre As String)
            Dim indice As Integer = grilla.Rows.Add()
            Dim valores As String() = _interfaz.GetDatosFarmOfNombre(nombre)

            'cmb_fraccion.DataSource = combo_fraccion
            Dim cod As String
            Dim num As String
            Dim nom As String
            Try
                nom = valores(1)
                cod = valores(0)
                num = valores(2)
            Catch ex As Exception
                Return
            End Try
            Dim i As Integer
            For i = 0 To grilla.Rows.Count - 1
                If grilla.Item("col_codFarmaco", i).Value = cod Then
                    MsgBox("Este producto ya se encuentra ingresado en la receta")
                    grilla.Item(0, indice).Value = ""
                    Exit Sub
                End If
            Next
            grilla.Item(0, indice).Value = nom
            grilla.Item(6, indice).Value = cod
            grilla.Item(7, indice).Value = num
            grilla.Item(1, indice).Value = dosis
            '_grilla.Item(2, indice).Value = var_fraccion
            grilla.Item(3, indice).Value = dias
            '_grilla.Item(4, indice).Value = var_fraccion
            grilla.Item(5, indice).Value = fraccion
            grilla.Item(8, indice).Value = via
            grilla.Item(0, indice).ReadOnly = True
            '_grilla.Columns.Item(0).ReadOnly = False
            grilla.Columns.Item(1).ReadOnly = False
            grilla.Columns.Item(2).ReadOnly = False
            grilla.Columns.Item(3).ReadOnly = False
            grilla.Columns.Item(4).ReadOnly = False
        End Sub

        Private Sub DataGridViewFarmacos_CellClick(sender As System.Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridViewFarmacos.CellPainting
            Try
                If e.RowIndex = Me.DataGridViewFarmacos.SelectedCells(0).RowIndex And e.ColumnIndex = 0 Then
                    Me.lblUnidadDeMedida.Text = _interfaz.GetUnidadMedida(Me.DataGridViewFarmacos(6, e.RowIndex).Value)
                End If
            Catch ex As Exception
                Me.lblUnidadDeMedida.Text = "Sin Unidad de Medida"
            End Try
        End Sub


    End Class
End NameSpace