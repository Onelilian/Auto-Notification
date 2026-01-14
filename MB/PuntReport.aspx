<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="PuntReport.aspx.cs" Inherits="MB_PuntReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        #attendanceChart {
            min-height: 400px;
            width: 100%;
        }

        #totalAttendanceChart {
            min-height: 400px;
            width: 100%;
            margin-top: 20px;
        }
    </style>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title" style="left: 0%;">Worker's Attendance List</h4>
                        <asp:Label runat="server" ID="lblMessage" ForeColor="Red" Font-Size="Medium"></asp:Label>
                        <div class="row mb-3">
                            <div class="col-12 col-lg-3 col-md-12">
                                Date:
                   <div class="input-group">
                       <input type="date" id="txtFromDate" runat="server" class="form-control" onchange="reloadWithNewDate()" />
                       <asp:Button ID="btnLoadData" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnLoadData_Click" />
                   </div>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <asp:ListView ID="AttendanceListView" runat="server">
                                <LayoutTemplate>
                                    <table class="table table-bordered">
                                        <tr>
                                            <th>Department ID</th>
                                            <th>Early Arrivals</th>
                                            <th>Late Arrivals</th>
                                            <th>Total Workers</th>
                                        </tr>
                                        <tr id="itemPlaceholder" runat="server">
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DepartmentName") %></td>
                                        <td><%# Eval("Early") %></td>
                                        <td><%# Eval("Late") %></td>
                                        <td><%# Eval("TotalWorkers") %></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <div class="alert alert-info">
                                        No attendance records found for today.
                                    </div>
                                </EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body ">
                        <div class="row mb-3">

                            <div class="col-12 col-lg-12 col-md-12  text-end">
                                <button type="button" class="btn btn-primary" id="download_Btn">
                                    <i class="bi-arrow-down"></i>Download (.pdf)
                                </button>
                                <button type="button" class="btn btn-primary" id="print_Btn" onclick="window.print()"
                                    runat="server" visible="false">
                                    <i class="bi-printer"></i>Print
   
                                </button>
                            </div>
                        </div>
                        <div class="row" id="print_me">
                            <div class="col-md-12">
                                <canvas id="totalAttendanceChart"></canvas>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-4">
                                <label for="ddlDepartment">Select Department:</label>
                                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control"
                                    AutoPostBack="false" onchange="updateChart(this.value)">
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-lg-12 col-md-12  text-end">
                                <button type="button" class="btn btn-primary" id="downloads_Btn">
                                    <i class="bi-arrow-down"></i>Download (.pdf)
                                </button>
                            </div>

                            <div class="col-md-12" id="print_me2">
                                <canvas id="attendanceChart"></canvas>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Add this in your page's head section -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.9.2/html2pdf.bundle.min.js"></script>
    <script>
        let attendanceChart = null;

        //PRINT
        function prinPage() {
            var printContent = document.querySelector('.print_me'); // Selecting the content to print
            var originalContent = document.body.innerHTML;
            document.body.innerHTML = printContent.innerHTML;
            window.print();
            document.body.innerHTML = originalContent; // Restore original content after printing
        }
        //document.getElementById('downloads_Btn').addEventListener('click', function () {
        //    // You could hide elements you don't want to print
        //    // const elementsToHide = document.querySelectorAll('.no-print');
        //    // elementsToHide.forEach(el => el.style.display = 'none');

        //    window.print();

        //    // Restore visibility after printing
        //    // setTimeout(function() {
        //    //     elementsToHide.forEach(el => el.style.display = '');
        //    // }, 100);
        //});
        // Download PDF
        document.getElementById('downloads_Btn').addEventListener('click', async function () {
            const content = document.getElementById('print_me2');
            const filename = 'Worker Punctuality Report Graph By Department.pdf';

            try {
                const opt = {
                    margin: 0,
                    filename: filename,
                    image: { type: 'jpeg', quality: 2 },
                    html2canvas: { scale: 2 },
                    jsPDF: {
                        unit: 'in',
                        format: 'A4',
                        orientation: 'landscape'
                    }
                };
                await html2pdf().set(opt).from(content).save();
            } catch (error) {
                console.error('Error:', error.message);
            }
        });
        document.getElementById('download_Btn').addEventListener('click', async function () {
            const content = document.getElementById('print_me');
            const filename = 'Worker Punctuality Report Graph For All Department.pdf';

            try {
                const opt = {
                    margin: 0,
                    filename: filename,
                    image: { type: 'jpeg', quality: 2 },
                    html2canvas: { scale: 2 },
                    jsPDF: {
                        unit: 'in',
                        format: 'A4',
                        orientation: 'landscape'
                    }
                };
                await html2pdf().set(opt).from(content).save();
            } catch (error) {
                console.error('Error:', error.message);
            }
        });

        // Function to update chart when department is selected
        function updateChart(departmentId) {
            if (!departmentData || !attendanceChart) return;

            // Find the selected department data
            const selectedDept = departmentData.find(dept => dept.DepartmentId == departmentId);

            if (selectedDept) {
                // Update the chart data
                attendanceChart.data.datasets[0].label = `Attendance for ${selectedDept.DepartmentName}`;
                attendanceChart.data.datasets[0].data = [selectedDept.Early, selectedDept.Late];
                attendanceChart.update();
            }
        }

        // Function to handle date changes and reload data
        function reloadWithNewDate() {
            // Trigger the server-side button click to reload data
            document.getElementById('<%= btnLoadData.ClientID %>').click();
        }

        // Update the initializeChart function to include date in title
        function initializeChart(data) {
            const ctx = document.getElementById('attendanceChart').getContext('2d');
            const chartElement = document.getElementById('attendanceChart');
            const dateStr = chartElement.getAttribute('data-date') || 'Selected Date';

            // Destroy existing chart if it exists
            if (attendanceChart) {
                attendanceChart.destroy();
            }

            // Get first department's data or empty data if none exists
            const firstDept = data.length > 0 ? data[0] : { DepartmentName: 'No Data', Early: 0, Late: 0 };

            attendanceChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['Early', 'Late'],
                    datasets: [{
                        label: `Attendance for ${firstDept.DepartmentName}`,
                        data: [firstDept.Early, firstDept.Late],
                        backgroundColor: [
                            'rgba(75, 192, 192, 0.6)', // Early - Teal
                            'rgba(255, 99, 132, 0.6)'   // Late - Red
                        ],
                        borderColor: [
                            'rgba(75, 192, 192, 1)',
                            'rgba(255, 99, 132, 1)'
                        ],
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
                                text: 'Number of Workers'
                            }
                        }
                    },
                    plugins: {
                        title: {
                            display: true,
                            text: `Department Attendance Statistics - ${dateStr}`
                        }
                    }
                }
            });
        }

        // Also update the total attendance chart to include date
        function initializeTotalAttendanceChart(data) {
            const ctx = document.getElementById('totalAttendanceChart').getContext('2d');
            const chartElement = document.getElementById('totalAttendanceChart');
            const dateStr = chartElement.getAttribute('data-date') || 'Selected Date';

            // Generate random colors for each department
            const generateRandomColors = (count) => {
                const colors = [];
                for (let i = 0; i < count; i++) {
                    const r = Math.floor(Math.random() * 255);
                    const g = Math.floor(Math.random() * 255);
                    const b = Math.floor(Math.random() * 255);
                    colors.push(`rgba(${r}, ${g}, ${b}, 0.6)`); // background color
                }
                return colors;
            };

            const departmentNames = data.map(dept => dept.DepartmentName);
            const totalWorkers = data.map(dept => dept.TotalWorkers);
            const backgroundColors = generateRandomColors(departmentNames.length);

            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: departmentNames,
                    datasets: [{
                        label: 'Total Attendance by Department',
                        data: totalWorkers,
                        backgroundColor: backgroundColors,
                        borderColor: backgroundColors.map(color => color.replace('0.6', '1')), // darker border
                        borderWidth: 1,
                        barPercentage: 0.8,
                        categoryPercentage: 0.9
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            title: {
                                display: true,
                                text: 'Departments'
                            }
                        },
                        y: {
                            beginAtZero: true,
                            title: {
                                display: true,
                                text: 'Total Workers'
                            }
                        }
                    },
                    plugins: {
                        title: {
                            display: true,
                            text: `Total Attendance by Department - ${dateStr}`
                        }
                    }
                }
            });
        }
    </script>
</asp:Content>
