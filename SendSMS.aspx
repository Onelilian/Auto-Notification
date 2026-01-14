<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="SendSMS.aspx.cs" Inherits="SendSMS" Async="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Send SMS</a></li>
            </ol>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="form-group">
                                <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCustomerInterest_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="Select Customer Interest"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="All customer"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:Label runat="server" ForeColor="Red" ID="lblMessage"></asp:Label>
                            </div>
                            <div class="form-group">
                                <asp:DropDownList ID="ddlCustomer" runat="server" Style="display: none;" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged"></asp:DropDownList>
                                <asp:Label runat="server" ForeColor="Red" ID="lblMessage2"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <div><asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label></div>
                                <label>Phone Number</label>
                                <asp:TextBox ID="PhoneNumberTextBox" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group col-md-12">
                                <label>Message</label>
                                <asp:TextBox ID="MessageTextBox" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-6">
                                <asp:Button ID="SendSmsButton" runat="server" CssClass="btn btn-info" Text="Send SMS" OnClick="SendSmsButton_Click" />
                            </div>
                        </div>
                        <div class="row text-center">
                            <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
