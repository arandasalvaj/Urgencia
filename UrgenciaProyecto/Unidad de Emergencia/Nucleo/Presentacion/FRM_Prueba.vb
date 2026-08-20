Public Class FRM_Prueba
    Private _interfaz As CLS_Controlador
    Private _userProfession As String = Nothing
    Private _username As String = Nothing
    Private _acceptedUserProfession As New List(Of String) From {"0001", "0002", "0003", "0020", "0009"} ' Medicos y matronas

    Public Sub New(interfaz As CLS_Controlador, user As String) ', password As String, serverIp As String, reference As String, patientNumber As Double, diagnostico As String, cama As String)

        ' This call is required by the designer.
        InitializeComponent()

        _interfaz = interfaz
        ' Add any initialization after the InitializeComponent() call.
        ConsentimientoBancoSangre1.Password = "15691" 'password
        ConsentimientoBancoSangre1.Usuario = user
        ConsentimientoBancoSangre1.Servidor = "10.6.29.54" 'serverIp
        ConsentimientoBancoSangre1.GatillaConexionBaseDatos = True
        ConsentimientoBancoSangre1.ReferenciaEpisodio = "" 'reference
        ConsentimientoBancoSangre1.TipoAtencion = "E"
        ConsentimientoBancoSangre1.NumeroPaciente = "676829" 'patientNumber
        ConsentimientoBancoSangre1.TipoServicio = 1
        ConsentimientoBancoSangre1.Servicio = "0022-002"
        ConsentimientoBancoSangre1.Diagnostico = "" 'diagnostico
        ConsentimientoBancoSangre1.Cama = "" 'cama
        ConsentimientoBancoSangre1.GatilloInicial = True
    End Sub
End Class