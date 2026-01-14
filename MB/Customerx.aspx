<%@ Page Title="" Language="C#" MasterPageFile="~/MB.master" AutoEventWireup="true" CodeFile="Customerx.aspx.cs" Inherits="MB_Customerx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">
    <script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
    <script src="/js/jquery-ui.min.js" type="text/javascript"></script>
    <link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Member</a></li>
            </ol>
        </div>
    </div>
    <script type="text/javascript">
        jQuery(function ($) {
            $("[id$=txtSearchName]").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/searchpage.aspx/Getstaff") %>',
                        data: "{ 'prefix': '" + request.term + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.split('-')[0],
                                    val: item.split('-')[1]
                                }
                            }))
                        },
                        error: function (response) {
                            alert(response.responseText);
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        }
                    });
                },
                select: function (e, i) {
                    $("[id$=hfSearchId]").val(i.item.val);
                },
                minLength: 2
            });
        });
    </script>
    <%--<div class="container-fluid">
        <div class="row">
            <div class="col-lg-12 col-sm-12 col-md-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="bootstrap-modal">
                            <div style="text-align: right" runat="server" visible="false">
                                <button type="button" class="btn btn-primary" runat="server"><i class="fa fa-plus"></i>&nbsp;<a href="Default.aspx" style="color: #fff; text-decoration: none;">Add Multiple Member</a></button>
                                <button type="button" class="btn btn-primary ml-2" runat="server" onserverclick="Unnamed_ServerClick"><i class="fa fa-plus"></i>&nbsp; Add single Member</button>
                            </div>


                            <div class="row mt-2">
                                <div class="col-lg-12">
                                    <div class="card">
                                        <div class="card-body">
                                            <div class="row">
                                                <div class="form-group col-sm-4 col-lg-4 col-md-4">
                                                    <asp:Label runat="server" ID="lblMessage"></asp:Label>
                                                    <label>Search Name</label>
                                                    <asp:TextBox ID="txtSearchName" class="form-control" runat="server" AutoPostBack="true" OnTextChanged="txtSearchName_TextChanged" placeholder="Search Member Name"></asp:TextBox>
                                                    <asp:HiddenField ID="hfSearchId" runat="server" />
                                                </div>
                                                <div class="col-4 col-lg-4">
                                                    <label>From</label>
                                                    <input type="date" id="txtFromDate" runat="server" class="form-control" />
                                                </div>
                                                <div class="col-4 col-lg-4">
                                                    <label>To</label>
                                                    <input type="date" id="txtToDate" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-12 col-lg-6 col-md-6">
                                                <asp:Button CssClass="btn btn-primary" ID="Filter" Text="Filter" runat="server" OnClick="Filters_Click" />
                                                <button type="button" class="btn btn-primary" id="download_Btn">
                                                    <i class="bi-arrow-down"></i>Download (.pdf)
                                                </button>
                                            </div>
                                        </div>
                                        <h3 class="card-title" style="left: 0%;">Member List</h3>
                                        <asp:HiddenField runat="server" ID="hfCustomerID" />

                                        <div class="table-responsive" id="report-content">
                                            <table class="table header-border">
                                                <thead>
                                                    <tr>
                                                        <th scope="col">#</th>
                                                        <th scope="col">First Name</th>
                                                        <th scope="col">Last Name</th>
                                                        <th scope="col">Phone No.</th>
                                                        <th scope="col">Phone No.(2)</th>
                                                        <%-- <th scope="col">Email Address</th>--%>
                                                        <th scope="col">Status</th>
                                                        <%--<th scope="col">Request</th>--%>
                                                        <th scope="col" runat="server" visible="false">Action</th>
                                                        <th scope="col">Change Status</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:ListView runat="server" ID="lstRecord" OnItemCommand="lstRecord_ItemCommand">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%#Container.DataItemIndex+1 %></td>
                                                                <td><%#Eval("FirstName")%></td>
                                                                <td><%#Eval("LastName")%></td>
                                                                <td><%#Eval("PhoneNo1")%></td>
                                                                <td><%#Eval("PhoneNo2")%></td>
                                                                <%--<td><%#Eval("EmailAddress")%></td>--%>
                                                                <td><%#Eval("Status")%></td>
                                                                <%--k<td><%#Eval("Request")%></td>--%>
                                                                <td runat="server" visible="false">
                                                                    <asp:LinkButton runat="server" ID="imgLnkButtonEdit" CommandName="Edt" CommandArgument='<%#Eval("CustomerID")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField runat="server" ID="hfStatus" Value='<%#Eval("Status") %>' />
                                                                    <asp:LinkButton ID="lnkDeactivate" runat="server" CommandName="Deact" CausesValidation="false" CommandArgument='<%# Bind("CustomerID")%>'><i style="color: orange" class="fa fa-edit-wrench">&nbsp;</i>Become a member</asp:LinkButton>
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
                                        <h5 class="modal-title">Add New Member</h5>
                                        <button type="button" class="close" data-dismiss="modal">
                                            <span>&times;</span>
                                        </button>
                                    </div>
                                    <div class="modal-body">
                                        <%--<asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>--%>
                                        <div class="row">
                                            <div class="form-group col-sm-3">
                                                <label>First Name <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtFirstName" class="form-control" runat="server" required></asp:TextBox>
                                            </div>
                                            <div class="form-group col-sm-3">
                                                <label>Last Name <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtLastName" class="form-control" runat="server" required></asp:TextBox>
                                            </div>
                                            <div class="form-group col-sm-6">
                                                <label>Address</label>
                                                <asp:TextBox ID="txtAddress" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-6">
                                                <label>Email Address</label>
                                                <asp:TextBox ID="txtEmail" class="form-control" runat="server"></asp:TextBox>
                                                <span id="emailError" style="color: red; display: none;">Invalid email address</span>


                                            </div>
                                            <div class="form-group col-sm-3">
                                                <label>Phone Number <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtPhoneNo" class="form-control" runat="server" required></asp:TextBox>
                                                <span id="phoneNoError" style="color: red; display: none;">Invalid Phone number</span>
                                                <br />
                                            </div>
                                            <div class="form-group col-sm-3">
                                                <label>Phone Number </label>
                                                <asp:TextBox ID="txtPhoneNo2" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-5">
                                                <label>Member Marital status <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlMaritalStatus" runat="server" class="form-control">
                                                    <asp:ListItem Text="Select Marital Status" Value="Select Marital Status"></asp:ListItem>
                                                    <asp:ListItem Text="Single" Value="Single"></asp:ListItem>
                                                    <asp:ListItem Text="Married" Value="Married"></asp:ListItem>
                                                    <asp:ListItem Text="Widow" Value="Widow"></asp:ListItem>
                                                </asp:DropDownList>
                                                <%--<span id="MaritalError" style="color: red; display: none;">Please select marital Status.</span>--%>
                                                <br />
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label>Member Gender <span class="text-danger">*</span></label>
                                                <asp:DropDownList ID="ddlGender" runat="server" class="form-control">
                                                    <asp:ListItem Text="Select Gender" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                                                    <asp:ListItem Text="Female" Value="F"></asp:ListItem>
                                                </asp:DropDownList>
                                                <span id="gendererr" style="color: red; display: none;">Please select a gender</span>
                                                <br />
                                            </div>
                                            <div class="form-group col-sm-3">
                                                <label>Date of Birth <span class="text-danger"></span></label>
                                                <%--<asp:TextBox ID="TextBox2" class="form-control" runat="server"></asp:TextBox>--%>
                                                <input type="date" runat="server" id="custDate" style="padding: 0.7rem; border: 1px solid #ced4da;" />
                                            </div>
                                            <hr />

                                            <div class="form-group col-sm-5">
                                                <label>Next of Kin <span class="text-danger"></span></label>
                                                <asp:TextBox ID="txtKin" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <%--<div class="form-group col-sm-3">
                                                    <label>Customer Interest <span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control"></asp:DropDownList>
                                                    <span id="interestError" style="color: red; display: none;">Please select customer interest.</span>
                                                    <br />
                                                </div>--%>
                                            <%--<div class="form-group col-sm-3" runat="server" id="statusddl" style="display: none">
                                                    <label>Customer Status <span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddlCustStatus" runat="server" class="form-control">
                                                        <asp:ListItem Text="Prospect" Value="Prospect"></asp:ListItem>
                                                        <asp:ListItem Text="Member" Value="Member"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>--%>
                                            <div class="form-group col-sm-4">
                                                <label>Request</label>
                                                <asp:TextBox ID="TextBox1" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-3">
                                                <label>How did you know us </label>
                                                <asp:DropDownList ID="ddlKnowusList" runat="server" class="form-control" onchange="toggleOthers()">
                                                    <asp:ListItem Text="From Friends" Value="Friends"></asp:ListItem>
                                                    <asp:ListItem Text="Family" Value="Family"></asp:ListItem>
                                                    <asp:ListItem Text="Social Media" Value="Social Media"></asp:ListItem>
                                                    <asp:ListItem Text="Others" Value="Others"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-8" id="othersId" runat="server" style="display: none">
                                                <label>others <span class="text-danger">*</span></label>
                                                <asp:TextBox ID="txtKnowUsComment" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-3">
                                                <label>Do you Feel Welcome <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlFeelReason" runat="server" class="form-control">
                                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-8">
                                                <label>Reason <span class="text-danger"></span></label>
                                                <asp:TextBox ID="txtReason" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-4">
                                                <label>Are you blessed <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlBlessed" runat="server" class="form-control">
                                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label>Are you Born Again <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlBornAgain" runat="server" class="form-control">
                                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label>Baptized By Immersion?? <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlBapImmer" runat="server" class="form-control">
                                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-4">
                                                <label>Want to become a member <span class="text-danger"></span></label>
                                                <asp:DropDownList ID="ddlMember" runat="server" class="form-control">
                                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-8">
                                                <label>Why?? <span class="text-danger"></span></label>
                                                <asp:TextBox ID="txtMemReason" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                            <hr />
                                            <div class="form-group col-sm-12">
                                                <label>Prayer Request <span class="text-danger"></span></label>
                                                <asp:TextBox ID="txtPrayRequest" class="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <%--<button runat="server" ID="btnSubmit" class="btn btn-primary" onserverclick="btnSubmit_Click" type="submit" onclick="return validateForm();">Submit</button>--%>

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

    <%--<script src="/plugins/common/common.min.js"></script>--%>


    <!--**********************************
        Scripts
    ***********************************-->
    <%--<script src="/plugins/common/common.min.js"></script>--%>

    <%--<script src="/js/dashboard/dashboard-1.js"></script>--%>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.9.2/html2pdf.bundle.min.js"></script>
    <script type="text/javascript">

        // Download PDF
        document.getElementById('download_Btn').addEventListener('click', async function () {
            const content = document.getElementById('report-content');
            const filename = 'Worker Attendance List.pdf';

            try {
                const opt = {
                    margin: 0,
                    filename: filename,
                    image: { type: 'jpeg', quality: 1 },
                    html2canvas: { scale: 2 },
                    jsPDF: {
                        unit: 'in',
                        format: 'A4',
                        orientation: 'portrait'
                    }
                };
                await html2pdf().set(opt).from(content).save();
            } catch (error) {
                console.error('Error:', error.message);
            }
        });

        function validateForm() {
            var phoneNo = document.getElementById('<%= txtPhoneNo.ClientID %>').value;
            var emailAddress = document.getElementById('<%= txtEmail.ClientID %>').value;
            var MaritalStatus = document.getElementById('<%= ddlMaritalStatus.ClientID %>').value;
            var GenderStatus = document.getElementById('<%= ddlGender.ClientID%>').value;
            var KnowUs = document.getElementById('<%= ddlKnowusList.ClientID%>').value;

            var isValid = true;

            // Regular expression to check if the phone number contains only digits
            var phoneNoPattern = /^0[789][01]\d{8}$/;
            var emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

            //phoneNo
            if (!phoneNoPattern.test(phoneNo)) {
                document.getElementById('phoneNoError').style.display = 'block';
                isValid = false;
            } else {
                document.getElementById('phoneNoError').style.display = 'none';
            }

            //email
            if (!string.IsNullOrEmpty(txtEmail.Text)) {
                if (!emailPattern.test(emailAddress)) {
                    document.getElementById('emailError').style.display = 'block';
                    isValid = false;
                } else {
                    document.getElementById('emailError').style.display = 'none';
                }
            }


            //if (customerInterest == "0") {
            //    document.getElementById('interestError').style.display = 'block';
            //    isValid = false;
            //} else {
            //    document.getElementById('interestError').style.display = 'none';
            //}

            //if (MaritalStatus == "Select Marital Status") {
            //    document.getElementById('MaritalError').style.display = 'block';
            //    isValid = false;
            //} else {
            //    document.getElementById('MaritalError').style.display = 'none';
            //}

            //if (Gender == "Select Marital Status") {
            //    document.getElementById('MaritalError').style.display = 'block';
            //    isValid = false;
            //} else {
            //    document.getElementById('MaritalError').style.display = 'none';
            //}

            return isValid;
        }
        function toggleOthers() {
            var KnowUs = document.getElementById('<%= ddlKnowusList.ClientID%>').value;
            console.log(KnowUs);
            if (KnowUs === "Others") {
                document.getElementById('MainContent_othersId').style.display = 'block';
                console.log(document.getElementById('MainContent_othersId').style.display);
            }
            else {
                document.getElementById('MainContent_othersId').style.display = 'none';
            }
        }
        window.onload = toggleOthers;
    </script>
</asp:Content>
