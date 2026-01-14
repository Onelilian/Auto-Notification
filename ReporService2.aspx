<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ReporService2.aspx.cs" Inherits="ReporService2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <!-- Add this to the <head> section of your Site.master file if not already present -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/3.7.1/chart.min.js"></script>

    <!-- Add these styles to improve chart appearance -->
    <style>
        .chart-container {
            position: relative;
            height: 400px;
            margin-bottom: 20px;
        }

        .card {
            margin-bottom: 20px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
        }

        .card-header {
            background-color: #f8f9fa;
            font-weight: bold;
            padding: 10px 15px;
        }

        .card-body {
            padding: 15px;
        }

        .filters {
            display: flex;
            gap: 15px;
            margin-bottom: 15px;
        }

        .filter-group {
            flex: 1;
        }
    </style>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="card-title">
                            Monthly Total Attendance
                        </div>
                        <div class="card-body">
                            <div class="filters">
                                <div class="filter-group">
                                    <label for="ddlYearMonthly">Select Year:</label>
                                    <asp:DropDownList ID="ddlYearMonthly" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlYearMonthly_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="chart-container">
                                <canvas id="monthlyChart"></canvas>
                            </div>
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
                            Weekly Attendance Breakdown
                        </div>
                        <div class="card-body">
                            <div class="filters">
                                <div class="filter-group">
                                    <label for="ddlYearWeekly">Select Year:</label>
                                    <asp:DropDownList ID="ddlYearWeekly" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlYearWeekly_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="filter-group">
                                    <label for="ddlMonths">Select Month:</label>
                                    <asp:DropDownList ID="ddlMonths" runat="server" CssClass="form-control form-select" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlMonths_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="chart-container">
                                <canvas id="weeklyChart"></canvas>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Hidden fields to store JSON data for charts -->
    <asp:HiddenField ID="hdnMonthlyData" runat="server" />
    <asp:HiddenField ID="hdnWeeklyData" runat="server" />

    <!-- JavaScript for charts -->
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
                    }
                }
            });
        });
    </script>
</asp:Content>
