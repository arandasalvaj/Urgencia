Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales
Public Class UC_Consentimiento
    Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
#Region "Variables"
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _interfaz As New ClsControlador
    Private ultimaPalabraEnConsentimientoInformado As String
    Private sugerenciasConsentimientoInformado As New Dictionary(Of String, String)
    Private _listaCausaConsentimientoInformado As List(Of String)

    <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Solicitario_estatico")> _
    Public Property TipoDocumento() As Integer
        Get
            Return 1
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _idActual As Integer = 0
    Public Property IdActual() As Integer
        Get
            Return _idActual
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _mereceTimbre As String
    Public Property MereceTimbre() As String
        Get
            Return _mereceTimbre
        End Get
        Set(ByVal value As String)
            _mereceTimbre = value
        End Set
    End Property

    Private _tipoAtencion As String = Nothing
    <System.ComponentModel.Description("Tipo de atenición"), System.ComponentModel.Category("Solicitario")> _
    Public Property TipoAtencion() As String
        Get
            Return _tipoAtencion
        End Get
        Set(ByVal value As String)
            _tipoAtencion = value
        End Set
    End Property

    Private _referenciaEpisodio As String = Nothing
    <System.ComponentModel.Description("Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia"), System.ComponentModel.Category("Solicitario")> _
    Public Property ReferenciaEpisodio() As String
        Get
            Return _referenciaEpisodio
        End Get
        Set(ByVal value As String)
            _referenciaEpisodio = value
        End Set
    End Property

    Private _tipoServicio As String = ""
    <System.ComponentModel.Description("Indica si el Servicio lo rescata de SER_Servicios (1) o de SER_Especiali (2)"), System.ComponentModel.Category("Solicitario")> _
    Public Property TipoServicio() As String
        Get
            Return _tipoServicio
        End Get
        Set(ByVal value As String)
            _tipoServicio = value
        End Set
    End Property

    Private _servicio As String
    <System.ComponentModel.Description("Servicio o Especialidad donde se encuentra el paciente"), System.ComponentModel.Category("Solicitario")> _
    Public Property Servicio() As String
        Get
            Return _servicio
        End Get
        Set(ByVal value As String)
            _servicio = value
        End Set
    End Property

    Private _cama As String
    <System.ComponentModel.Description("Cama o Camilla donde se encuentra el paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property Cama() As String
        Get
            Return _cama
        End Get
        Set(ByVal value As String)
            _cama = value
        End Set
    End Property

    Private _numeroPaciente As Double
    <System.ComponentModel.Description("Ide del Paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property NumeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    Private _fechaAtencion As Date
    <System.ComponentModel.Description("Fecha de la solicitud actual."), System.ComponentModel.Category("Solicitario")> _
    Public Property FechaAtencion() As Date
        Get
            Return _fechaAtencion
        End Get
        Set(ByVal value As Date)
            _fechaAtencion = value
        End Set
    End Property

    <System.ComponentModel.Description("Diagnostico del paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property Diagnostico() As String
        Get
            Return txtCI_Diagnostico.Text
        End Get
        Set(ByVal value As String)
            txtCI_Diagnostico.Text = value
        End Set
    End Property

    <System.ComponentModel.Description("Acción de cargar el UC."), System.ComponentModel.Category("Acciones")> _
    Public Property GatilloInicial() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If value Then
                IntentarConectar()
                CargarData()
                limpiarFormulario()
                CargarIndice()
            End If
        End Set
    End Property

    <System.ComponentModel.Description("Gatilla la conexión a la base de datos."), System.ComponentModel.Category("Acciones")> _
    Public Property GatillaConexionBaseDatos() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If value Then
                IntentarConectar()
            End If
        End Set
    End Property
#End Region

#Region "variables de conexion"
    Private _usuario As String
    <System.ComponentModel.Description("Usuario de Base de Datos"), System.ComponentModel.Category("Conexión")> _
    Public Property Usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
        End Set
    End Property

    Private _password As String
    <System.ComponentModel.Description("Contraseña del Usuario"), System.ComponentModel.Category("Conexión")> _
    Public Property Password() As String
        Get
            Return _password
        End Get
        Set(ByVal value As String)
            _password = value
        End Set
    End Property

    Private _servidor As String
    <System.ComponentModel.Description("Base de datos a Conectar"), System.ComponentModel.Category("Conexión")> _
    Public Property Servidor() As String
        Get
            Return _servidor
        End Get
        Set(ByVal value As String)
            _servidor = value
        End Set
    End Property

    <System.ComponentModel.Description("Indica si estas haciendo pruebas en el controlador"), System.ComponentModel.Category("Accesibilidad")> _
    Public Property Debug() As Boolean
        Get
            Return pbDebug.Visible
        End Get
        Set(ByVal value As Boolean)
            pbDebug.Visible = value
        End Set
    End Property
#End Region

    Private Sub op_representante_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles op_representante.CheckedChanged
        grb_Representante.Enabled = op_representante.Checked
        op_Menor18.Checked = False
        op_CapMentalReducida.Checked = False
        op_CompromisoConciencia.Checked = False


        txt_nombreRep.Text = ""
        txt_apellPatRep.Text = ""
        txt_apellMatRep.Text = ""
        txt_rutRep.Text = ""
        txtRelacionPac.Text = ""
    End Sub

    Private Sub chk_UrgVital_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_UrgVital.CheckedChanged
        grb_Consentimiento.Enabled = Not chk_UrgVital.Checked
        grb_Firma.Enabled = Not chk_UrgVital.Checked
        grb_Representante.Enabled = Not chk_UrgVital.Checked

        txt_TestigoUrgVital.Enabled = chk_UrgVital.Checked
        txt_RutTestigoUrgVital.Enabled = chk_UrgVital.Checked

        txt_TestigoUrgVital.Text = ""
        txt_RutTestigoUrgVital.Text = ""
    End Sub

    Private Sub IntentarConectar()
        Try
            If _interfaz.Conectar(Usuario, Password, Servidor) Then
                pbDebug.Image = iconos.Images("debug_ok")
            Else
                pbDebug.Image = iconos.Images("debug_no_ok")
            End If
        Catch ex As Exception
            pbDebug.Image = iconos.Images("debug_no_ok")
        End Try
    End Sub

    Private Sub limpiarFormulario()
        txtCausaConsentimiento.Text = ""
        op_paciente.Checked = True
        op_representante.Checked = False
        txtCI_Diagnostico.Text = ""

        op_Menor18.Checked = False
        op_CapMentalReducida.Checked = False
        op_CompromisoConciencia.Checked = False


        txt_nombreRep.Text = ""
        txt_apellPatRep.Text = ""
        txt_apellMatRep.Text = ""
        txt_rutRep.Text = ""
        txtRelacionPac.Text = ""

        chk_UrgVital.Checked = False
        txt_TestigoUrgVital.Text = ""
        txt_RutTestigoUrgVital.Text = ""

        chk_AceptaConsentimiento.Checked = False
        chk_RechazaConsentimiento.Checked = False

        chk_AceptaRevocacion.Checked = False
        chk_RechazaRevocacion.Checked = False
    End Sub

    Public Sub CargarData()
        Me.sugerenciasConsentimientoInformado = _interfaz.getAbreviaturas
        _listaCausaConsentimientoInformado = _interfaz.getCausaConsentimientoInformado(Usuario)
    End Sub

    Private Sub cargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "7", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "7", NumeroPaciente, 1)
            End If
        Catch ex As Exception
        End Try

        If indiceIdSolicitud Is Nothing Then
            indiceIdSolicitud = New List(Of String)
        End If

        indiceIdSolicitud.Add("0")

        BindingSource1 = New BindingSource(indiceIdSolicitud, Nothing)
        BindingNavigator1.BindingSource = Nothing
        BindingNavigator1.BindingSource = BindingSource1
        BindingNavigatorMoveLastItem.PerformClick()
    End Sub

    Private Sub pib_GrabarConsInf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_GrabarConsInf.Click
        Dim causaRep As Integer = 0
        Dim quienFirma As String = ""

        If op_Menor18.Checked Then causaRep = 1
        If op_CapMentalReducida.Checked Then causaRep = 2
        If op_CompromisoConciencia.Checked Then causaRep = 3
        If op_representante.Checked Then
            quienFirma = "R"
        End If
        If op_paciente.Checked Then
            quienFirma = "P"
        End If
        Dim aGrabar As New ClsSolicitudDeApoyo(7, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        Dim consentimiento As New CLS_ConsentimientoInformado(nuevoId, 0, txtCausaConsentimiento.Text, txtCI_Diagnostico.Text, quienFirma, causaRep, txt_nombreRep.Text, txt_apellPatRep.Text, txt_apellMatRep.Text, txt_rutRep.Text, txtRelacionPac.Text, chk_UrgVital.Checked, txt_RutTestigoUrgVital.Text, txt_TestigoUrgVital.Text, chk_AceptaConsentimiento.Checked, chk_RechazaConsentimiento.Checked, chk_AceptaRevocacion.Checked, chk_RechazaRevocacion.Checked)
        _interfaz.grabarConsentimientoInformado(consentimiento)
        cargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub BindingSource1_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.PositionChanged
        Dim idSolicitud As String = BindingSource1.Current
        If (idSolicitud = 0) Then
            limpiarFormulario()
        Else
            Dim consentimiento As CLS_ConsentimientoInformado = _interfaz.getConsentimientoInformado(idSolicitud)
            llenarFormulario(consentimiento)
        End If
    End Sub

    Private Sub pib_imprimirExamenRayo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_ImprimirConsInf.Click
        Dim idSolicitud As String = BindingSource1.Current
        If (idSolicitud = 0) Then
            MsgBox("Aún no realiza registro, debe hacerlo antes de imprimir", MsgBoxStyle.OkOnly, "SICLOPE")
        Else
            Dim evento As New CLS_EventoImprimir(idSolicitud, 7, Me.NumeroPaciente)
            RaiseEvent Imprimir(Me, evento)
        End If
    End Sub

    Public Sub llenarFormulario(ByVal consentimiento As CLS_ConsentimientoInformado)
        txtCausaConsentimiento.Text = consentimiento.intervencionProced
        txtCI_Diagnostico.Text = consentimiento.diagnostico

        Select Case consentimiento.quienFirma
            Case "R"
                op_representante.Checked = True
            Case "P"
                op_paciente.Checked = True
        End Select

        Select Case consentimiento.causaReqRepresent
            Case 1
                op_Menor18.Checked = True
            Case 2
                op_CapMentalReducida.Checked = True
            Case 3
                op_CompromisoConciencia.Checked = True
        End Select

        txt_nombreRep.Text = consentimiento.nombreRep
        txt_apellPatRep.Text = consentimiento.apellPaternoRep
        txt_apellMatRep.Text = consentimiento.apellMaternoRep
        txt_rutRep.Text = consentimiento.rutRep
        txtRelacionPac.Text = consentimiento.relacionPacRep

        chk_UrgVital.Checked = consentimiento.urgenciaVital

        txt_TestigoUrgVital.Text = consentimiento.nombreTestigoUrgVit
        txt_RutTestigoUrgVital.Text = consentimiento.rutTestigoUrgVit

        chk_AceptaConsentimiento.Checked = consentimiento.aceptaProc
        chk_RechazaConsentimiento.Checked = consentimiento.rechazaProc

        chk_AceptaRevocacion.Checked = consentimiento.revocacionAcepta
        chk_RechazaRevocacion.Checked = consentimiento.revocacionRechaza
    End Sub

    Private Sub chk_AceptaConsentimiento_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_AceptaConsentimiento.CheckedChanged
        If (chk_AceptaConsentimiento.Checked) Then
            chk_RechazaConsentimiento.Checked = False
        End If
    End Sub

    Private Sub chk_RechazaConsentimiento_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_RechazaConsentimiento.CheckedChanged
        If (chk_RechazaConsentimiento.Checked) Then
            chk_AceptaConsentimiento.Checked = False
        End If
    End Sub

    Private Sub chk_AceptaRevocacion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_AceptaRevocacion.CheckedChanged
        If (chk_AceptaRevocacion.Checked) Then
            chk_RechazaRevocacion.Checked = False
        End If
    End Sub

    Private Sub chk_RechazaRevocacion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_RechazaRevocacion.CheckedChanged
        If (chk_RechazaRevocacion.Checked) Then
            chk_AceptaRevocacion.Checked = False
        End If
    End Sub

    Private Sub txtCausaConsentimiento_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCausaConsentimiento.Enter
        pnlSugerido.Visible = True
    End Sub

    Private Sub txtCausaConsentimiento_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCausaConsentimiento.Leave
        If Not dgvProcedimientoConsentimiento.Focused Then
            pnlSugerido.Visible = False
        End If
        If Not Me.lblSugerencia.Text.Equals("") Then
            Dim largoString As Integer = Me.txtCausaConsentimiento.Text.Split(" ").Last.Split(vbCrLf).Last.Length
            Dim comodin As String = ""
            Try
                If Me.txtCausaConsentimiento.Text(Me.txtCausaConsentimiento.Text.Length - largoString) = vbLf Then
                    comodin = vbCrLf
                End If
            Catch ex As Exception

            End Try
            Me.txtCausaConsentimiento.Text.Substring(0, Me.txtCausaConsentimiento.Text.Length - largoString)
            Me.txtCausaConsentimiento.Text = Me.txtCausaConsentimiento.Text.Substring(0, Me.txtCausaConsentimiento.Text.Length - largoString) + comodin + Me.lblSugerencia.Text
            Me.lblSugerencia.Text = ""
        End If
    End Sub

    Private Sub txtCausaConsentimiento_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCausaConsentimiento.KeyUp
        Me.dgvProcedimientoConsentimiento.Rows.Clear()

        Dim nuevoTexto As String = Nothing
        Dim buscaRelleno As Boolean = True

        For Each posibleValor As String In _listaCausaConsentimientoInformado
            If buscaRelleno Then
                If posibleValor.StartsWith(txtCausaConsentimiento.Text) And Not txtCausaConsentimiento.Text.Trim.Equals("") Then
                    nuevoTexto = posibleValor
                    buscaRelleno = False
                End If
            End If
            If posibleValor.Contains(txtCausaConsentimiento.Text) Then
                dgvProcedimientoConsentimiento.Rows.Add(posibleValor)
            End If
        Next

        If e.KeyCode = Keys.Space And Me.ultimaPalabraEnConsentimientoInformado <> "" Then
            Try
                Dim inicio As Integer = Me.txtCausaConsentimiento.SelectionStart - (Me.ultimaPalabraEnConsentimientoInformado.Length + 1)
                Dim largoCambio As Integer = Me.ultimaPalabraEnConsentimientoInformado.Length
                Dim stringParte1 As String = Me.txtCausaConsentimiento.Text.Substring(0, inicio)
                Dim stringParte2 As String = Me.txtCausaConsentimiento.Text.Substring(inicio + largoCambio)
                Dim comodin As String = " "
                Dim comodin2 As String = " "
                Try
                    If Me.txtCausaConsentimiento.Text(inicio - 1) = vbLf Then
                        comodin = vbCrLf
                    End If
                    If Me.txtCausaConsentimiento.Text(inicio + largoCambio + 1) = vbCr Then
                        comodin2 = " " + vbCrLf
                    End If
                Catch ex As Exception

                End Try

                Me.txtCausaConsentimiento.Text = LTrim((stringParte1.Trim + comodin + sugerenciasConsentimientoInformado(ultimaPalabraEnConsentimientoInformado) + comodin2 + stringParte2.Trim))
                If comodin.Equals(vbCrLf) Then
                    Me.txtCausaConsentimiento.SelectionStart = stringParte1.Trim.Length + sugerenciasConsentimientoInformado(ultimaPalabraEnConsentimientoInformado).Trim.Length + 3
                Else
                    Me.txtCausaConsentimiento.SelectionStart = stringParte1.Trim.Length + sugerenciasConsentimientoInformado(ultimaPalabraEnConsentimientoInformado).Trim.Length + 2
                End If
                Me.ultimaPalabraEnConsentimientoInformado = ""
            Catch ex As Exception

            End Try
        End If

        If e.KeyCode = Keys.Enter And Me.ultimaPalabraEnConsentimientoInformado <> "" Then
            Try
                Dim inicio As Integer = Me.txtCausaConsentimiento.SelectionStart - (Me.ultimaPalabraEnConsentimientoInformado.Length + 2)
                Dim largoCambio As Integer = Me.ultimaPalabraEnConsentimientoInformado.Length + 2
                Dim stringParte1 As String = Me.txtCausaConsentimiento.Text.Substring(0, inicio)
                Dim stringParte2 As String = Me.txtCausaConsentimiento.Text.Substring(inicio + largoCambio)
                Dim comodin As String = " "
                Try
                    If Me.txtCausaConsentimiento.Text(inicio - 1) = vbLf Then
                        comodin = vbCrLf
                    End If
                Catch ex As Exception

                End Try
                Me.txtCausaConsentimiento.Text = LTrim((stringParte1.Trim + comodin + sugerenciasConsentimientoInformado(ultimaPalabraEnConsentimientoInformado) + vbCrLf + stringParte2.Trim))
                Me.txtCausaConsentimiento.SelectionStart = Me.txtCausaConsentimiento.Text.Length + 2

                Me.ultimaPalabraEnConsentimientoInformado = ""
            Catch ex As Exception

            End Try
        End If

        Me.ultimaPalabraEnConsentimientoInformado = ""
        If e.KeyCode = Keys.Escape Then
            Me.lblSugerencia.Text = ""
            Me.ultimaPalabraEnConsentimientoInformado = ""
        Else
            Dim ubicacionCursor As Integer = Me.txtCausaConsentimiento.SelectionStart
            Dim cadenaHastaElCursor As String = Me.txtCausaConsentimiento.Text.Substring(0, ubicacionCursor)
            Dim ultimoEspacio As Integer = cadenaHastaElCursor.LastIndexOf(" ")
            If ultimoEspacio < cadenaHastaElCursor.LastIndexOf(vbCrLf) Then
                ultimoEspacio = cadenaHastaElCursor.LastIndexOf(vbCrLf)
            End If
            'Dim ultimoEspacio As Integer = Me.txtCausaConsentimiento.Text.LastIndexOf(" ")
            Dim ultimaPalabra As String = ""
            If ultimoEspacio > -1 Then
                ultimaPalabra = cadenaHastaElCursor.Substring(ultimoEspacio).Trim
            Else
                Try
                    If cadenaHastaElCursor.Last() = " " Then
                        ultimaPalabra = ""
                    Else
                        ultimaPalabra = cadenaHastaElCursor.Trim
                    End If
                Catch ex As Exception
                    ultimaPalabra = ""
                End Try
            End If
            If Not ultimaPalabra.Equals("") Then
                Try
                    Me.lblSugerencia.Text = sugerenciasConsentimientoInformado(ultimaPalabra)
                    Me.ultimaPalabraEnConsentimientoInformado = ultimaPalabra
                Catch ex As Exception
                    Me.lblSugerencia.Text = ""
                End Try
            Else
                Me.lblSugerencia.Text = ""
            End If
        End If

        If nuevoTexto IsNot Nothing And _
                e.KeyCode <> Keys.Back And _
                e.KeyCode <> Keys.Up And _
                e.KeyCode <> Keys.Down And _
                e.KeyCode <> Keys.Left And _
                e.KeyCode <> Keys.Right And _
                e.KeyCode <> Keys.Shift And _
                e.KeyCode <> Keys.Delete And _
                e.KeyCode <> Keys.ShiftKey _
        Then
            Me.lblSugerencia.Text = ""
            Me.ultimaPalabraEnConsentimientoInformado = ""
            Dim largoSeleccion As Integer = nuevoTexto.Length - txtCausaConsentimiento.Text.Length
            Dim inicioSeleccion As Integer = txtCausaConsentimiento.Text.Length
            If inicioSeleccion > 0 And largoSeleccion > 0 Then
                txtCausaConsentimiento.Text = nuevoTexto
                txtCausaConsentimiento.Select(inicioSeleccion, largoSeleccion)
                txtCausaConsentimiento.Refresh()
            End If
        End If
    End Sub

    Private Sub dgvProcedimientoConsentimiento_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvProcedimientoConsentimiento.CellClick
        Try
            Me.txtCausaConsentimiento.Text = dgvProcedimientoConsentimiento.SelectedCells(0).Value
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pnlSugerido_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pnlSugerido.VisibleChanged
        If pnlSugerido.Visible Then
            dgvProcedimientoConsentimiento.Rows.Clear()
            For Each posibleValor As String In _listaCausaConsentimientoInformado
                If posibleValor.Contains(txtCausaConsentimiento.Text) Then
                    dgvProcedimientoConsentimiento.Rows.Add(posibleValor)
                End If
            Next
        End If
    End Sub

    Private Sub dgvProcedimientoConsentimiento_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgvProcedimientoConsentimiento.Leave
        If Not txtCausaConsentimiento.Focused Then
            pnlSugerido.Visible = False
        End If
    End Sub
End Class
