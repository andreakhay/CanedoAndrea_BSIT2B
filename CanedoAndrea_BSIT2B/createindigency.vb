Imports MySql.Data.MySqlClient

Public Class createindigency
    Public adminRef As admin
    Public docRef As documentreq
    Public editMode As Boolean = False
    Public indigencyID As String = ""

    Private Sub createindigency_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtRequest.Value = Date.Today
        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange({"Pending", "Processing", "Approved", "Released", "Rejected", "Cancelled"})
        cmbStatus.SelectedIndex = 0

        If editMode AndAlso indigencyID <> "" Then
            PrefillData()
        End If
    End Sub

    Private Sub PrefillData()
        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
                conn.Open()
                Dim query As String = "SELECT * FROM barangay_indigency WHERE indigency_id = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", indigencyID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtLname.Text = reader("last_name").ToString()
                            txtFname.Text = reader("first_name").ToString()
                            txtMname.Text = reader("middle_name").ToString()
                            txtSuffix.Text = reader("suffix_name").ToString()
                            cmbSex.Text = reader("sex").ToString()
                            cmbCivil.Text = reader("civil_status").ToString()
                            dtBdate.Value = Convert.ToDateTime(reader("birthdate"))
                            txtContact.Text = reader("contact_number").ToString()
                            txtAddress.Text = reader("address").ToString()
                            dtRequest.Value = Convert.ToDateTime(reader("request_date"))
                            txtProcessed.Text = reader("processed_by").ToString()
                            cmbStatus.Text = reader("status").ToString()
                            txtAmount.Text = reader("amount").ToString()
                            prpose.Text = reader("purpose").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading indigency data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If adminRef IsNot Nothing Then
            If docRef Is Nothing Then
                docRef = New documentreq()
                docRef.adminRef = adminRef
            End If
            docRef.cmbFilter.SelectedItem = "Barangay Indigency"
            adminRef.LoadForm(docRef)
            docRef.LoadFilteredDocuments()
        End If
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        If txtLname.Text.Trim() = "" OrElse txtFname.Text.Trim() = "" OrElse cmbSex.Text = "" OrElse cmbCivil.Text = "" OrElse
           txtAddress.Text.Trim() = "" OrElse txtProcessed.Text.Trim() = "" OrElse cmbStatus.Text = "" OrElse prpose.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all required fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim parsedAmount As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Trim(), parsedAmount) Then
            MessageBox.Show("Please enter a valid numeric amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=dbac")
                conn.Open()

                Dim query As String
                If editMode Then
                    query = "UPDATE barangay_indigency SET
                            last_name = @lname,
                            first_name = @fname,
                            middle_name = @mname,
                            suffix_name = @suffix,
                            sex = @sex,
                            civil_status = @civil,
                            birthdate = @bdate,
                            contact_number = @contact,
                            address = @address,
                            request_date = @rdate,
                            processed_by = @processed,
                            status = @status,
                            amount = @amount,
                            purpose = @purpose
                         WHERE indigency_id = @id"
                Else
                    query = "INSERT INTO barangay_indigency 
                         (last_name, first_name, middle_name, suffix_name, sex, civil_status, birthdate, contact_number, address, request_date, processed_by, status, amount, purpose) 
                         VALUES 
                         (@lname, @fname, @mname, @suffix, @sex, @civil, @bdate, @contact, @address, @rdate, @processed, @status, @amount, @purpose)"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lname", txtLname.Text.Trim())
                    cmd.Parameters.AddWithValue("@fname", txtFname.Text.Trim())
                    cmd.Parameters.AddWithValue("@mname", txtMname.Text.Trim())
                    cmd.Parameters.AddWithValue("@suffix", txtSuffix.Text.Trim())
                    cmd.Parameters.AddWithValue("@sex", cmbSex.Text)
                    cmd.Parameters.AddWithValue("@civil", cmbCivil.Text)
                    cmd.Parameters.AddWithValue("@bdate", dtBdate.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim())
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())
                    cmd.Parameters.AddWithValue("@rdate", dtRequest.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@processed", txtProcessed.Text.Trim())
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                    cmd.Parameters.AddWithValue("@amount", parsedAmount)
                    cmd.Parameters.AddWithValue("@purpose", prpose.Text.Trim())

                    If editMode Then
                        cmd.Parameters.AddWithValue("@id", indigencyID)
                    End If

                    cmd.ExecuteNonQuery()
                End Using

                If Not editMode Then
                    Dim fullName As String = $"{txtFname.Text.Trim()} {txtMname.Text.Trim()} {txtLname.Text.Trim()} {txtSuffix.Text.Trim()}".Trim()
                    Dim docQuery As String = "INSERT INTO document_requests (resident_name, document_type, request_date, purpose, processed_by, status)
                                          VALUES (@resident, 'Barangay Indigency', @date, @purpose, @processedBy, @status)"

                    Using docCmd As New MySqlCommand(docQuery, conn)
                        docCmd.Parameters.AddWithValue("@resident", fullName)
                        docCmd.Parameters.AddWithValue("@date", dtRequest.Value.ToString("yyyy-MM-dd"))
                        docCmd.Parameters.AddWithValue("@purpose", prpose.Text.Trim())
                        docCmd.Parameters.AddWithValue("@processedBy", txtProcessed.Text.Trim())
                        docCmd.Parameters.AddWithValue("@status", cmbStatus.Text)
                        docCmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MessageBox.Show("Indigency record " & If(editMode, "updated", "saved") & " successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If adminRef IsNot Nothing Then
                If docRef Is Nothing Then
                    docRef = New documentreq()
                    docRef.adminRef = adminRef
                End If
                docRef.cmbFilter.SelectedItem = "Barangay Indigency"
                adminRef.LoadForm(docRef)
                docRef.LoadFilteredDocuments()
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving indigency data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
