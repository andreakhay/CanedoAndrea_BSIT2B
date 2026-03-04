Imports MySql.Data.MySqlClient

Public Class transactions
    Public Property adminRef As admin

    Private Sub transactions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If dgv_transactions.Columns.Count = 0 Then
            dgv_transactions.Columns.Add("Resident Name", "Resident Name")
            dgv_transactions.Columns.Add("Transaction Type", "Transaction Type")
            dgv_transactions.Columns.Add("Transaction Date", "Transaction Date")
            dgv_transactions.Columns.Add("Amount", "Amount")
            dgv_transactions.Columns.Add("Status", "Status")
            dgv_transactions.Columns.Add("Processed By", "Processed By")
            dgv_transactions.Columns.Add("TransactionID", "Transaction ID")
            dgv_transactions.Columns("TransactionID").Visible = False
        End If

        LoadTransactions()
    End Sub

    Public Sub LoadTransactions()
        dgv_transactions.Rows.Clear()

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "SELECT transaction_id, resident_name, transaction_type, transaction_date, amount, status, processed_by FROM barangay_transactions"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()

            Try
                conn.Open()
                adapter.Fill(table)

                For Each row As DataRow In table.Rows
                    dgv_transactions.Rows.Add(
                        row("resident_name").ToString(),
                        row("transaction_type").ToString(),
                        Convert.ToDateTime(row("transaction_date")).ToString("MM/dd/yyyy"),
                        row("amount").ToString(),
                        row("status").ToString(),
                        row("processed_by").ToString(),
                        row("transaction_id").ToString()
                    )
                Next
            Catch ex As Exception
                MessageBox.Show("Error loading transactions: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim addForm As New addtransac()
        addForm.adminRef = adminRef
        addForm.editMode = False
        addForm.TopLevel = False
        addForm.FormBorderStyle = FormBorderStyle.None
        addForm.Dock = DockStyle.Fill
        adminRef.transactionFormInstance = Me
        adminRef.Panel5.Controls.Clear()
        adminRef.Panel5.Controls.Add(addForm)
        addForm.Show()
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If dgv_transactions.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a transaction to edit.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgv_transactions.SelectedRows(0)
        Dim transactionID As String = selectedRow.Cells("TransactionID").Value.ToString()

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "SELECT * FROM barangay_transactions WHERE transaction_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", transactionID)

            Try
                conn.Open()
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim editForm As New addtransac()
                    editForm.adminRef = adminRef
                    editForm.editMode = True
                    editForm.transactionID = transactionID
                    editForm.TopLevel = False
                    editForm.FormBorderStyle = FormBorderStyle.None
                    editForm.Dock = DockStyle.Fill
                    adminRef.transactionFormInstance = Me

                    editForm.prefillData(
                        reader("resident_name").ToString(),
                        reader("transaction_type").ToString(),
                        Convert.ToDateTime(reader("transaction_date")),
                        Convert.ToDateTime(reader("issued_date")),
                        reader("amount").ToString(),
                        reader("status").ToString(),
                        reader("processed_by").ToString(),
                        reader("payment_method").ToString(),
                        reader("item_issued").ToString(),
                        reader("quantity").ToString(),
                        reader("remarks").ToString()
                    )

                    adminRef.Panel5.Controls.Clear()
                    adminRef.Panel5.Controls.Add(editForm)
                    editForm.Show()
                End If
            Catch ex As Exception
                MessageBox.Show("Error editing transaction: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If dgv_transactions.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a transaction to delete.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgv_transactions.SelectedRows(0)
        Dim transactionID As String = selectedRow.Cells("TransactionID").Value.ToString()

        If MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim query As String = "DELETE FROM barangay_transactions WHERE transaction_id = @id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", transactionID)

            Try
                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    dgv_transactions.Rows.Remove(selectedRow)
                    MessageBox.Show("Transaction deleted successfully.")
                Else
                    MessageBox.Show("Transaction not found.")
                End If
            Catch ex As Exception
                MessageBox.Show("Error deleting transaction: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
