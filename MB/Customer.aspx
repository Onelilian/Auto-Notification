<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="Customer.aspx.cs" Inherits="MB_Customer" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">
    <script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
    <script src="/js/jquery-ui.min.js" type="text/javascript"></script>
    <link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Member</a></li>
            </ol>
        </div>
    </div>
    <script type="text/javascript">
        jQuery(function ($) {
            $("[id$=txtSearchName]").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/searchpage.aspx/Getstaff") %>',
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
    <%--<div class="container-fluid">
        <div class="row">
            <div class="col-lg-12 col-sm-12 col-md-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row mt-2">
                            <div class="col-lg-12">
                                <div class="card">
                                    <div class="card-body">
                                        <asp:Label runat="server" ID="lblMessage"></asp:Label>
                                        <div class="row">
                                            <div class="form-group col-sm-4 col-lg-4 col-md-4">
                                                <label>Search Name</label>
                                                <asp:TextBox ID="txtSearchName" class="form-control" runat="server" AutoPostBack="true" OnTextChanged="txtSearchName_TextChanged" placeholder="Search Member Name"></asp:TextBox>
                                                <asp:HiddenField ID="hfSearchId" runat="server" />
                                            </div>
                                            <div class="col-4 col-lg-4">
                                                <label>From</label>
                                                <input type="date" id="txtFromDate" runat="server" class="form-control" />
                                            </div>
                                            <div class="col-4 col-lg-4">
                                                <label>To</label>
                                                <input type="date" id="txtToDate" runat="server" class="form-control" />
                                            </div>
                                        </div>
                                        <div class="col-12 col-lg-6 col-md-6">
                                            <asp:Button CssClass="btn btn-primary" ID="Filter" Text="Filter" runat="server" OnClick="Filters_Click" />

                                            <button type="button" class="btn btn-primary" id="download_Btn">
                                                <i class="bi-arrow-down"></i>Download (.pdf)
                                            </button>
                                        </div>
                                    </div>
                                    <h3 class="card-title" style="left: 0%;">Member List</h3>
                                    <asp:HiddenField runat="server" ID="hfCustomerID" />

                                    <div class="table-responsive" id="report-content">
                                        <table class="table header-border">
                                            <thead>
                                                <tr>
                                                    <th scope="col">#</th>
                                                    <th scope="col">First Name</th>
                                                    <th scope="col">Last Name</th>
                                                    <th scope="col">Phone No.</th>
                                                    <th scope="col">Phone No.(2)</th>
                                                    <%-- <th scope="col">Email Address</th>--%>
                                                    <th scope="col">Status</th>
                                                    <th scope="col">Created Date</th>
                                                    <%--<th scope="col">Request</th>--%>
                                                    <th scope="col" runat="server" visible="false">Action</th>
                                                    <th scope="col">Change Status</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:ListView runat="server" ID="lstRecord" OnItemCommand="lstRecord_ItemCommand">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%#Container.DataItemIndex+1 %></td>
                                                            <td><%#Eval("FirstName")%></td>
                                                            <td><%#Eval("LastName")%></td>
                                                            <td><%#Eval("PhoneNo1")%></td>
                                                            <td><%#Eval("PhoneNo2")%></td>
                                                            <td><%#Eval("Status")%></td>
                                                            <td><%#Eval("DateAdded")%></td>
                                                            <td runat="server" visible="false">
                                                                <asp:LinkButton runat="server" ID="imgLnkButtonEdit" CommandName="Edt" CommandArgument='<%#Eval("CustomerID")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:HiddenField runat="server" ID="hfStatus" Value='<%#Eval("Status") %>' />
                                                                <asp:LinkButton ID="lnkDeactivate" runat="server" CommandName="Deact" CausesValidation="false" CommandArgument='<%# Bind("CustomerID")%>'><i style="color: orange" class="fa fa-edit-wrench">&nbsp;</i>Become a member</asp:LinkButton>
                                                            </td>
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

    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.9.2/html2pdf.bundle.min.js"></script>
    <script type="text/javascript">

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
