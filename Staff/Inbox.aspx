<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Inbox.aspx.cs" Inherits="Staff_Inbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <style>
        .foot {
            background-color: #0f7bb1;
            padding: 4px;
            font-size: 14px;
            color: #eee;
        }

            .foot a {
                color: #ffffff;
            }
            @media (max-width: 768px) {
    .email-left-box {
        margin-bottom: 20px; 
    }
    .email-right-box {
        margin-top: 20px; /* Removes margin that might push the content down on small screens */
    }
    .message {
        padding: 10px; /* Adjust padding for smaller screens */
    }
    .col-mail-2 .subject, .col-mail-2 .date {
        font-size: 14px; /* Adjust text size for better readability */
    }
}
    </style>
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="bootstrap-modal">
                            <div class="email-left-box">
                                <a href="Message.aspx" class="btn btn-primary btn-block">Compose</a>
                                <div class="mail-list mt-4">
                                    <a href="/Staff/Inbox.aspx" class="list-group-item border-0 p-r-0"><i class="fa fa-paper-plane font-18 align-middle mr-2"></i><b>Sent</b><span class="badge badge-primary badge-sm float-right m-t-5">19</span></a>
                                    <a href="#" class="list-group-item border-0 p-r-0"><i class="fa fa-trash font-18 align-middle mr-2"></i>Trash</a>
                                </div>
                            </div>
                            <div class="email-right-box mt-2">
                                <div class="email-list m-t-0">
                                    <asp:HiddenField runat="server" ID="hfmessageID" />
                                     <div class="table-responsive">
                                                <table class="table header-border">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col">#</th>
                                                            <th scope="col">Message</th>
                                                            <th scope="col">Date added</th>
                                                            <%--<th scope="col">Time added</th>--%>
                                                            <th scope="col">Action</th>
                                                            <th scope="col">Trash</th>

                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:ListView runat="server" ID="lstEmail" OnItemCommand="lstEmail_ItemCommand">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%#Container.DataItemIndex+1 %></td>
                                                                    <td><%#Eval("MessageSubject")%></td>
                                                                    <td><%#Eval("timeAdded")%></td>

                                                                    <td>
                                                                        <asp:LinkButton runat="server" CommandName="view" CommandArgument='<%#Eval("MessageSentId")%>'><i class="fa fa-edit text-warning"></i>&nbsp;<span class="text-warning">View
                                                                                                                                                                                                                    </span></asp:LinkButton>
                                                                    </td>
                                                                    <td>
                                                                        <asp:LinkButton runat="server" CommandName="view" CommandArgument='<%#Eval("MessageSentId")%>'><i class="fa fa-trash font-18 align-middle mr-2"></i></asp:LinkButton>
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
                                    <div class="col-5">
                                        <div class="btn-group float-right">
                                            <button class="btn btn-gradient" type="button">
                                                <i class="fa fa-angle-left"></i>
                                            </button>
                                            <button class="btn btn-dark" type="button">
                                                <i class="fa fa-angle-right"></i>
                                            </button>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal fade bd-example-modal-lg" id="basicModal" tabindex="-1" role="dialog" aria-hidden="true">
                                    <div class="modal-dialog modal-lg">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <h5 class="modal-title">Read Email</h5>
                                                <button type="button" class="close" data-dismiss="modal">
                                                    <span>&times;</span>
                                                </button>
                                            </div>
                                            <div class="modal-body">
                                                <%--<asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>--%>
                                                <div class="read-content">
                                                    <div class="media pt-5">
                                                        <img class="mr-3 rounded-circle" src="/images/avatar/1.jpg">
                                                        <div class="media-body">
                                                            <h5 class="m-b-3" id="staffName" runat="server"></h5>
                                                            <p class="m-b-2" id="dateSent" runat="server"></p>
                                                        </div>

                                                    </div>
                                                    <hr>
                                                    <div>
                                                        <div class="media-body mt-1">
                                                            <p class="float-right"  id="timeSent" runat="server"></p>

                                                            <p>To: <a class="text-primary" id="emailList" runat="server"></a></p>

                                                        </div>
                                                    </div>
                                                    <h5>THIS IS AN EMAIL SENT FROM THE FEMISH AUTONOTIFICATION APP</h5>
                                                    <p><b>This is an Email to Test the FEMISH AUTONOTIFICATION APP Email Module, please find below the content of the message.</b></p>
                                                    <h5 class="m-b-15" id="subjecttxt" runat="server"></h5>
                                                    <textbox id="bobytxt" runat="server"></textbox>
                                                    <p>Sincerely,</p>
                                                    <p>
                                                        FEMISH AUTONOTIFICATION APP
                                                    </p>

                                                    <hr />

                                                    <h5 class="foot">This email was sent from <a href="{WebsiteURL}">FEMISH AUTONOTIFICATION APP</a>.</h5>

                                                </div>

                                            </div>
                                            <div class="modal-footer">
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
    </div>
    <%--***********************************-->--%>
    <script src="/plugins/common/common.min.js"></script>

    <script src="/js/dashboard/dashboard-1.js"></script>
</asp:Content>

