Imports System.Data
Imports Npgsql
Imports System.Configuration
Imports System.Web.Script.Serialization

Partial Class Dashboard
    Inherits System.Web.UI.Page

    Public ChartDataJson As String
    Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("SupabaseConnection").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("role")?.ToString().ToLower() <> "admin" Then
            Response.Redirect("Default.aspx")
        End If

        If Not IsPostBack Then
            LoadAllChartData()
        End If
    End Sub

    Private Sub LoadAllChartData()
        Dim data = New With {
        .bar = GetStudentsPerCourse(),
        .topInstructors = GetTopInstructors(),
        .format = GetCourseFormatDistribution(),
        .topCourses = GetTopCourses(), ' 🔄 was .zero
        .timeline = GetEnrollmentTimeline(),
        .age = GetAgeDistribution()
    }

        Dim serializer As New JavaScriptSerializer()
        ChartDataJson = serializer.Serialize(data)
    End Sub

    ' ========== STUDENT INSIGHTS ==========

    Private Function GetEnrollmentTimeline()
        Dim monthlyCounts As New SortedDictionary(Of String, Integer)

        ' Step 1: Collect enrollments
        Dim minDate As Date = Date.MaxValue
        Dim maxDate As Date = Date.MinValue

        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT enrollment_date FROM students WHERE enrollment_date IS NOT NULL"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim dt = Convert.ToDateTime(reader("enrollment_date"))
                    Dim monthKey = dt.ToString("yyyy-MM")
                    If monthlyCounts.ContainsKey(monthKey) Then
                        monthlyCounts(monthKey) += 1
                    Else
                        monthlyCounts(monthKey) = 1
                    End If
                    If dt < minDate Then minDate = dt
                    If dt > maxDate Then maxDate = dt
                End While
            End Using
        End Using

        ' Step 2: Fill all months in range
        Dim filledCounts As New SortedDictionary(Of String, Integer)
        Dim cursor As Date = New Date(minDate.Year, minDate.Month, 1)
        Dim endDate As Date = New Date(maxDate.Year, maxDate.Month, 1)

        While cursor <= endDate
            Dim key = cursor.ToString("yyyy-MM")
            If monthlyCounts.ContainsKey(key) Then
                filledCounts(key) = monthlyCounts(key)
            Else
                filledCounts(key) = 0
            End If
            cursor = cursor.AddMonths(1)
        End While

        ' Step 3: Compute moving average
        Dim scatterPoints As New List(Of Object)()
        Dim maPoints As New List(Of Object)()
        Dim windowSize As Integer = 3
        Dim queue As New Queue(Of Integer)
        Dim rollingSum As Integer = 0

        For Each kvp In filledCounts
            Dim x = kvp.Key & "-01"
            Dim y = kvp.Value
            scatterPoints.Add(New With {.x = x, .y = y})

            queue.Enqueue(y)
            rollingSum += y
            If queue.Count > windowSize Then
                rollingSum -= queue.Dequeue()
            End If
            Dim avg = rollingSum / queue.Count
            maPoints.Add(New With {.x = x, .y = Math.Round(avg, 2)})
        Next

        Return New With {
        .scatter = scatterPoints,
        .ma = maPoints
    }
    End Function


    Private Function GetAgeDistribution()
        Dim ranges = New Dictionary(Of String, Integer) From {
            {"<18", 0}, {"18–20", 0}, {"21–25", 0}, {"26–40", 0}, {">40", 0}
        }

        Dim currentYear = DateTime.Now.Year

        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT birth_year FROM students WHERE birth_year IS NOT NULL"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim age = currentYear - Convert.ToInt32(reader("birth_year"))
                    Select Case age
                        Case < 18 : ranges("<18") += 1
                        Case 18 To 20 : ranges("18–20") += 1
                        Case 21 To 25 : ranges("21–25") += 1
                        Case 26 To 40 : ranges("26–40") += 1
                        Case Else : ranges(">40") += 1
                    End Select
                End While
            End Using
        End Using

        Return New With {.labels = ranges.Keys.ToList(), .data = ranges.Values.ToList()}
    End Function

    ' ========== COURSE ANALYTICS ==========

    Private Function GetStudentsPerCourse()
        Dim labels As New List(Of String)()
        Dim data As New List(Of Integer)()
        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT c.course_name, COUNT(e.student_id) AS total_students FROM courses c LEFT JOIN enrollments e ON c.id = e.course_id GROUP BY c.course_name ORDER BY c.course_name"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    labels.Add(reader("course_name").ToString())
                    data.Add(Convert.ToInt32(reader("total_students")))
                End While
            End Using
        End Using
        Return New With {.labels = labels, .data = data}
    End Function

    Private Function GetTopInstructors()
        Dim labels As New List(Of String)()
        Dim data As New List(Of Integer)()
        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT instructor, COUNT(e.student_id) AS total FROM courses c LEFT JOIN enrollments e ON c.id = e.course_id GROUP BY instructor ORDER BY total DESC LIMIT 3"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    labels.Add(reader("instructor").ToString())
                    data.Add(Convert.ToInt32(reader("total")))
                End While
            End Using
        End Using
        Return New With {.labels = labels, .data = data}
    End Function

    Private Function GetCourseFormatDistribution()
        Dim labels As New List(Of String)()
        Dim data As New List(Of Integer)()
        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT format, COUNT(*) FROM courses GROUP BY format"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    labels.Add(reader("format").ToString())
                    data.Add(Convert.ToInt32(reader("count")))
                End While
            End Using
        End Using
        Return New With {.labels = labels, .data = data}
    End Function

    Private Function GetTopCourses()
        Dim labels As New List(Of String)()
        Dim data As New List(Of Integer)()
        Using con As New NpgsqlConnection(connStr)
            con.Open()
            Dim query = "SELECT c.course_name, COUNT(e.student_id) AS total_students FROM courses c LEFT JOIN enrollments e ON c.id = e.course_id GROUP BY c.course_name ORDER BY total_students DESC LIMIT 3"
            Using cmd As New NpgsqlCommand(query, con)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    labels.Add(reader("course_name").ToString())
                    data.Add(Convert.ToInt32(reader("total_students")))
                End While
            End Using
        End Using
        Return New With {.labels = labels, .data = data}
    End Function

End Class