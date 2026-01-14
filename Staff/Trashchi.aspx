<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Trashchi.aspx.cs" Inherits="Trash" %>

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
                        </div>
                        <div class="email-right-box mt-5">
                            <div class="email-list m-t-15">
                                <asp:HiddenField runat="server" ID="hfViewMessage" />
                                <div class="table-responsive">
                                <table class="table table-bordered">
                                    <thead>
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
                                        <td></td>
                                    </tr>
                                        </thead>
                                    <tbody>
                                    <asp:ListView runat="server" ID="lvMessages" OnItemCommand="lvMessages_ItemCommand1">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%#Container.DataItemIndex+1%></td>
                                                <td>
                                                    <asp:LinkButton runat="server" CommandName="View" CommandArgument='<%# Eval("TrashId") %>'><%#Eval("TrashDescription") %></asp:LinkButton>
                                                </td>
                                                <td><%#Eval("DateAdded")%></td>
                                                <td><%#Eval("TimeAdded")%></td>
                                                <td>
                                                    <asp:LinkButton runat="server" CommandName="Dlt" OnClientClick="return confirm('Are you sure you want to delete this permanently?');" CommandArgument='<%# Eval("TrashId") %>'><i class="fa fa-trash text-danger"></i></asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                        </tbody>
                                </table>
                                    </div>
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
                                                                            Even the all-powerful Pointing has no control about the blind texts it is an almost unorthographic life One day however a small line of blind text by the name of Lorem Ipsum decided to leave for the far World of
                                            Grammar.
                                       
                                                                        </p>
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

