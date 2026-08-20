Public Class FRM_CambiarCorrelativoDau
    Private controlador As CLS_Controlador

    Sub New(_controlador As CLS_Controlador)
        InitializeComponent()
        controlador = _controlador

    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub btn_grIngreso_Click(sender As System.Object, e As System.EventArgs) Handles btn_grIngreso.Click
        Dim resultado As String = controlador.generarCorrelativoDAU(RPA_FOR_NumerFormu.Text)

        Select Case resultado
            Case "00"
                MsgBox("No se ha acutalizado el correlativo DAU", vbCritical)
                Exit Sub
            Case "01"
                MsgBox("Número del correlativo es inferior al vigente", vbCritical)
                Exit Sub
            Case "02", "03"
                MsgBox("Correlativo DAU actualizado", vbInformation, "Grabación Correlativo DAU")
            Case Else
                MsgBox("No se ha acutalizado el correlativo DAU", vbCritical)
                Exit Sub
        End Select

    End Sub

    Private Sub FRM_CambiarCorrelativoDau_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim correlativo As String

        correlativo = controlador.obtenerCorrelaYearMesDia()

        RPA_FOR_NumerFormu.Text = Trim(correlativo)
    End Sub
End Class