Imports MySql.Data.MySqlClient

Public Class resident
    Public Property adminRef As admin

    Private Sub resident_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If dgv_resident.Columns("ResidentID") Is Nothing Then
            dgv_resident.Columns.Add("ResidentID", "ID")
            dgv_resident.Columns("ResidentID").Visible = False
        End If
        LoadResidents()
    End Sub

    Public Sub LoadResidents()
        dgv_resident.Rows.Clear()

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "SELECT * FROM resident_data"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()

            Try
                conn.Open()
                adapter.Fill(table)

                For Each row As DataRow In table.Rows
                    Dim fullName As String = row("last_name") & ", " & row("first_name") & " " & row("middle_name") & " " & row("suffix_name")
                    Dim birthDateFormatted As String = Convert.ToDateTime(row("birthdate")).ToString("MM/dd/yyyy")

                    dgv_resident.Rows.Add(
                        fullName,
                        row("sex"),
                        row("address"),
                        birthDateFormatted,
                        row("civil_status"),
                        row("contact_number"),
                        row("resident_id")
                    )
                Next
            Catch ex As Exception
                MessageBox.Show("Error loading residents: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim addForm As New addnewresident()
        addForm.adminRef = adminRef
        addForm.editMode = False
        addForm.TopLevel = False
        addForm.FormBorderStyle = FormBorderStyle.None
        addForm.Dock = DockStyle.Fill
        adminRef.residentFormInstance = Me
        adminRef.Panel5.Controls.Clear()
        adminRef.Panel5.Controls.Add(addForm)
        addForm.Show()
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If dgv_resident.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a resident to edit.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgv_resident.SelectedRows(0)
        Dim residentID As String = selectedRow.Cells("ResidentID").Value.ToString()

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "SELECT * FROM resident_data WHERE resident_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", residentID)

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim editForm As New addnewresident()
                    editForm.adminRef = adminRef
                    editForm.editMode = True
                    editForm.residentID = residentID
                    editForm.TopLevel = False
                    editForm.FormBorderStyle = FormBorderStyle.None
                    editForm.Dock = DockStyle.Fill
                    adminRef.residentFormInstance = Me

                    editForm.prefillData(
                        reader("last_name"),
                        reader("first_name"),
                        reader("middle_name"),
                        reader("suffix_name"),
                        reader("sex"),
                        Convert.ToDateTime(reader("birthdate")),
                        reader("age"),
                        reader("blood_type"),
                        reader("voter_status"),
                        reader("nationality"),
                        reader("religion"),
                        reader("employment_status"),
                        reader("civil_status"),
                        reader("contact_number"),
                        reader("address")
                    )

                    adminRef.Panel5.Controls.Clear()
                    adminRef.Panel5.Controls.Add(editForm)
                    editForm.Show()
                End If
            Catch ex As Exception
                MessageBox.Show("Error editing resident: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If dgv_resident.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a resident to delete.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgv_resident.SelectedRows(0)
        Dim residentID As String = selectedRow.Cells("ResidentID").Value.ToString()

        If MessageBox.Show("Are you sure you want to delete this resident?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "DELETE FROM resident_data WHERE resident_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", residentID)

            Try
                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    dgv_resident.Rows.Remove(selectedRow)
                    MessageBox.Show("Resident deleted successfully.")
                Else
                    MessageBox.Show("Resident not found.")
                End If
            Catch ex As Exception
                MessageBox.Show("Error deleting resident: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

End Class
