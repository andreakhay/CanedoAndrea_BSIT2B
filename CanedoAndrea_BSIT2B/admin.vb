Public Class admin

    ' Make residentFormInstance public so it can be accessed by AddNewResident.vb
    Public residentFormInstance As New resident()
    Public Property transactionFormInstance As transactions


    Public Sub LoadForm(form As Form)
        Label2.Visible = False
        Label3.Visible = False

        Panel5.Controls.Clear()
        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        Panel5.Controls.Add(form)
        form.Show()
    End Sub

    Private Sub dash_Click(sender As Object, e As EventArgs)
        Panel5.Controls.Clear()

        Label2.Visible = True
        Label3.Visible = True

        Dim dashForm As New dashboard()
        dashForm.TopLevel = False
        dashForm.FormBorderStyle = FormBorderStyle.None
        dashForm.Dock = DockStyle.Fill
        Panel5.Controls.Add(dashForm)
        dashForm.Show()
    End Sub

    Private Sub resdnt_Click(sender As Object, e As EventArgs) Handles resdnt.Click
        ' Use the shared residentFormInstance instead of creating new each time
        residentFormInstance.adminRef = Me
        LoadForm(residentFormInstance)
    End Sub

    Private Sub brgyofc_Click(sender As Object, e As EventArgs) Handles brgyofc.Click
        Dim brgyForm As New baranggayofficialsmn()
        brgyForm.adminRef = Me
        LoadForm(brgyForm)
    End Sub

    Private Sub transcts_Click(sender As Object, e As EventArgs) Handles transcts.Click
        Dim transForm As New transactions()
        transForm.adminRef = Me
        LoadForm(transForm)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim loginForm As New Form1()
        loginForm.Show()
        Me.Close()
    End Sub

    Private Sub Guna2PictureBox1_Click(sender As Object, e As EventArgs) Handles Guna2PictureBox1.Click
    End Sub

    Private Sub docurqs_Click(sender As Object, e As EventArgs) Handles docurqs.Click
        Dim docReqForm As New documentreq()
        docReqForm.adminRef = Me
        LoadForm(docReqForm)
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint
    End Sub

    Private Sub admin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel5.Controls.Clear()

        Label2.Visible = True
        Label3.Visible = True

        Dim dashForm As New dashboard()
        dashForm.TopLevel = False
        dashForm.FormBorderStyle = FormBorderStyle.None
        dashForm.Dock = DockStyle.Fill
        Panel5.Controls.Add(dashForm)
        dashForm.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim incidentForm As New incidentreports()
        incidentForm.adminRef = Me
        LoadForm(incidentForm)
    End Sub


    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles dash.Click
        Dim dashForm As New dashboard()
        Panel5.Controls.Clear()
        dashForm.TopLevel = False
        dashForm.FormBorderStyle = FormBorderStyle.None
        dashForm.Dock = DockStyle.Fill
        Panel5.Controls.Add(dashForm)
        dashForm.Show()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
