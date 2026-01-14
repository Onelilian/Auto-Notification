<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Addworker.aspx.cs" Inherits="Staff_Addworker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Add Worker</a></li>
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
                                <h5 class="fs-9 mt-4 text-nowrap py-2 py-xl-0">Add Worker</h5>
                            </div>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="form-group col-md-6">
                                <label>Department</label>
                                <asp:Label ID="ErrDepMess" runat="server" ForeColor="Red"></asp:Label>
                                <asp:DropDownList ID="ddlDepartment" runat="server" class="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-4">
                                <label>First Name<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtfirstname" CssClass="form-control" runat="server" required></asp:TextBox>
                                <span id="txtSurnameError" style="color: red; display: none;">*Input name was not written in a correct format</span>
                            </div>
                            <div class="form-group col-md-4">
                                <label>Last Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtSecondname" CssClass="form-control" runat="server" required></asp:TextBox>
                                <span id="txtFirstError" style="color: red; display: none;">*Input name was not written in a correct format</span>
                            </div>
                            <div class="form-group col-md-4">
                                <label>Other Names</label>
                                <asp:TextBox ID="txtOtherNames" CssClass="form-control" runat="server"></asp:TextBox>
                                <span id="txtLastError" style="color: red; display: none;">*Input name was not written in a correct format</span>
                            </div>
                            <div class="form-group col-md-4">
                                <label>Phone Number<span class="text-danger">*</span></label>
                                <asp:Label ID="ErrPhMes" runat="server" ForeColor="Red"></asp:Label>
                                <asp:TextBox ID="txtNumber" CssClass="form-control" runat="server"></asp:TextBox>
                                <span id="phoneNoError" style="color: red; display: none;">*Input value was not in a correct format</span>
                            </div>
                            <div class="form-group col-md-4">
                                <label>Gender<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlGender" runat="server" class="form-control">
                                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-4">
                                <label>Date of Birth</label>
                                <asp:TextBox ID="txtWorkerDate" CssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
                            </div>

                            <div class="form-group col-md-4">
                                <label>Marital Status<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlMaritalStatus" runat="server" class="form-control" onchange="changeMaritalState()">
                                    <asp:ListItem Text="Single" Value="Single"></asp:ListItem>
                                    <asp:ListItem Text="Married" Value="Married"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group col-md-8">
                                <label>Address</label>
                                <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-6" id="sName" runat="server">
                                <label>Spouse Name</label>
                                <asp:TextBox ID="txtSpouseName" CssClass="form-control" runat="server"></asp:TextBox>
                                <span id="txtSpouseNameError" style="color: red; display: none;">*Input name was not written in a correct format</span>
                            </div>
                            <div class="form-group col-md-6" id="sNumber" runat="server">
                                <label>Spouse Phone Number</label>
                                <asp:TextBox ID="txtSpouseNumber" CssClass="form-control" runat="server"></asp:TextBox>
                                <span id="txtSpouseNumberError" style="color: red; display: none;">*Input name was not written in a correct format</span>
                            </div>
                            <%-- <div class="form-group col-md-6">
                                <div>
                                    <asp:Label runat="server" ForeColor="Red" ID="txtDepartment"></asp:Label>
                                </div>
                                <label>Day created</label>
                                <asp:DropDownList ID="ddlChallenge" runat="server" class="form-control">
                                    <asp:ListItem Text="Select a day" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Monday" Value="Monday"></asp:ListItem>
                                    <asp:ListItem Text="Tuesday" Value="Tuesday"></asp:ListItem>
                                    <asp:ListItem Text="Wednesday" Value="Wednesday"></asp:ListItem>
                                    <asp:ListItem Text="Thursday" Value="Thursday"></asp:ListItem>
                                    <asp:ListItem Text="Friday" Value="Friday"></asp:ListItem>
                                    <asp:ListItem Text="Saturday" Value="Saturday"></asp:ListItem>
                                    <asp:ListItem Text="Sunday" Value="Sunday"></asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>
                        </div>
                    </div>
                    <div class="row ml-3">
                        <div class="form-group col-md-6">
                            <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" CssClass="btn btn-info" OnClientClick="return validateForm()" Text="Submit" />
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
        function changeMaritalState() {
            var MaritalStatus = document.getElementById('<%= ddlMaritalStatus.ClientID%>').value;
            console.log(MaritalStatus);
            if (MaritalStatus === "Married") {
                document.getElementById('MainContent_sName').style.display = 'block';
                document.getElementById('MainContent_sNumber').style.display = 'block';
                console.log(document.getElementById('MainContent_sName').style.display);
            }
            else {
                document.getElementById('MainContent_sName').style.display = 'none';
                document.getElementById('MainContent_sNumber').style.display = 'none';
            }
        }
        window.onload = changeMaritalState;
    </script>
    <script type="text/javascript">
        function validateForm() {
            var phoneNo = document.getElementById('<%= txtNumber.ClientID %>').value;
            var NameError = document.getElementById('<%= txtfirstname.ClientID %>').value;
            var FNameError = document.getElementById('<%= txtSecondname.ClientID %>').value;
            var LNameError = document.getElementById('<%= txtOtherNames.ClientID %>').value;
            var SpousepNameError = document.getElementById('<%= txtSpouseName.ClientID %>').value;
            var SpousephoneNoError = document.getElementById('<%= txtSpouseNumber.ClientID %>').value;
            var MaritalStatus = document.getElementById('<%= ddlMaritalStatus.ClientID%>').value;
            var isValid = true;

            // Regular expression to check if the phone number contains only digits
            var phoneNoPattern = /^0[789][01]\d{8}$/;

            if (!phoneNoPattern.test(phoneNo)) {
                document.getElementById('phoneNoError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('phoneNoError').style.display = 'none';
            }

            var SpousephoneNoPattern = /^0[789][01]\d{8}$/;
            var SpouseNamePattern = /^[a-zA-Z'-\s]+$/;
            // checking Spouse status
            if (MaritalStatus === "Married") {
                if (!SpousephoneNoPattern.test(SpousephoneNoError)) {
                    document.getElementById('txtSpouseNumberError').style.display = 'block';
                    isValid = false;
                } else {
                    document.getElementById('txtSpouseNumberError').style.display = 'none';
                }
                if (!SpouseNamePattern.test(SpousepNameError)) {
                    document.getElementById('txtSpouseNameError').style.display = 'block';
                    isValid = false;
                } else {
                    document.getElementById('txtSpouseNameError').style.display = 'none';
                }
            }
            // Regular expression to check if the Name contains only letters ' -
            var NamePattern = /^[a-zA-Z'-]+$/;
            if (!NamePattern.test(NameError)) {
                document.getElementById('txtSurnameError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('txtSurnameError').style.display = 'none';
            }
            if (!NamePattern.test(FNameError)) {
                document.getElementById('txtFirstError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('txtFirstError').style.display = 'none';
            }
            if (LNameError == "") {

            } else {
                if (!NamePattern.test(LNameError)) {
                    document.getElementById('txtLastError').style.display = 'block';
                    isValid = false;
                } else {
                    document.getElementById('txtLastError').style.display = 'none';
                }
            }


            return isValid;
        }
    </script>
</asp:Content>

