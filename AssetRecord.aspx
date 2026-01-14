<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AssetRecord.aspx.cs" Inherits="AssetRecord" %>
<%@ Register Src="~/include/AssetRecorduc.ascx" TagPrefix="uc1" TagName="AssetRecorduc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <uc1:AssetRecorduc runat="server" ID="AssetRecorduc" />
</asp:Content>

