<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StudentParentsaddxx.ascx.cs" Inherits="Include_StudentParentsadd" %>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>--%>

<%--<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>--%>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />


<%--<script type="text/javascript">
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
</script>--%>

<%--<script type="text/javascript">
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
</script>--%>

<%--<script type="text/javascript">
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
</script>--%>

<%--<script type="text/javascript">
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
</script>--%>

<%--<script type="text/javascript">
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
</script>--%>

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
			<%--<li><a href="#">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src="../img/icons/home-icon1.png" width="20" height="20" />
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

							<div class="row print-me" runat="server" id="hideStudentListView" visible="true">
								<%--<div class="panel-heading">
									<h4 class="panel-title" style="background-color: #0e32a8; padding: 10px; color: #FFF"><b>STUDENTS-PARENTS LINK PANEL - Link student(s) to the above parent</b></h4>
									<label style="color: #F00"><b>NB:</b> Type at least 3 characters from the student name. If the name pops up, select it from the list by clicking.</label>
								</div>--%>
								<div class="col-sm-12">
									<div class="grid-view table-responsive" runat="server" style="height: auto; overflow: auto; width: 100%">
										<%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>--%>
										<table id="tblListOfStudents" class="table table-striped table-bordered" style="width: 150%">
											<tr>
												<td>
													<b>S/N</b>
												</td>
												<td style="white-space: nowrap">
													<b>Customer Interest</b>
												</td>
												<td style="white-space: nowrap">
													<b>Phone Number</b>
												</td>
												<td style="white-space: nowrap">
													<b>Phone Number </b>
												</td>
												<td style="white-space: nowrap">
													<b>First Name</b>
												</td>
												<td style="white-space: nowrap">
													<b>last Name</b>
												</td>
												<td style="white-space: nowrap">
													<b>Customer Address</b>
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
														<td>
                                                    <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control"></asp:DropDownList>

															<%--<asp:TextBox ID="ddlCustomerInterest" runat="server" CssClass="form-control" Text='<%# Eval("StudentName")%>' placeholder="Student name/Admission/Student number" />&nbsp; --%>
                                    <asp:HiddenField ID="hfCustomerID" runat="server" Value='<%# Eval("CustomerID")%>' />
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtPhoneNo" BackColor="White"  CssClass="form-control" placeholder="Phone No"  ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtPhoneNo2"  BackColor="White" CssClass="form-control" placeholder="Phone No"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtFirstName"  BackColor="White"  CssClass="form-control" placeholber="FirstName"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtLastName"  BackColor="White" CssClass="form-control" placeholber="lastName"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtAddress" BackColor="White"  CssClass="form-control" placeholber="Address" ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtEmail"  BackColor="White"  CssClass="form-control" placeholber="Email Address" ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtRequest" BackColor="White" CssClass="form-control" placeholber="Request" ></asp:TextBox>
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
														<td>
                                                    <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control"></asp:DropDownList>

															<%--<asp:TextBox ID="ddlCustomerInterest" runat="server" CssClass="form-control" Text='<%# Eval("StudentName")%>' placeholder="Student name/Admission/Student number" />&nbsp; --%>
                                    <asp:HiddenField ID="hfCustomerID" runat="server" />
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtPhoneNo" BackColor="White"  CssClass="form-control" placeholder="Phone No"  ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtPhoneNo2"  BackColor="White" CssClass="form-control" placeholder="Phone No"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtFirstName"  BackColor="White" CssClass="form-control" placeholder="FirstName"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtLastName"  BackColor="White" CssClass="form-control" placeholder="lastName"></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtAddress" BackColor="White"  CssClass="form-control" placeholder="Address" ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtEmail"  BackColor="White"  CssClass="form-control" placeholder="Email Address" ></asp:TextBox>
														</td>
														<td>
															<asp:TextBox runat="server" ID="txtRequest" BackColor="White" CssClass="form-control" placeholder="Request" ></asp:TextBox>
														</td>
													</tr>
												</ItemTemplate>
											</asp:ListView>

											<tr>
												<td colspan="10" style="text-align: right;">

													<button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more&nbsp;</button>

												</td>
											</tr>
										</table>
										<%--</ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnUploadDoc" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>--%>
									</div>

								</div>
							</div>
							<div class="row">
								<div class="col-sm-6">
									<div class="form-group">
										<asp:Button ID="SubmitButton" runat="server" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />&nbsp;&nbsp;
                            <asp:Button ID="ResetButton" runat="server" class="btn btn-info" Text="Cancel" OnClick="cancelButton2_Click1" />
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>

		<asp:Button ID="btnUploadDoc" Text="Process" runat="server" CausesValidation="false" OnClick="Submit" Style="display: none;" />

		<%--<script type="text/javascript">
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
		</script>--%>
