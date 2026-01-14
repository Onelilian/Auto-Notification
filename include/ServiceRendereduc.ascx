<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ServiceRendereduc.ascx.cs" Inherits="include_ServiceRendereduc" %>

<style type="text/css">
    .sub-heading {
        position: relative;
        background-color: #E5F8F6;
        padding: 8px 5px;
    }

        .sub-heading h2 {
            font-size: 14px;
            font-weight: 600;
        }

    .panel-close {
        position: absolute;
        top: 5px;
        right: 20px;
    }

    .radio {
        white-space: nowrap;
        max-width: 30%;
    }

    .req {
        color: #f00;
    }

    .mutilineTextBox {
        border: 2px solid rgba(0, 0, 0, 0.09) !important;
        border-radius: 5px;
    }
</style>

<div class="row page-titles mx-0">
    <div class="col p-md-0">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Asset Maintenance</a></li>
            <li class="breadcrumb-item active"><a href="javascript:void(0)">Rendered Service</a></li>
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
                        <h4 class="card-title" runat="server" id="AddEdit">RENDERED SERVICE</h4>

                        <asp:Label runat="server" ForeColor="Red" Font-Size="Small">NB: All fields marked * are required</asp:Label>
                        <br />

                        <div class="row">
                            <div class="col-sm-6 form-group">
                                <label>Service Type <span class="req">*</span></label>
                                <asp:DropDownList ID="ddlServiceType" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>

                            <div class="col-sm-6 form-group">
                                <label>Asset Name <span class="req">*</span></label>
                                <asp:DropDownList ID="ddlAssetName" runat="server" CssClass="form-control" ></asp:DropDownList>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-6 form-group">
                                <label>Service Time <span class="req">*</span></label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="txtServiceTime"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtServiceTime" TextMode="Time" runat="server" CssClass="form-control" ></asp:TextBox>
                            </div>

                            <div class="col-sm-6 form-group">
                                <label>Service Date <span class="req">*</span></label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="txtServiceDate"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtServiceDate" TextMode="Date" runat="server" CssClass="form-control" ></asp:TextBox>
                            </div>

                            <div class="col-sm-6 form-group">
                                <label>Next Service Date <span class="req">*</span></label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="txtNextServiceDate"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtNextServiceDate" TextMode="Date" runat="server" CssClass="form-control" ></asp:TextBox>
                            </div>
                            <div class="col-sm-6 form-group">
                                <label>Any Oberservation? <span class="req">*</span></label>
                                <asp:DropDownList ID="ddlAnyObservation" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlAnyObservation_SelectedIndexChanged" CssClass="form-control" >
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem>No</asp:ListItem>
                                    <asp:ListItem>Yes</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-12 form-group" runat="server" id="hideObservationTextBox" visible="false">
                                <label>Observation <span class="req">*</span></label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" SetFocusOnError="true" EnableClientScript="true" ControlToValidate="txtObservation"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtObservation" CssClass="form-control" TextMode="MultiLine" AutoComplete="Off" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-6 form-group">
                                <button id="SubmitButton" runat="server" onserverclick="SubmitButton_ServerClick" class="btn btn-primary">Submit</button>&nbsp;&nbsp;
                                <button id="CancelButton" runat="server" onserverclick="CancelButton_ServerClick" causesvalidation="false" class="btn btn-dark">Cancel</button>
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
