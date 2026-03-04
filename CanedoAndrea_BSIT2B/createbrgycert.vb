Imports MySql.Data.MySqlClient

Public Class createbrgycert
    Public adminRef As admin
    Public editMode As Boolean = False
    Public clearanceID As String
    Public docRef As documentreq

    Private Sub createbrgycert_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpRequestDate.Value = Date.Today
        cmbStatus.SelectedIndex = 0

        If editMode Then
            LoadClearanceData()
        End If
    End Sub

    Private Sub LoadClearanceData()
        Try
            Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim query As String = "SELECT * FROM barangay_clearance WHERE clearance_id = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", clearanceID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtLastName.Text = reader("last_name").ToString()
                            txtFirstName.Text = reader("first_name").ToString()
                            txtMiddleName.Text = reader("middle_name").ToString()
                            txtSuffix.Text = reader("suffix").ToString()
                            txtAddress.Text = reader("address").ToString()
                            txtContact.Text = reader("contact_number").ToString()
                            cmbSex.Text = reader("sex").ToString()
                            cmbCivilStatus.Text = reader("civil_status").ToString()
                            dtpBirthdate.Value = Convert.ToDateTime(reader("birthdate"))
                            dtpRequestDate.Value = Convert.ToDateTime(reader("request_date"))
                            txtProcessedBy.Text = reader("processed_by").ToString()
                            cmbStatus.Text = reader("status").ToString()
                            txtAmount.Text = reader("amount").ToString()
                            prpose.Text = reader("purpose").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim docForm As New documentreq()
        docForm.adminRef = adminRef
        adminRef.LoadForm(docForm)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim lastName As String = txtLastName.Text.Trim()
        Dim firstName As String = txtFirstName.Text.Trim()
        Dim middleName As String = txtMiddleName.Text.Trim()
        Dim suffix As String = txtSuffix.Text.Trim()
        Dim address As String = txtAddress.Text.Trim()
        Dim contact As String = txtContact.Text.Trim()
        Dim sex As String = cmbSex.Text
        Dim civilStatus As String = cmbCivilStatus.Text
        Dim birthdate As Date = dtpBirthdate.Value.Date
        Dim requestDate As Date = dtpRequestDate.Value.Date
        Dim processedBy As String = txtProcessedBy.Text.Trim()
        Dim status As String = cmbStatus.Text
        Dim purpose As String = prpose.Text.Trim()
        Dim amount As Decimal

        If lastName = "" Or firstName = "" Or address = "" Or sex = "" Or
           civilStatus = "" Or processedBy = "" Or status = "" Or txtAmount.Text.Trim() = "" Or purpose = "" Then
            MessageBox.Show("Please fill in all required fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not Decimal.TryParse(txtAmount.Text.Trim(), amount) Then
            MessageBox.Show("Please enter a valid amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                Dim query As String
                If editMode Then
                    query = "UPDATE barangay_clearance SET
                            last_name=@last_name,
                            first_name=@first_name,
                            middle_name=@middle_name,
                            suffix=@suffix,
                            sex=@sex,
                            civil_status=@civil_status,
                            birthdate=@birthdate,
                            contact_number=@contact,
                            address=@address,
                            request_date=@request_date,
                            processed_by=@processed_by,
                            status=@status,
                            amount=@amount,
                            purpose=@purpose
                         WHERE clearance_id=@id"
                Else
                    query = "INSERT INTO barangay_clearance (
                            last_name, first_name, middle_name, suffix, sex,
                            civil_status, birthdate, contact_number, address,
                            request_date, processed_by, status, amount, purpose
                         ) VALUES (
                            @last_name, @first_name, @middle_name, @suffix, @sex,
                            @civil_status, @birthdate, @contact, @address,
                            @request_date, @processed_by, @status, @amount, @purpose
                         )"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@last_name", lastName)
                    cmd.Parameters.AddWithValue("@first_name", firstName)
                    cmd.Parameters.AddWithValue("@middle_name", middleName)
                    cmd.Parameters.AddWithValue("@suffix", suffix)
                    cmd.Parameters.AddWithValue("@sex", sex)
                    cmd.Parameters.AddWithValue("@civil_status", civilStatus)
                    cmd.Parameters.AddWithValue("@birthdate", birthdate)
                    cmd.Parameters.AddWithValue("@contact", contact)
                    cmd.Parameters.AddWithValue("@address", address)
                    cmd.Parameters.AddWithValue("@request_date", requestDate)
                    cmd.Parameters.AddWithValue("@processed_by", processedBy)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@purpose", purpose)

                    If editMode Then
                        cmd.Parameters.AddWithValue("@id", clearanceID)
                    End If

                    cmd.ExecuteNonQuery()
                End Using

                If Not editMode Then
                    Dim fullName As String = $"{firstName} {middleName} {lastName} {suffix}".Trim()
                    Dim docQuery As String = "INSERT INTO document_requests (resident_name, document_type, request_date, purpose, processed_by, status) 
                                          VALUES (@resident, 'Barangay Clearance', @date, @purpose, @processedBy, @status)"

                    Using docCmd As New MySqlCommand(docQuery, conn)
                        docCmd.Parameters.AddWithValue("@resident", fullName)
                        docCmd.Parameters.AddWithValue("@date", requestDate.ToString("yyyy-MM-dd"))
                        docCmd.Parameters.AddWithValue("@purpose", purpose)
                        docCmd.Parameters.AddWithValue("@processedBy", processedBy)
                        docCmd.Parameters.AddWithValue("@status", status)
                        docCmd.ExecuteNonQuery()
                    End Using
                End If

            End Using

            MessageBox.Show("Barangay Clearance " & If(editMode, "updated", "saved") & " successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim docForm As New documentreq()
            docForm.adminRef = adminRef
            adminRef.LoadForm(docForm)

        Catch ex As Exception
            MessageBox.Show("Error saving clearance: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
