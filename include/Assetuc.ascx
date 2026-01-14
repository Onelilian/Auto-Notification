<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Assetuc.ascx.cs" Inherits="include_ProductCategoryuc" %>

<style>
    .req {
        color: #f00;
    }

    /*--- UPLOAD IMAGE ----*/
    .upload-btn-wrapper {
        position: relative;
        overflow: hidden;
        display: inline-block;
        color: #fff;
    }

        .upload-btn-wrapper input[type=file] {
            font-size: 100px;
            position: absolute;
            left: 0;
            top: 0;
            opacity: 0;
            color: #fff;
        }

    .data-table .btn {
        border: 1px solid gray !important;
        color: #808080 !important;
        background-color: #fff !important;
        padding: 5px 5px;
        border-radius: 8px;
        font-size: 12px;
        font-weight: 400;
    }
</style>


<%-- Page Navigation Direction --%>
<div class="row page-titles mx-0">
    <div class="col p-md-0">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Asset </a></li>
            <li class="breadcrumb-item active"><a href="javascript:void(0)">Add Asset</a></li>
        </ol>
    </div>
</div>
<div class="container-fluid">
    <div class="row">
        <div class="col-lg-12">
            <div class="card">
                <div class="card-body">
                    <h1 class="card-title" id="AddEdit" runat="server">ADD ASSET(S)</h1>

                    <div runat="server" id="hideRequiredMsg" visible="false">
                        <asp:Label runat="server" ForeColor="Red" Font-Size="Small">NB: Fields marked with * are required.</asp:Label>
                    </div>

                    <p style="color: #FF0000; text-align: center">
                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                    </p>
                    <div class="row">
                        <div class="form-group" style="float: left" runat="server" id="hideNoAssets">
                            <div class="col-12 col-sm-6 col-lg-6 col-md-6">
                                <label>No. of Asset</label>
                                <asp:DropDownList runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlNoAssets_SelectedIndexChanged" ID="ddlNoAssets" CssClass="form-control mb-3">
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem>1</asp:ListItem>
                                    <asp:ListItem>2</asp:ListItem>
                                    <asp:ListItem>3</asp:ListItem>
                                    <asp:ListItem>4</asp:ListItem>
                                    <asp:ListItem>5</asp:ListItem>
                                    <asp:ListItem>6</asp:ListItem>
                                    <asp:ListItem>7</asp:ListItem>
                                    <asp:ListItem>8</asp:ListItem>
                                    <asp:ListItem>9</asp:ListItem>
                                    <asp:ListItem>10</asp:ListItem>
                                    <asp:ListItem>11</asp:ListItem>
                                    <asp:ListItem>12</asp:ListItem>
                                    <asp:ListItem>13</asp:ListItem>
                                    <asp:ListItem>14</asp:ListItem>
                                    <asp:ListItem>15</asp:ListItem>
                                    <asp:ListItem>16</asp:ListItem>
                                    <asp:ListItem>17</asp:ListItem>
                                    <asp:ListItem>18</asp:ListItem>
                                    <asp:ListItem>19</asp:ListItem>
                                    <asp:ListItem>20</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        </div>
                    </div>
                    <div runat="server" id="hideAssetListView" visible="false" class="row" style="overflow-x: auto; width: 100%">
                        <div class="form-group">
                            <table id="tblAssetList" class="table table-bordered" style="width: 100%">
                                <tr>
                                    <td>
                                        <b>S/No.</b>
                                    </td>
                                    <td>
                                        <b>Asset Description <span class="req">*</span></b>
                                    </td>
                                    <td>
                                        <b>Amount purchased<span class="req">*</span></b>
                                    </td>
                                    <td>
                                        <b>Purchased Date<span class="req">*</span></b>
                                    </td>
                                    <td>
                                        <b>Service Date<span class="req">*</span></b>
                                    </td>
                                    <td>
                                        <b>Next Date<span class="req">*</span></b>
                                    </td>
                                    <td>
                                        <b>Asset Image</b>
                                    </td>
                                </tr>
                                <asp:ListView ID="AssetListView" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="width: 30px">
                                                <asp:HiddenField runat="server" ID="HiddenField1" />
                                                <%#Container.DataItemIndex+1%>
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ForeColor="Red" Font-Bold="true" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="txtAssetDescription" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" Font-Size="12px" Font-Bold="true" ControlToValidate="txtAssetDescription" ErrorMessage="Symbols: - & , / ' only" ForeColor="Red" ValidationExpression="[A-Za-z 0-9 &,-/']*$"></asp:RegularExpressionValidator>--%>
                                                <asp:TextBox runat="server" ID="txtAssetDescription" AutoComplete="Off" class="form-control"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ForeColor="Red" Font-Bold="true" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="Amountpurchased" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:TextBox runat="server" ID="Amountpurchased" AutoComplete="Off" class="form-control"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ForeColor="Red" Font-Bold="true" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="PurchasedDate" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:TextBox runat="server" ID="PurchasedDate" AutoComplete="Off" class="form-control" TextMode="Date"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" ForeColor="Red" Font-Bold="true" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="ServiceDate" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:TextBox runat="server" ID="ServiceDate" AutoComplete="Off" class="form-control" TextMode="Date"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ForeColor="Red" Font-Bold="true" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="NextDate" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <asp:TextBox runat="server" ID="NextDate" AutoComplete="Off" class="form-control" TextMode="Date"></asp:TextBox>
                                            </td>
                                            <td>
                                                <%--<br />--%>
                                                <asp:FileUpload ID="AssetImage" class="form-control" runat="server" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:ListView>
                            </table>
                        </div>
                    </div>

                    <div class="row" runat="server" id="hideEditAsset" visible="false">
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Asset Description <span class="req">*</span></label>
                                <asp:TextBox ID="txtAssetDesc" class="form-control" AutoComplete="Off" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Amount Purchased <span class="req">*</span></label>
                                <asp:TextBox ID="txtAmountpurchased" class="form-control" AutoComplete="Off" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" Font-Bold="true" runat="server" ControlToValidate="txtAmountpurchased" ErrorMessage="Input number only '" ForeColor="Red" ValidationExpression="^\d+(\.\d+)?$"></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Purchased Date <span class="req">*</span></label>
                                <asp:TextBox ID="txtPurchasedDate" class="form-control" AutoComplete="Off" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Service Date <span class="req">*</span></label>
                                <asp:TextBox ID="txtServiceDate" class="form-control" AutoComplete="Off" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Next Date <span class="req">*</span></label>
                                <asp:TextBox ID="txtNextDate" class="form-control" AutoComplete="Off" runat="server" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-6">
                            <div class="form-group">
                                <label>Asset Image</label>
                                <asp:FileUpload ID="FileUpload" class="form-control" runat="server" />
                            </div>
                        </div>
                    </div>

                    <div class="row" runat="server" id="buttonHide" visible="false">
                        <div class="col-sm-6">
                            <div class="form-group">
                                <button id="SubmitButton" runat="server" causesvalidation="true" onserverclick="SubmitButton_ServerClick" class="btn-main btn btn-primary">Submit</button>&nbsp;&nbsp;
        <button id="btnCancel" runat="server" causesvalidation="true" onserverclick="btnCancel_ServerClick" class="btn-main btn btn-primary">Cancel</button>
                            </div>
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
</script>
