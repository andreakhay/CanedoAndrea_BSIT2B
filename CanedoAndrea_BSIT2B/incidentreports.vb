Imports MySql.Data.MySqlClient

Public Class incidentreports
    Public Property adminRef As admin

    Private Sub incidentreports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Add hidden incident_id column if it doesn't exist
        If dgvinci.Columns("IncidentID") Is Nothing Then
            dgvinci.Columns.Add("IncidentID", "ID")
            dgvinci.Columns("IncidentID").Visible = False
        End If

        LoadIncidentData()
    End Sub

    Public Sub LoadIncidentData()
        dgvinci.Rows.Clear()

        Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
            Dim query As String = "SELECT * FROM incident_reports ORDER BY incident_date DESC"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()

            Try
                conn.Open()
                adapter.Fill(table)

                For Each row As DataRow In table.Rows
                    dgvinci.Rows.Add(
                        row("incident_type").ToString(),
                        row("reported_by").ToString(),
                        Convert.ToDateTime(row("incident_date")).ToString("MM/dd/yyyy"),
                        row("status").ToString(),
                        row("action_taken").ToString(),
                        row("incident_id").ToString()
                    )
                Next
            Catch ex As Exception
                MessageBox.Show("Error loading incident data: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Dim addForm As New addincident()
        addForm.adminRef = adminRef
        addForm.incidentFormRef = Me
        addForm.editMode = False
        addForm.TopLevel = False
        addForm.FormBorderStyle = FormBorderStyle.None
        addForm.Dock = DockStyle.Fill

        adminRef.Panel5.Controls.Clear()
        adminRef.Panel5.Controls.Add(addForm)
        addForm.Show()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvinci.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to edit.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvinci.SelectedRows(0)
        Dim id As String = selectedRow.Cells("IncidentID").Value.ToString()

        Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
            Dim query As String = "SELECT * FROM incident_reports WHERE incident_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    Dim editForm As New addincident()
                    editForm.adminRef = adminRef
                    editForm.incidentFormRef = Me
                    editForm.editMode = True
                    editForm.incidentID = CInt(id)
                    editForm.TopLevel = False
                    editForm.FormBorderStyle = FormBorderStyle.None
                    editForm.Dock = DockStyle.Fill

                    editForm.prefillData(
                        reader("incident_type").ToString(),
                        reader("reported_by").ToString(),
                        Convert.ToDateTime(reader("incident_date")),
                        reader("status").ToString(),
                        reader("action_taken").ToString(),
                        reader("official_in_charge").ToString(),
                        reader("involved_parties").ToString(),
                        reader("description").ToString()
                    )

                    adminRef.Panel5.Controls.Clear()
                    adminRef.Panel5.Controls.Add(editForm)
                    editForm.Show()
                End If

            Catch ex As Exception
                MessageBox.Show("Error editing record: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvinci.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvinci.SelectedRows(0)
        Dim id As String = selectedRow.Cells("IncidentID").Value.ToString()

        If MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
            Dim query As String = "DELETE FROM incident_reports WHERE incident_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)

            Try
                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    dgvinci.Rows.Remove(selectedRow)
                    MessageBox.Show("Incident deleted successfully.")
                Else
                    MessageBox.Show("Incident not found.")
                End If
            Catch ex As Exception
                MessageBox.Show("Error deleting record: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
