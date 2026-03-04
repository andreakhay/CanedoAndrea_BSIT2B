Imports MySql.Data.MySqlClient
Imports System.Runtime.CompilerServices

Public Class documentreq
    Public adminRef As admin

    Private Sub documentreq_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbFilter.Items.Clear()
        cmbFilter.Items.AddRange(New String() {
            "All",
            "Barangay Clearance",
            "Certificate of Residency",
            "Certificate of Indigency",
            "Business Permit Application",
            "Barangay ID Issuance"
        })
        cmbFilter.SelectedIndex = 0

        SetupDocumentGrid()
        LoadFilteredDocuments()
    End Sub

    Private Sub SetupDocumentGrid()
        dgvDocuments.Columns.Clear()
        dgvDocuments.Rows.Clear()

        ' ✅ Add hidden request_id column
        dgvDocuments.Columns.Add("RequestID", "Request ID")
        dgvDocuments.Columns("RequestID").Visible = False

        dgvDocuments.Columns.Add("ResidentName", "Resident Name")
        dgvDocuments.Columns.Add("DocType", "Document Type")
        dgvDocuments.Columns.Add("RequestDate", "Request Date")
        dgvDocuments.Columns.Add("Purpose", "Purpose")
        dgvDocuments.Columns.Add("ProcessedBy", "Processed By")
        dgvDocuments.Columns.Add("Status", "Status")
    End Sub

    Public Sub LoadFilteredDocuments()
        dgvDocuments.Rows.Clear()

        Dim filter As String = cmbFilter.SelectedItem.ToString()

        Try
            Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
                conn.Open()

                Dim query As String = "SELECT * FROM document_requests"
                If filter <> "All" Then
                    query &= " WHERE document_type = @filter"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If filter <> "All" Then
                        cmd.Parameters.AddWithValue("@filter", filter)
                    End If

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim requestID As String = reader.SafeGet("request_id")
                            Dim fullName As String = reader.SafeGet("resident_name")
                            Dim docType As String = reader.SafeGet("document_type")
                            Dim reqDate As String = reader.SafeGet("request_date", "yyyy-MM-dd")
                            Dim purpose As String = reader.SafeGet("purpose")
                            Dim processedBy As String = reader.SafeGet("processed_by")
                            Dim status As String = reader.SafeGet("status")

                            ' ✅ Include requestID in first (hidden) column
                            dgvDocuments.Rows.Add(requestID, fullName, docType, reqDate, purpose, processedBy, status)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading documents: " & ex.Message)
        End Try
    End Sub

    Private Sub cmbFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilter.SelectedIndexChanged
        LoadFilteredDocuments()
    End Sub

    Private Sub btnAddClearance_Click(sender As Object, e As EventArgs) Handles clrance.Click
        Dim form As New createbrgycert With {.adminRef = adminRef, .docRef = Me, .editMode = False}
        adminRef.LoadForm(form)
    End Sub

    Private Sub btnAddIndigency_Click(sender As Object, e As EventArgs) Handles indigency.Click
        Dim form As New createindigency With {.adminRef = adminRef, .docRef = Me, .editMode = False}
        adminRef.LoadForm(form)
    End Sub

    Private Sub btnAddBlotter_Click(sender As Object, e As EventArgs) Handles blotter.Click
        Dim form As New createblotter With {.adminRef = adminRef, .docRef = Me, .editMode = False}
        adminRef.LoadForm(form)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvDocuments.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a transaction to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirmResult = DialogResult.Yes Then
            Try
                ' ✅ request_id is now in column index 0
                Dim requestID As String = dgvDocuments.SelectedRows(0).Cells(0).Value.ToString()

                Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
                    conn.Open()

                    Dim query As String = "DELETE FROM document_requests WHERE request_id = @id"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id", requestID)
                        Dim rowsAffected = cmd.ExecuteNonQuery()

                        If rowsAffected > 0 Then
                            dgvDocuments.Rows.RemoveAt(dgvDocuments.SelectedRows(0).Index)
                            MessageBox.Show("Transaction deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("Deletion failed. Record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using

            Catch ex As Exception
                MessageBox.Show("Error deleting transaction: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class

' ✅ Extension Methods
Module MySqlExtensions
    <Extension()>
    Public Function HasColumn(reader As MySqlDataReader, columnName As String) As Boolean
        For i As Integer = 0 To reader.FieldCount - 1
            If reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function

    <Extension()>
    Public Function SafeGet(reader As MySqlDataReader, columnName As String, Optional dateFormat As String = "") As String
        If reader.HasColumn(columnName) AndAlso Not IsDBNull(reader(columnName)) Then
            If Not String.IsNullOrWhiteSpace(dateFormat) AndAlso TypeOf reader(columnName) Is Date Then
                Return Convert.ToDateTime(reader(columnName)).ToString(dateFormat)
            End If
            Return reader(columnName).ToString()
        End If
        Return ""
    End Function
End Module
