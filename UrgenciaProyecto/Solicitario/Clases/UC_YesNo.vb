Public Class UC_YesNo
    Public Sub clean()
        rbNo.Checked = False
        rbSi.Checked = False
    End Sub

    Public Function value() As Integer?
        If rbSi.Checked Then
            Return True
        ElseIf rbNo.Checked Then
            Return False
        Else
            Return Nothing
        End If
    End Function

    <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Diseño")> _
    Public Overrides Property text() As String
        Get
            Return Me.gbSiNo.Text
        End Get
        Set(ByVal value As String)
            Me.gbSiNo.Text = value
        End Set
    End Property
End Class
