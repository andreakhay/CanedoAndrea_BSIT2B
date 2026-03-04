Imports MySql.Data.MySqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class dashboard

    Private Sub dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateResidentCount()
        UpdateRequestCount()
        UpdateIncidentReportCount()
        LoadDashboardChart()
    End Sub

    Private Sub Guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel1.Paint
    End Sub

    Private Sub Guna2Panel2_Paint(sender As Object, e As PaintEventArgs)
    End Sub

    Private Sub noresidents_Click(sender As Object, e As EventArgs) Handles noresidents.Click
        UpdateResidentCount()
        LoadDashboardChart()
    End Sub

    Private Sub norequests_Click(sender As Object, e As EventArgs) Handles norequests.Click
        UpdateRequestCount()
        LoadDashboardChart()
    End Sub

    Private Sub noreports_Click(sender As Object, e As EventArgs) Handles noreports.Click
        UpdateIncidentReportCount()
        LoadDashboardChart()
    End Sub

    Private Sub UpdateResidentCount()
        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM resident_data", conn)
            Try
                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                noresidents.Text = count.ToString()
            Catch ex As Exception
                MessageBox.Show("Error loading resident count: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub UpdateRequestCount()
        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM document_requests", conn)
            Try
                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                norequests.Text = count.ToString()
            Catch ex As Exception
                MessageBox.Show("Error loading request count: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub UpdateIncidentReportCount()
        Using conn As New MySqlConnection("server=localhost;user id=root;password=;database=dbac")
            Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM incident_reports", conn)
            Try
                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                noreports.Text = count.ToString()
            Catch ex As Exception
                MessageBox.Show("Error loading incident report count: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub LoadDashboardChart()
        chartOverview.Series.Clear()
        chartOverview.ChartAreas.Clear()
        chartOverview.Titles.Clear()

        ' Add chart area
        Dim chartArea As New ChartArea("MainArea")
        chartOverview.ChartAreas.Add(chartArea)

        ' Create new series
        Dim series As New Series("Summary")
        series.ChartType = SeriesChartType.Column
        series.IsValueShownAsLabel = True
        series.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        ' Add data from labels
        series.Points.AddXY("Residents", Integer.Parse(noresidents.Text))
        series.Points.AddXY("Requests", Integer.Parse(norequests.Text))
        series.Points.AddXY("Incidents", Integer.Parse(noreports.Text))

        chartOverview.Series.Add(series)
    End Sub

End Class
