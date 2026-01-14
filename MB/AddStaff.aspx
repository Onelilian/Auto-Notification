<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="AddStaff.aspx.cs" Inherits="MB_AddStaff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">

    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default.aspx">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Customer</a></li>
            </ol>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="bootstrap-modal">
                            <div style="text-align: right" runat="server" visible="false">
                                <button type="button" class="btn btn-primary" runat="server" onserverclick="Unnamed_ServerClick"><i class="fa fa-plus"></i>&nbsp;Add Staff</button>
                            </div>


                            <div class="row mt-2">
                                <div class="col-lg-12">
                                    <div class="card">
                                        <div class="card-body">
                                            <h4 class="card-title">Staff List</h4>
                                            <asp:HiddenField runat="server" ID="hfStaffID" />
                                            <div class="table-responsive">
                                                <table class="table header-border">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col">#</th>
                                                            <th scope="col">First Name</th>
                                                            <th scope="col">Last Name</th>
                                                            <th scope="col">Username</th>
                                                            <th scope="col">Phone No.</th>
                                                            <th scope="col">Gender</th>
                                                            <th scope="col">Action</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:ListView runat="server" ID="lstRecord" OnItemCommand="lstRecord_ItemCommand">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%#Container.DataItemIndex+1 %></td>
                                                                    <td><%#Eval("FirstName")%></td>
                                                                    <td><%#Eval("LastName")%></td>
                                                                    <td><%#Eval("UserName")%></td>
                                                                    <td><%#Eval("PhoneNo")%></td>
                                                                    <%--<td><%#Eval("Password")%></td>--%>
                                                                    <td><%#Eval("Gender")%></td>
                                                                    <%--k<td><%#Eval("Request")%></td>--%>
                                                                    <td>
                                                                        <asp:LinkButton runat="server" ID="imgLnkButtonEdit" CommandName="Edt" CommandArgument='<%#Eval("StaffID")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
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


                            <div class="modal fade bd-example-modal-lg" id="basicModal" tabindex="-1" role="dialog" aria-hidden="true">
                                <div class="modal-dialog modal-lg">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title">Add New Staff</h5>
                                            <button type="button" class="close" data-dismiss="modal">
                                                <span>&times;</span>
                                            </button>
                                        </div>
                                        <div class="modal-body">
                                            <%--<asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>--%>
                                            <div class="row">
                                                <div class="form-group col-sm-12">
                                                    <label>Staff Catergory <span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddlStaffCategories" runat="server" class="form-control"></asp:DropDownList>
                                                    <span id="interestError" style="color: red; display: none;">Please select customer catergory.</span>
                                                    <br />
                                                </div>
                                                <div class="form-group col-sm-6">
                                                    <label>Phone Number <span class="text-danger">*</span></label>
                                                    <asp:TextBox ID="txtPhoneNo" class="form-control" runat="server" required></asp:TextBox>
                                                    <span id="phoneNoError" style="color: red; display: none;">Invalid Phone number</span>
                                                    <br />
                                                </div>

                                                <div class="form-group col-sm-6">
                                                    <label>First Name <span class="text-danger">*</span></label>
                                                    <asp:TextBox ID="txtFirstName" class="form-control" runat="server" required></asp:TextBox>
                                                </div>
                                                <div class="form-group col-sm-6">
                                                    <label>Last Name <span class="text-danger">*</span></label>
                                                    <asp:TextBox ID="txtLastName" class="form-control" runat="server" required></asp:TextBox>
                                                </div>
                                                <div class="form-group col-sm-6">
                                                    <label>Username</label>
                                                    <asp:TextBox ID="txtUsername" class="form-control" runat="server" required></asp:TextBox>
                                                </div>
                                                <div class="form-group col-sm-6">
                                                    <label>Password</label>
                                                    <asp:TextBox ID="txtPassword" TextMode="Password" class="form-control" runat="server" required></asp:TextBox>
                                                </div>
                                                <div class="form-group col-sm-6">
                                                    <label>Gender</label>
                                                    <asp:DropDownList ID="ddlGender" runat="server" class="form-control">
                                                        <asp:ListItem Text="Select Gender" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <%--<asp:Button runat="server" ID="btnSubmit" class="btn btn-primary" Text="Submit" OnClick="btnSubmit_Click" />&nbsp;--%>
                                            <asp:Button ID="btnSubmit" CssClass="btn btn-primary" runat="server" Text="Submit" OnClick="btnSubmit_Click" OnClientClick="return validateForm();" />&nbsp

                                            <button type="button" class="btn btn-dark" data-dismiss="modal">Cancel</button>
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

    <script src="/plugins/common/common.min.js"></script>


    <!--**********************************
        Scripts
    ***********************************-->
    <script src="/plugins/common/common.min.js"></script>

    <script src="/js/dashboard/dashboard-1.js"></script>
    <script type="text/javascript">
        function validateForm() {
            var phoneNo = document.getElementById('<%= txtPhoneNo.ClientID %>').value;
            var customerInterest = document.getElementById('<%= ddlStaffCategories.ClientID %>').value;

            var isValid = true;

            // Regular expression to check if the phone number contains only digits
            var phoneNoPattern = /^\d{11}$/;

            if (!phoneNoPattern.test(phoneNo)) {
                document.getElementById('phoneNoError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('phoneNoError').style.display = 'none';
            }

            if (customerInterest == "0") {
                document.getElementById('interestError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('interestError').style.display = 'none';
            }

            return isValid;
        }
    </script>

</asp:Content>

