<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Query.aspx.cs" Inherits="Query" %>

<%@ Register Src="~/SQLQueryuc.ascx" TagPrefix="uc1" TagName="SQLQueryuc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:SQLQueryuc runat="server" ID="SQLQueryuc" />
</asp:Content>