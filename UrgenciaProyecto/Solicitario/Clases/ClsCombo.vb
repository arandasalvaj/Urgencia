Namespace Clases_Generales
    Public Class ClsCombo
        Private _id As String
        Private _descripcion As String
        Private _usuarioMed As String

        Public Enum Tipocombo
            Especialidad = 1
            PoliProcedimiento = 2
            Anestesia = 3
            Medico = 4
            CodigoFonasa = 5
            Hospital = 6
            Servicio = 7
            Diagnostico = 8
            EstadoCivil = 9
            Ciudad = 10
            MotHospi = 11
            UrgHospi = 12

        End Enum
        Sub New(ByVal id As String, ByVal descripcion As String)
            _id = id
            _descripcion = descripcion
        End Sub
        Sub New(ByVal id As String, ByVal descripcion As String, ByVal tipo As Tipocombo)
            If tipo = Tipocombo.MotHospi Or tipo = Tipocombo.UrgHospi Or tipo = Tipocombo.Hospital Then
                _id = Trim(id)
                _descripcion = Trim(descripcion)
            Else
                _id = id
                _descripcion = descripcion
            End If

        End Sub
        Sub New(ByVal id As String, ByVal descripcion As String, ByVal rutSolicitario As String)
            _id = id
            _descripcion = descripcion
            _usuarioMed = rutSolicitario
        End Sub


        Property ObtId()
            Get
                ObtId = _id
            End Get
            Set(ByVal value)
                _id = value
            End Set
        End Property

        Property IdSinEspacio()
            Get
                IdSinEspacio = _id.Trim()
            End Get
            Set(ByVal value)
                _id = value
            End Set
        End Property
        Property ObtDescripcion()
            Get
                ObtDescripcion = _descripcion
            End Get
            Set(ByVal value)
                _descripcion = value
            End Set
        End Property
        Property ObtUsuarioRut()
            Get
                ObtUsuarioRut = _usuarioMed
            End Get
            Set(ByVal value)
                _usuarioMed = value
            End Set
        End Property
        Public Shared Function IntepretarTipo(ByVal tipo As Tipocombo) As String
            IntepretarTipo = ""
            Select Case tipo
                Case Tipocombo.Especialidad
                    IntepretarTipo = "BD_HCE..PRO_HCE_GetServicio"
                Case Tipocombo.PoliProcedimiento
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarPolisProcedimientos"
                Case Tipocombo.Anestesia
                    IntepretarTipo = "BD_ENTI_CORPORATIVA..MM_PAB_anesol"
                Case Tipocombo.Medico
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarMedicos"
                Case Tipocombo.Hospital
                    'IntepretarTipo = "BD_ENTI_CORPORATIVA..SIC_GetEstablecimientosForaneos"
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarHospitales"
                Case Tipocombo.Servicio
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarEspecialidades"
                Case Tipocombo.EstadoCivil
                    IntepretarTipo = "BD_HCE..PRO_HCE_LlenarCbEstadCivil"
                Case Tipocombo.Ciudad
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarComuna"
                Case Tipocombo.MotHospi
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarMotivo"
                Case Tipocombo.UrgHospi
                    IntepretarTipo = "BD_HCE..PRO_HCE_BuscarPrioridad"



            End Select
        End Function
        Public Shared Function ObtenerDescripcion(ByVal tipo As Tipocombo) As String
            ObtenerDescripcion = ""
            Select Case tipo
                Case Tipocombo.Especialidad
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesServicio"
                Case Tipocombo.PoliProcedimiento
                    ObtenerDescripcion = "BD_HCE.."
                Case Tipocombo.Anestesia
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesAnestesia"
                Case Tipocombo.Medico
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesMedico"
                Case Tipocombo.CodigoFonasa
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesPrestacion"
                Case Tipocombo.Hospital
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesHospital"
                Case Tipocombo.Servicio
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesServicio"
                Case Tipocombo.Diagnostico
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesDiagnostico"
                Case Tipocombo.EstadoCivil
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesEstadCivil"
                Case Tipocombo.MotHospi
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesMotivoHospi"
                Case Tipocombo.UrgHospi
                    ObtenerDescripcion = "BD_HCE..PRO_HCE_GetDesPrioridadHospi"
            End Select
        End Function

        Public Overrides Function ToString() As String
            Return _descripcion
        End Function
    End Class
End Namespace