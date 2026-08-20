Module variables
    Public urlServicioReportabilidadWeb As String
    Public interfaz As CLS_Interface
    Public Declare Function ShellExecute Lib "shell32.dll" Alias "ShellExecuteA" (ByRef hwnd As Long, ByVal lpOperation As String, ByVal lpFile As String, ByVal lpParameters As String, ByVal lpDirectory As String, ByVal nShowCmd As Long) As Long
    Public _loginUsuario As String
    Public _usuarioGlobal As CLS_Usuario
    Private Const REG_SZ = 1    'Constant for a string variable type.
    Private Const HKEY_LOCAL_MACHINE = &H80000002
    Public ReadOnly EstaIntegradoALaboratorio = True
    Public WithEvents timer As New Timer
    Private WithEvents notifyIcon1 As NotifyIcon

    Public Const segundosTick As Integer = 1000



End Module
