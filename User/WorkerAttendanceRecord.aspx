<%@ Page Title="" Language="C#" MasterPageFile="~/Staff.master" AutoEventWireup="true" CodeFile="WorkerAttendanceRecord.aspx.cs" Inherits="User_WorkerAttendanceRecord" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">
    <%-- These are needed for the search to work --%>
    <script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
    <script src="/js/jquery-ui.min.js" type="text/javascript"></script>
    <link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

    <%--<script type="text/javascript">
        $(function () {
            $("[id$=MainContent_txtSearchName]").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/searchpage.aspx/GetCustomers") %>',
                        data: "{ 'prefix': '" + request.term + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.split('-')[0],
                                    val: item.split('-')[1]
                                }
                            }))
                        },
                        error: function (response) {
                            alert(response.responseText);
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        }
                    });
                },
                select: function (e, i) {
                    $("[id$=MainContent_hfSearchId]").val(i.item.val);
                },
                minLength: 1
            });
        });
</script>--%>

    <%-- These are also needed for the search to work --%>
    <script type="text/javascript">
        jQuery(function ($) {
            $("[id$=txtSearchName]").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/searchpage.aspx/GetCustomers") %>',
                        data: "{ 'prefix': '" + request.term + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.split('-')[0],
                                    val: item.split('-')[1]
                                }
                            }))
                        },
                        error: function (response) {
                            alert(response.responseText);
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        }
                    });
                },
                select: function (e, i) {
                    $("[id$=hfSearchId]").val(i.item.val);
                },
                minLength: 2
            });
        });
    </script>

    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">WorkerAttendance</a></li>
            </ol>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-12 col-lg-3 col-md-12">
                                From:
                        <input type="date" id="txtFromDate" runat="server" class="form-control" />
                            </div>
                            <div class="col-12 col-lg-3 col-md-12">
                                To:
                    <input type="date" id="txtToDate" runat="server" class="form-control" />
                            </div>
                            <div class="col-12 col-lg-4 col-md-12">
                                <div class="form-group">
                                    Search Name :
                                <asp:TextBox ID="txtSearchName" class="form-control" runat="server"></asp:TextBox>
                                    <asp:HiddenField ID="hfSearchId" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="row mb-3 mt-3">
                            <div class="col-12 col-lg-12 col-md-12">
                                <asp:Button CssClass="btn btn-primary " ID="Filter" Text="Filter" runat="server" OnClick="Filter_Click" />
                            </div>
                            <div class="col-12 col-lg-12 col-md-12  text-end">
                                <button type="button" class="btn btn-primary" onclick="printPage()">Print</button>
                                <button type="button" class="btn btn-primary" id="download_Btn">
                                    <i class="bi-arrow-down"></i>Download (.pdf)
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="bootstrap-modal">
                            <div class="row mt-2">
                                <div class="col-lg-12">
                                    <div class="card" id="report-content">
                                        <div class="card-body print_me">
                                            <h5 class="card-title" style="left: 0%;">Worker Attendance List</h5>
                                            <div class="table-responsive">
                                                <asp:Label runat="server" ID="lblMessage"></asp:Label>
                                                <table class="table header-border">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col">S/N</th>
                                                            <th scope="col">Worker ID</th>
                                                            <th scope="col">Worker Name</th>
                                                            <th scope="col">Service date</th>
                                                            <th scope="col">Service Day</th>
                                                            <th scope="col">Time In</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:ListView runat="server" ID="lstRecord">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%#Container.DataItemIndex+1%></td>
                                                                    <td><%#Eval("WorkerNumber")%></td>
                                                                    <td><%#Eval("FirstName")%> <%#Eval("LastName")%></td>
                                                                    <td><%#Eval("ServiceDate")%></td>
                                                                    <td><%#Eval("ServiceDay")%></td>
                                                                    <td><%#Eval("TimeIn")%></td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:ListView>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script src="/plugins/common/common.min.js"></script>
    <script src="/js/dashboard/dashboard-1.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.9.2/html2pdf.bundle.min.js"></script>
    <script type="text/javascript">
        function printPage() {
            var printContent = document.querySelector('.print_me'); // Selecting the content to print
            var originalContent = document.body.innerHTML;
            document.body.innerHTML = printContent.innerHTML;
            window.print();
            document.body.innerHTML = originalContent; // Restore original content after printing
        }
        // Download PDF
        document.getElementById('download_Btn').addEventListener('click', async function () {
            const content = document.getElementById('report-content');
            const filename = 'Worker Attendance List.pdf';

            try {
                const opt = {
                    margin: 0,
                    filename: filename,
                    image: { type: 'jpeg', quality: 1 },
                    html2canvas: { scale: 2 },
                    jsPDF: {
                        unit: 'in',
                        format: 'A4',
                        orientation: 'portrait'
                    }
                };
                await html2pdf().set(opt).from(content).save();
            } catch (error) {
                console.error('Error:', error.message);
            }
        });
    </script>
</asp:Content>
