<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Asset.aspx.cs" Inherits="Asset" %>

<%@ Register Src="~/include/Assetuc.ascx" TagPrefix="uc1" TagName="Assetuc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:Assetuc runat="server" ID="Assetuc" />
</asp:Content>

