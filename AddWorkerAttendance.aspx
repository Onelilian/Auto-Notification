<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AddWorkerAttendance.aspx.cs" Inherits="AddWorkerAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">
    <%-- These are needed for the search to work --%>
    <script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
    <script src="/js/jquery-ui.min.js" type="text/javascript"></script>
    <link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Add WorkerAttendance</a></li>
            </ol>
        </div>
    </div>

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

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row justify-content-center">
                            <div class="col-sm-6">
                                <a href="#">
                                    <img src="/images/20241113_155557_0000.png" style="object-fit: contain; display: block; margin: auto; margin-top: -25px;" />
                                    <%--<img src="images/femish%20logo2.png" alt="logo" />--%>
                                </a>
                            </div>
                        </div>
                        <div class="row">
                            <div class="d-flex align-items-center pe-0 col-sm-auto col-4">
                                <h5 class="fs-9 mt-1 text-nowrap py-0 py-xl-0">WORKERS ATTENDANCE REGISTER</h5>
                            </div>
                            <div class="form-group col-sm-12">
                                <label>Search Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSearchName" class="form-control" runat="server" required></asp:TextBox>
                                <asp:HiddenField ID="hfSearchId" runat="server" />
                            </div>
                            <div class="form-group col-sm-6">
                                <label>Service Date<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlday" runat="server" class="form-control" readonly>
                                    <asp:ListItem Text="Select a day" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Monday" Value="Monday"></asp:ListItem>
                                    <asp:ListItem Text="Tuesday" Value="Tuesday"></asp:ListItem>
                                    <asp:ListItem Text="Wednesday" Value="Wednesday"></asp:ListItem>
                                    <asp:ListItem Text="Thursday" Value="Thursday"></asp:ListItem>
                                    <asp:ListItem Text="Friday" Value="Friday"></asp:ListItem>
                                    <asp:ListItem Text="Saturday" Value="Saturday"></asp:ListItem>
                                    <asp:ListItem Text="Sunday" Value="Sunday"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-sm-6">
                                <label>Service Time <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtServtime" class="form-control" runat="server" TextMode="Time" required></asp:TextBox>
                            </div>
                        </div>
                        <asp:Button ID="btnSubmit" CssClass="btn btn-primary" runat="server" Text="Submit" OnClick="btnSubmit_Click" OnClientClick="return validateForm();" />
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

