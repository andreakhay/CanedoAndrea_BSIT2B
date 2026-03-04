Imports MySql.Data.MySqlClient

Public Class userbrgy

    Private Sub userbrgy_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBrgyData()
    End Sub

    Public Sub LoadBrgyData()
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
                MessageBox.Show("Error loading barangay officials: " & ex.Message)
            End Try
        End Using
    End Sub

End Class
