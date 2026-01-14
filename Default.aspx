<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
   
    <div class="container-fluid mt-3">
        <div class="row">
            <div class="col-lg-4 col-sm-12">
                <div class="card gradient-1">
                    <div class="card-body">
                        <h3 class="card-title text-white">Total Customer</h3>
                        <div class="d-inline-block">
                            <a href="/Staff/Customer.aspx" title="Click to View Customers">
								<h2 class="text-white" id="totalCustomer" runat="server"></h2>
							</a>
                            <p class="text-white mb-0">Jan - Dec 2025</p>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-4 col-sm-12">
                <div class="card gradient-2">
                    <div class="card-body">
                        <h3 class="card-title text-white">New Customer</h3>
                        <div class="d-inline-block">
                            <h2 class="text-white" id="NewCustomer" runat="server"></h2>
                            <p class="text-white mb-0">Jan - Dec 2025</p>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-4 col-sm-12">
                <div class="card gradient-3">
                    <div class="card-body">
                        <h3 class="card-title text-white" runat="server">Sent SMS</h3>
                        <div class="d-inline-block">
                            <a href="Staff/messageSentchi.aspx" title="Click to View Sent Messages">
								<h2 class="text-white" id="TotalSMS" runat="server">0</h2>
							</a>
                            <p class="text-white mb-0">Jan - Dec 2025</p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row mt-4">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <h3 class="card-title">Customer Growth</h3>
                        <canvas id="customerGrowthChart" width="400" height="200"></canvas>
                    </div>
                </div>
            </div>
        </div>
    </div>
     <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        // JavaScript to initialize the bar chart
        document.addEventListener('DOMContentLoaded', function () {
            var ctx = document.getElementById('customerGrowthChart').getContext('2d');
            var customerGrowthChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
                    datasets: [{
                        label: '# of Customers',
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
    </script>
</asp:Content>
