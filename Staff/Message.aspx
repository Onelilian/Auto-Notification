<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Message.aspx.cs" Inherits="Staff_Message" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <div class="container-fluid mt-3">
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="email-left-box">
                            <a href="Message.aspx" class="btn btn-primary btn-block">Compose</a>
                            <div class="mail-list mt-4">
                                <a href="Inbox.aspx" class="list-group-item border-0 text-prim ary p-r-0"><i class="fa fa-inbox font-18 align-middle mr-2"></i><b>Inbox</b> <span class="badge badge-primary badge-sm float-right m-t-5">198</span> </a>
                                <a href="#" class="list-group-item border-0 p-r-0"><i class="fa fa-paper-plane font-18 align-middle mr-2"></i>Sent</a>  <a href="#" class="list-group-item border-0 p-r-0"><i class="fa fa-star-o font-18 align-middle mr-2"></i>Important <span class="badge badge-danger badge-sm float-right m-t-5">47</span> </a>
                                <a href="#" class="list-group-item border-0 p-r-0"><i class="mdi mdi-file-document-box font-18 align-middle mr-2"></i>Draft</a><a href="#" class="list-group-item border-0 p-r-0"><i class="fa fa-trash font-18 align-middle mr-2"></i>Trash</a>
                            </div>
                        </div>
                        <div class="email-right-box">

                            <div class="compose-content mt-5">
                                <div class="form-group">
                                    <div class="form-group">
                                        <asp:DropDownList ID="ddlCustomerInterest" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCustomerInterest_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:Label runat="server" ForeColor="Red" ID="lblMessage"></asp:Label>
                                    </div>
                                    <div class="form-group">
                                        <asp:DropDownList ID="ddlCustomer" runat="server" Style="display: none;" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:Label runat="server" ForeColor="Red" ID="lblMessage2"></asp:Label>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <asp:Label runat="server" ForeColor="Red" ID="lblMessage3"></asp:Label>
                                    <asp:TextBox ID="EmailTextBox" CssClass="form-control" runat="server"></asp:TextBox>

                                </div>
                                <div class="form-group">
                                    <asp:Label runat="server" ForeColor="Red" ID="lblMessage4"></asp:Label>

                                    <asp:TextBox ID="txtSubject" CssClass="form-control" placeholder=" Subject" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label runat="server" ForeColor="Red" ID="lblMesage5"></asp:Label>
                                    <%--<textarea class="textarea_editor form-control bg-light" rows="15" placeholder="Enter text ..." runat="server" id="txtBody"></textarea>--%>
                                    <asp:TextBox ID="txtBody" CssClass="textarea_editor form-control bg-light" placeholder=" Enter text ..." TextMode="MultiLine" runat="server" Rows="15"></asp:TextBox>
                                </div>

                                <h5 class="m-b-20"><i class="fa fa-paperclip m-r-5 f-s-18"></i>Attatchment</h5>

                                <div class="form-group">
                                    <div class="fallback">
                                        <input class="l-border-1" name="file" type="file" multiple="multiple" id="txtFile" runat="server">
                                    </div>
                                </div>

                            </div>
                            <div class="text-left m-t-15">
                                <button class="btn btn-primary m-b-30 m-t-15 f-s-14 p-l-20 p-r-20 m-r-10" id="sendEmail" runat="server" onserverclick="btnSend_email">Send</button>
                                <button class="btn btn-dark m-b-30 m-t-15 f-s-14 p-l-20 p-r-20" type="button"><i class="ti-close m-r-5 f-s-12"></i>Discard</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- #/ container -->

    <!--**********************************
            Content body end
        ***********************************-->


</asp:Content>

