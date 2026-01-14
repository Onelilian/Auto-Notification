<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Staff_Default" %>

<%@ Register Src="~/Staff/StudentParentsadd.ascx" TagPrefix="uc1" TagName="StudentParentsadd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:StudentParentsadd runat="server" id="StudentParentsadd1" />
</asp:Content>