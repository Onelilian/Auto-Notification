<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="messageSentchi.aspx.cs" Inherits="messageSent" EnableEventValidation="false" Async="true"  %>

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
                        <div class="email-left-box">
                            <a href="Message.aspx" class="btn btn-primary btn-block">Compose</a>
                            <div class="mail-list mt-4">
                                <a href="Inbox.aspx" class="list-group-item border-0 text-primary p-r-0"><i class="fa fa-inbox font-18 align-middle mr-2"></i><b>Inbox</b> <span class="badge badge-primary badge-sm float-right m-t-5" id="total_msgMain" runat="server">198</span> </a>
                                
                                <a href="/Trashchi.aspx" class="list-group-item border-0 p-r-0"><i class="fa fa-trash font-18 align-middle mr-2"></i>Trash</a>
                            </div>
                            <asp:HiddenField runat="server" ID="hfEditMessage" />
                        </div>
                        <div class="email-right-box mt-5">
                            <div class="email-list m-t-15">
                                <asp:HiddenField runat="server" ID="hfViewMessage" />
                                <table class="table table-bordered">
                                    <tr>
                                        <td>
                                            <b>S/No</b>
                                        </td>
                                        <td>
                                            <b>Message Description</b>
                                        </td>
                                        <td>
                                            <b>Date</b>
                                        </td>
                                        <td>
                                            <b>Time</b>
                                        </td>
                                        <td>Action</td>
                                        <td>Action</td>
                                    </tr>
                                    <asp:ListView runat="server" ID="lvMessages" OnItemCommand="lvMessages_ItemCommand1">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%#Container.DataItemIndex+1%></td>
                                                <td>
                                                    <asp:LinkButton runat="server" CommandName="View" CommandArgument='<%# Eval("MessageID") %>'><%#Eval("MessageDescription") %></asp:LinkButton>
                                                </td>
                                                <td style="white-space: nowrap;"><%#Eval("DateAdded")%></td>
                                                <td style="white-space: nowrap;"><%#Eval("TimeAdded")%></td>
                                                <td style="white-space: nowrap;">
                                                    <asp:LinkButton runat="server" CommandName="DeleteAndArchive" CommandArgument='<%# Eval("MessageID") %>'><i class="fa fa-trash text-warning"></i>&nbsp;<span class="text-warning">Delete</span></asp:LinkButton>
                                                </td>
                                                <td style="white-space: nowrap;">
                                                    <asp:LinkButton runat="server" ID="imgLnkButtonEdit" CommandName="Edt" CommandArgument='<%#Eval("MessageID")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">Edit</span></asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </table>

                            </div>
                            <!-- panel -->
                            <div class="row">
                                <div class="col-7">
                                    <div class="text-left" id="total_msg" runat="server">1 - 20 of 568</div>
                                </div>
                                <%-- <div class="col-5">
                                            <div class="btn-group float-right">
                                                <button class="btn btn-gradient" type="button"><i class="fa fa-angle-left"></i>
                                                </button>
                                                <button class="btn btn-dark" type="button"><i class="fa fa-angle-right"></i>
                                                </button>
                                            </div>
                                        </div>--%>



                                <div class="modal fade bd-example-modal-lg" id="basicModal" tabindex="-1" role="dialog" aria-hidden="true">
                                    <div class="modal-dialog modal-lg">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <h5 class="modal-title">Message Details</h5>
                                                <button type="button" class="close" data-dismiss="modal">
                                                    <span>&times;</span>
                                                </button>
                                            </div>
                                            <div class="modal-body">
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <div class="card">
                                                            <div class="card-body">
                                                                <div class="media mb-4 mt-1">

                                                                    <div class="media-body">
                                                                        <span class="float-right" runat="server" id="txtTime">07:23 AM</span><span runat="server" id="txtDate">07:23 AM</span>
                                                                        <br />
                                                                        <%--<small class="text-muted" runat="server" id="txtPhone">To:Me,</small>--%>
                                                                        <br />
                                                                        <h5 class="m-b-15" runat="server" id="txtName">To, </h5>
                                                                        <p runat="server" id="txtBody">
                                                                        </p>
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

                                <div class="modal fade bd-example-modal-lg" id="basicModal1" tabindex="-1" role="dialog" aria-hidden="true">
                                    <div class="modal-dialog modal-lg">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <h5 class="modal-title">Message Details</h5>
                                                <button type="button" class="close" data-dismiss="modal">
                                                    <span>&times;</span>
                                                </button>
                                            </div>
                                            <div class="modal-body">
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <div class="card">
                                                            <div class="card-body">
                                                                <div class="media mb-4 mt-1">

                                                                    <div class="media-body">
                                                                        <div class="row">
                                                                            <div class="form-group col-md-12">
                                                                                <div>
                                                                                    <asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label>
                                                                                </div>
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
                                                                                <asp:Button ID="SendSmsButton" runat="server" CssClass="btn btn-info" Text="Send SMS" OnClick="SendSmsButton_Click" />&nbsp
                                                                            <button type="button" class="btn btn-dark" data-dismiss="modal">Cancel</button>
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
    </div>
    <script src="/plugins/common/common.min.js"></script>

    <script src="/js/dashboard/dashboard-1.js"></script>
</asp:Content>

