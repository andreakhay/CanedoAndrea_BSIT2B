Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class brgyoffic
    Public adminRef As admin
    Private parentForm As baranggayofficialsmn
    Public Property officialID As String ' For edit mode

    ' Constructor
    Public Sub New(parent As baranggayofficialsmn)
        InitializeComponent()
        parentForm = parent
    End Sub

    ' Load form
    Private Sub brgyoffic_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        statuscmb.Items.Clear()
        statuscmb.Items.AddRange(New String() {"Active", "Inactive", "Term Ended"})

        If Me.Tag Is Nothing Then
            ClearFields()
        ElseIf Me.Tag.ToString() = "edit" AndAlso Not String.IsNullOrEmpty(officialID) Then
            LoadOfficialData(officialID)
        End If
    End Sub

    ' Go Back button
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        If adminRef IsNot Nothing Then
            adminRef.Panel5.Controls.Clear()
            adminRef.Panel5.Controls.Add(parentForm)
            parentForm.Dock = DockStyle.Fill
            parentForm.Show()
        End If
    End Sub

    ' Save/Add button
    Private Sub savebtnn_Click(sender As Object, e As EventArgs) Handles savebtnn.Click
        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()

                Dim isEditMode As Boolean = Me.Tag IsNot Nothing AndAlso Me.Tag.ToString() = "edit"
                Dim id As String = If(savebtnn.Tag IsNot Nothing, savebtnn.Tag.ToString(), "")

                Dim query As String
                If isEditMode Then
                    query = "UPDATE barangay_officials SET 
                                last_name = @lastName, 
                                first_name = @firstName, 
                                middle_name = @middleName, 
                                suffix_name = @suffixName, 
                                sex = @sex, 
                                birthdate = @birthdate, 
                                civil_status = @civilStatus, 
                                contact_number = @contactNumber, 
                                position = @position, 
                                term_start_date = @termStart, 
                                term_end_date = @termEnd,
                                status = @status
                             WHERE official_id = @id"
                Else
                    query = "INSERT INTO barangay_officials 
                             (last_name, first_name, middle_name, suffix_name, sex, birthdate, civil_status, contact_number, position, term_start_date, term_end_date, status) 
                             VALUES 
                             (@lastName, @firstName, @middleName, @suffixName, @sex, @birthdate, @civilStatus, @contactNumber, @position, @termStart, @termEnd, @status)"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@middleName", txtMiddleName.Text.Trim())
                    cmd.Parameters.AddWithValue("@suffixName", txtSuffixName.Text.Trim())
                    cmd.Parameters.AddWithValue("@sex", cmbSex.SelectedItem?.ToString())
                    cmd.Parameters.AddWithValue("@birthdate", dtpBirthdate.Value.Date)
                    cmd.Parameters.AddWithValue("@civilStatus", cmbCivilStatus.SelectedItem?.ToString())
                    cmd.Parameters.AddWithValue("@contactNumber", txtContactNumber.Text.Trim())
                    cmd.Parameters.AddWithValue("@position", txtPosition.Text.Trim())
                    cmd.Parameters.AddWithValue("@termStart", dtpStart.Value.Date)
                    cmd.Parameters.AddWithValue("@termEnd", dtpEnd.Value.Date)
                    cmd.Parameters.AddWithValue("@status", statuscmb.SelectedItem?.ToString())

                    If isEditMode Then
                        cmd.Parameters.AddWithValue("@id", id)
                    End If

                    Dim affected = cmd.ExecuteNonQuery()
                    If affected > 0 Then
                        MessageBox.Show(If(isEditMode, "Updated successfully!", "Saved successfully!"), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        parentForm.LoadOfficials() ' Refresh DGV
                        Guna2Button2.PerformClick() ' Return to main form
                    Else
                        MessageBox.Show("No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Error saving: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Load official data for editing
    Private Sub LoadOfficialData(id As String)
        Dim connStr As String = "server=localhost;user id=root;password=;database=dbac"
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "SELECT * FROM barangay_officials WHERE official_id = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Dim reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        txtLastName.Text = reader("last_name").ToString()
                        txtFirstName.Text = reader("first_name").ToString()
                        txtMiddleName.Text = reader("middle_name").ToString()
                        txtSuffixName.Text = reader("suffix_name").ToString()
                        cmbSex.SelectedItem = reader("sex").ToString()
                        dtpBirthdate.Value = Convert.ToDateTime(reader("birthdate"))
                        cmbCivilStatus.SelectedItem = reader("civil_status").ToString()
                        txtContactNumber.Text = reader("contact_number").ToString()
                        txtPosition.Text = reader("position").ToString()
                        dtpStart.Value = Convert.ToDateTime(reader("term_start_date"))
                        dtpEnd.Value = Convert.ToDateTime(reader("term_end_date"))
                        statuscmb.SelectedItem = reader("status").ToString()

                        savebtnn.Tag = id ' Store for update
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Failed to load data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Clear all fields (Add Mode)
    Private Sub ClearFields()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMiddleName.Clear()
        txtSuffixName.Clear()
        cmbSex.SelectedIndex = -1
        dtpBirthdate.Value = DateTime.Now
        cmbCivilStatus.SelectedIndex = -1
        txtContactNumber.Clear()
        txtPosition.Clear()
        dtpStart.Value = DateTime.Now
        dtpEnd.Value = DateTime.Now
        statuscmb.SelectedIndex = -1
    End Sub
End Class
