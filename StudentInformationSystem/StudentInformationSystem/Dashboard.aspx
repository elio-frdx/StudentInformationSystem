<%@ Page Title="Dashboard" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.vb" Inherits="StudentInformationSystem.Dashboard" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">

        <h3 class="mb-4">👨‍🎓 Student Insights</h3>
        <div class="row">
            <div class="col-md-6 mb-4">
                <h5>📈 Enrollment Timeline</h5>
                <canvas id="enrollmentTimeline" style="max-height: 300px"></canvas>
                <p class="text-muted small">Each student enrollment date plotted over time. A smoothed trend line highlights patterns.</p>
            </div>
            <div class="col-md-6 mb-4">
                <h5>🎂 Age Distribution</h5>
                <canvas id="ageChart" style="max-height: 300px"></canvas>
                <p class="text-muted small">Student age groups across common university ranges.</p>
            </div>
        </div>

        <hr class="my-5">

        <h3 class="mb-4">📘 Course Analytics</h3>
        <div class="row">
            <div class="col-md-6 mb-4">
                <h5>📊 Students per Course</h5>
                <canvas id="barChart"></canvas>
                <p class="text-muted small">How many students are enrolled in each course.</p>
            </div>
            <div class="col-md-6 mb-4">
                <h5>🏆 Top 3 Instructors</h5>
                <canvas id="topInstructorsChart"></canvas>
                <p class="text-muted small">Instructors teaching the largest number of students.</p>
            </div>
            <div class="col-md-6 mb-4">
                <h5>🧩 Format Distribution</h5>
                <canvas id="formatChart" style="max-height: 300px"></canvas>
                <p class="text-muted small">Courses offered by format: online, campus, blended.</p>
            </div>
            <div class="col-md-6 mb-4">
                <h5>📚 Top 3 Most Enrolled Courses</h5>
                <canvas id="topCoursesChart"></canvas>
                <p class="text-muted small">Courses with the highest number of enrolled students.</p>
            </div>
        </div>
    </div>

    <!-- Chart.js and Luxon Date Adapter -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.0/dist/chart.umd.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/luxon@3.4.4/build/global/luxon.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chartjs-adapter-luxon@1.3.1"></script>

    <script type="text/javascript">
        const chartData = JSON.parse('<%= ChartDataJson.Replace("'", "\\'") %>');

        // ENROLLMENT TIMELINE
        // ENROLLMENT TIMELINE WITH MOVING AVERAGE
        new Chart(document.getElementById("enrollmentTimeline"), {
            type: 'scatter',
            data: {
                datasets: [
                    {
                        label: 'Enrollments',
                        data: chartData.timeline.scatter,
                        showLine: false,
                        pointRadius: 3,
                        backgroundColor: 'rgba(75, 192, 192, 1)'
                    },
                    {
                        label: '3-month Moving Average',
                        data: chartData.timeline.ma,
                        type: 'line',
                        borderColor: 'rgba(255, 99, 132, 1)',
                        fill: false,
                        tension: 0.3,
                        pointRadius: 0
                    }
                ]
            },
            options: {
                scales: {
                    x: {
                        type: 'time',
                        time: {
                            unit: 'month',
                            tooltipFormat: 'yyyy-MM-dd'
                        },
                        title: {
                            display: true,
                            text: 'Date'
                        }
                    },
                    y: {
                        beginAtZero: true,
                        title: {
                            display: true,
                            text: 'Enrollments'
                        }
                    }
                },
                responsive: true
            }
        });

        // AGE DISTRIBUTION
        new Chart(document.getElementById("ageChart"), {
            type: 'pie',
            data: {
                labels: chartData.age.labels,
                datasets: [{
                    label: "Age Groups",
                    data: chartData.age.data
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false
            }
        });

        // STUDENTS PER COURSE
        new Chart(document.getElementById("barChart"), {
            type: 'bar',
            data: {
                labels: chartData.bar.labels,
                datasets: [{
                    label: "Students",
                    data: chartData.bar.data
                }]
            }
        });

        // TOP 3 INSTRUCTORS
        new Chart(document.getElementById("topInstructorsChart"), {
            type: 'bar',
            data: {
                labels: chartData.topInstructors.labels,
                datasets: [{
                    label: "Students Taught",
                    data: chartData.topInstructors.data
                }]
            },
            options: {
                indexAxis: 'y'
            }
        });

        // FORMAT DISTRIBUTION
        new Chart(document.getElementById("formatChart"), {
            type: 'pie',
            data: {
                labels: chartData.format.labels,
                datasets: [{
                    label: "Courses",
                    data: chartData.format.data
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false
            }
        });

        // TOP COURSES CHART
        new Chart(document.getElementById("topCoursesChart"), {
            type: 'bar',
            data: {
                labels: chartData.topCourses.labels,
                datasets: [{
                    label: "Enrollments",
                    data: chartData.topCourses.data,
                    backgroundColor: "rgba(54, 162, 235, 0.6)"
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true,
                        title: {
                            display: true,
                            text: 'Students'
                        }
                    }
                }
            }
        });
    </script>
</asp:Content>