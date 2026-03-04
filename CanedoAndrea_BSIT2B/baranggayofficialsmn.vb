Imports MySql.Data.MySqlClient

Public Class baranggayofficialsmn
    Public adminRef As admin

    Public Sub LoadOfficials()
        dgvbrgy.Rows.Clear()
        dgvbrgy.Columns.Clear()

        dgvbrgy.Columns.Add("FullName", "Full Name")
        dgvbrgy.Columns.Add("Position", "Position")
        dgvbrgy.Columns.Add("TermStart", "Term Start")
        dgvbrgy.Columns.Add("TermEnd", "Term End")
        dgvbrgy.Columns.Add("Status", "Status")

        Dim idColumn As New DataGridViewTextBoxColumn()
        idColumn.Name = "official_id"
        idColumn.HeaderText = "Official ID"
        idColumn.Visible = False
        dgvbrgy.Columns.Add(idColumn)

        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim sql As String = "SELECT official_id, CONCAT(last_name, ', ', first_name, ' ', middle_name, ' ', suffix_name) AS full_name, position, term_start_date, term_end_date, status FROM barangay_officials"
                Using cmd As New MySqlCommand(sql, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            dgvbrgy.Rows.Add(
                                reader("full_name").ToString(),
                                reader("position").ToString(),
                                Convert.ToDateTime(reader("term_start_date")).ToString("yyyy-MM-dd"),
                                Convert.ToDateTime(reader("term_end_date")).ToString("yyyy-MM-dd"),
                                reader("status").ToString(),
                                reader("official_id").ToString()
                            )
                        End While
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading officials: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub baranggayofficialsmn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOfficials()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim brgyForm As New brgyoffic(Me)
        brgyForm.adminRef = adminRef
        adminRef.LoadForm(brgyForm)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If dgvbrgy.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to edit.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvbrgy.SelectedRows(0)
        Dim officialID As String = selectedRow.Cells("official_id").Value.ToString()

        Dim editForm As New brgyoffic(Me)
        editForm.adminRef = adminRef
        editForm.Tag = "edit"
        editForm.officialID = officialID

        adminRef.LoadForm(editForm)
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If dgvbrgy.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to delete.")
            Return
        End If

        Dim result = MessageBox.Show("Are you sure you want to delete this official?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result <> DialogResult.Yes Then
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvbrgy.SelectedRows(0)
        Dim officialID As String = selectedRow.Cells("official_id").Value.ToString()

        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim deleteQuery As String = "DELETE FROM barangay_officials WHERE official_id = @id"
                Using cmd As New MySqlCommand(deleteQuery, conn)
                    cmd.Parameters.AddWithValue("@id", officialID)
                    cmd.ExecuteNonQuery()
                End Using

                dgvbrgy.Rows.Remove(selectedRow)

                MessageBox.Show("Official deleted successfully.")
            Catch ex As Exception
                MessageBox.Show("Error deleting official: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub dgvbrgy_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbrgy.CellContentClick
    End Sub
End Class
