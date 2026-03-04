Public Class User

    Private Sub brgyofc_Click(sender As Object, e As EventArgs) Handles brgyofc.Click
        Dim frm As New userbrgy()
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill

        Panel5.Controls.Clear()
        Panel5.Controls.Add(frm)
        frm.BringToFront()
        frm.Show()
    End Sub

    Private Sub User_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim dash As New dashboard()
        dash.TopLevel = False
        dash.FormBorderStyle = FormBorderStyle.None
        dash.Dock = DockStyle.Fill

        Panel5.Controls.Clear()
        Panel5.Controls.Add(dash)
        dash.BringToFront()
        dash.Show()
    End Sub

    Private Sub ext_Click(sender As Object, e As EventArgs) Handles ext.Click
        Dim loginForm As New Form1()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
