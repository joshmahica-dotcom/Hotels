Public Class Contact
    Private Sub BtnHome_Click(sender As Object, e As EventArgs) Handles BtnHome.Click
        Dim frm As New Form1()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub BtnRooms_Click(sender As Object, e As EventArgs) Handles BtnRooms.Click
        Dim frm As New Room()
        frm.Show()
        Me.Hide()
    End Sub


End Class