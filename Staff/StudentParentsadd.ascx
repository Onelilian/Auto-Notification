<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StudentParentsadd.ascx.cs" Inherits="Include_StudentParentsadd" %>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>--%>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_txtSearch_0]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStudentSiblings") %>',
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
                $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_hfStudentId_0]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_txtSearch_1]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStudentSiblings") %>',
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
                $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_hfStudentId_1]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_txtSearch_2]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStudentSiblings") %>',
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
                $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_hfStudentId_2]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_txtSearch_3]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStudentSiblings") %>',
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
                $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_hfStudentId_3]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_txtSearch_4]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStudentSiblings") %>',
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
                $("[id$=ContentPlaceHolder1_StudentParentsadd1_gvStudentSigblings_hfStudentId_4]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<style type="text/css">
    #tblEmpDetails {
        width: 500px;
        border: 2px;
        border-color: black;
        padding: 4px;
        margin: 5px 5px 5px 5px;
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #EFEFEF;
    }

    input[type="checkbox"] {
        margin-right: 5px;
    }
</style>



<%--<div class="page-header" style="margin-bottom: 0px; margin-top: 0px;">
	<div class="breadcrumb-line" style="background-color: white; margin-left: 15px; margin-right: 15px; margin-bottom: 0px; margin-top: 0px;">
		<ul class="breadcrumb" style="background-color: white;">
			<li><a href="#">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src="../img/icons/home-icon1.png" width="20" height="20" />
				Home</a></li>
			<li><a href="#">Parents</a></li>
			<li class="active">Parents Information</li>
			<asp:DropDownList runat="server" ID="ddldetails" class="navbar-right" Visible="false"
				OnSelectedIndexChanged="ddldetails_SelectedIndexChanged">
			</asp:DropDownList>
		</ul>
	</div>
</div>--%>

<div class="content">
    <div class="row">
        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">PARENTS DATA</h4>
                </div>

                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div style="text-align: center">
                                <asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>
                            </div>



                            <br />

                            <div class="row print-me" runat="server" id="hideStudentListView">
                                <div class="panel-heading">
                                    <h4 class="panel-title" style="background-color: #0e32a8; padding: 10px; color: #FFF"><b>STUDENTS-PARENTS LINK PANEL - Link student(s) to the above parent</b></h4>

                                </div>
                                <div class="col-sm-12">
                                    <div class="grid-view table-responsive" runat="server" style="height: auto; overflow: auto; width: 100%">

                                        <table id="tblListOfStudents" class="table table-bordered" style="width: 120%">
                                            <tr>
                                                <td>
                                                    <b>S/N</b>
                                                </td>
                                                <%--<td style="white-space: nowrap">
                                                    <b>Customer Interest</b>
                                                </td>--%>
                                                <td style="white-space: nowrap">
                                                    <b>Gender</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Marrital status</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Date of birth</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>First Name</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>last Name</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Phone Number</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Phone Number</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Address</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Email Address</b>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <b>Request</b>
                                                </td>
                                            </tr>

                                            <asp:ListView ID="grdSiblingRecords" OnItemDataBound="gvStudentSigblings_ItemDataBound" runat="server" Visible="false">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" Text='<%#Container.DataItemIndex+1%>'></asp:Label>
                                                        </td>
                                                        <%--<td>
                                                            <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control"></asp:DropDownList>
                                                            <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                        </td>--%>
                                                        <td style="width: 17%">
                                                            <asp:DropDownList ID="ddlgender" runat="server" class="form-control"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlmarrista" runat="server" class="form-control"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox TextMode="Date" runat="server" ID="custDate" Style="padding: 0.7rem; border: 1px solid #ced4da;" ></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFirstName" class="form-control" runat="server" placeholder="Firstname" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtLastName" class="form-control" runat="server" placeholder="Lastname" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPhoneNo" class="form-control" runat="server" placeholder="Phone No" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPhoneNo2" class="form-control" runat="server" placeholder="Phone No"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtAddress" class="form-control" runat="server" placeholder="Address"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtEmail" class="form-control" runat="server" placeholder="Email"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="TextBox1" class="form-control" runat="server" placeholder="Reques"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:ListView>
                                            <asp:ListView ID="gvStudentSigblings" OnItemDataBound="gvStudentSigblings_ItemDataBound" runat="server" OnItemCreated="gvStudentSigblings_ItemCreated">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <%# Eval("RowNumber")%>
                                                        </td>

                                                        <%--<td>
                                                            <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control"></asp:DropDownList>
                                                            
                                                        </td>--%>
                                                        <td style="width: 17%">
                                                            <asp:DropDownList ID="ddlgender" runat="server" class="form-control"></asp:DropDownList>
                                                            <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlmarrista" runat="server" class="form-control"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox TextMode="Date" runat="server" ID="custDate" Style="padding: 0.7rem; border: 1px solid #ced4da;" ></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFirstName" class="form-control" runat="server" placeholder="Firstname" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtLastName" class="form-control" runat="server" placeholder="Lastname" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPhoneNo" class="form-control" runat="server" placeholder="Phone No" required></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPhoneNo2" class="form-control" runat="server" placeholder="Phone No"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtAddress" class="form-control" runat="server" placeholder="Address"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtEmail" class="form-control" runat="server" placeholder="Email"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="TextBox1" class="form-control" runat="server" placeholder="Request"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:ListView>

                                            <tr>
                                                <td colspan="12" style="text-align: left;">

                                                    <button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more&nbsp;</button>

                                                </td>

                                            </tr>
                                        </table>

                                    </div>

                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <asp:Button ID="SubmitButton" runat="server" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" OnClientClick="return validateForm();" />&nbsp;&nbsp;
                            <asp:Button ID="ResetButton" CausesValidation="false" runat="server" class="btn btn-info" Text="Cancel" OnClick="cancelButton2_Click1" />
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

<asp:Button ID="btnUploadDoc" Text="Process" runat="server" CausesValidation="false" OnClick="Submit" Style="display: none;" />

<script type="text/javascript">
    function UploadFile() {
        document.getElementById("<%=btnUploadDoc.ClientID %>").click();
    }

</script>

<script type="text/javascript">
    $(document).ready(function () {

        $('#tblEmpDetails').DataTable();
    });
</script>


<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app6").classList.add("active");
</script>



