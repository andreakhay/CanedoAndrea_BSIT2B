Imports MySql.Data.MySqlClient

Public Class addnewresident
    Public Property adminRef As admin
    Public Property editMode As Boolean = False
    Public Property residentID As String

    Public Sub prefillData(
        lastName As String,
        firstName As String,
        middleName As String,
        suffixName As String,
        sex As String,
        birthdate As Date,
        age As String,
        bloodType As String,
        voterStatus As String,
        nationality As String,
        religion As String,
        employmentStatus As String,
        civilStatus As String,
        contactNumber As String,
        address As String
    )
        txtLastName.Text = lastName
        txtFirstName.Text = firstName
        txtMiddleName.Text = middleName
        txtSuffixName.Text = suffixName
        cmbSex.SelectedItem = sex
        dtpBirthdate.Value = birthdate
        txtage.Text = age
        cb_bloodtype.SelectedItem = bloodType
        cb_voter.SelectedItem = voterStatus
        txt_nationality.Text = nationality
        txt_religion.Text = religion
        cb_employment.SelectedItem = employmentStatus
        cmbCivilStatus.SelectedItem = civilStatus
        txtContact.Text = contactNumber
        txt_address.Text = address
    End Sub

    Private Sub cncelbtn_Click(sender As Object, e As EventArgs) Handles cncelbtn.Click
        If adminRef IsNot Nothing Then
            Dim residentForm As New resident()
            residentForm.adminRef = adminRef
            residentForm.TopLevel = False
            residentForm.FormBorderStyle = FormBorderStyle.None
            residentForm.Dock = DockStyle.Fill
            adminRef.Panel5.Controls.Clear()
            adminRef.Panel5.Controls.Add(residentForm)
            residentForm.Show()
        End If
    End Sub

    Private Sub savtbtn_Click(sender As Object, e As EventArgs) Handles savtbtn.Click
        ' === VALIDATION ===
        If String.IsNullOrWhiteSpace(txtLastName.Text) OrElse
           String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse
           cmbSex.SelectedIndex = -1 OrElse
           cb_bloodtype.SelectedIndex = -1 OrElse
           cb_voter.SelectedIndex = -1 OrElse
           cb_employment.SelectedIndex = -1 OrElse
           cmbCivilStatus.SelectedIndex = -1 Then

            MessageBox.Show("Please fill in all required fields.")
            Return
        End If

        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Dim query As String

        If editMode Then
            query = "UPDATE resident_data SET 
                    last_name=@ln, first_name=@fn, middle_name=@mn, suffix_name=@sn, sex=@sex,
                    birthdate=@dob, age=@age, blood_type=@bt, voter_status=@vs, nationality=@nat,
                    religion=@rel, employment_status=@emp, civil_status=@cs, contact_number=@cn,
                    address=@addr
                 WHERE resident_id=@id"
        Else
            query = "INSERT INTO resident_data (
                    resident_id, last_name, first_name, middle_name, suffix_name, sex,
                    birthdate, age, blood_type, voter_status, nationality, religion,
                    employment_status, civil_status, contact_number, address)
                 VALUES (
                    UUID(), @ln, @fn, @mn, @sn, @sex, @dob, @age, @bt, @vs, @nat, @rel,
                    @emp, @cs, @cn, @addr)"
        End If

        Using conn As New MySqlConnection(connStr)
            Using cmd As New MySqlCommand(query, conn)
                ' === BIND PARAMETERS ===
                cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim())
                cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim())
                cmd.Parameters.AddWithValue("@mn", txtMiddleName.Text.Trim())
                cmd.Parameters.AddWithValue("@sn", txtSuffixName.Text.Trim())
                cmd.Parameters.AddWithValue("@sex", cmbSex.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@dob", dtpBirthdate.Value.Date)
                cmd.Parameters.AddWithValue("@age", txtage.Text.Trim())
                cmd.Parameters.AddWithValue("@bt", cb_bloodtype.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@vs", cb_voter.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@nat", txt_nationality.Text.Trim())
                cmd.Parameters.AddWithValue("@rel", txt_religion.Text.Trim())
                cmd.Parameters.AddWithValue("@emp", cb_employment.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@cs", cmbCivilStatus.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@cn", txtContact.Text.Trim())
                cmd.Parameters.AddWithValue("@addr", txt_address.Text.Trim())

                If editMode Then
                    cmd.Parameters.AddWithValue("@id", residentID)
                End If

                Try
                    conn.Open()
                    Dim result As Integer = cmd.ExecuteNonQuery()

                    If result > 0 Then
                        MessageBox.Show("Resident saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' === RETURN TO RESIDENT FORM ===
                        If adminRef IsNot Nothing Then
                            Dim residentForm As New resident()
                            residentForm.adminRef = adminRef
                            residentForm.TopLevel = False
                            residentForm.FormBorderStyle = FormBorderStyle.None
                            residentForm.Dock = DockStyle.Fill
                            adminRef.Panel5.Controls.Clear()
                            adminRef.Panel5.Controls.Add(residentForm)
                            residentForm.Show()
                        End If
                    Else
                        MessageBox.Show("No changes saved.")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error saving resident: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub addnewresident_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class