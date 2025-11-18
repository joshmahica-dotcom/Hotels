Public Class Form1

    ' ===============================
    '   FORM LOAD
    ' ===============================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PnlMenu.Visible = False
        PnlMenu.BringToFront()   ' Make sure menu stays ABOVE everything


    End Sub


    ' ===============================
    '   HAMBURGER MENU CLICK
    ' ===============================
    Private Sub PccMenu_Click(sender As Object, e As EventArgs) Handles PicMenu.Click
        ' Toggle menu
        PnlMenu.Visible = Not PnlMenu.Visible
        PnlMenu.BringToFront()
    End Sub


    ' ===============================
    '   ROOMS BUTTON CLICK
    ' ===============================
    Private Sub BtnRooms_Click(sender As Object, e As EventArgs) Handles BtnRooms.Click
        Dim frm As New Room()
        frm.Show()
        Me.Hide()
    End Sub


    ' ===============================
    '   CLICK OUTSIDE THE MENU
    ' ===============================
    Private Sub Form1_Click(sender As Object, e As EventArgs) Handles MyBase.Click
        ' Only close if panel is visible
        If PnlMenu.Visible = True Then
            PnlMenu.Visible = False
        End If
    End Sub

    ' BACK BUTTON INSIDE THE PANEL
    Private Sub PicMenu2_Click(sender As Object, e As EventArgs) Handles PicMenu2.Click
        PnlMenu.Visible = False   ' Hide menu when clicked
    End Sub

    Private Sub PicContact_Click(sender As Object, e As EventArgs) Handles PicContact.Click
        Dim frm As New Contact()
        frm.Show()
        Me.Hide()
    End Sub
End Class
