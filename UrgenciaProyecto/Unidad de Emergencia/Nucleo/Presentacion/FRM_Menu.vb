Public Class FRM_Menu

    Public Declare Function ShellExecute Lib "shell32.dll" Alias "ShellExecuteA" (hWnd As Long, lpOperation As String, lpFile As String, lpParameters As String, lpDirectory As String, nShowCmd As Long) As Long
    Public Var_Usuario As String
    Public Var_Servidor As String
    Private controlador As CLS_Controlador
    Private codigoHospital As String
    Private edificio As String
    Private tiempoServ As CLS_Tiempo



    Sub New(_controlador As CLS_Controlador, _edificio As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio

    End Sub

    Private Sub FRM_Menu_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        End
    End Sub

    Private Sub FRM_Menu_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        incializaComponentes()
        BuscarHospital()
    End Sub
    Private Sub incializaComponentes()
        tiempoServ = controlador.getTiempo

        Me.TXT_Fecha.Text = tiempoServ.getFecha

        Me.TXT_Hora.Text = tiempoServ.getHora
        Timer1.Start()
        LlenarDatosMenuInicio()
    End Sub

    Public Sub LlenarDatosMenuInicio()
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        TXT_Usuario.Text = usuario.obtUsuario
        TXT_Servidor.Text = usuario.obtServidor
        Dim nombreArchivo As String = "Formularios_Solicitario.dll"
        Dim info_dll As FileVersionInfo = FileVersionInfo.GetVersionInfo(nombreArchivo)

        TXT_Version.Text = My.Application.Info.Version.ToString()
        TXT_VersionSol.Text = info_dll.FileVersion.ToString()
        lblLugarAtencion.Text = "ADMISION URGENCIA CALAMA"
        op_regAtencion.Visible = True
        op_admisionUrg.Visible = True
        Me.SalirToolStripMenuItem.Visible = True
        Select Case usuario.obtPrivilegio
            Case "01" ' SuperUsuario --> Todos los Privilegios Funcionarios informaticos
                Me.SalasToolStripMenuItem.Visible = True
                Me.VisualizadorToolStripMenuItem.Visible = True
                Me.ReportesToolStripMenuItem.Visible = True
                Me.AyudaToolStripMenuItem.Visible = True
                'Me.CategorizaciónToolStripMenuItem.Visible = True
            Case "02" ' Administrador --> Solo encender los monitores
                Me.SalasToolStripMenuItem.Visible = False
                Me.VisualizadorToolStripMenuItem.Visible = True
                Me.ReportesToolStripMenuItem.Visible = False
                Me.AyudaToolStripMenuItem.Visible = True
            Case "03" ' Digitador --> Registra Procedimientos
                Me.VisualizadorToolStripMenuItem.Visible = False
                Me.ReportesToolStripMenuItem.Visible = False
                If (usuario.obtTipo = "") Then
                    op_regAtencion.Visible = False
                Else
                    If (usuario.obtTipo = "0001" Or usuario.obtTipo = "0002" Or usuario.obtTipo = "0003" Or usuario.obtTipo = "0010" Or usuario.obtTipo = "0008" Or usuario.obtTipo = "0009") Then
                        op_admisionUrg.Visible = False
                    End If
                End If
            Case "04" ' Digitador -Consultor --> Registra y Consulta Reportes
                Me.SalasToolStripMenuItem.Visible = True
                If (usuario.obtTipo = "") Then
                    op_regAtencion.Visible = False
                Else
                    If (usuario.obtTipo = "0001" Or usuario.obtTipo = "0010" Or usuario.obtTipo = "0008" Or usuario.obtTipo = "0009") Then
                        op_admisionUrg.Visible = False
                    End If
                End If
                Me.VisualizadorToolStripMenuItem.Visible = False
                Me.ReportesToolStripMenuItem.Visible = True
                Me.AyudaToolStripMenuItem.Visible = True
            Case "05" ' Consultor --> Solo Ve Reportes
                Me.SalasToolStripMenuItem.Visible = False
                Me.VisualizadorToolStripMenuItem.Visible = False
                Me.ReportesToolStripMenuItem.Visible = True
                Me.AyudaToolStripMenuItem.Visible = True
            Case Else
        End Select
    End Sub


    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        Dim myTime As String = ""
        Dim myState As String = " "
        Dim myHor As Integer
        Dim myMin As String
        Dim mySec As String

        With Now()
            myHor = IIf(.Hour > 12, .Hour Mod 12, .Hour)
            myState += IIf(.Hour >= 12, "p", "a") & ".m. "
            myMin = IIf(.Minute > 10, "", "0") & .Minute
            mySec = IIf(.Second > 10, "", "0") & .Second

            myTime += myHor & ":" & myMin & ":" & mySec & myState
        End With

    End Sub

    Private Sub PictureBox3_Click(sender As System.Object, e As System.EventArgs)
        cerrarSistema()
    End Sub

    Private Sub SalasToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles SalasToolStripMenuItem.Click


    End Sub
    Private Sub cerrarSistema()
        Dim Result As DialogResult = MessageBox.Show("Desea Cerrar el Sistema ?", "Proyecto", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = System.Windows.Forms.DialogResult.Yes Then
            End
        End If
    End Sub

    Private Sub PictureBox6_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub SalirToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles SalirToolStripMenuItem.Click
        cerrarSistema()
    End Sub

    Private Sub AdmisiónDeUrgenciaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles op_admisionUrg.Click
        Dim activo As Integer = controlador.obtnerUrgenciasActivas() ' ATENCION RESPIRATORIA (activa =1)
        If activo > 1 Then
            Dim objGeneraPlanilla As FRM_Recepcion = New FRM_Recepcion(controlador, edificio)
            CLS_Controlador.Abrir_Formulario(objGeneraPlanilla, False)
        Else
            If edificio = 2 Then
                Dim objGeneraPlanilla As FRM_Recepcion = New FRM_Recepcion(controlador, edificio)
                CLS_Controlador.Abrir_Formulario(objGeneraPlanilla, False)
            Else
                MessageBox.Show("¡ Por traslado de Urgencia ya no se pueden generar Daus !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                            MessageBoxDefaultButton.Button1)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub RegistroDeAtenciónToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles op_regAtencion.Click
        Dim objGeneraPlanilla As FRM_RegistroAtencion = New FRM_RegistroAtencion("", controlador, edificio) '("NUMERO DE FORMUALARIO",controlador, 2 (RESPIRATORIO))
        CLS_Controlador.Abrir_Formulario(objGeneraPlanilla, True)
        If controlador.get_Usuario Is Nothing Then
            End
        Else
            LlenarDatosMenuInicio()
        End If
    End Sub

    Private Sub PictureBox3_Click_1(sender As System.Object, e As System.EventArgs) Handles PictureBox3.Click
        cerrarSistema()
    End Sub

    Private Sub PictureBox2_Click(sender As System.Object, e As System.EventArgs) Handles PictureBox2.Click
        Dim AcercaDe As FRM_AcercaDe = New FRM_AcercaDe()
        CLS_Controlador.Abrir_Formulario(AcercaDe, False)
    End Sub

    Private Sub PictureBox1_Click(sender As System.Object, e As System.EventArgs) Handles PictureBox1.Click
        Dim ruta As String
        ruta = "\\10.6.30.143\Sistemas\Ejecutables\UrgenciaNET\Manual\Manual.pdf"
        Process.Start(ruta)
    End Sub

    Private Sub AcercaDeUrgenciaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles AcercaDeUrgenciaToolStripMenuItem.Click
        Dim AcercaDe As FRM_AcercaDe = New FRM_AcercaDe()
        CLS_Controlador.Abrir_Formulario(AcercaDe, False)
    End Sub

    Private Sub ManualToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ManualToolStripMenuItem.Click
        Dim ruta As String
        ruta = "\\10.6.30.143\Sistemas\Ejecutables\UrgenciaNET\Manual\Manual.pdf"
        Process.Start(ruta)
    End Sub

    Private Sub ImpDauToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImpDauToolStripMenuItem.Click
        Dim imprimir As FRM_ImprimirDau = New FRM_ImprimirDau(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(imprimir, False)
    End Sub

    Private Sub BuscarFoliosToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles BuscarFoliosToolStripMenuItem.Click
        Dim foliosPorPeriodo As FRM_UrgConsulta = New FRM_UrgConsulta(controlador)
        CLS_Controlador.Abrir_Formulario(foliosPorPeriodo, False)
    End Sub

    Private Sub InformesToolStripMenuItem_Click_1(sender As System.Object, e As System.EventArgs) Handles InformesToolStripMenuItem.Click
        Dim informes As FRM_OpcionesInforme = New FRM_OpcionesInforme(controlador)
        CLS_Controlador.Abrir_Formulario(informes, False)
    End Sub

    Private Sub LlamadaDemandaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles LlamadaDemandaToolStripMenuItem.Click
        Dim llamadoDemanda As FRM_LlamadoDemanda = New FRM_LlamadoDemanda(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(llamadoDemanda, False)
    End Sub

    Private Sub LlamadaPorBoxToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles LlamadaPorBoxToolStripMenuItem.Click
        Dim objGeneraPlanilla As FRM_LlamadoPacientes = New FRM_LlamadoPacientes(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(objGeneraPlanilla, False)
    End Sub

    Private Sub PacientesEsperaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles PacientesEsperaToolStripMenuItem.Click
        Dim pacientes As FRM_PacientesEsperaAtencion = New FRM_PacientesEsperaAtencion(controlador, edificio)
        CLS_Controlador.Abrir_Formulario(pacientes, False)
    End Sub

    'Private Sub GestionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GestionToolStripMenuItem.Click
    '    MsgBox("En Desarrollo")

    'End Sub

    Private Sub ImpPacientesBoxsToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImpPacientesBoxsToolStripMenuItem.Click
        controlador.levantarReporteListadoPacientesDau("RPT_ListadoPacientes.rpt", "")
    End Sub
    Private Sub InformesMaternalToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles InformesMaternalToolStripMenuItem.Click
        Dim infMaternal As FRM_InformesMaternal = New FRM_InformesMaternal(controlador)
        CLS_Controlador.Abrir_Formulario(infMaternal, False)
    End Sub

    Private Sub CategorizaciónToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CategorizaciónToolStripMenuItem.Click

        Select Case RTrim(codigoHospital)
            Case 100, 350 ' 100,350
                Dim objetoFormulario As FRM_DetCategorizacionESI = New FRM_DetCategorizacionESI(controlador, edificio)
                CLS_Controlador.Abrir_Formulario(objetoFormulario, False)
            Case 101 'Else
                Dim objCateg As FRM_Categorizacion = New FRM_Categorizacion(controlador, edificio)
                CLS_Controlador.Abrir_Formulario(objCateg, False)
        End Select
    End Sub

    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub



    Private Sub op_CambioDauURG_Click(sender As System.Object, e As System.EventArgs) Handles op_CambioDauURG.Click
        Dim correlativoDau As FRM_CambiarCorrelativoDau = New FRM_CambiarCorrelativoDau(controlador)
        CLS_Controlador.Abrir_Formulario(correlativoDau, False)
    End Sub

    Private Sub AnularAltaUrgenciasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnularAltaUrgenciasToolStripMenuItem.Click
        Dim mensaje As String

        mensaje = controlador.obtenerSupervisor(Trim(TXT_Usuario.Text))

        If mensaje = "no" Then
            MessageBox.Show("¡ No tiene permiso de Supervisor para anular egreso !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                            MessageBoxDefaultButton.Button1)
            Exit Sub
        Else
            Dim anularAlta As FRM_AnularAlta = New FRM_AnularAlta(controlador, Trim(TXT_Usuario.Text))
            CLS_Controlador.Abrir_Formulario(anularAlta, False)
        End If


    End Sub

    Private Sub ArchivarDAURechazadosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ArchivarDAURechazadosToolStripMenuItem.Click
        'Dim uploadFile As FRM_ArchivarDauRechazados = New FRM_ArchivarDauRechazados(controlador)
        'CLS_Controlador.Abrir_Formulario(uploadFile, False)
    End Sub

    Private Sub RevisarDAURechazadosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RevisarDAURechazadosToolStripMenuItem.Click
        'Dim verArchivos As FRM_ListarDausRechazados = New FRM_ListarDausRechazados(controlador)
        'CLS_Controlador.Abrir_Formulario(verArchivos, False)
    End Sub

    Private Sub TrasladoLugarURGToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrasladoLugarURGToolStripMenuItem.Click
        Dim mensaje As String

        mensaje = controlador.UsuarioPuedeRealizarTrasladoEntreUrgencias(Trim(TXT_Usuario.Text))

        If mensaje = "no" Then
            MessageBox.Show("¡ No se encuentra registrado con el rol enfermeria de Unidad de Emergencia !", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                            MessageBoxDefaultButton.Button1)
            Exit Sub
        Else
            Dim frmTraslado As FRM_TrasladoCamilla = New FRM_TrasladoCamilla(controlador, edificio)
            CLS_Controlador.Abrir_Formulario(frmTraslado, False)
        End If
    End Sub

    Private Sub CambiarPantallaAtenciónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CambiarPantallaAtenciónToolStripMenuItem.Click
        Me.Hide()
        Me.Dispose(True)
        Dim objAtencion As FRM_Atencion = New FRM_Atencion(controlador)
        CLS_Controlador.Abrir_Formulario(objAtencion, False)
    End Sub

    Private Sub PacienteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PacienteToolStripMenuItem.Click
        Dim asistente As FRM_VistaPaciente = New FRM_VistaPaciente(controlador)
        CLS_Controlador.Abrir_Formulario(asistente, False)
    End Sub
End Class