<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AddDept.aspx.cs" Inherits="Staff_Addworker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Add Department</a></li>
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
                                <h5 class="fs-9 mt-4 text-nowrap py-2 py-xl-0">Add Department</h5>
                            </div>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="form-group col-md-4">
                                <label>Department Name<span class="text-danger">*</span></label>
                                <asp:Label ID="ErrPhMes" runat="server" ForeColor="Red"></asp:Label>
                                <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ForeColor="Red" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic" ControlToValidate="txtfirstname"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtfirstname" CssClass="form-control" runat="server" required></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row ml-3">
                        <div class="form-group col-md-6">
                            <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" CssClass="btn btn-info"  Text="Submit" />
                        </div>
                    </div>
                    <div class="row text-center">
                        <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

