Imports VB = Microsoft.VisualBasic

Public Class FRM_Conexion
    Inherits System.Windows.Forms.Form
    Private controlador As CLS_Controlador
    Private Sub FRM_Conexion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        controlador = New CLS_Controlador
        controlador.Llenar_ComboServidores(Me.CMB_Servidor)

        lb_version.Text = "Version : " & My.Application.Info.Version.ToString()
    End Sub
    Private Sub BT_Cancelar_Click(sender As System.Object, e As System.EventArgs) Handles BT_Cancelar.Click
        Call controlador.Terminar_Aplicacion(Me)
    End Sub
    Private Sub BT_Aceptar_Click(sender As System.Object, e As System.EventArgs) Handles BT_Aceptar.Click
        Dim usuario As CLS_Usuario = controlador.autentificarUsuario(Me.TX_Usuario.Text, Me.TX_Contraseña.Text, Me.CMB_Servidor.Text)
        If usuario IsNot Nothing Then
            If usuario.obtEstaVigente = "si" Then
                If usuario.obtPrivilegio <> "" Then
                    controlador.Cerrar_Formulario(Me)
                    VentanaPresentacion()
                    ConexionesFtp = controlador.DescubrirConexionesFtp()
                Else
                    MessageBox.Show("Usted no posee privilegios para ingresar al sistema, pongase en contacto con el Departamento de Informática. Gracias !!!", _
                                "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                MessageBox.Show("Su Clave no está vigente pongase en contacto con el Departamento de Informática. Gracias !!!", _
                                    "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Public Sub VentanaPresentacion()
        Dim Presentacion As FRM_Presentacion = New FRM_Presentacion(controlador)
        Presentacion.Activate()
        Presentacion.BringToFront()
        Presentacion.Show()
        Llenar_DatosUsuarioConectado(Presentacion)
    End Sub

    Public Sub Llenar_DatosUsuarioConectado(Presentacion As FRM_Presentacion)
        Presentacion.LB_Usuario.Text = controlador.get_Usuario.obtUsuario
    End Sub
    Private Sub TX_Contraseña_KeyPress1(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles TX_Contraseña.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            Me.BT_Aceptar_Click(sender, e)
        End If
    End Sub


End Class
