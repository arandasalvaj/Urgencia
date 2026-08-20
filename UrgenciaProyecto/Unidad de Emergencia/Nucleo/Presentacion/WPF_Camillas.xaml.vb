Imports Microsoft.VisualBasic
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Text
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data
Imports System.Windows.Documents
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports System.Windows.Navigation
Imports System.Windows.Shapes
Imports DevExpress.Xpf.Docking
Imports System.Windows.Threading
'Imports DevExpress.Xpf.Editors

Partial Public Class UserControl1
    Private Shared ZeroLength As New GridLength(0, GridUnitType.Star)
    Private Shared Duration As New TimeSpan(0, 0, 0, 0, 500)
    Private animationLock As Integer = 0
    Private isExpanded As Boolean
    Private panelContentList As New List(Of PanelContentControl)()

    Private _totalCamillas As Integer
    Private _dauList As List(Of CLS_Dau)
    Private controlador As CLS_Controlador
    Private _listaCamillas As List(Of CLS_Combo)

    Public Sub New(ByVal _listCamillas As List(Of CLS_Combo), ByVal _controlador As CLS_Controlador)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        _totalCamillas = _listCamillas.Count
        controlador = _controlador
        _listaCamillas = _listCamillas

        'Dim _comboCamilla As CLS_Combo
        'Dim _dau As CLS_Dau

        'For Each _comboCamilla In _listCamillas
        '    If _comboCamilla.display <> 0 Then
        '        _dau = controlador.cargaRegAtencionUrgencia(_comboCamilla.display)
        '    End If
        'Next


    End Sub



    Private Sub OnTileLayoutChanged()
        rootGroup.Clear()
        Dim rowCount As Integer = 1
        Dim columnCount As Integer = 5

        Dim _valorFila As Integer
        Dim _fraccion, _filaDecimal As Double
        _filaDecimal = _totalCamillas / columnCount
        _valorFila = Math.Truncate(_filaDecimal)
        _fraccion = _filaDecimal - _valorFila

        If _fraccion > 0 Then
            rowCount = _valorFila + 1
        Else
            rowCount = _valorFila
        End If

        Dim rows(rowCount - 1) As BaseLayoutItem
        panelContentList.Clear()
        For i As Integer = 0 To rowCount - 1
            rows(i) = CreateRow(i, columnCount)
        Next i
        rootGroup.AddRange(rows)
        dockManager.Update()
    End Sub
    Private Function CreateRow(ByVal row As Integer, ByVal itemsCount As Integer) As LayoutGroup
        Dim group As New LayoutGroup() With {.AllowSplitters = False}
        Dim items(itemsCount - 1) As BaseLayoutItem
        For i As Integer = 0 To itemsCount - 1

            items(i) = CreateItem(row * itemsCount + i)

        Next i
        group.AddRange(items)
        Return group
    End Function
    Private Function CreateItem(ByVal index As Integer) As LayoutPanel
        Dim panel As New LayoutPanel()
        Dim _dau As CLS_Dau
        Dim _comboCamilla As CLS_Combo
        Dim _motivoAtencion As String
        panel.CaptionTemplate = CType(FindResource("PanelCaptionTemplate"), DataTemplate)
        panel.ContentTemplate = CType(FindResource("PanelContentTemplate"), DataTemplate)
        Dim random As New Random(DateTime.Now.Millisecond)
        If _listaCamillas.Count > index Then
            _comboCamilla = _listaCamillas.Item(index)
            Dim panelContentControl As PanelContentControl
            If _comboCamilla.display <> 0 Then
                _dau = controlador.cargaRegAtencionUrgencia(_comboCamilla.display)
                If _dau.obtMotivConsu = 0 Then
                    _motivoAtencion = "Accidente " & _dau.obtClaseAccGlosa
                Else
                    _motivoAtencion = _dau.obtMotConGlosa & " " & _dau.obtMotUbicacionGlosa
                End If
                panelContentControl = New PanelContentControl With {.IndexName = _dau.obtPaciente.obtApPaterno,
                                                                      .CurrentValue = _dau.obtNumForm,
                                                                      .CurrentChange = _dau.obtNumForm,
                                                                      .NombrePaciente = _dau.obtPaciente.obtNombreCompleto,
                                                                      .IdCamilla = "Camilla " & _comboCamilla.value,
                                                                    .RutPaciente = _dau.obtPaciente.obtRut,
                                                                    .FichaPaciente = _dau.obtPaciente.obtNumFicha,
                                                                    .EdadPaciente = _dau.obtPaciente.obtEdad & " " & _dau.obtPaciente.obtUnidadEdad,
                                                                    .AdmisionHora = _dau.obtFechaDigit & " " & _dau.obtHoraDigit,
                                                                    .MotivoAtencion = _motivoAtencion,
                                                                    .Observacion = _dau.obtEnferText}
        Else
                panelContentControl = New PanelContentControl() With {.IndexName = "Disponible",
                                                                      .CurrentValue = 0,
                                                                      .CurrentChange = 0,
                                                                      .NombrePaciente = "",
                                                                     .IdCamilla = "Camilla " & _comboCamilla.value,
                                                                    .RutPaciente = "",
                                                                    .FichaPaciente = "",
                                                                    .EdadPaciente = "",
                                                                      .AdmisionHora = "",
                                                                      .MotivoAtencion = "",
                                                                      .Observacion = ""}
        End If
           
            'random.Next(400, 1000)
            'Math.Round(random.NextDouble() - 0.5, 3)

            For i As Integer = 0 To 6
                Dim punto As New Point(i, random.Next(0, 300))
                panelContentControl.Data.Add(punto)
                'panelContentControl.Data.Add(New Point(i, random.Next(0, 300)))
            Next i

            AddHandler panelContentControl.MouseLeftButtonDown, AddressOf OnPanelContentControlMouseLeftButtonDown
            AddHandler panelContentControl.BackButtonClicked, AddressOf panelContentControlBackButtonClicked
            panelContentList.Add(panelContentControl)
            panel.Content = panelContentControl
        End If
        Return panel
    End Function
    Private Sub panelContentControlBackButtonClicked(ByVal sender As Object, ByVal e As EventArgs)
        If animationLock > 0 Then
            Return
        End If
        Dim pcc As PanelContentControl = CType(sender, PanelContentControl)
        DoExpand(DockLayoutManager.GetLayoutItem(TryCast(sender, DependencyObject)))
        pcc.IsExpanded = Not pcc.IsExpanded
    End Sub
    'Private Sub OnPanelContentControlMouseLeftButtonDown(ByVal sender As Object, ByVal e As MouseButtonEventArgs)
    '    If animationLock > 0 Then
    '        Return
    '    End If
    '    Dim pcc As PanelContentControl = CType(sender, PanelContentControl)
    '    If (Not pcc.IsExpanded) Then
    '        DoExpand(DockLayoutManager.GetLayoutItem(TryCast(sender, DependencyObject)))
    '        pcc.IsExpanded = Not pcc.IsExpanded
    '    End If
    'End Sub


    Private Sub dockManager_Loaded(ByVal sender As Object, ByVal e As RoutedEventArgs)
        For Each item As BaseLayoutItem In dockManager.GetItems()
            widths(item) = GridLength.Auto 'item.ItemWidth
            heights(item) = GridLength.Auto ' item.ItemHeight
        Next item
    End Sub
    Private Sub DoAnimation()
        If dockManager Is Nothing Then
            Return
        End If
        For Each item As BaseLayoutItem In dockManager.GetItems()
            If item Is dockManager.LayoutRoot Then
                Continue For
            End If
            Animate(item)
        Next item
    End Sub
    Private maximizedItem As BaseLayoutItem
    Private widths As New Dictionary(Of BaseLayoutItem, GridLength)
    Private heights As New Dictionary(Of BaseLayoutItem, GridLength)
    Private Sub Animate(ByVal layoutItem As BaseLayoutItem)

        'BeginAnimationToFixedValue(layoutItem, widths(layoutItem), BaseLayoutItem.ItemWidthProperty)
        'BeginAnimationToFixedValue(layoutItem, heights(layoutItem), BaseLayoutItem.ItemHeightProperty)
        Animate(layoutItem, False)
    End Sub
    Private Sub Animate(ByVal layoutItem As BaseLayoutItem, ByVal expanded As Boolean)
        Dim w As GridLength = layoutItem.Width
        Dim h As GridLength = layoutItem.Height
        If (Not expanded) Then
            widths(layoutItem) = w
            heights(layoutItem) = h
        Else
            w = widths(layoutItem)
            h = heights(layoutItem)
        End If
        animationLock += 2
        layoutItem.BeginWidthAnimation(If(expanded, ZeroLength, w), If(expanded, w, ZeroLength), Duration, AddressOf AnimationCompleted)
        layoutItem.BeginHeightAnimation(If(expanded, ZeroLength, h), If(expanded, h, ZeroLength), Duration, AddressOf AnimationCompleted)
    End Sub
    Private Sub DoExpand(ByVal clickItem As BaseLayoutItem)
        If clickItem IsNot Nothing Then
            'tileLayoutListBox.IsEnabled = isExpanded
            Dim itemsToAnimate = GetItemsToAnimate(clickItem)
            For Each item As BaseLayoutItem In itemsToAnimate
                If item IsNot clickItem AndAlso item IsNot clickItem.Parent Then
                    Animate(item, isExpanded)
                End If
            Next item
            isExpanded = Not isExpanded
        End If
    End Sub
    Private Function GetItemsToAnimate(ByVal target As BaseLayoutItem) As IEnumerable(Of BaseLayoutItem)
        Dim animationGroup As LayoutGroup = target.Parent
        Return _
         From item In dockManager.GetItems() _
         Where (item IsNot target AndAlso item IsNot animationGroup) AndAlso (Object.Equals(item.Parent, animationGroup) OrElse Object.Equals(item.Parent, animationGroup.Parent)) _
         Select item
    End Function
    Private Sub AnimationCompleted(ByVal sender As Object, ByVal e As EventArgs)
        animationLock -= 1
    End Sub
    Private Sub BeginAnimationToFixedValue(ByVal layoutItem As BaseLayoutItem, ByVal l As GridLength, ByVal prop As DependencyProperty)

        Dim a As GridLengthAnimation = CreateAnimation(layoutItem, prop, l)
        AddHandler a.Completed, Function(s, e) AnonymousMethod1(s, e, layoutItem, prop, a)
        layoutItem.BeginAnimation(prop, a)
    End Sub

    Private Function AnonymousMethod1(ByVal s As Object, ByVal e As Object, ByVal layoutItem As BaseLayoutItem, ByVal prop As DependencyProperty, ByVal a As GridLengthAnimation) As Boolean
        layoutItem.SetValue(prop, a.To)
        Return True
    End Function
    Private Function CreateAnimation(ByVal item As BaseLayoutItem, ByVal [property] As DependencyProperty, ByVal value As GridLength) As GridLengthAnimation
        Dim [to] As New GridLength(0, GridUnitType.Star)

        If maximizedItem IsNot Nothing Then
            If maximizedItem Is item OrElse maximizedItem.Parent Is item Then
                [to] = value
            End If
        Else
            [to] = value
        End If
        Dim a As GridLengthAnimation = New GridLengthAnimation With {.From = CType(item.GetValue([property]), GridLength), .To = [to], .Duration = New TimeSpan(0, 0, 0, 0, 500), .FillBehavior = System.Windows.Media.Animation.FillBehavior.Stop}
        Return a
    End Function
    Private Sub OnPanelContentControlBackButtonClicked(ByVal sender As Object, ByVal e As EventArgs)
        'maximizedItem = Nothing
        'DoAnimation()
        'CType(sender, PanelContentControl).IsExpanded = False
        If animationLock > 0 Then
            Return
        End If
        Dim pcc As PanelContentControl = CType(sender, PanelContentControl)
        DoExpand(DockLayoutManager.GetLayoutItem(TryCast(sender, DependencyObject)))
        pcc.IsExpanded = Not pcc.IsExpanded
    End Sub
    Private Sub OnPanelContentControlMouseLeftButtonDown(ByVal sender As Object, ByVal e As MouseButtonEventArgs)
        'maximizedItem = DockLayoutManager.GetLayoutItem(TryCast(sender, DependencyObject))
        'DoAnimation()
        'CType(sender, PanelContentControl).IsExpanded = True
        If animationLock > 0 Then
            Return
        End If
        Dim pcc As PanelContentControl = CType(sender, PanelContentControl)
        If (Not pcc.IsExpanded) Then
            DoExpand(DockLayoutManager.GetLayoutItem(TryCast(sender, DependencyObject)))
            pcc.IsExpanded = Not pcc.IsExpanded
        End If
    End Sub
    Private Sub PanelContentControl_Loaded(sender As Object, e As System.Windows.RoutedEventArgs) Handles Me.Loaded
        OnTileLayoutChanged()
    End Sub
End Class


Public Class PanelContentControl
    Inherits ContentControl
#Region "static"
    Public Shared ReadOnly IndexNameProperty As DependencyProperty
    Public Shared ReadOnly CurrentChangeProperty As DependencyProperty
    Public Shared ReadOnly CurrentValueProperty As DependencyProperty
    Public Shared ReadOnly IsChangePositiveProperty As DependencyProperty
    Public Shared ReadOnly IsExpandedProperty As DependencyProperty
    Public Shared ReadOnly DataProperty As DependencyProperty
    Public Shared ReadOnly NombrePacienteProperty As DependencyProperty
    Public Shared ReadOnly IdCamillaProperty As DependencyProperty
    Public Shared ReadOnly RutPacienteProperty As DependencyProperty
    Public Shared ReadOnly FichaPacienteProperty As DependencyProperty
    Public Shared ReadOnly EdadPacienteProperty As DependencyProperty
    Public Shared ReadOnly AdmisionHoraProperty As DependencyProperty
    Public Shared ReadOnly MotivoAtencionProperty As DependencyProperty
    Public Shared ReadOnly ObservacionProperty As DependencyProperty
    Shared Sub New()
        IndexNameProperty = DependencyProperty.Register("IndexName", GetType(String), GetType(PanelContentControl))
        CurrentChangeProperty = DependencyProperty.Register("CurrentChange", GetType(Double), GetType(PanelContentControl), New PropertyMetadata(0.0, AddressOf OnCurrentChangeChanged))
        CurrentValueProperty = DependencyProperty.Register("CurrentValue", GetType(Double), GetType(PanelContentControl), New PropertyMetadata(0.0))
        IsChangePositiveProperty = DependencyProperty.Register("IsChangePositive", GetType(Boolean?), GetType(PanelContentControl), New PropertyMetadata(Nothing, AddressOf OnIsChangePositiveChanged))
        IsExpandedProperty = DependencyProperty.Register("IsExpanded", GetType(Boolean), GetType(PanelContentControl), New PropertyMetadata(False, AddressOf OnIsExpandedChanged))
        DataProperty = DependencyProperty.Register("Data", GetType(ObservableCollection(Of Point)), GetType(PanelContentControl))
        NombrePacienteProperty = DependencyProperty.Register("NombrePaciente", GetType(String), GetType(PanelContentControl))
        IdCamillaProperty = DependencyProperty.Register("IdCamilla", GetType(String), GetType(PanelContentControl))
        RutPacienteProperty = DependencyProperty.Register("RutPaciente", GetType(String), GetType(PanelContentControl))
        FichaPacienteProperty = DependencyProperty.Register("FichaPaciente", GetType(String), GetType(PanelContentControl))
        EdadPacienteProperty = DependencyProperty.Register("EdadPaciente", GetType(String), GetType(PanelContentControl))
        AdmisionHoraProperty = DependencyProperty.Register("AdmisionHora", GetType(String), GetType(PanelContentControl))
        MotivoAtencionProperty = DependencyProperty.Register("MotivoAtencion", GetType(String), GetType(PanelContentControl))
        ObservacionProperty = DependencyProperty.Register("Observacion", GetType(String), GetType(PanelContentControl))
    End Sub
    Private Shared Sub OnCurrentChangeChanged(ByVal d As DependencyObject, ByVal e As DependencyPropertyChangedEventArgs)
        Dim panelContentControl As PanelContentControl = CType(d, PanelContentControl)
        panelContentControl.IsChangePositive = If(CDbl(e.NewValue) = 0, Nothing, CType(CDbl(e.NewValue) > 0, Boolean?))
    End Sub
    Private Shared Sub OnIsChangePositiveChanged(ByVal d As DependencyObject, ByVal e As DependencyPropertyChangedEventArgs)
        CType(d, PanelContentControl).UpdateVisualState()
    End Sub
    Private Shared Sub OnIsExpandedChanged(ByVal d As DependencyObject, ByVal e As DependencyPropertyChangedEventArgs)
        CType(d, PanelContentControl).UpdateVisualState()
    End Sub
#End Region
    Public Sub New()
        DefaultStyleKey = GetType(PanelContentControl)
        Background = Brushes.Transparent
        Data = New ObservableCollection(Of Point)()
        AddHandler Unloaded, AddressOf PanelContentControl_Unloaded
        AddHandler SizeChanged, AddressOf PanelContentControl_SizeChanged
        Cursor = Cursors.Hand
    End Sub
    Private Sub PanelContentControl_Unloaded(ByVal sender As Object, ByVal e As RoutedEventArgs)
        If PartBackButton IsNot Nothing Then
            RemoveHandler PartBackButton.Click, AddressOf PartBackButton_Click
        End If
    End Sub
    Private Sub PanelContentControl_SizeChanged(ByVal sender As Object, ByVal e As SizeChangedEventArgs)
        UpdateVisualState()
    End Sub
    Public Event BackButtonClicked As EventHandler
    Protected Sub RaiseBackButtonClicked()
        RaiseEvent BackButtonClicked(Me, EventArgs.Empty)
    End Sub
    Private PartBackButton As Button
    Public Overrides Sub OnApplyTemplate()
        MyBase.OnApplyTemplate()
        UpdateVisualState()
        PartBackButton = TryCast(GetTemplateChild("PART_BackButton"), Button)
        If PartBackButton IsNot Nothing Then
            AddHandler PartBackButton.Click, AddressOf PartBackButton_Click
        End If
    End Sub
    Private Sub PartBackButton_Click(ByVal sender As Object, ByVal e As RoutedEventArgs)
        RaiseBackButtonClicked()
    End Sub
    Protected Overrides Sub OnMouseEnter(ByVal e As MouseEventArgs)
        MyBase.OnMouseEnter(e)
        UpdateVisualState()
    End Sub
    Protected Overrides Sub OnMouseLeave(ByVal e As MouseEventArgs)
        MyBase.OnMouseEnter(e)
        UpdateVisualState()
    End Sub
    Private Sub UpdateVisualState()
        If IsMouseOver Then
            VisualStateManager.GoToState(Me, "MouseOver", True)
        Else
            VisualStateManager.GoToState(Me, "Normal", True)
        End If
        If IsChangePositive Is Nothing Then
            VisualStateManager.GoToState(Me, "Zero", False)
        End If
        If IsChangePositive = True Then
            VisualStateManager.GoToState(Me, "Positive", False)
        End If
        If IsChangePositive = False Then
            VisualStateManager.GoToState(Me, "Negative", False)
        End If
        If IsExpanded Then
            Cursor = Cursors.Arrow
            VisualStateManager.GoToState(Me, "Checked", False)
        Else
            Cursor = Cursors.Hand
            VisualStateManager.GoToState(Me, "Unchecked", False)
        End If
        If RenderSize.Width < 165 Then
            VisualStateManager.GoToState(Me, "CompactView", False)
        Else
            VisualStateManager.GoToState(Me, "AdvancedView", False)
        End If
    End Sub
    Public Property IndexName() As String
        Get
            Return CStr(GetValue(IndexNameProperty))
        End Get
        Set(ByVal value As String)
            SetValue(IndexNameProperty, value)
        End Set
    End Property
    Public Property CurrentChange() As Double
        Get
            Return CDbl(GetValue(CurrentChangeProperty))
        End Get
        Set(ByVal value As Double)
            SetValue(CurrentChangeProperty, value)
        End Set
    End Property
    Public Property CurrentValue() As Double
        Get
            Return CDbl(GetValue(CurrentValueProperty))
        End Get
        Set(ByVal value As Double)
            SetValue(CurrentValueProperty, value)
        End Set
    End Property
    Public Property NombrePaciente() As String
        Get
            Return CStr(GetValue(NombrePacienteProperty))
        End Get
        Set(ByVal value As String)
            SetValue(NombrePacienteProperty, value)
        End Set
    End Property
    Public Property IdCamilla() As String
        Get
            Return CStr(GetValue(IdCamillaProperty))
        End Get
        Set(ByVal value As String)
            SetValue(IdCamillaProperty, value)
        End Set
    End Property
    Public Property RutPaciente() As String
        Get
            Return CStr(GetValue(RutPacienteProperty))
        End Get
        Set(ByVal value As String)
            SetValue(RutPacienteProperty, value)
        End Set
    End Property
    Public Property FichaPaciente() As String
        Get
            Return CStr(GetValue(FichaPacienteProperty))
        End Get
        Set(ByVal value As String)
            SetValue(FichaPacienteProperty, value)
        End Set
    End Property
    Public Property EdadPaciente() As String
        Get
            Return CStr(GetValue(EdadPacienteProperty))
        End Get
        Set(ByVal value As String)
            SetValue(EdadPacienteProperty, value)
        End Set
    End Property
    Public Property AdmisionHora() As String
        Get
            Return CStr(GetValue(AdmisionHoraProperty))
        End Get
        Set(ByVal value As String)
            SetValue(AdmisionHoraProperty, value)
        End Set
    End Property
    Public Property MotivoAtencion() As String
        Get
            Return CStr(GetValue(MotivoAtencionProperty))
        End Get
        Set(ByVal value As String)
            SetValue(MotivoAtencionProperty, value)
        End Set
    End Property
    Public Property Observacion() As String
        Get
            Return CStr(GetValue(ObservacionProperty))
        End Get
        Set(ByVal value As String)
            SetValue(ObservacionProperty, value)
        End Set
    End Property
    Public Property IsChangePositive() As Boolean?
        Get
            Return CType(GetValue(IsChangePositiveProperty), Boolean?)
        End Get
        Set(ByVal value? As Boolean)
            SetValue(IsChangePositiveProperty, value)
        End Set
    End Property
    Public Property IsExpanded() As Boolean
        Get
            Return CBool(GetValue(IsExpandedProperty))
        End Get
        Set(ByVal value As Boolean)
            SetValue(IsExpandedProperty, value)
        End Set
    End Property
    Public Property Data() As ObservableCollection(Of Point)
        Get
            Return CType(GetValue(DataProperty), ObservableCollection(Of Point))
        End Get
        Set(ByVal value As ObservableCollection(Of Point))
            SetValue(DataProperty, value)
        End Set
    End Property


End Class

