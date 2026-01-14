<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ServiceAttd.aspx.cs" Inherits="ServiceAttd" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="/ServiceAttd">Service Attendance</a></li>
                <li class="breadcrumb-item active"><a href="/ServiceAttdlist">Service Attendance list</a></li>
            </ol>
        </div>
    </div>

    <div class="container-fluid">
        <asp:HiddenField ID="serviceId" Value="" runat="server" />
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-header">
                        <div class="flex-between-center row">
                            <div class="d-flex align-items-center pe-0 col-sm-auto col-4">
                                <h5 class="fs-9 mt-4 text-nowrap py-2 py-xl-0">Service Attendance page</h5>
                            </div>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label>
                                </div>
                                <label>Service Date</label>
                                <asp:Label ID="ErrServiceDate" runat="server" ForeColor="Red"></asp:Label>
                                <asp:TextBox ID="txtServiceDate" CssClass="form-control" TextMode="Date" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-6">
                                <label>No of men</label>
                                <input type="number" min="0" id="txtNofMen" class="form-control" runat="server" required />
                                <span id="NofMenError" style="color: red; display: none;">*Invalid number (0-9)</span>
                            </div>
                            <div class="form-group col-md-6">
                                <label>No of women</label>
                                <input type="number" min="0" id="txtNofWomen" class="form-control" runat="server" required />
                                <span id="NofWomenError" style="color: red; display: none;">*Invalid number (0-9)</span>
                            </div>
                            <div class="form-group col-md-6">
                                <label>No of Youths</label>
                                <input type="number" min="0" id="txtNofYouths" class="form-control" runat="server" required />
                                <span id="NofYouthsError" style="color: red; display: none;">*Invalid number (0-9)</span>
                            </div>
                            <div class="form-group col-md-6">
                                <label>No of Children</label>
                                <input type="number" ontextchanged="txt_TextChanged" min="0" id="txtNofChildren" class="form-control" runat="server" autopostback="True" required />
                                <span id="NofChildrenError" style="color: red; display: none;">*Invalid number (0-9)</span>
                            </div>
                            <div class="form-group col-md-6" runat="server" visible="false">
                                <label>Total</label>
                                <asp:TextBox ID="txtTotal" CssClass="form-control" runat="server" TextMode="Number" ReadOnly required></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row ml-3">
                        <div class="form-group col-md-6">
                            <asp:Button ID="SubmitButton" OnClick="btn_SubmitClick" OnClientClick="return validateForm()" runat="server" CssClass="btn btn-info" Text="Submit" />
                        </div>
                    </div>
                    <div class="row text-center">
                        <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function validateForm() {
            var NofMen = document.getElementById('<%= txtNofMen.ClientID %>').value;
             var NofWomen = document.getElementById('<%= txtNofWomen.ClientID %>').value;
             var NofYouths = document.getElementById('<%= txtNofYouths.ClientID %>').value;
            var NofChildren = document.getElementById('<%= txtNofChildren.ClientID %>').value;

            var isValid = true;

            var NumberPattern = /^[0-9]*$/;
            if (!NumberPattern.test(phoneNo)) {
                document.getElementById('NofMenError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('NofMenError').style.display = 'none';
            }

            if (!NumberPattern.test(phoneNo)) {
                document.getElementById('NofWomenError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('NofWomenError').style.display = 'none';
            }
            if (!NumberPattern.test(phoneNo)) {
                document.getElementById('NofYouthsError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('NofYouthsError').style.display = 'none';
            }
            if (!NumberPattern.test(phoneNo)) {
                document.getElementById('NofChildrenError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('NofChildrenError').style.display = 'none';
            }

            return isValid;
        }
    </script>
</asp:Content>

