<%@ Page Title="" Language="C#" MasterPageFile="~/Staff.master" AutoEventWireup="true" CodeFile="WorkerAttendance.aspx.cs" Inherits="User_WorkerAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <style>
        .req {
            color: #F00F00;
        }
    </style>

    <div class="container-fluid">
        <asp:HiddenField ID="serviceId" Value="" runat="server" />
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
                            <label class="text-primary">NB: Enter a valid worker number, then click on the button to mark attendance.</label>
                            <div>
                                <asp:Label runat="server" ForeColor="Red" ID="MessageLabel"></asp:Label>
                            </div>
                            <div class="form-group col-md-6">
                                <label>Worker Number</label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ForeColor="Red" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic" ControlToValidate="txtWorkerNumber"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtWorkerNumber" CssClass="form-control" runat="server"></asp:TextBox>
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
                        <div class="row">
                            <div class="form-group col-md-4">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-primary" runat="server" Text="Submit" OnClick="btnSubmit_Click" OnClientClick="return validateForm();" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
