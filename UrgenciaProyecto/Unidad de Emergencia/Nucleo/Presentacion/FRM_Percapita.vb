Public Class FRM_Percapita
    Private numPaciente As Integer
    Private percapita As String
    Private procedencia As String
    Private detProc As String
    Private controlador As CLS_Controlador
    Public nombrePercapita As String
    Public graboBien As String

    Sub New(_numPaciente As Integer, _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numPaciente = _numPaciente
        controlador = _controlador
    End Sub
    Private Sub FRM_Percapita_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        OpS.Checked = True
        OpN.Checked = False
        OpN.Enabled = False


        Dim param As List(Of String) = New List(Of String)
        param.Add("01")
        controlador.LlenarCombo(CLS_Combo.tipoCombo.consultorios, param, CConsultorio)
        Dim res_percapita As Hashtable = controlador.ATAPAC_RecuperaPercapita_Exec(numPaciente)
        If res_percapita.Count > 0 Then
            percapita = res_percapita.Item("PAC_PAC_Percapita")
            procedencia = res_percapita.Item("PAC_PAC_Procedencia")
            detProc = res_percapita.Item("PAC_PAC_DetProc")
            If percapita = "S" Then
                OpS.Checked = True
                CConsultorio.SelectedValue = detProc
                'Call DecodeConsultorio(DetProc)
            Else
                OpN.Checked = True
            End If
        Else
            OpS.Checked = True
        End If
    End Sub

    Private Sub CancelButton_Click(sender As System.Object, e As System.EventArgs) Handles CancelarButton.Click
        Me.Dispose()
    End Sub


    Private Sub OpS_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles OpS.CheckedChanged
        If OpS.Checked = True Then
            LbConsultorio.Visible = True
            CConsultorio.Visible = True
            Try
                percapita = "S"
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub OpN_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles OpN.CheckedChanged
        If OpN.Checked = True Then
            LbConsultorio.Visible = False
            CConsultorio.Visible = False
            Try
                percapita = "N"
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub OKButton_Click(sender As System.Object, e As System.EventArgs) Handles OKButton.Click
        procedencia = "01" 'consultorio

        If percapita = "N" Then
            procedencia = "02" 'hospital
            detProc = "025"    'antofagasta
        ElseIf detProc = "" Then
            procedencia = "02" 'hospital
            detProc = "025"    'antofagasta
        Else
            detProc = CConsultorio.SelectedValue
            nombrePercapita = CConsultorio.Text
        End If

        Call GrabarPercapita()
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub GrabarPercapita()
        graboBien = controlador.GrabarPercapita(numPaciente, percapita, procedencia, detProc)
        If graboBien = "NO" Then
            MessageBox.Show("No se pudo grabar percápita...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
        ElseIf graboBien = "" Then
            MessageBox.Show("Debe ingresar Percápita", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
        Else
            Me.Dispose()
        End If

    End Sub

    Private Sub CConsultorio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CConsultorio.SelectedIndexChanged
        Try
            If CConsultorio.SelectedIndex = -1 Then
                Exit Sub
            End If
            detProc = CConsultorio.SelectedValue
        Catch ex As Exception

        End Try
    End Sub
End Class