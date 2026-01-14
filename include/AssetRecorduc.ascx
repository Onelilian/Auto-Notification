<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AssetRecorduc.ascx.cs" Inherits="include_ProductRecorduc" %>

<style>
    .linkClass {
        text-decoration: none !important;
    }

    @media print {
        .body {
            -webkit-print-color-adjust: exact;
        }

        .print-me {
            display: block;
            -webkit-print-color-adjust: exact;
        }

        .hide-me, .print .hide-me {
            display: none !important;
            -webkit-print-color-adjust: exact;
        }
    }
</style>

<div class="row page-titles mx-0">
    <div class="col p-md-0">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Asset</a></li>
            <li class="breadcrumb-item active"><a href="javascript:void(0)">List of Asset</a></li>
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
                        <div class="option hide-me" runat="server" id="hidePrintButton" style="float: right; text-align: right; width: 100%">
                            <div class="col-sm-12">
                                <button class="print btn" onclick="printPage()"><i class="fa fa-print"></i>&nbsp;Print</button>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <!-- ALL CONTENT GOES HERE -->
                        <div class="col-sm-12 print-me" style="padding: 40px; padding-top: 5px !important; background-color: #fff" runat="server" id="hideAssetRecord" visible="false">
                            <h1 class="card-title">LIST OF ASSETS</h1>
                            <table id="tblAssetRecords" style="width: 100%" class="table table-bordered">
                                <thead>
                                    <tr>
                                        <th>
                                            <b>S/N</b>
                                        </th>
                                        <th>
                                            <b>Asset Name</b>
                                        </th>
                                        <th>
                                            <b>Asset Image</b>
                                        </th>
                                        <th>
                                            <b>Amount Purchased</b>
                                        </th>
                                        <th>
                                            <b>Date Created</b>
                                        </th>
                                        <th>
                                            <b>Created By</b>
                                        </th>
                                        <th class="hide-me">
                                            <b>Operation</b>
                                        </th>
                                    </tr>
                                </thead>

                                <asp:ListView ID="AssetRecordListView" OnItemCommand="AssetRecordListView_ItemCommand" runat="server" OnPagePropertiesChanging="AssetRecordListView_PagePropertiesChanging">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <%#Container.DataItemIndex+1%>
                                            </td>
                                            <td>
                                                <%#Eval("AssetName")%>
                                            </td>
                                            <td style="text-align: center">
                                                <asp:Image ID="AssetImg" ImageUrl='<%# Eval("AssetImage")%>' Width="40px" Height="40px" runat="server" ImageAlign="Middle" />
                                            </td>
                                            <td>
                                                <%#Eval("AmountPurchased")%>
                                            </td>
                                            <td>
                                                <%#Eval("CreatedDate")%>
                                            </td>
                                            <td>
                                                <%#Eval("CreatedBy")%>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton1" CommandName="Edt" CausesValidation="false" CommandArgument='<%#Eval("AssetID")%>' ForeColor="#808080" class="linkClass hide-me" runat="server"><i style="color:orange" class="fa fa-edit"></i>&nbsp Edit</asp:LinkButton>
                                                &nbsp;&nbsp;&nbsp;
                                <asp:LinkButton ID="LinkButton2" CommandName="Del" CausesValidation="false" CommandArgument='<%#Eval("AssetID")%>' runat="server" class="linkClass hide-me" ForeColor="#808080" OnClientClick="javascript:return confirm('Are you sure you want to delete this asset?');"><i  style="color:red" class="fa fa-trash"></i>&nbsp; Delete</asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:ListView>
                                <tr>
                                    <td style="text-align: center" colspan="6">
                                        <i class="fa fa-angle-left"></i>&nbsp; &nbsp; 
                                <asp:DataPager ID="lvDataPager1" runat="server" PagedControlID="AssetRecordListView" PageSize="50">
                                    <Fields>
                                        <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-drk" NextPreviousButtonCssClass="btn btn-dark" />
                                    </Fields>
                                </asp:DataPager>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class="row">
                        <div class="sub-main" style="text-align: center; font-size: larger; padding: 10%" runat="server" id="hideNoRecord" visible="false">
                            <p>No Asset Found.</p>
                        </div>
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
