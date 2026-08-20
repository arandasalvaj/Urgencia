Imports System.Text
Imports Solicitario.Clases.Compartido

Namespace clases_generales
    Public Class ClsSolicitudDeApoyo
        Property RangoEtareo() As String
        Property PesoPaciente() As Double?
        Property LugarDiferido() As String
        Property PrioridadAjustada() As Integer? = Nothing
        Property FirmoConsentimiento() As Boolean?

        Private _tipoSolicitud As Integer
        Public Property TipoSolicitud() As Integer
            Get
                Return _tipoSolicitud
            End Get
            Set(ByVal value As Integer)
                _tipoSolicitud = value
            End Set
        End Property

        Private _ambito As String
        Public Property Ambito() As String
            Get
                Return _ambito
            End Get
            Set(ByVal value As String)
                _ambito = value
            End Set
        End Property
        Private _referencia As String
        Public Property Referencia() As String
            Get
                Return _referencia
            End Get
            Set(ByVal value As String)
                _referencia = value
            End Set
        End Property

        Private _ubicacion As String
        Public Property Ubicacion() As String
            Get
                Return _ubicacion
            End Get
            Set(ByVal value As String)
                _ubicacion = value
            End Set
        End Property

        Private _tipoUbicacion As Integer
        Public Property TipoUbicacion() As Integer
            Get
                Return _tipoUbicacion
            End Get
            Set(ByVal value As Integer)
                _tipoUbicacion = value
            End Set
        End Property

        Private _cama As String
        Public Property Cama() As String
            Get
                Return _cama
            End Get
            Set(ByVal value As String)
                _cama = value
            End Set
        End Property

        Private _numPaciente
        Public Property NumPaciente() As Double
            Get
                Return _numPaciente
            End Get
            Set(ByVal value As Double)
                _numPaciente = value
            End Set
        End Property

        Private _prioridad As String
        Public Property Prioridad() As String
            Get
                Return _prioridad
            End Get
            Set(ByVal value As String)
                _prioridad = value
            End Set
        End Property
        Private _rutMedico As String
        Public Property RutMedico() As String
            Get
                Return _rutMedico
            End Get
            Set(ByVal value As String)
                _rutMedico = value
            End Set
        End Property
        Private _listaSolicitudDeApoyos As List(Of ClsItemSolicitudDeApoyo)
        Public Property ListaSolicitudDeApoyos() As List(Of ClsItemSolicitudDeApoyo)
            Get
                Return _listaSolicitudDeApoyos
            End Get
            Set(ByVal value As List(Of ClsItemSolicitudDeApoyo))
                _listaSolicitudDeApoyos = value
            End Set
        End Property

        Property ListaElementos() As List(Of KeyValuePair(Of String, IDetalleSolicitud))

        Public Sub New(ByVal tipoSolicitud As Integer, ByVal ambito As String, ByVal referencia As String, ByVal ubicacion As String, _
                       ByVal tipoUbicacion As Integer, ByVal cama As String, ByVal numPaciente As Double, ByVal prioridad As String, _
                       ByVal rutMedico As String, Optional firmoConsentimiento As Boolean? = Nothing)
            Me.TipoSolicitud = tipoSolicitud
            Me.Ambito = ambito
            Me.Referencia = referencia
            Me.Ubicacion = ubicacion
            Me.TipoUbicacion = tipoUbicacion
            Me.Cama = cama
            Me.NumPaciente = numPaciente
            Me.Prioridad = prioridad
            ListaSolicitudDeApoyos = New List(Of ClsItemSolicitudDeApoyo)
            ListaElementos = New List(Of KeyValuePair(Of String, IDetalleSolicitud))
            Me.FirmoConsentimiento = firmoConsentimiento
        End Sub

        Public Function GenerarXml() As String
            Dim retorno as New StringBuilder
            If(FirmoConsentimiento IsNot Nothing)
                retorno.Append("<firmoConsentimiento>")
                If(FirmoConsentimiento)
                    retorno.Append("Y")
                Else 
                    retorno.Append("N")
                End If
                retorno.Append("</firmoConsentimiento>")
            End If

            If(PrioridadAjustada IsNot Nothing)
                retorno.Append("<prioridadAjustada>")
                retorno.Append(PrioridadAjustada)
                retorno.Append("</prioridadAjustada>")
            End If

            If(PesoPaciente IsNot Nothing)
                retorno.Append("<pesoPaciente>")
                retorno.Append(PesoPaciente)
                retorno.Append("</pesoPaciente>")
            End If

            If(LugarDiferido IsNot Nothing)
                retorno.Append("<lugarDiferido>")
                retorno.Append(LugarDiferido)
                retorno.Append("</lugarDiferido>")
            End If

            If(RangoEtareo IsNot Nothing)
                retorno.Append("<rangoEtareo>")
                retorno.Append(rangoEtareo)
                retorno.Append("</rangoEtareo>")
            End If

            If(retorno.Length = 0)
                Return Nothing
            End If
            return retorno.ToString()
        End Function
    End Class
End Namespace