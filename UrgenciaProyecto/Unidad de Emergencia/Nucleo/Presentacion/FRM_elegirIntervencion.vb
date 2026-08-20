Public Class FRM_ElegirIntervencion

    Private ReadOnly frmRegistroAtencion As FRM_RegistroAtencion
    Private controlador As CLS_Controlador
    Private numForm As String
    Sub New(_frmRegistroAtencion As FRM_RegistroAtencion, _controlador As CLS_Controlador, _numForm As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        frmRegistroAtencion = _frmRegistroAtencion
        controlador = _controlador
        numForm = _numForm
    End Sub
    Private Sub btnIntervencionEnfermeria_Click(sender As Object, e As EventArgs) Handles btnIntervencionEnfermeria.Click
        If frmRegistroAtencion.tieneEgreso = "S" Then
            Return
        Else
            If numForm <> "" Then
                Dim frmIntervencionEnfermeria = New FRM_IntervencionEnfermeria(numForm, controlador, Me.frmRegistroAtencion, Me)
                CLS_Controlador.Abrir_Formulario(CType(frmIntervencionEnfermeria, Form), CBool(True))
            Else
                MsgBox("Debe seleccionar a un paciente")
            End If
        End If
    End Sub

    Private Sub btnIntervencionTecnicoParamedico_Click(sender As Object, e As EventArgs) Handles btnIntervencionTecnicoParamedico.Click
        If frmRegistroAtencion.tieneEgreso = "S" Then
            Return
        Else
            If numForm <> "" Then
                Dim frmIntervecnionTecnicoParamedico = New FRM_IntervencionTecnicoParamedico(numForm, controlador, frmRegistroAtencion, Me)
                CLS_Controlador.Abrir_Formulario(CType(frmIntervecnionTecnicoParamedico, Form), CBool(True))
            Else
                MsgBox("Debe seleccionar a un paciente")
            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Dispose()
    End Sub

    Private Sub FRM_ElegirIntervencion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class