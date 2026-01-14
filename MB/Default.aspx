<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/MB.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="MB_Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid mt-3">
        <div class="row">
            <div class="col-lg-4 col-sm-12">
                <div class="card gradient-1">
                    <div class="card-body">
                        <h3 class="card-title text-white">Total Member</h3>
                        <div class="d-inline-block">
                            <a href="/Staff/Customer.aspx" title="Click to View Customers">
                                <h2 class="text-white" id="totalCustomer" runat="server"></h2>
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-4 col-sm-12">
                <div class="card gradient-2">
                    <div class="card-body">
                        <h3 class="card-title text-white">New Member</h3>
                        <div class="d-inline-block">
                            <h2 class="text-white" id="NewCustomer" runat="server"></h2>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-4 col-sm-12" runat="server" visible="false">
                <div class="card gradient-3">
                    <div class="card-body">
                        <h3 class="card-title text-white" runat="server">Sent SMS</h3>
                        <div class="d-inline-block">
                            <a href="Staff/messageSentchi.aspx" title="Click to View Sent Messages">
                                <h2 class="text-white" id="TotalSMS" runat="server">0</h2>
                            </a>
                            <p class="text-white mb-0">Jan - Dec <span id="yearLabel" runat="server">2025</span></p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row mt-4">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="text-end mb-3">
                            <button type="button" class="btn btn-secondary me-2" id="printChartBtn" runat="server" visible="false">
                                <i class="bi-printer"></i>Print Chart
                            </button>
                            <button type="button" class="btn btn-primary" id="downloadChartBtn">
                                <i class="bi-arrow-down"></i>Download PDF
                            </button>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <h3 class="card-title">Member Growth</h3>
                            <div class="form-group mb-0">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-lg-12 align-items-center">
                                                <label class="col-lg-12" for="ddlYear" class="me-2">Select Year:</label>
                                                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control"
                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <canvas id="customerGrowthChart" width="400" height="200"></canvas>
                    </div>
                </div>
            </div>
        </div>
        <!-- Weekly Member Growth card -->
        <div class="row mt-4">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="text-end mb-3">
                            <button type="button" class="btn btn-primary" id="downloadWeeklyChartBtn">
                                <i class="bi-arrow-down"></i>Download PDF
                            </button>
                        </div>
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <h3 class="card-title">Weekly Member Growth</h3>
                            <div class="form-group mb-0">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-lg-6 align-items-center">
                                                <label class="col-lg-12" for="ddlYearWeekly">Year:</label>
                                                <asp:DropDownList ID="ddlYearWeekly" runat="server" CssClass="form-control"
                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlYearWeekly_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-lg-6 align-items-center">
                                                <label class="col-lg-12" for="ddlMonth">Month:</label>
                                                <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control"
                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                                                    <asp:ListItem Value="1" Text="January"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text="February"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text="March"></asp:ListItem>
                                                    <asp:ListItem Value="4" Text="April"></asp:ListItem>
                                                    <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                                    <asp:ListItem Value="6" Text="June"></asp:ListItem>
                                                    <asp:ListItem Value="7" Text="July"></asp:ListItem>
                                                    <asp:ListItem Value="8" Text="August"></asp:ListItem>
                                                    <asp:ListItem Value="9" Text="September"></asp:ListItem>
                                                    <asp:ListItem Value="10" Text="October"></asp:ListItem>
                                                    <asp:ListItem Value="11" Text="November"></asp:ListItem>
                                                    <asp:ListItem Value="12" Text="December"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <canvas id="weeklyGrowthChart" width="400" height="200"></canvas>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <!-- Add this in the head section of your page or near your other script tags -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
    <script>

        // Initialize print button event handler
        // Initialize buttons event handlers
        document.addEventListener('DOMContentLoaded', function () {
            if (document.getElementById('printChartBtn')) {
                document.getElementById('printChartBtn').addEventListener('click', printMemberGrowthChart);
            }

            if (document.getElementById('downloadChartBtn')) {
                document.getElementById('downloadChartBtn').addEventListener('click', downloadMemberGrowthChart);
            }
        });

        // Chart.js instance variable - global so we can update it
        var customerGrowthChart;

        // JavaScript to initialize the bar chart
        document.addEventListener('DOMContentLoaded', function () {
            var ctx = document.getElementById('customerGrowthChart').getContext('2d');
            customerGrowthChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
                    datasets: [{
                        label: '# of Member',
                        data: [<%=Month1%>, <%=Month2%>, <%=Month3%>, <%=Month4%>, <%=Month5%>, <%=Month6%>, <%=Month7%>, <%=Month8%>, <%=Month9%>, <%=Month10%>, <%=Month11%>, <%=Month12%>],
                        backgroundColor: [
                            'rgba(255, 99, 132, 0.2)',
                            'rgba(54, 162, 235, 0.2)',
                            'rgba(255, 206, 86, 0.2)',
                            'rgba(75, 192, 192, 0.2)',
                            'rgba(153, 102, 255, 0.2)',
                            'rgba(255, 159, 64, 0.2)',
                            'rgba(255, 119, 80, 0.2)',
                            'rgba(255, 109, 4, 0.2)',
                            'rgba(255, 199, 10, 0.2)',
                            'rgba(255, 209, 20, 0.2)',
                            'rgba(255, 150, 34, 0.2)',
                            'rgba(255, 189, 14, 0.2)'
                        ],
                        borderColor: [
                            'rgba(255, 99, 132, 1)',
                            'rgba(54, 162, 235, 1)',
                            'rgba(255, 206, 86, 1)',
                            'rgba(75, 192, 192, 1)',
                            'rgba(153, 102, 255, 1)',
                            'rgba(255, 159, 64, 1)',
                            'rgba(255, 119, 80, 1)',
                            'rgba(255, 109, 4, 1)',
                            'rgba(255, 199, 10, 1)',
                            'rgba(255, 209, 20, 1)',
                            'rgba(255, 150, 34, 1)',
                            'rgba(255, 189, 14, 1)'
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        });

        // Function to update chart data when year selection changes
        function updateChartData(monthData) {
            if (customerGrowthChart) {
                customerGrowthChart.data.datasets[0].data = monthData;
                customerGrowthChart.update();
            }
        }

        // Print function for the Member Growth chart
        function printMemberGrowthChart() {
            // Store the original page content
            const originalContent = document.body.innerHTML;

            // Get the year selected from dropdown for the title
            const yearDropdown = document.getElementById('ddlYear');
            const selectedYear = yearDropdown ? yearDropdown.options[yearDropdown.selectedIndex].text : new Date().getFullYear();

            // Get total member count for the header
            const totalMember = document.getElementById('totalCustomer') ?.innerText || '';
            const newMember = document.getElementById('NewCustomer') ?.innerText || '';

            // Create a clean layout for printing just the chart
            let printContent = `
        <div style="font-family: Arial, sans-serif; max-width: 800px; margin: 0 auto; padding: 20px;">
            <div style="text-align: center; margin-bottom: 20px;">
                <h1 style="margin-bottom: 5px;">Member Growth Report</h1>
                <h3>Year: ${selectedYear}</h3>
                <p>Total Members: ${totalMember} | New Members: ${newMember}</p>
            </div>
            <div style="margin-bottom: 30px;">
                <canvas id="printChartCanvas" width="800" height="400"></canvas>
            </div>
            <div style="text-align: center; color: #666; font-size: 12px; margin-top: 30px;">
                <p>Generated on ${new Date().toLocaleDateString()}</p>
            </div>
        </div>
    `;

            // Replace body content with our print content
            document.body.innerHTML = printContent;

            // Get the data from the original chart
            const originalData = customerGrowthChart.data;

            // Create a new chart for printing (optimized for printing)
            const printCanvas = document.getElementById('printChartCanvas');
            const printChart = new Chart(printCanvas, {
                type: 'bar',
                data: {
                    labels: originalData.labels,
                    datasets: [{
                        label: '# of Member',
                        data: originalData.datasets[0].data,
                        backgroundColor: originalData.datasets[0].backgroundColor,
                        borderColor: originalData.datasets[0].borderColor,
                        borderWidth: 1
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
                                text: 'Number of Members'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Month'
                            }
                        }
                    },
                    plugins: {
                        title: {
                            display: true,
                            text: 'Member Growth by Month',
                            font: {
                                size: 16
                            }
                        },
                        legend: {
                            position: 'bottom'
                        }
                    }
                }
            });

            // Add small delay to ensure chart renders before printing
            setTimeout(function () {
                window.print();

                // Restore original content
                document.body.innerHTML = originalContent;

                // Re-initialize any charts or event handlers
                reinitializeCharts();
            }, 500);
        }

        // Function to download the chart as a PDF
        function downloadMemberGrowthChart() {
            // Require jsPDF library
            if (typeof jspdf === 'undefined') {
                // If jsPDF is not available, load it dynamically
                const script = document.createElement('script');
                script.src = 'https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js';
                script.onload = function () {
                    // Once loaded, try again
                    downloadMemberGrowthChart();
                };
                document.head.appendChild(script);
                return;
            }

            // Get the year selected from dropdown for the title
            const yearDropdown = document.getElementById('ddlYear');
            const selectedYear = yearDropdown ? yearDropdown.options[yearDropdown.selectedIndex].text : new Date().getFullYear();

            // Get total member count for the header
            const totalMember = document.getElementById('totalCustomer') ?.innerText || '';

            // Get the canvas element
            const canvas = document.getElementById('customerGrowthChart');

            // Create new jsPDF instance
            const { jsPDF } = window.jspdf;
            const pdf = new jsPDF('landscape', 'mm', 'a4');

            // Add title and info
            pdf.setFontSize(18);
            pdf.text('Member Growth Report', 150, 20, { align: 'center' });
            pdf.setFontSize(12);
            pdf.text(`Year: ${selectedYear}`, 150, 30, { align: 'center' });
            pdf.text(`Total Members: ${totalMember}`, 150, 40, { align: 'center' });

            // Add the chart as an image
            const imgData = canvas.toDataURL('image/png');
            pdf.addImage(imgData, 'PNG', 20, 50, 260, 130);

            // Add footer
            pdf.setFontSize(10);
            pdf.text(`Generated on ${new Date().toLocaleDateString()}`, 150, 190, { align: 'center' });

            // Save the PDF
            pdf.save(`Member_Growth_${selectedYear}.pdf`);
        }

        // Function to reinitialize charts and event handlers after printing
        function reinitializeCharts() {
            // Re-initialize customer growth chart
            var ctx = document.getElementById('customerGrowthChart').getContext('2d');
            customerGrowthChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
                    datasets: [{
                        label: '# of Member',
                        data: [<%=Month1%>, <%=Month2%>, <%=Month3%>, <%=Month4%>, <%=Month5%>, <%=Month6%>, <%=Month7%>, <%=Month8%>, <%=Month9%>, <%=Month10%>, <%=Month11%>, <%=Month12%>],
                        backgroundColor: [
                            'rgba(255, 99, 132, 0.2)',
                            'rgba(54, 162, 235, 0.2)',
                            'rgba(255, 206, 86, 0.2)',
                            'rgba(75, 192, 192, 0.2)',
                            'rgba(153, 102, 255, 0.2)',
                            'rgba(255, 159, 64, 0.2)',
                            'rgba(255, 119, 80, 0.2)',
                            'rgba(255, 109, 4, 0.2)',
                            'rgba(255, 199, 10, 0.2)',
                            'rgba(255, 209, 20, 0.2)',
                            'rgba(255, 150, 34, 0.2)',
                            'rgba(255, 189, 14, 0.2)'
                        ],
                        borderColor: [
                            'rgba(255, 99, 132, 1)',
                            'rgba(54, 162, 235, 1)',
                            'rgba(255, 206, 86, 1)',
                            'rgba(75, 192, 192, 1)',
                            'rgba(153, 102, 255, 1)',
                            'rgba(255, 159, 64, 1)',
                            'rgba(255, 119, 80, 1)',
                            'rgba(255, 109, 4, 1)',
                            'rgba(255, 199, 10, 1)',
                            'rgba(255, 209, 20, 1)',
                            'rgba(255, 150, 34, 1)',
                            'rgba(255, 189, 14, 1)'
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });

            // Re-attach event handlers
            if (document.getElementById('printChartBtn')) {
                document.getElementById('printChartBtn').addEventListener('click', printMemberGrowthChart);
            }

            if (document.getElementById('downloadChartBtn')) {
                document.getElementById('downloadChartBtn').addEventListener('click', downloadMemberGrowthChart);
            }
        }
        // Weekly Chart.js instance variable
        var weeklyGrowthChart;

        // Document ready function - add this code inside your existing DOMContentLoaded event handler
        document.addEventListener('DOMContentLoaded', function () {
            // Initialize weekly growth chart
            var weeklyCtx = document.getElementById('weeklyGrowthChart').getContext('2d');
            weeklyGrowthChart = new Chart(weeklyCtx, {
                type: 'line',
                data: {
                    labels: ['Week 1', 'Week 2', 'Week 3', 'Week 4', 'Week 5', 'Week 6'],
                    datasets: [{
                        label: '# of New Members',
                        data: [0, 0, 0, 0, 0, 0],
                        backgroundColor: 'rgba(54, 162, 235, 0.2)',
                        borderColor: 'rgba(54, 162, 235, 1)',
                        borderWidth: 2,
                        tension: 0.1,
                        fill: true
                    }]
                },
                options: {
                    responsive: true,
                    scales: {
                        y: {
                            beginAtZero: true,
                            title: {
                                display: true,
                                text: 'Number of New Members'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Week'
                            }
                        }
                    },
                    plugins: {
                        title: {
                            display: true,
                            text: 'Weekly Member Growth',
                            font: {
                                size: 16
                            }
                        }
                    }
                }
            });

            // Event listener for weekly chart download button
            if (document.getElementById('downloadWeeklyChartBtn')) {
                document.getElementById('downloadWeeklyChartBtn').addEventListener('click', downloadWeeklyGrowthChart);
            }
        });

        // Function to update weekly chart data
        function updateWeeklyChartData(weekData, weekLabels) {
            if (weeklyGrowthChart) {
                weeklyGrowthChart.data.labels = weekLabels;
                weeklyGrowthChart.data.datasets[0].data = weekData;
                weeklyGrowthChart.update();
            }
        }

        // Function to download the weekly chart as a PDF
        function downloadWeeklyGrowthChart() {
            // Get the month and year selected from dropdowns for the title
            const yearDropdown = document.getElementById('ddlYearWeekly');
            const monthDropdown = document.getElementById('ddlMonth');

            const selectedYear = yearDropdown ? yearDropdown.options[yearDropdown.selectedIndex].text : new Date().getFullYear();
            const selectedMonth = monthDropdown ? monthDropdown.options[monthDropdown.selectedIndex].text : '';

            // Get the canvas element
            const canvas = document.getElementById('weeklyGrowthChart');

            // Create new jsPDF instance
            const { jsPDF } = window.jspdf;
            const pdf = new jsPDF('landscape', 'mm', 'a4');

            // Add title and info
            pdf.setFontSize(18);
            pdf.text('Weekly Member Growth Report', 150, 20, { align: 'center' });
            pdf.setFontSize(12);
            pdf.text(`${selectedMonth} ${selectedYear}`, 150, 30, { align: 'center' });

            // Add the chart as an image
            const imgData = canvas.toDataURL('image/png');
            pdf.addImage(imgData, 'PNG', 20, 50, 260, 130);

            // Add footer
            pdf.setFontSize(10);
            pdf.text(`Generated on ${new Date().toLocaleDateString()}`, 150, 190, { align: 'center' });

            // Save the PDF
            pdf.save(`Weekly_Member_Growth_${selectedMonth}_${selectedYear}.pdf`);
        }

    </script>
</asp:Content>
