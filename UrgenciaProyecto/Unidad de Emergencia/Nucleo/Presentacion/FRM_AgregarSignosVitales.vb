Public Class FRM_AgregarSignosVitales
    Private numForm As String
    Private modo As String
    Private numero As Integer
    Private fecha As String
    Private hora As String
    Private presion As String
    Private pulso As String
    Private respiracion As String
    Private temperatura As String
    Private glasgow As String
    Private tempRectal As String
    Private hgt As String
    Private sat02 As String
    Private eva As String
    Private fio2 As String
    Private pam As String


    Private profesional As String
    Private controlador As CLS_Controlador

    Sub New(_numForm As String, _modo As String, _sigVitales As DataGridView, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        modo = _modo
        numForm = _numForm
        If _sigVitales IsNot Nothing Then
            numero = _sigVitales.CurrentRow.Cells("gr_sig_numero").Value
            fecha = _sigVitales.CurrentRow.Cells("gr_sig_fecha").Value
            hora = _sigVitales.CurrentRow.Cells("gr_sig_hora").Value
            presion = _sigVitales.CurrentRow.Cells("gr_sig_pa").Value
            pulso = _sigVitales.CurrentRow.Cells("gr_sig_fc").Value
            respiracion = _sigVitales.CurrentRow.Cells("gr_sig_fr").Value
            temperatura = _sigVitales.CurrentRow.Cells("gr_sig_t").Value
            glasgow = _sigVitales.CurrentRow.Cells("gr_sig_glasgow").Value
            fio2 = _sigVitales.CurrentRow.Cells("gr_sig_tr").Value
            hgt = _sigVitales.CurrentRow.Cells("gr_sig_hgt").Value
            sat02 = _sigVitales.CurrentRow.Cells("Sat02").Value
            eva = _sigVitales.CurrentRow.Cells("Eva").Value
            pam = _sigVitales.CurrentRow.Cells("gr_sig_pam").Value
        Else
            numero = -1
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            profesional = usuario.obtUsuario
        End If
    End Sub

    Private Sub FRM_AgregarSignosVitales_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        If modo = "add" Then
            Me.Text = "Agregar Nuevos Signos Vitales"
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            txt_fecha.Text = tiempo.getFecha
            txt_hora.Text = tiempo.getHora
        Else
            Me.Text = "Editar Signos Vitales"
            txt_fecha.Text = fecha
            txt_hora.Text = hora
            txt_pa.Text = presion
            txt_fc.Text = pulso
            txt_fr.Text = respiracion
            txt_glasgow.Text = glasgow
            txt_hgt.Text = hgt
            txt_fio2.Text = fio2
            txt_temp.Text = temperatura
            txt_sat02.Text = sat02
            txt_eva.Text = eva
            txt_pam.Text = pam
        End If

    End Sub

    Private Sub Cmd_Cerrar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Cerrar.Click
        controlador.Cerrar_Formulario(Me)
    End Sub


    Private Sub Cmd_Agregar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Agregar.Click

        If controlador.validarFecha(Trim(txt_fecha.Text)) Then
            If controlador.validarHora(Trim(txt_hora.Text)) Then
                'valida signos
                If Trim(txt_pa.Text) = "" And Trim(txt_fc.Text) = "" And Trim(txt_fr.Text) = "" _
                    And Trim(txt_temp.Text) = "" And Trim(txt_fio2.Text) = "" And Trim(txt_hgt.Text) = "" _
                    And Trim(txt_glasgow.Text) = "" And Trim(txt_pam.Text) = "" Then
                    MsgBox("No ha ingresado ningún signo vital", 16, "Signos Vitales")
                    Exit Sub
                End If

                fecha = Trim(txt_fecha.Text)
                hora = Trim(txt_hora.Text)
                presion = Trim(txt_pa.Text)
                pulso = Trim(txt_fc.Text)
                respiracion = Trim(txt_fr.Text)
                temperatura = Trim(txt_temp.Text)
                glasgow = Trim(txt_glasgow.Text)
                tempRectal = ""
                fio2 = Trim(txt_fio2.Text)
                hgt = Trim(txt_hgt.Text)
                sat02 = Trim(txt_sat02.Text)
                eva = Trim(txt_eva.Text)
                pam = Trim(txt_pam.Text)
                controlador.guardarRegistroSignosVitales(numForm, presion, pulso, respiracion, temperatura, tempRectal, hgt, glasgow,
                                                         sat02, eva, fio2, pam, numero, fecha, hora,
                                                         profesional, CLS_Registro.tipoRegistro.signosvitales)
                controlador.Cerrar_Formulario(Me)
        Else
            txt_hora.Select()
        End If
        Else
            txt_fecha.Select()
        End If
    End Sub


End Class