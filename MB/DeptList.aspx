<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="DeptList.aspx.cs" Inherits="MB_WorkerList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <style>
    /* General styles for screen */
    body {
        font-family: Arial, sans-serif;
        color: #333;
    }

    /* Styles specific for printing */
    @media print {
        /* Hide the Print button during printing */
        .btn-success {
            display: none;
        }

        /* Hide the Filter section if you don't want it printed */
        .container-fluid .row:first-of-type {
            display: none;
        }

        /* Ensure the content is centered and margins are adjusted */
        .container-fluid {
            margin: 0;
            padding: 0;
            width: 100%;
        }

        /* Table styling for printing */
        table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
        }

        th, td {
            padding: 8px;
            text-align: left;
            border: 1px solid #ddd;
        }

        th {
            background-color: #f4f4f4;
            font-weight: bold;
        }

        td {
            font-size: 14px;
        }

        /* Styling for header text */
        h4.card-title {
            font-size: 20px;
            font-weight: bold;
        }

        /* Adjust page margins */
        @page {
            margin: 20mm;
        }
    }
</style>
    
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row mt-2">
                            <div class="col-lg-12">
                                <div class="card">
                                    <div class="card-body print_me">
                                        <h4 class="card-title" style="left: 0%;">Department List</h4>
                                        <asp:HiddenField runat="server" ID="hfCustomerID" />
                                        <div class="table-responsive">
                                            <asp:label runat="server" id="lblMessage"></asp:label>
                                            <table class="table header-border">
                                                <thead>
                                                    <tr>
                                                        <th scope="col">#</th>
                                                        <th scope="col">Department Name</th>
                                                        <th scope="col">Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:ListView runat="server" ID="lstRecord" OnItemCommand="lstRecord_ItemCommand">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%#Container.DataItemIndex+1 %></td>
                                                                <td><%#Eval("DepartmentName")%></td>
                                                                <td>
                                                                    <asp:LinkButton runat="server" ID="imgLnkButtonEdit" CommandName="Edt" CommandArgument='<%#Eval("DepartmentId")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>
                                                </tbody>
                                            </table>
                                        </div>
                                        <div style="text-align: center">
                                            <asp:Button runat="server" ID="btnPrevious" CssClass="btn btn-primary m-2" Text="<" OnClick="btnPrevious_Click" />
                                            <asp:DataPager runat="server" ID="lvDataPager1" PagedControlID="lstRecord" PageSize="100" OnPagePropertiesChanging="lvDataPager1_PagePropertiesChanging">
                                                <Fields>
                                                    <asp:NumericPagerField
                                                        ButtonType="Button"
                                                        CurrentPageLabelCssClass="btn btn-primary m-2"
                                                        NumericButtonCssClass="btn btn-light-primary m-2"
                                                        NextPreviousButtonCssClass="btn btn-light-primary m-2" />
                                                </Fields>
                                            </asp:DataPager>
                                            <asp:Button runat="server" ID="btnNext" CssClass="btn btn-primary m-2" Text=">" OnClick="btnNext_Click" />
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

<script type="text/javascript">
    function printPage() {
        var printContent = document.querySelector('.print_me'); // Selecting the content to print
        var originalContent = document.body.innerHTML;
        document.body.innerHTML = printContent.innerHTML;
        window.print();
        document.body.innerHTML = originalContent; // Restore original content after printing
    }
</script>
    </asp:Content>
