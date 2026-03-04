Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
    Dim cmd As MySqlCommand
    Dim reader As MySqlDataReader

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel2.BringToFront()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs)
    End Sub

    Private Sub PictureBox1_Click_2(sender As Object, e As EventArgs)
    End Sub

    Private Sub PictureBox1_Click_3(sender As Object, e As EventArgs) Handles PictureBox1.Click
    End Sub

    Private Sub Username_TextChanged(sender As Object, e As EventArgs)
    End Sub

    Private Sub Guna2TextBox1_TextChanged(sender As Object, e As EventArgs)
    End Sub

    Private Sub Guna2TextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
    End Sub

    Private Sub Guna2PictureBox1_Click(sender As Object, e As EventArgs) Handles Guna2PictureBox1.Click
        Guna2TextBox1.Clear()

    End Sub

    Private Sub Guna2TextBox2_Click(sender As Object, e As EventArgs) Handles Guna2TextBox2.Click
        Guna2TextBox2.Clear()
    End Sub


    Private Sub Guna2GradientButton1_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton1.Click
        Try
            conn.Open()
            Dim username As String = Guna2TextBox1.Text.Trim()
            Dim password As String = Guna2TextBox2.Text.Trim()

            cmd = New MySqlCommand("SELECT * FROM accounts WHERE username=@username AND password=@password", conn)
            cmd.Parameters.AddWithValue("@username", username)
            cmd.Parameters.AddWithValue("@password", password)

            reader = cmd.ExecuteReader()

            If reader.HasRows Then
                reader.Read()
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                If username.ToLower() = "user" Then
                    Dim userForm As New User()
                    userForm.Show()
                Else
                    Dim adminForm As New admin()
                    adminForm.Show()
                End If

                Me.Hide()
            Else
                MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Connection failed: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub Guna2GradientButton3_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton3.Click
        Application.Exit()
    End Sub

    Private Sub Guna2PictureBox3_Click(sender As Object, e As EventArgs) Handles Guna2PictureBox3.Click
    End Sub
End Class
