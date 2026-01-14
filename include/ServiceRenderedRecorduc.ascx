<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ServiceRenderedRecorduc.ascx.cs" Inherits="include_ServiceRenderedRecorduc" %>

<style>
    .linkClass {
        text-decoration: none !important;
    }
</style>

<div class="row page-titles mx-0">
    <div class="col p-md-0">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Asset Maintenance</a></li>
            <li class="breadcrumb-item active"><a href="javascript:void(0)">Rendered Service Records</a></li>
        </ol>
    </div>
</div>
<div class="container-fluid">
    <div class="row">
        <div class="col-lg-12">
            <div class="card">
                <div class="card-body">
                    <p style="color: #FF0000; text-align: center">
                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                    </p>
                    <div class="row">
                        <div class="col-sm-2 hide-me float-right text-right mt-3">
                            <label>Filter By Date </label>
                        </div>
                        <div class="col-sm-3 hide-me float-left">
                            <asp:TextBox runat="server" ID="txtFilterByDate" OnTextChanged="txtFilterByDate_TextChanged" AutoPostBack="true" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-sm-6 hide-me text-right" runat="server" id="hidePrintButton">
                            <button class="print btn" onclick="printPage()"><i class="fa fa-print"></i>&nbsp;Print</button>
                        </div>
                    </div>

                    <div class="row print-me mt-4" runat="server" id="hideRenderedServices" visible="false">
                        <!-- ALL CONTENT GOES HERE -->
                        <h1 class="card-title print-me" id="print-me">LIST OF RENDERED SERVICES</h1>
                        <table id="tblRenderedServices" style="width: 100%" class="table table-bordered">
                            <thead>
                                <tr>
                                    <th>
                                        <b>S/N</b>
                                    </th>
                                    <th>
                                        <b>Asset Name</b>
                                    </th>
                                    <th>
                                        <b>Service Date</b>
                                    </th>
                                    <th>
                                        <b>Service Time</b>
                                    </th>
                                    <th style="text-align: right">
                                        <b>Amount Spent</b>
                                    </th>
                                    <th>
                                        <b>Next Service Date</b>
                                    </th>
                                    <th>
                                        <b>Recorded By</b>
                                    </th>
                                </tr>
                            </thead>

                            <asp:ListView ID="gvRenderedServices" runat="server" OnPagePropertiesChanging="gvRenderedServices_PagePropertiesChanging">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <%#Container.DataItemIndex+1%>
                                        </td>
                                        <td>
                                            <%#Eval("AssetName")%>
                                        </td>
                                        <td>
                                            <%#Eval("ServiceDate")%>
                                        </td>
                                        <td>
                                            <%#Eval("ServiceTime")%>
                                        </td>
                                        <td style="text-align: right; color: blue">
                                            <%#Eval("SpendMoney")%>
                                        </td>
                                        <td>
                                            <%#Eval("NextServiceDate")%>
                                        </td>
                                        <td>
                                            <%#Eval("CreatedBy")%>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>
                            <tr>
                                <td style="text-align: center" colspan="7">
                                    <i class="fa fa-angle-left"></i>&nbsp; &nbsp; 
                                <asp:DataPager ID="lvDataPager1" runat="server" PagedControlID="gvRenderedServices" PageSize="50">
                                    <Fields>
                                        <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
                                    </Fields>
                                </asp:DataPager>
                                </td>
                            </tr>
                        </table>
                    </div>

                    <div class="row" style="text-align: center; font-size: larger; padding: 10%" runat="server" id="hideNoRecord" visible="false">
                        <p>No Record Found.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>


<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app19").classList.add("active");

    var clas = document.getElementsByTagName("a")
    for (var i = 0; i < clas.length; i++) {
        if (clas[i].classList.contains('expanded')) {
            clas[i].classList.remove("expanded");
        }
    }
    document.getElementById("app19a").classList.add("expanded");

    function printPage() {
        var printContent = document.querySelector('.print-me'); // Selecting the content to print
        var originalContent = document.body.innerHTML;
        document.body.innerHTML = printContent.innerHTML;
        window.print();
        document.body.innerHTML = originalContent; // Restore original content after printing
    }
</script>
