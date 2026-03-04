Imports MySql.Data.MySqlClient

Public Class addtransac
    Public Property adminRef As admin
    Public Property editMode As Boolean = False
    Public Property transactionID As String

    Public Sub prefillData(residentName As String, transactionType As String, transactionDate As Date,
                           amount As String, status As String, processedBy As String,
                           paymentMethod As String,
                           itemIssued As String, quantity As String, remarks As String)

        txtName.Text = residentName
        cmbType.Text = transactionType
        dtpTransactionDate.Value = transactionDate
        txtAmount.Text = amount
        cmbStatus.Text = status
        txtProcessedBy.Text = processedBy
        cmbPaymentMethod.Text = paymentMethod
        cmbItemIssued.Text = itemIssued
        txtQuantity.Text = quantity
        txtRemarks.Text = remarks
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If adminRef IsNot Nothing Then
            Dim transList As New transactions()
            transList.adminRef = adminRef
            transList.TopLevel = False
            transList.FormBorderStyle = FormBorderStyle.None
            transList.Dock = DockStyle.Fill
            adminRef.Panel5.Controls.Clear()
            adminRef.Panel5.Controls.Add(transList)
            transList.Show()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse
           String.IsNullOrWhiteSpace(txtAmount.Text) OrElse
           cmbType.SelectedIndex = -1 OrElse
           cmbPaymentMethod.SelectedIndex = -1 OrElse
           cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Dim query As String

        If editMode Then
            query = "UPDATE barangay_transactions SET 
                        resident_name=@resident_name, amount=@amount, processed_by=@processedBy,
                        transaction_type=@type, payment_method=@method, status=@status,
                        transaction_date=@tdate,
                        item_issued=@item, quantity=@qty, remarks=@remarks
                     WHERE transaction_id=@id"
        Else
            query = "INSERT INTO barangay_transactions (
                        resident_name, amount, processed_by,
                        transaction_type, payment_method, status,
                        transaction_date, item_issued, quantity, remarks
                    ) VALUES (
                        @resident_name, @amount, @processedBy, @type, @method, @status,
                        @tdate, @item, @qty, @remarks
                    )"
        End If

        Using conn As New MySqlConnection(connStr)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@resident_name", txtName.Text.Trim())
                cmd.Parameters.AddWithValue("@amount", txtAmount.Text.Trim())
                cmd.Parameters.AddWithValue("@processedBy", txtProcessedBy.Text.Trim())
                cmd.Parameters.AddWithValue("@type", cmbType.Text.Trim())
                cmd.Parameters.AddWithValue("@method", cmbPaymentMethod.Text.Trim())
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text.Trim())
                cmd.Parameters.AddWithValue("@tdate", dtpTransactionDate.Value.Date)
                cmd.Parameters.AddWithValue("@item", cmbItemIssued.Text.Trim())
                cmd.Parameters.AddWithValue("@qty", txtQuantity.Text.Trim())
                cmd.Parameters.AddWithValue("@remarks", txtRemarks.Text.Trim())

                If editMode Then
                    cmd.Parameters.AddWithValue("@id", transactionID)
                End If

                Try
                    conn.Open()
                    Dim result As Integer = cmd.ExecuteNonQuery()

                    If result > 0 Then
                        MessageBox.Show("Transaction saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        If adminRef IsNot Nothing Then
                            Dim transList As New transactions()
                            transList.adminRef = adminRef
                            transList.TopLevel = False
                            transList.FormBorderStyle = FormBorderStyle.None
                            transList.Dock = DockStyle.Fill
                            adminRef.Panel5.Controls.Clear()
                            adminRef.Panel5.Controls.Add(transList)
                            transList.Show()
                        End If
                    Else
                        MessageBox.Show("No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error saving transaction: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub addtransac_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbItemIssued.Items.Clear()
        cmbItemIssued.Items.AddRange(New String() {
            "Food Pack", "Medical Assistance Kit", "Cash Aid", "School Supplies",
            "Relief Goods", "Livelihood Starter Kit", "Uniforms or IDs", "Office Supplies",
            "Construction Materials", "Barangay Clearance", "Certificate of Indigency",
            "Barangay ID", "Certificate of Residency", "Travel Clearance",
            "Business Permit", "Endorsement"
        })
        cmbItemIssued.SelectedIndex = -1

        cmbPaymentMethod.Items.Clear()
        cmbPaymentMethod.Items.AddRange(New String() {"Cash", "Check", "Voucher", "In-Kind"})
        cmbPaymentMethod.SelectedIndex = -1

        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange(New String() {"Pending", "Processing", "Released", "Returned", "Cancelled"})
        cmbStatus.SelectedIndex = -1

        cmbType.Items.Clear()
        cmbType.Items.AddRange(New String() {
            "Financial Assistance", "Medical Assistance", "Educational Support", "Relief Distribution",
            "Livelihood Grant", "Document Payment", "Barangay Project", "Others"
        })
        cmbType.SelectedIndex = -1
    End Sub

    Public Sub prefillData(residentName As String, transactionType As String, transactionDate As Date, issuedDate As Date, amount As String, status As String, processedBy As String, paymentMethod As String, itemIssued As String, quantity As String, remarks As String)
        txtName.Text = residentName
        cmbType.Text = transactionType
        dtpTransactionDate.Value = transactionDate
        dtpIssuedDate.Value = issuedDate
        txtAmount.Text = amount
        cmbStatus.Text = status
        txtProcessedBy.Text = processedBy
        cmbPaymentMethod.Text = paymentMethod
        cmbItemIssued.Text = itemIssued
        txtQuantity.Text = quantity
        txtRemarks.Text = remarks
    End Sub

End Class
