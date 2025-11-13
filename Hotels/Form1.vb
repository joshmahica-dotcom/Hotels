Public Class Form1

    ' Timer for delayed hiding
    Private hideTimer As New Timer With {.Interval = 300} ' delay in milliseconds
    Private currentPanel As Panel ' currently visible panel

    Public Sub New()
        InitializeComponent()
        AddHandler hideTimer.Tick, AddressOf HideCurrentPanel
    End Sub

    ' Hover a button → show its panel
    Private Sub Button_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Control = CType(sender, Control)
        Dim pnl As Panel = CType(btn.Tag, Panel)

        ' Stop hide timer
        hideTimer.Stop()

        ' Hide previous panel if different
        If currentPanel IsNot Nothing AndAlso currentPanel IsNot pnl Then
            currentPanel.Visible = False
        End If

        ' Show new panel
        pnl.Visible = True
        currentPanel = pnl
    End Sub

    ' Hover panel → keep visible
    Private Sub Panel_MouseEnter(sender As Object, e As EventArgs)
        hideTimer.Stop()
        currentPanel = CType(sender, Panel)
    End Sub

    ' Mouse leaves button or panel → start hide timer
    Private Sub ButtonOrPanel_MouseLeave(sender As Object, e As EventArgs)
        hideTimer.Stop()
        hideTimer.Start()
    End Sub

    ' Hide panel if mouse leaves
    Private Sub HideCurrentPanel(sender As Object, e As EventArgs)
        If currentPanel IsNot Nothing Then
            Dim pos As Point = Me.PointToClient(Cursor.Position)
            If Not currentPanel.Bounds.Contains(pos) Then
                currentPanel.Visible = False
                currentPanel = Nothing
            End If
        End If
        hideTimer.Stop()
    End Sub

    ' Wire buttons and panels
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Rooms
        Btnroom.Tag = Pnlroom
        AddHandler Btnroom.MouseEnter, AddressOf Button_MouseEnter
        AddHandler Btnroom.MouseLeave, AddressOf ButtonOrPanel_MouseLeave
        AddHandler Pnlroom.MouseEnter, AddressOf Panel_MouseEnter
        AddHandler Pnlroom.MouseLeave, AddressOf ButtonOrPanel_MouseLeave

        ' Dining
        Btndining.Tag = Pnldining
        AddHandler Btndining.MouseEnter, AddressOf Button_MouseEnter
        AddHandler Btndining.MouseLeave, AddressOf ButtonOrPanel_MouseLeave
        AddHandler Pnldining.MouseEnter, AddressOf Panel_MouseEnter
        AddHandler Pnldining.MouseLeave, AddressOf ButtonOrPanel_MouseLeave
    End Sub

End Class
