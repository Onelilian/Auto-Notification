<%@ Page Language="C#" AutoEventWireup="true" CodeFile="testingreport.aspx.cs" Inherits="Account_testingreport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TEST TEST</title>
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="row">
            <div class="col-sm-12">
                <div class="row">
                    <div class="col-sm-4">
                        <label>Start Date</label>
                        <asp:TextBox runat="server" ID="txtStartDate" TextMode="Date"></asp:TextBox>
                    </div>

                    <div class="col-sm-4">
                        <label>End Date</label>
                        <asp:TextBox runat="server" ID="txtEndDate" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="col-sm-12">
                <asp:Literal ID="LitGender" runat="server" Mode="Transform"></asp:Literal>
                <div id="chartGender" style="background-color: #ffffff; float: left;">
                </div>
            </div>
        </div>
    </form>
</body>
</html>
