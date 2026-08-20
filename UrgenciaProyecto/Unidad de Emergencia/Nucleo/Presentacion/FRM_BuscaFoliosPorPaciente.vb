Public Class FRM_BuscaFoliosPorPaciente
    Public WithEvents msg As Comunicacion.CMensaje   'Esto en los dos ejecutables
    Private numPaciente As Integer
    Public numForm As String
    Private controlador As CLS_Controlador
    Private ruta_ejecutable As String

    Sub New(_numPaciente As Integer, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        controlador = _controlador
    End Sub
    Private Sub FRM_BuscaFoliosPorPaciente_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim paciente As CLS_Paciente = controlador.buscaPacientePorNumPac(numPaciente)
        If paciente IsNot Nothing Then
            If paciente.obtNumPaciente <> 0 Then
                numPaciente = paciente.obtNumPaciente
                PAC_PAC_Rut.Text = paciente.obtRut
                PAC_PAC_Nombre.Text = paciente.obtNombre
                PAC_PAC_ApellPater.Text = paciente.obtApPaterno
                PAC_PAC_ApellMater.Text = paciente.obtApMaterno
                PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
                Call LlenaGrillaDauPaciente()
                Call coloresGrillaPorEstado()
            End If
        End If
        BuscarRutaIndicePaciente()

    End Sub
    Private Sub BuscarRutaIndicePaciente()
        ruta_ejecutable = controlador.ObtrutaIndPac()
    End Sub
    Private Sub LlenaGrillaDauPaciente()
        Dim cargando As FRM_Cargando = New FRM_Cargando
        cargando.Show()
        GroupBox3.Enabled = False
        llenaGrilla()
        If GridNomina.Rows.Count = 0 Then
            MsgBox("No se encontraron folios...")
        End If
        cargando.Dispose()
        GroupBox3.Enabled = True
    End Sub

    Private Sub llenaGrilla()
        Dim lista As List(Of Hashtable)
        lista = controlador.buscaFoliosPaciente(numPaciente)
        GridNomina.DataSource = Nothing
        GridNomina.Rows.Clear()
        If lista IsNot Nothing Then
            For i = 0 To lista.Count - 1
                Dim listado As Hashtable = lista.Item(i)
                GridNomina.Rows.Add()
                GridNomina.Item("buscadau_f", i).Value = ""
                GridNomina.Item("buscadau_dau", i).Value = listado.Item("numerFormu")
                GridNomina.Item("buscadau_vigencia", i).Value = listado.Item("vigencia")
                GridNomina.Item("buscardau_fecha", i).Value = listado.Item("fechaDigit")
                GridNomina.Item("buscardau_tipoatencion", i).Value = listado.Item("tipoAtencion")
                GridNomina.Item("buscardau_valor", i).Value = listado.Item("valor")
            Next
            GridNomina.ClearSelection()
        End If
    End Sub

    Private Sub ClickGridNomina()
        ' Desmarcar todos
        Dim n_filas As Integer = GridNomina.RowCount
        For i = 0 To n_filas - 1
            GridNomina.Rows(i).DefaultCellStyle.BackColor = Color.White
            GridNomina.Rows(i).Cells(0).Value = ""
        Next

        GridNomina.CurrentRow.Cells(0).Value = "S"
        GridNomina.CurrentRow.DefaultCellStyle.BackColor = Color.Aqua
        numForm = (Convert.ToString(GridNomina.CurrentRow.Cells(1).Value))
    End Sub
    Private Sub coloresGrillaPorEstado()
        For i = 0 To GridNomina.Rows.Count - 1
            Select Case GridNomina.Rows(i).Cells("buscadau_vigencia").Value
                Case "N"
                    GridNomina.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case Else
                    GridNomina.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
            End Select
        Next
    End Sub


    Private Sub Cmd_Paciente_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Paciente.Click
        Dim cargando As FRM_Cargando = New FRM_Cargando
        cargando.Show()
        GroupBox3.Enabled = False
        Dim programa As String
        msg = New Comunicacion.CMensaje
        'programa = "\\10.6.30.143\Sistemas\Ejecutables\Paciente\Pac.exe"

        programa = ruta_ejecutable

        Dim objProcess As System.Diagnostics.Process = New System.Diagnostics.Process()
        Dim output As String = 0
        Try
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            objProcess.StartInfo.FileName = programa
            objProcess.StartInfo.Arguments = " " & usuario.obtUsuario & "#" & usuario.obtContraseña & "#" & usuario.obtServidor & "#" & UCase(Trim(PAC_PAC_Nombre.Text)) & _
                "#" & UCase(Trim(PAC_PAC_ApellPater.Text)) & "#" & UCase(Trim(PAC_PAC_ApellMater.Text)) & "#" & Str(numPaciente) & "#"
            objProcess.StartInfo.RedirectStandardInput = True
            objProcess.StartInfo.UseShellExecute = False
            objProcess.StartInfo.CreateNoWindow = True
            objProcess.Start()
            objProcess.WaitForExit()
            objProcess.Close()

        Catch
            MessageBox.Show("Could not start process ", "Error")
        End Try

        If numPaciente <> 0 Then
            Dim paciente As CLS_Paciente = controlador.buscaPacientePorNumPac(numPaciente)
            PAC_PAC_Nombre.Text = paciente.obtNombre
            PAC_PAC_ApellPater.Text = paciente.obtApPaterno
            PAC_PAC_ApellMater.Text = paciente.obtApMaterno
            PAC_PAC_Rut.Text = paciente.obtRut
            PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
            llenaGrilla()
        End If

        cargando.Dispose()
        GroupBox3.Enabled = True
    End Sub

    Private Sub msg_ComunicacionChange() Handles msg.ComunicacionChange
        If Not numPaciente = msg.Comunicacion Then
            numPaciente = msg.Comunicacion
        End If
    End Sub

    Private Sub PAC_PAC_Nombre_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_Nombre.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub PAC_PAC_ApellPater_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_ApellPater.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub PAC_PAC_ApellMater_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_ApellMater.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        numPaciente = 0
        PAC_PAC_Rut.Text = ""
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_ApellPater.Text = ""
        PAC_PAC_ApellMater.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        GridNomina.DataSource = Nothing
        GridNomina.Rows.Clear()
    End Sub

    Private Sub PAC_PAC_Rut_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_Rut.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            PAC_PAC_Rut.Text = controlador.agregaCeros(PAC_PAC_Rut.Text)
            If LTrim(PAC_PAC_Rut.Text) <> "" Then
                Dim rut As String = PAC_PAC_Rut.Text
                If controlador.verificarRut(rut) Then
                    rut = controlador.completaRut(rut)
                    Call buscarRut(rut)
                    If numPaciente <> 0 Then
                        llenaGrilla()
                    Else
                        MsgBox("Paciente no se encuentra ingresado en nuestra Base de Datos.", MsgBoxStyle.Critical)
                        Exit Sub
                    End If
                Else
                    MsgBox("Rut Incorrecto", vbInformation + vbOKOnly, "Sistema de Urgencia")
                    PAC_PAC_Rut.Select()
                End If
            End If
        End If
    End Sub

    Private Sub buscarRut(rut As String)
        Dim paciente As CLS_Paciente = controlador.buscaPacientePorRut(rut)
        numPaciente = paciente.obtNumPaciente
        PAC_PAC_ApellPater.Text = paciente.obtApPaterno
        PAC_PAC_ApellMater.Text = paciente.obtApMaterno
        PAC_PAC_Nombre.Text = paciente.obtNombre
        PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub Cmd_Aceptar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Aceptar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub PAC_CAR_NumerFicha_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_CAR_NumerFicha.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            ' 1) Limpiar espacios y validar longitud máxima
            Dim texto = PAC_CAR_NumerFicha.Text.Trim()
            If texto.Length > 9 Then
                MsgBox("El número de ficha es demasiado grande.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' 2) Intentar parsear a Integer
            Dim nFicha As Integer
            If Not Integer.TryParse(texto, nFicha) Then
                MsgBox("El número de ficha no es un número válido.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' 3) Si llegamos aquí, nFicha es seguro de usar
            Cmd_Limpiar_Click(e, e)
            PAC_CAR_NumerFicha.Text = nFicha.ToString()

            ' 4) Resto de tu lógica original
            If PAC_CAR_NumerFicha.Text <> "" Then
                Dim paciente As CLS_Paciente = controlador.buscaPacientePorNumFicha(nFicha)
                numPaciente = paciente.obtNumPaciente
                If numPaciente <> 0 Then
                    PAC_PAC_Rut.Text = paciente.obtRut
                    PAC_PAC_ApellPater.Text = paciente.obtApPaterno
                    PAC_PAC_ApellMater.Text = paciente.obtApMaterno
                    PAC_PAC_Nombre.Text = paciente.obtNombre
                    PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
                    llenaGrilla()
                End If
            End If

        End If
    End Sub

    Private Sub GridNomina_CellContentClick1(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GridNomina.CellContentClick
        ClickGridNomina()
    End Sub

    Private Sub GridNomina_DoubleClick1(sender As Object, e As System.EventArgs) Handles GridNomina.DoubleClick
        ClickGridNomina()
        Me.Dispose()
    End Sub


End Class