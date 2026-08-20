Namespace Clases.Compartido
    Public Interface IFormularioDetalleSolicitud
        Function GetData() As IDetalleSolicitud
        Function DeboAgregarOtroRegistro() As Boolean
        Function DeboAgregarEsteRegistro() As Boolean
        Function DeboAparecer() As Boolean
        sub DelegarControlador(controlador As ClsControlador, codigoPrestacion As String)
        sub Aparecer(padre As Form)
        Sub CargarDetalle(detalleSolicitud As IDetalleSolicitud)
        Sub SetEditionMode()
    End Interface
End NameSpace