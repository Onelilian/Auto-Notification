<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="Reports.aspx.cs" Inherits="MB_Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Report </a></li>
            </ol>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-header">
                        <div class="flex-between-center row">
                            <div class="d-flex align-items-center pe-0 col-sm-auto col-4">
                                <h5 class="fs-9 mt-4 text-nowrap py-2 py-xl-0">Report page</h5>
                            </div>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label>
                                </div>
                                <label>Report Date</label>
                                <asp:Label ID="DateMess" runat="server" ForeColor="Red"></asp:Label>
                                <asp:TextBox ID="txtReportDate" CssClass="form-control" TextMode="Date" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="Label2"></asp:Label>
                                </div>
                                <label>Report Type</label>
                                <asp:DropDownList ID="ddlReportType" runat="server" class="form-control">
                                    <asp:ListItem Text="Weekly" Value="Weekly"></asp:ListItem>
                                    <asp:ListItem Text="Monthly" Value="Monthly"></asp:ListItem>
                                    <asp:ListItem Text="Report" Value="Report"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="Label1"></asp:Label>
                                </div>
                                <label>Status</label>
                                <asp:DropDownList ID="ddlstatus" runat="server" class="form-control">
                                    <asp:ListItem Text="Reported" Value="Reported"></asp:ListItem>
                                    <asp:ListItem Text="Reviewed" Value="Reviewed"></asp:ListItem>
                                    <asp:ListItem Text="Closed" Value="Closed"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="txtDepartment"></asp:Label>
                                </div>
                                <label>Department</label>
                                <asp:Label ID="ErrDepMess" runat="server" ForeColor="Red"></asp:Label>
                                <asp:DropDownList ID="ddlDepartment" runat="server" class="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-6">
                                <label>Any Challenge</label>
                                <asp:DropDownList ID="ddlChallenge" runat="server" class="form-control" onchange="toggleChallenge()">
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-12" style="display: none" runat="server" id="chaldet">
                                <label>Challenge Detail</label>
                                <asp:Label ID="ChalMess" runat="server" ForeColor="Red"></asp:Label>
                                <asp:TextBox ID="txtChallengeDetail" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-6">
                                <label>Any Observation</label>
                                <asp:DropDownList ID="ddlObservation" runat="server" class="form-control" onchange="toggleObservation()">
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-6">
                                <label>Remarks</label>
                                <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-12" style="display: none" runat="server" id="observe">
                                <label>Observation Detail</label>
                                <asp:Label ID="ObsMess" runat="server" ForeColor="Red"></asp:Label>
                                <asp:TextBox ID="txtObservationDetail" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row ml-3">
                        <div class="form-group col-md-6">
                            <asp:Button ID="SubmitButton" OnClick="SubmitButton_Click" runat="server" CssClass="btn btn-info" Text="Submit" />
                        </div>
                    </div>
                    <div class="row text-center">
                        <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        function toggleChallenge() {
            var challenge = document.getElementById('<%= ddlChallenge.ClientID%>').value;
            console.log(challenge);
            if (challenge === "Yes") {
                document.getElementById('MainContent_chaldet').style.display = 'block';
                console.log(document.getElementById('MainContent_chaldet').style.display);
            }
            else {
                document.getElementById('MainContent_chaldet').style.display = 'none';
            }
        }
        function toggleObservation() {
            var observation = document.getElementById('<%= ddlObservation.ClientID%>').value;
            console.log(observation);
            if (observation === "Yes") {
                document.getElementById('MainContent_observe').style.display = 'block';
                console.log(document.getElementById('MainContent_observe').style.display);
            }
            else {
                document.getElementById('MainContent_observe').style.display = 'none';
            }
        }
        window.onload = toggleChallenge;
        window.onload = toggleObservation;
    </script>
    <script type="text/javascript">
        function validateForm() {
            <%--var ReportType = document.getElementById('<%= txtReportType.ClientID %>').value;--%>
            var isValid = true;
            var TextPattern = /^[a-zA-Z\s\W]+$/;
            if (!TextPattern.test(ReportType)) {
                document.getElementById('NofMenError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('NofMenError').style.display = 'none';
            }

            return isValid;
        }
    </script>
</asp:Content>

