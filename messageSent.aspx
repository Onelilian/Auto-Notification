<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="messageSent.aspx.cs" Inherits="messageSent" Async="true"%>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row page-titles mx-0">
        <div class="col p-md-0">
            <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/Default.aspx">Dashboard</a></li>
                <li class="breadcrumb-item active"><a href="javascript:void(0)">Sent messages</a></li>
            </ol>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="bootstrap-modal">


                            <div class="row mt-2">
                                <div class="col-lg-12">
                                    <div class="card">
                                        <div class="card-body">
                                            <h4 class="card-title" style="left: 0%;">Messages sent</h4>
                                            <asp:HiddenField runat="server" ID="hfMessageSentID" />
                                            <div class="table-responsive">
                                                <table class="table header-border">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col">#</th>
                                                            <th scope="col">Message</th>
                                                            <th scope="col">Date added</th>
                                                            <th scope="col">Time added</th>
                                                            <th scope="col">Action</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:ListView runat="server" ID="lstRecord" OnItemCommand="lstRecord_ItemCommand">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%#Container.DataItemIndex+1 %></td>
                                                                    <td><%#Eval("MessageDescription")%></td>
                                                                    <td style="white-space: nowrap;"><%#Eval("dateAdded")%></td>
                                                                    <td style="white-space: nowrap;"><%#Eval("timeAdded")%></td>

                                                                    <td style="white-space: nowrap;">
                                                                        <asp:LinkButton runat="server" CommandName="EdtMessage" CommandArgument='<%#Eval("MessageID")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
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
                                            <h5 class="card-title" style="left: 0%;">Read message</h5>
                                            <button type="button" class="close" data-dismiss="modal">
                                                <span>&times;</span>
                                            </button>
                                        </div>
                                        <div class="modal-body">
                                            <div class="row text-center">
                                                <asp:Label ID="LblMessage" runat="server" ForeColor="Red"></asp:Label>
                                            </div>
                                            <div class="row">

                                                <div class="form-group col-md-12">
                                                    <div>
                                                        <asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label>
                                                    </div>
                                                    <label>Phone Number</label>
                                                    <asp:TextBox ID="PhoneNumberText" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-md-12">
                                                    <label>Message</label>
                                                    <asp:TextBox ID="MessageText" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>

                                        </div>
                                    <div class="modal-footer">
                                        <asp:Button ID="SendSmsButton" runat="server" CssClass="btn btn-info" Text="Send SMS" OnClick="SendSmsButton_Click" />

                                        <button type="button" class="btn btn-dark" data-dismiss="modal">Cancel</button>
                                        <div class="row text-center">
                                            <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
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
    </div>
     <script src="/plugins/common/common.min.js"></script>

    <script src="/js/dashboard/dashboard-1.js"></script>
</asp:Content>

