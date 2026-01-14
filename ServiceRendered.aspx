<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ServiceRendered.aspx.cs" Inherits="ServiceRendered" %>

<%@ Register Src="~/include/ServiceRendereduc.ascx" TagPrefix="uc1" TagName="ServiceRendereduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:ServiceRendereduc runat="server" ID="ServiceRendereduc" />
</asp:Content>

