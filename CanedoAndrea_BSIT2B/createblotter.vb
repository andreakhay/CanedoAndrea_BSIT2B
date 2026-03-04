Imports MySql.Data.MySqlClient

Public Class createblotter
    Public Property editMode As Boolean = False
    Public Property blotterID As String
    Public docRef As documentreq
    Public adminRef As admin

    Private Sub createblotter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange(New String() {"Pending", "Processing", "Resolved", "Cancelled"})
        cmbStatus.SelectedIndex = 0

        If editMode Then
            LoadBlotterData()
        End If
    End Sub

    Private Sub LoadBlotterData()
        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
                conn.Open()
                Dim query As String = "SELECT * FROM blotter_records WHERE blotter_id = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", blotterID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtName.Text = reader("name").ToString() ' This is "Reported By" → Resident Name
                            txtRespondent.Text = reader("respondent_name").ToString()
                            txtIncidentType.Text = reader("incident_type").ToString()
                            txtLocation.Text = reader("location").ToString()
                            cmbStatus.Text = reader("status").ToString()
                            txtAction.Text = reader("action_taken").ToString()
                            txtRecordedBy.Text = reader("recorded_by").ToString()
                            txtProcessed.Text = reader("processed_by").ToString()
                            txtDetails.Text = reader("details").ToString()
                            dtDateReported.Value = Convert.ToDateTime(reader("date_reported"))
                            txtAmount.Text = reader("amount").ToString()
                            prpose.Text = reader("purpose").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading blotter: " & ex.Message)
        End Try
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim docForm As New documentreq()
        docForm.adminRef = adminRef
        adminRef.LoadForm(docForm)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        ' Basic validation
        If txtName.Text.Trim() = "" Or txtRespondent.Text.Trim() = "" Or txtIncidentType.Text.Trim() = "" Or
           txtLocation.Text.Trim() = "" Or cmbStatus.Text = "" Or txtAction.Text.Trim() = "" Or
           txtRecordedBy.Text.Trim() = "" Or txtProcessed.Text.Trim() = "" Or txtDetails.Text.Trim() = "" Or
           prpose.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all required fields.")
            Return
        End If

        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
                conn.Open()
                Dim query As String

                If editMode Then
                    query = "UPDATE blotter_records SET name=@name, respondent_name=@respondent, incident_type=@type, location=@location, status=@status, action_taken=@action, recorded_by=@recorded, processed_by=@processed, details=@details, date_reported=@date, amount=@amount, purpose=@purpose WHERE blotter_id=@id"
                Else
                    query = "INSERT INTO blotter_records (name, respondent_name, incident_type, location, status, action_taken, recorded_by, processed_by, details, date_reported, amount, purpose) 
                         VALUES (@name, @respondent, @type, @location, @status, @action, @recorded, @processed, @details, @date, @amount, @purpose)"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", txtName.Text)
                    cmd.Parameters.AddWithValue("@respondent", txtRespondent.Text)
                    cmd.Parameters.AddWithValue("@type", txtIncidentType.Text)
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text)
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                    cmd.Parameters.AddWithValue("@action", txtAction.Text)
                    cmd.Parameters.AddWithValue("@recorded", txtRecordedBy.Text)
                    cmd.Parameters.AddWithValue("@processed", txtProcessed.Text)
                    cmd.Parameters.AddWithValue("@details", txtDetails.Text)
                    cmd.Parameters.AddWithValue("@date", dtDateReported.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@amount", If(IsNumeric(txtAmount.Text), Convert.ToDecimal(txtAmount.Text), 0))
                    cmd.Parameters.AddWithValue("@purpose", prpose.Text)

                    If editMode Then
                        cmd.Parameters.AddWithValue("@id", blotterID)
                    End If

                    cmd.ExecuteNonQuery()
                End Using

                ' ✅ Insert to document_requests if this is a new record
                If Not editMode Then
                    Dim docQuery As String = "INSERT INTO document_requests (resident_name, document_type, request_date, purpose, processed_by, status) 
                                          VALUES (@resident, 'Blotter Record', @date, @purpose, @processedBy, @status)"

                    Using docCmd As New MySqlCommand(docQuery, conn)
                        docCmd.Parameters.AddWithValue("@resident", txtName.Text)
                        docCmd.Parameters.AddWithValue("@date", dtDateReported.Value.ToString("yyyy-MM-dd"))
                        docCmd.Parameters.AddWithValue("@purpose", prpose.Text)
                        docCmd.Parameters.AddWithValue("@processedBy", txtProcessed.Text)
                        docCmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                        docCmd.ExecuteNonQuery()
                    End Using
                End If

            End Using

            MessageBox.Show("Blotter record " & If(editMode, "updated", "saved") & " successfully.")

            ' Reload the documentreq form
            Dim docForm As New documentreq()
            docForm.adminRef = adminRef
            adminRef.LoadForm(docForm)

        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message)
        End Try
    End Sub

End Class
