<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ServiceRenderedRecord.aspx.cs" Inherits="ServiceRenderedRecord" %>

<%@ Register Src="~/include/ServiceRenderedRecorduc.ascx" TagPrefix="uc1" TagName="ServiceRenderedRecorduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:ServiceRenderedRecorduc runat="server" ID="ServiceRenderedRecorduc" />
</asp:Content>
