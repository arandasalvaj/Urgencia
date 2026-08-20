Imports System.Net
Imports Newtonsoft.Json
Imports System.IO

Public Class CLS_FormSistemaWebEmbebidoRegistrosEnfermeria

	Inherits Form

	Private Property NumeroPaciente As String
	Private Property NumeroDau As String
	Private Property UrlSistemaRegistrosEnfermeria As String
	Private Property UrlAPIAuth As String
	Private Property Usuario As String
	Private Property Contrasenia As String

	Private Property EsEntornoDesarrollo As Boolean = False

	Private WithEvents webView As EO.WebBrowser.WebView

	Private tokenAcceso As String
	Private tokenActualizacion As String
	Private ttl As String

	Private sesionCaducada As String = False


	Public Sub New(usuario As String, contrasenia As String, numeroPaciente As String, numeroDau As String, urlSistemaRegistrosEnfermeria As String)
		Text = "Sistema WEB - Registros de Enfermería"
		Me.NumeroPaciente = numeroPaciente
		Me.NumeroDau = numeroDau

		If urlSistemaRegistrosEnfermeria = "localhost" Then
			EsEntornoDesarrollo = True
			Me.UrlSistemaRegistrosEnfermeria = "http://localhost:5173"
			UrlAPIAuth = "http://localhost:5109/"
			EO.WebBrowser.WebView.ShowDebugUI()
		Else
			Me.UrlSistemaRegistrosEnfermeria = urlSistemaRegistrosEnfermeria
			UrlAPIAuth = "http://apis2022.hospitalantofagasta.gob.cl"
		End If

		Me.Usuario = usuario
		Me.Contrasenia = contrasenia

		Dim webControl As New EO.WinForm.WebControl()
		webControl.Dock = DockStyle.Fill

		' Agregar el nuevo WebControl al nuevo formulario
		Size = New Size(900, 600)
		Controls.Add(webControl)

		webView = New EO.WebBrowser.WebView()
		webControl.WebView = webView

		AddHandler webView.ConsoleMessage, AddressOf HandleConsoleMessage

		Dim request As HttpWebRequest = CType(WebRequest.Create($"{UrlAPIAuth}/auth/login"), HttpWebRequest)
		request.Method = "POST"
		request.ContentType = "application/json"

		Dim requestBody As String = $"{{""usuario"": ""{usuario}"", ""contrasenia"": ""{contrasenia}""}}"

		request.ContentLength = requestBody.Length

		Using streamWriter As New StreamWriter(request.GetRequestStream())
			streamWriter.Write(requestBody)
		End Using

		Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
		Using streamReader As New StreamReader(response.GetResponseStream())
			Dim result As String = streamReader.ReadToEnd()
			Dim datosDeserializados As Dictionary(Of String, Object) = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
			Dim data As String = datosDeserializados("data").ToString()
			Dim deserializacionDeData As Dictionary(Of String, Object) = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(data)

			tokenAcceso = deserializacionDeData("token_acceso").ToString()
			ttl = deserializacionDeData("ttl").ToString()
			tokenActualizacion = deserializacionDeData("token_actualizacion").ToString()
		End Using
	End Sub

	Private Sub HandleConsoleMessage(sender As Object, e As EO.WebBrowser.ConsoleMessageEventArgs)
		If e.Severity = EO.WebBrowser.ConsoleMessageSeverity.Warning And e.Message = ">>>EMBED_SYSTEM:CLOSE" And sesionCaducada = False Then
			sesionCaducada = True
			webView.Close(True)
			MsgBox("Su sesión en el sistema Registros de Enfermería ha caducado.")
			Close()
		End If
	End Sub

	Protected Overrides Sub OnShown(e As EventArgs)
		MyBase.OnShown(e)

		webView.SetFocus()
		webView.Engine.Start()

		webView.Engine.CookieManager.SetCookie(CreateCookie("HRA_token_acceso", tokenAcceso))
		webView.Engine.CookieManager.SetCookie(CreateCookie("HRA_token_actualizacion", tokenActualizacion))
		webView.Engine.CookieManager.SetCookie(CreateCookie("HRA_ttl", ttl))
		webView.Engine.CookieManager.SetCookie(CreateCookie("HRA_embed", "Sistema de Unidad de Emergencia"))

		webView.LoadUrl($"{Me.UrlSistemaRegistrosEnfermeria}/registro-enfermeria/crear?numero_dau={NumeroDau}&numero_paciente={NumeroPaciente}")
	End Sub


	Private Function CreateCookie(name As String, value As String)
		Dim dominio As String = UrlSistemaRegistrosEnfermeria

		If EsEntornoDesarrollo Then
			dominio = "localhost"
		End If

		Return New EO.WebEngine.Cookie(name, value) With {
			.Name = name,
			.Value = value,
			.Path = "/",
			.Domain = dominio,
			.Secure = False,
			.HttpOnly = False
		}
	End Function
End Class
