Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases.Imagenes

Namespace Formularios.Imagenologia
    Public Class DatosAnexosEscanner
        Implements IFormularioDetalleSolicitud

        Private _agregarOtro As Boolean
        Private _debeSerAgregado as Boolean = False
        Private Property Detalle() As DetalleEscaner
        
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
                Detalle = New DetalleEscaner( _
                    gbContraste:= gbContraste, _
                    gbNoSe := gb, _
                    reconstruccion3D := cbReconstrucción3D.Checked, _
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
            Throw New NotImplementedException
        End Function

        Public Sub DelegarControlador(controlador As ClsControlador, codigoPrestacion As String) Implements IFormularioDetalleSolicitud.DelegarControlador
            Throw New NotImplementedException
        End Sub

        Public Sub Aparecer(padre As Form) Implements IFormularioDetalleSolicitud.Aparecer
            Throw New NotImplementedException
        End Sub

        Public Sub CargarDetalle(detalleSolicitud As IDetalleSolicitud) Implements IFormularioDetalleSolicitud.CargarDetalle
            Throw New NotImplementedException
        End Sub

        Public Sub SetEditionMode() Implements IFormularioDetalleSolicitud.SetEditionMode
            Throw New NotImplementedException
        End Sub
    End Class
End NameSpace