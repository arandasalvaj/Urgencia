Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases.Imagenes

Namespace Formularios.Imagenologia

    Public Class DatosAnexosRadiografia
        Implements IFormularioDetalleSolicitud

        Private _controlador as Controlador

        Private _agregarOtro As Boolean
        Private _debeSerAgregado as Boolean = False
        Private Property Detalle() As DetalleRadiografia
        Private Sub btnGrabar_Click(sender As Object, e As EventArgs) Handles btnGrabar.Click
            _agregarOtro = True
            Grabar()
        End Sub

        Private Sub btnGrabarYAgregarOtro_Click(sender As Object, e As EventArgs) Handles btnGrabarYAgregarOtro.Click
            _agregarOtro = True
            Grabar()
        End Sub

        Private sub Grabar
            Try
                Detalle = New DetalleRadiografia( _
                    carga:= GetValue(gbCarga), _
                    lateralidad := GetValue(gbLateralidad), _
                    plano := GetValue(gbPlano), _
                    otroPlano := txtOtroPlano.Text, _
                    segmento := cmbSegmento.SelectedText, _
                    detalle := txtDetalle.Text)
                Close()
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.OkOnly, "SOLICITARIO DE IMAGENOLOGÍA")
            End Try
        End sub

        Private Function GetValue(gb As GroupBox) As String
            For Each control As Control In gb.Controls
                Dim radioButton  = TryCast(control, RadioButton)
                If (radioButton IsNot Nothing)
                    If(radioButton.Checked)
                        Return radioButton.Text
                    End If
                End If
            Next
            Return Nothing
        End Function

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

        Private Sub DatosAnexosRadiografia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            _controlador.GetSegmentos(Tag)
        End Sub
    End Class
End NameSpace