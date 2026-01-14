<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="ReporService3.aspx.cs" Inherits="MB_ReporService3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/3.7.1/chart.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.9.2/html2pdf.bundle.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>

    <style>
        /* Base styles and containers */
        .chart-container {
            position: relative;
            height: 400px;
            margin-bottom: 20px;
            width: 100%;
        }

        .card {
            margin-bottom: 20px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            border-radius: 5px;
            overflow: hidden;
        }

        .card-title {
            font-size: 1.25rem;
            font-weight: bold;
            margin-bottom: 15px;
            padding-bottom: 10px;
            border-bottom: 1px solid #eee;
        }

        .card-body {
            padding: 20px;
        }

        /* Table styling */
        .data-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
            font-size: 1rem;
        }

            .data-table th,
            .data-table td {
                padding: 8px;
                border: 1px solid #ddd;
                text-align: center;
            }

            .data-table th {
                background-color: #f2f2f2;
                font-weight: bold;
            }

            .data-table tr:nth-child(even) {
                background-color: #f9f9f9;
            }

            .data-table tr:hover {
                background-color: #f1f1f1;
            }

        /* Worker report specific styling */
        #gvWorkerWeeklyReport {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

            #gvWorkerWeeklyReport th {
                background-color: #f2f2f2;
                font-weight: bold;
                padding: 8px;
                border: 1px solid #ddd;
                text-align: center;
            }

            #gvWorkerWeeklyReport td {
                padding: 8px;
                border: 1px solid #ddd;
                text-align: center;
            }

        /* Table striping */
        .table-striped > tbody > tr:nth-of-type(odd) {
            background-color: rgba(0, 0, 0, 0.05);
        }

        /* Special row highlighting */
        .week-total-row {
            background-color: #f0f0f0 !important;
        }

        .grand-total-row {
            background-color: #e6f0ff !important;
        }

        /* Form and filter controls */
        .filters {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 15px;
        }

        .filter-group {
            flex: 1;
            min-width: 200px;
        }

        .btn-primary {
            margin-bottom: 15px;
        }

        /* Responsive adjustments */
        @media (max-width: 1200px) {
            .chart-container {
                height: 350px;
            }
        }

        @media (max-width: 992px) {
            .card-body {
                padding: 15px;
            }

            .chart-container {
                height: 300px;
            }
        }

        @media (max-width: 768px) {
            .data-table {
                font-size: 0.85rem;
            }

                .data-table th,
                .data-table td {
                    padding: 6px 4px;
                }

            .card-title {
                font-size: 1.1rem;
            }

            .chart-container {
                height: 250px;
            }

            /* Force tables to scroll horizontally on small screens */
            .table {
                overflow-x: auto;
                display: block;
                width: 100%;
            }
        }

        @media (max-width: 576px) {
            .card-body {
                padding: 10px;
            }

            .chart-container {
                height: 200px;
            }

            .btn-primary {
                width: 100%;
                margin-top: 10px;
            }

            /* Adjust form controls for mobile */
            .col-12 {
                margin-bottom: 10px;
            }

            /* Make the dropdowns more touch-friendly */
            .form-control, .form-select {
                height: 40px;
                font-size: 16px; /* Prevents iOS zoom on focus */
            }
        }

        /* Print media query for better PDF exports */
        @media print {
            .chart-container {
                height: 300px !important;
                page-break-inside: avoid;
            }

            .card {
                break-inside: avoid;
                box-shadow: none;
            }

            .btn-primary {
                display: none;
            }
        }
    </style>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="card-title">
                            Monthly Total Service Attendance
                        </div>
                        <div class="card-body">
                            <div class="row ml-5 mb-2">
                                <div class="col-12 col-lg-3 col-md-12">
                                    <label for="ddlYearMonthly">Select Year:</label>
                                    <asp:DropDownList ID="ddlYearMonthly" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlYearMonthly_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-12 col-lg-12 col-md-12 text-end">
                                <button id="downloadMonthlyChartBtn" class="btn btn-primary" type="button">Download Monthly Chart</button>
                            </div>
                            <div class="chart-wrapper">
                                <div class="chart-container" id="monthlyChartContainer">
                                    <canvas id="monthlyChart"></canvas>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="card-title">
                            Monthly Service Attendance Table
                        </div>
                        <!-- Monthly Data Table -->
                        <div class="table">
                            <h4>Monthly Attendance Data</h4>
                            <asp:GridView ID="gvMonthlyData" runat="server" CssClass="data-table" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField DataField="Month" HeaderText="Month" />
                                    <asp:BoundField DataField="Total" HeaderText="Total Attendance" DataFormatString="{0:N0}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="card-title">
                            Weekly Service Attendance Breakdown
                        </div>
                        <div class="row ml-5 mb-2">
                            <div class="col-12 col-lg-3 col-md-12">
                                <label for="ddlYearWeekly">Select Year:</label>
                                <asp:DropDownList ID="ddlYearWeekly" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlYearWeekly_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-lg-3 col-md-12">
                                <label for="ddlMonths">Select Month:</label>
                                <asp:DropDownList ID="ddlMonths" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlMonths_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-12 col-lg-12 col-md-12 text-end">
                            <button id="downloadWeeklyChartBtn" class="btn btn-primary" type="button">Download Weekly Chart</button>
                        </div>
                        <div class="chart-wrapper">
                            <div class="chart-container" id="weeklyChartContainer">
                                <canvas id="weeklyChart"></canvas>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Worker Weekly Attendance Report Section -->
        <div class="row">
            <div class="col-lg-12">
                <div class="card" id="workerReportCard">
                    <div class="card-body">
                        <div class="card-title">
                            Worker Weekly Attendance Report
                        </div>
                        <div class="row ml-5 mb-2">
                            <div class="col-12 col-lg-3 col-md-12">
                                <label for="ddlYearWorker">Select Year:</label>
                                <asp:DropDownList ID="ddlYearWorker" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlYearWorker_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-lg-3 col-md-12">
                                <label for="ddlMonthsWorker">Select Month:</label>
                                <asp:DropDownList ID="ddlMonthsWorker" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlMonthsWorker_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <!-- Worker Weekly Report Table -->
                        <div class="table">
                            <h4>Worker Weekly Attendance Data</h4>
                            <asp:GridView ID="gvWorkerWeeklyReport" runat="server" CssClass="table table-striped" AutoGenerateColumns="false"
                                OnRowDataBound="gvWorkerWeeklyReport_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="Week" HeaderText="Week" />
                                    <asp:BoundField DataField="DateRange" HeaderText="Date Range" />
                                    <asp:BoundField DataField="NoChildren" HeaderText="Children" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="NoOfWomen" HeaderText="Women" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="NoOfMen" HeaderText="Men" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="NoYouths" HeaderText="Youths" DataFormatString="{0:N0}" />
                                    <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:N0}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-12 text-end mt-3" runat="server" visible="false">
                            <button id="downloadWorkerReportBtn" class="btn btn-primary" type="button">Download Report</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Hidden fields to store JSON data for charts -->
    <asp:HiddenField ID="hdnMonthlyData" runat="server" />
    <asp:HiddenField ID="hdnWeeklyData" runat="server" />

    <!-- JavaScript for charts and download functionality -->
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            // Load monthly chart data
            var monthlyData = JSON.parse(document.getElementById('<%= hdnMonthlyData.ClientID %>').value);
            var monthlyCtx = document.getElementById('monthlyChart').getContext('2d');
            var monthlyChart = new Chart(monthlyCtx, {
                type: 'line',
                data: {
                    labels: monthlyData.labels,
                    datasets: [{
                        label: 'Total Attendance',
                        data: monthlyData.data,
                        backgroundColor: 'rgba(54, 162, 235, 0.2)',
                        borderColor: 'rgba(54, 162, 235, 1)',
                        borderWidth: 2,
                        tension: 0.1,
                        pointBackgroundColor: 'rgba(54, 162, 235, 1)',
                        pointRadius: 4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            title: {
                                display: true,
                                text: 'Total Attendance'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Month'
                            }
                        }
                    },
                    animation: {
                        duration: 0 // Set to 0 to prevent animation issues during capture
                    }
                }
            });

            // Load weekly chart data
            var weeklyData = JSON.parse(document.getElementById('<%= hdnWeeklyData.ClientID %>').value);
            var weeklyCtx = document.getElementById('weeklyChart').getContext('2d');
            var weeklyChart = new Chart(weeklyCtx, {
                type: 'line',
                data: {
                    labels: weeklyData.labels,
                    datasets: [{
                        label: 'Weekly Attendance',
                        data: weeklyData.data,
                        backgroundColor: 'rgba(75, 192, 192, 0.2)',
                        borderColor: 'rgba(75, 192, 192, 1)',
                        borderWidth: 2,
                        tension: 0.1,
                        pointBackgroundColor: 'rgba(75, 192, 192, 1)',
                        pointRadius: 4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            title: {
                                display: true,
                                text: 'Total Attendance'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Week'
                            }
                        }
                    },
                    animation: {
                        duration: 0 // Set to 0 to prevent animation issues during capture
                    }
                }
            });

            // Monthly Chart Download Button
            document.getElementById('downloadMonthlyChartBtn').addEventListener('click', function () {
                try {
                    // Get selected year
                    var yearSelect = document.getElementById('<%= ddlYearMonthly.ClientID %>');
                    var selectedYear = yearSelect.options[yearSelect.selectedIndex].text;

                    setTimeout(function () {
                        var canvas = document.getElementById('monthlyChart');
                        var imageURL = canvas.toDataURL('image/png');

                        // Create a PDF
                        var { jsPDF } = window.jspdf;
                        var pdf = new jsPDF();

                        // Add title
                        pdf.setFontSize(16);
                        pdf.text('Monthly Attendance Report - ' + selectedYear, 10, 10);

                        // Add image to PDF
                        pdf.addImage(imageURL, 'PNG', 10, 20, 180, 100);

                        // Save as PDF
                        pdf.save('Monthly_Attendance_' + selectedYear + '.pdf');
                    }, 500);
                } catch (error) {
                    console.error('Download error:', error);
                    alert('Error downloading chart. Please try again.');
                }
            });

            // Weekly Chart Download Button
            document.getElementById('downloadWeeklyChartBtn').addEventListener('click', function () {
                try {
                    // Get selected year and month
                    var yearSelect = document.getElementById('<%= ddlYearWeekly.ClientID %>');
                    var monthSelect = document.getElementById('<%= ddlMonths.ClientID %>');
                    var selectedYear = yearSelect.options[yearSelect.selectedIndex].text;
                    var selectedMonth = monthSelect.options[monthSelect.selectedIndex].text;

                    setTimeout(function () {
                        var canvas = document.getElementById('weeklyChart');
                        var imageURL = canvas.toDataURL('image/png');

                        // Create a PDF
                        var { jsPDF } = window.jspdf;
                        var pdf = new jsPDF();

                        // Add title
                        pdf.setFontSize(16);
                        pdf.text('Weekly Attendance Report - ' + selectedMonth + ' ' + selectedYear, 10, 10);

                        // Add image to PDF
                        pdf.addImage(imageURL, 'PNG', 10, 20, 180, 100);

                        // Save as PDF
                        pdf.save('Weekly_Attendance_' + selectedMonth + '_' + selectedYear + '.pdf');
                    }, 500);
                } catch (error) {
                    console.error('Download error:', error);
                    alert('Error downloading chart. Please try again.');
                }
            });

            // Worker Report Download Button - FIXED
            document.getElementById('downloadWorkerReportBtn').addEventListener('click', function () {
                try {
                    var yearSelect = document.getElementById('<%= ddlYearWorker.ClientID %>');
                    var monthSelect = document.getElementById('<%= ddlMonthsWorker.ClientID %>');
                    var selectedYear = yearSelect.options[yearSelect.selectedIndex].text;
                    var selectedMonth = monthSelect.options[monthSelect.selectedIndex].text;

                    // Get the worker report card by its ID
                    var element = document.getElementById('workerReportCard');

                    // Options for the PDF
                    var opt = {
                        margin: 1,
                        filename: 'Worker_Weekly_Report_' + selectedMonth + '_' + selectedYear + '.pdf',
                        image: { type: 'jpeg', quality: 0.98 },
                        html2canvas: { scale: 2 },
                        jsPDF: { unit: 'in', format: 'letter', orientation: 'portrait' }
                    };

                    // Create the PDF
                    html2pdf().set(opt).from(element).save();

                } catch (error) {
                    console.error('Download error:', error);
                    alert('Error downloading report. Please try again.');
                }
            });
        });
    </script>
</asp:Content>
