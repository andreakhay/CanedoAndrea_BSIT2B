Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class addincident
    Public Property adminRef As admin
    Public Property incidentFormRef As incidentreports
    Public Property editMode As Boolean = False
    Public Property incidentID As Integer

    ' Prefill form for Edit
    Public Sub prefillData(incidentType As String, reportedBy As String, incidentDate As Date,
                           status As String, actionTaken As String, officialInCharge As String,
                           involvedParties As String, description As String)

        txtIncidentType.Text = incidentType
        txtReportedBy.Text = reportedBy
        dtpIncidentDate.Value = incidentDate
        txtStatus.Text = status
        txtActionTaken.Text = actionTaken
        txtOfficial.Text = officialInCharge
        txtInvolved.Text = involvedParties
        txtDescription.Text = description
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        If Not ValidateFields() Then Exit Sub

        Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
            Dim query As String

            If editMode Then
                query = "UPDATE incident_reports SET incident_type = @type, reported_by = @reportedBy, " &
                        "incident_date = @date, status = @status, action_taken = @action, " &
                        "official_in_charge = @official, involved_parties = @involved, description = @description " &
                        "WHERE incident_id = @id"
            Else
                query = "INSERT INTO incident_reports (incident_type, reported_by, incident_date, status, " &
                        "action_taken, official_in_charge, involved_parties, description) " &
                        "VALUES (@type, @reportedBy, @date, @status, @action, @official, @involved, @description)"
            End If

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@type", txtIncidentType.Text)
            cmd.Parameters.AddWithValue("@reportedBy", txtReportedBy.Text)
            cmd.Parameters.AddWithValue("@date", dtpIncidentDate.Value.Date)
            cmd.Parameters.AddWithValue("@status", txtStatus.Text)
            cmd.Parameters.AddWithValue("@action", txtActionTaken.Text)
            cmd.Parameters.AddWithValue("@official", txtOfficial.Text)
            cmd.Parameters.AddWithValue("@involved", txtInvolved.Text)
            cmd.Parameters.AddWithValue("@description", txtDescription.Text)

            If editMode Then
                cmd.Parameters.AddWithValue("@id", incidentID)
            End If

            Try
                conn.Open()
                cmd.ExecuteNonQuery()

                MessageBox.Show(If(editMode, "Incident updated successfully.", "Incident added successfully."))

                ' Reload data in main form
                incidentFormRef.LoadIncidentData()

                ' Return to incidentreports panel
                adminRef.Panel5.Controls.Clear()
                adminRef.Panel5.Controls.Add(incidentFormRef)
                incidentFormRef.Dock = DockStyle.Fill
                incidentFormRef.Show()
            Catch ex As Exception
                MessageBox.Show("Error saving incident: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Function ValidateFields() As Boolean
        If txtStatus.Text.Trim() = "" OrElse txtReportedBy.Text.Trim() = "" OrElse txtStatus.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all required fields: Incident Type, Reported By, Status.")
            Return False
        End If
        Return True
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' Return to main incident form
        adminRef.Panel5.Controls.Clear()
        adminRef.Panel5.Controls.Add(incidentFormRef)
        incidentFormRef.Dock = DockStyle.Fill
        incidentFormRef.Show()
    End Sub

    Private Sub addincident_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
