Public Class IconoCama

    Private colorDesocupado As Color = ColorTranslator.FromOle(RGB(0, 255, 0))
    Private colorA1 As Color = ColorTranslator.FromOle(RGB(255, 0, 0))
    Private colorA2 As Color = ColorTranslator.FromOle(RGB(255, 0, 0))
    Private colorA3 As Color = ColorTranslator.FromOle(RGB(255, 0, 0))
    Private colorB1 As Color = ColorTranslator.FromOle(RGB(128, 128, 255))
    Private colorB2 As Color = ColorTranslator.FromOle(RGB(128, 128, 255))
    Private colorB3 As Color = ColorTranslator.FromOle(RGB(128, 128, 255))
    Private colorC1 As Color = ColorTranslator.FromOle(RGB(255, 128, 255))
    Private colorC2 As Color = ColorTranslator.FromOle(RGB(255, 128, 255))
    Private colorC3 As Color = ColorTranslator.FromOle(RGB(255, 128, 255))
    Private colorD1 As Color = ColorTranslator.FromOle(RGB(255, 255, 0))
    Private colorD2 As Color = ColorTranslator.FromOle(RGB(255, 255, 0))
    Private colorD3 As Color = ColorTranslator.FromOle(RGB(255, 255, 0))
    Private colorSinCategorizar As Color = ColorTranslator.FromOle(RGB(128, 128, 128))
    Private colorForeColorSinCategorizar As Color = ColorTranslator.FromOle(RGB(5, 0, 0))
    Private colorForeColorOtros As Color = ColorTranslator.FromOle(RGB(0, 0, 0))
    Private colorForeColorCamaNumerada As Color = ColorTranslator.FromOle(RGB(7, 0, 0))

    Private cama As CLS_MapaCamaCamaDetalle

    Public Sub New(ByVal codigoCama As String)
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        cama = interfaz.getCamaDetalle(codigoCama)

        Me.setComportamiento(cama)

        Dim toolTip1 As New ToolTip()
        ' Set up the delays for the ToolTip.
        toolTip1.AutoPopDelay = 5000
        toolTip1.InitialDelay = 1000
        toolTip1.ReshowDelay = 500
        ' Force the ToolTip text to be displayed whether or not the form is active.
        toolTip1.ShowAlways = True

        ' Set up the ToolTip text for the Button and Checkbox.
        toolTip1.SetToolTip(Me, cama.descripcion + " , SEXO: " + getSexo(cama.sexo))
        toolTip1.SetToolTip(Me.lblCategorizacion, cama.descripcion + " , SEXO: " + getSexo(cama.sexo))
    End Sub

    Private Sub setComportamiento(ByVal cama As CLS_MapaCamaCamaDetalle)
        If cama.superNumerada.Equals("NO") Then
            If cama.ocupada.Equals("NO") Then
                Me.BackColor = Me.colorDesocupado
                Me.lblCategorizacion.Text = ""
            Else
                Me.colorear(cama.categoria)
                Me.lblCategorizacion.Text = cama.categoria
                If cama.categoria.Equals("SC") Then
                    Me.ForeColor = colorForeColorSinCategorizar
                    If cama.categorizacionIngreso.Equals("") Then
                        Me.lblCategorizacion.Text = ""
                    Else
                        Me.lblCategorizacion.Text = cama.categorizacionIngreso
                    End If
                Else
                    Me.ForeColor = colorForeColorOtros
                End If
            End If
        Else
            If cama.ocupada.Equals("NO") Then
                Me.BackColor = Me.colorDesocupado
                Me.lblCategorizacion.Text = ""
            Else
                Me.ForeColor = colorForeColorSinCategorizar
                If cama.categorizacionIngreso.Equals("") Then
                    Me.lblCategorizacion.Text = ""
                Else
                    Me.lblCategorizacion.Text = cama.categorizacionIngreso
                End If

                If Not cama.categoria.Equals("") Then
                    colorear(cama.categoria)
                    Me.lblCategorizacion.Text = cama.categorizacionIngreso
                    Me.ForeColor = colorForeColorCamaNumerada
                End If
            End If
        End If
    End Sub

    Private Function getSexo(ByVal sexo As String) As String
        Dim _sexo As String = ""
        Select Case sexo.Trim
            Case "F"
                _sexo = "Femenino"
            Case "M"
                _sexo = "Masculino"
            Case "A"
                _sexo = "Ambos"
        End Select
        Return _sexo
    End Function

    Private Sub colorear(ByVal categoria As String)
        Select Case categoria
            Case "A1", "A2", "A3"
                Me.BackColor = Me.colorA1
            Case "B1", "B2", "B3"
                Me.BackColor = Me.colorB1
            Case "C1", "C2", "C3"
                Me.BackColor = Me.colorC1
            Case "D1", "D2", "D3"
                Me.BackColor = Me.colorD1
            Case Else
                Me.BackColor = Me.colorSinCategorizar
        End Select
    End Sub

    Private Sub clickOnMe()
        Try
            CType(Me.ParentForm, PadreAgenda).seleccionarCama(cama.codigo)
        Catch ex As Exception
            MsgBox("Aún no implementado")
        End Try
    End Sub

    Private Sub IconoCama_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Click
        Me.clickOnMe()
    End Sub

    Private Sub lblCategorizacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblCategorizacion.Click
        Me.clickOnMe()
    End Sub
End Class
