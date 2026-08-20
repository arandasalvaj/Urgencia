Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases.Imagenes

Namespace Formularios.Imagenologia
    Public Class DatosAnexosImagenologiaV2
        Implements IFormularioDetalleSolicitud
        Private _controlador as Controlador
        Private _agregarOtro As Boolean
        Private _debeSerAgregado as Boolean = False
        Private _deboAparecer as Boolean = False    
        Private Property Detalle() As DetalleV2
        
        Private Sub btnGrabar_Click(sender As Object, e As EventArgs) Handles btnGrabar.Click
            _agregarOtro = False
            Grabar()
        End Sub

        Private Sub btnGrabarYAgregarOtro_Click(sender As Object, e As EventArgs) Handles btnGrabarYAgregarOtro.Click
            _agregarOtro = True
            Grabar()
        End Sub

        Private sub Grabar
            Try
                dim reconstruccion3D As boolean? = Nothing
                if(gbReconstruccion3D.Enabled)
                    reconstruccion3D = cbReconstrucción3D.Checked
                End If

                Dim tipoImagen as String = Nothing
                If(gbTipoImagen.Enabled)
                    If(rbVentanaOsea.Checked)
                        tipoImagen = "Ventana Osea"
                    End If
                    If(rbPartesBlandas.Checked)
                        tipoImagen = "Partes Blandas"
                    End If
                    
                    If(not rbPartesBlandas.Checked And not rbVentanaOsea.Checked)
                        MsgBox("DEBE INDICAR EL TIPO DE IMAGEN")
                        Return
                    End If
                End If

                dim carga as String = Nothing
                If(gbCarga.Enabled)
                    If(rbMonopodal.Checked)
                        carga = "Carga Monopodal"
                    End If
                    if(rbBipestacion.Checked)
                        carga = "Carga Bipestación"
                    End If
                    if(rbSinCarga.Checked)
                        carga = "Sin Carga"
                    End If
                    if(not rbMonopodal.Checked And not rbBipestacion.Checked And not rbSinCarga.Checked)
                        MsgBox("DEBE INDICAR EL TIPO DE CARGA")
                        Return
                    End If
                End If

                dim lateralidad as String = Nothing
                If(gbLateralidad.Enabled)
                    If(rbIzquierda.Checked)
                        lateralidad = "Izquierda"
                    End If
                    If(rbDerecha.Checked)
                        lateralidad = "Derecha"
                    End If
                    If (Not rbIzquierda.Checked And not rbDerecha.Checked) Then
                        MsgBox("DEBE INDICAR LA LATERALIDAD")
                        Return
                    End If
                End If
                
                dim contraste as Boolean? = nothing
                If(gbContraste.Enabled)
                    If(rbContrasteSi.Checked)
                        contraste = True
                    End If
                    if(rbContrasteNo.Checked)
                        contraste = False
                    End If
                    If(not rbContrasteSi.Checked and not rbContrasteNo.Checked)
                        MsgBox("DEBE INDICAR SI NECESITA O NO CONTRASTE")
                        Return
                    End If
                End If

                Dim segmento as String = Nothing
                If(gbSegmento.Enabled)
                    segmento = cmbSegmento.SelectedItem.value
                End If

                Detalle = New DetalleV2( _
                    carga:= carga, _
                    lateralidad := lateralidad, _
                    plano := Nothing, _
                    otroPlano := Nothing, _
                    segmento := segmento, _
                    contraste := contraste, _
                    tipoImagen := tipoImagen, _
                    reconstruccion3D := reconstruccion3D, _
                    detalle := txtDetalle.Text)
                _debeSerAgregado = true
                Close()
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.OkOnly, "SOLICITARIO DE IMAGENOLOGÍA")
            End Try
        End sub

        Public Function GetData() As IDetalleSolicitud Implements IFormularioDetalleSolicitud.GetData
            Return Detalle
        End Function

        Public Function DeboAgregarOtroRegistro() As Boolean Implements IFormularioDetalleSolicitud.DeboAgregarOtroRegistro
            Return _agregarOtro
        End Function

        Public Function DeboAgregarEsteRegistro() As Boolean Implements IFormularioDetalleSolicitud.DeboAgregarEsteRegistro
            Return _debeSerAgregado
        End Function

        Public Function DeboAparecer() As Boolean Implements IFormularioDetalleSolicitud.DeboAparecer
            return _deboAparecer
        End Function

        Public Sub Aparecer(padre As Form) Implements IFormularioDetalleSolicitud.Aparecer
            Try
                ShowDialog(padre)
            Catch ex As Exception
                Show()
            End Try
        End Sub

        Public Sub CargarDetalle(detalleSolicitud As IDetalleSolicitud) Implements IFormularioDetalleSolicitud.CargarDetalle
            If(TypeOf detalleSolicitud Is DetalleV2)
                Dim miDetalle as DetalleV2 = detalleSolicitud
                
                If(miDetalle.Carga IsNot Nothing)
                    Select miDetalle.Carga
                        case "Carga Monopodal"
                            rbMonopodal.Checked = True
                        case "Carga Bipestación"
                            rbBipestacion.Checked = True
                        case "Sin Carga"
                            rbSinCarga.Checked = True
                    end select
                End If

                If(miDetalle.Reconstruccion3D isnot Nothing)
                    cbReconstrucción3D.Checked = miDetalle.Reconstruccion3D
                End If

                If(miDetalle.TipoImagen IsNot Nothing)
                    Select miDetalle.TipoImagen
                        Case "Ventana Osea"
                            rbVentanaOsea.Checked = True
                        Case "Partes Blandas"
                            rbPartesBlandas.Checked = true
                    end select
                End If

                If(miDetalle.Lateralidad IsNot Nothing)
                    select miDetalle.Lateralidad
                        Case "Izquierda"
                            rbIzquierda.Checked = True
                        case "Derecha"
                            rbDerecha.Checked = True
                    End Select
                End If

                If(miDetalle.contraste IsNot Nothing)
                    If(miDetalle.contraste)
                        _rbContrasteSi.Checked = true
                    else
                        _rbContrasteNo.Checked = true
                    End If
                End If

                txtDetalle.Text = miDetalle.Detalle
            End If
        End Sub

        Public Sub instanciar(controlador As ClsControlador, codigoPrestacion As String) Implements IFormularioDetalleSolicitud.DelegarControlador
            _controlador = controlador
            Tag = codigoPrestacion

            If(Not _controlador.PrestacionNecesitaCarga(codigoPrestacion))
                gbCarga.Enabled = False
            Else 
                _deboAparecer = True
            End If

            Dim necesitoContraste as Boolean? = _controlador.PrestacionNecesitaContraste(codigoPrestacion)
            If(necesitoContraste Is Nothing)
                gbContraste.Enabled = False
            Else 
                _deboAparecer = True
                If(necesitoContraste)
                    gbContraste.Enabled = False
                    rbContrasteSi.Checked = True
                End If
            End If

            if(Not _controlador.PrestacionNecesitaLateralidad(codigoPrestacion))
                gbLateralidad.Enabled = False
            Else 
                _deboAparecer = True
            End If

            If(Not _controlador.PrestacionNecesitaReconstruccion3D(codigoPrestacion))
                gbReconstruccion3D.Enabled =False
            Else 
                _deboAparecer = True
            End If

            If(Not _controlador.PrestacionNecesitaTipoImagen(codigoPrestacion))
                gbTipoImagen.Enabled = False
            Else 
                _deboAparecer = True
            End If

            Dim segmentos as List(Of KeyValuePair(Of String,String)) = _controlador.GetSegmentos(codigoPrestacion)
            If(segmentos.Count = 0)
                gbSegmento.Enabled = False
            Else 
                _deboAparecer = True
                cmbSegmento.DataSource = New BindingSource(segmentos, Nothing)
                cmbSegmento.DisplayMember = "Value"
                cmbSegmento.ValueMember = "Key"
            End If
        End Sub

        public sub SetEditionMode() Implements IFormularioDetalleSolicitud.SetEditionMode
            btnGrabarYAgregarOtro.Visible = False
            btnGrabarYAgregarOtro.Enabled = False
            btnGrabar.Text = "Editar"
        End sub
    End Class
End NameSpace