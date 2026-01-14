<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SQLQueryuc.ascx.cs" Inherits="include_SQLQueryuc" %>

<style type="text/css">
    #assets-data-table {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        border-collapse: collapse;
    }

    #tblEmpDetails td {
        padding: 5px;
    }

    #tblEmpDetailx {
        width: 100%;
        border: 1px solid black;
        padding: 0px;
        margin: 0px;
        border-collapse: collapse;
    }

        #tblEmpDetailx td {
            padding: 5px;
        }

    #tblEmpDetailxx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetailxx td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFF;
    }

    .altRow {
        background-color: #f7f7f7;
    }

    .highwtd {
        width: 150px;
    }

    input[type="checkbox"] {
        margin-right: 5px;
    }
</style>

<div class="page-header" style="margin-bottom: 0px; margin-top: 0px;">
    <div class="breadcrumb-line" style="background-color: white; margin-left: 10px; margin-right: 10px; margin-bottom: 0px; margin-top: 0px;">
        <ul class="breadcrumb" style="background-color: white;">
            <li><a href="#">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src="../img/icons/home-icon1.png" width="20" height="20" />
                Home</a></li>
            <li><a href="#">Administration</a></li>
            <li class="active">SQL Query Platform</li>
        </ul>
    </div>
</div>
<div class="content">
    <div class="row">
        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">SQL QUERY</h4>
                </div>
                <div style="text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </div>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Enter SQL Query Here</label>
                                        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ForeColor="Red" ControlToValidate="txtQuery" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtQuery" AutoComplete="off" TextMode="MultiLine" Height="250" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <asp:Button ID="ProcessButton" runat="server" class="btn btn-info" OnClick="ProcessButton_Click" Text="Execute" Visible="True" />
                                    </div>
                                </div>
                            </div>

                            <div class="row" runat="server" id="hideGridviewData" visible="false">
                                <br />
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>The above query returns the following result: </label>
                                        <div class="grid-view table-responsive" style="height: auto; overflow: auto">
                                            <asp:GridView ID="GridView1" runat="server" Width="100%" class="table table-striped table-bordered"></asp:GridView>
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

<script type="text/javascript">
    $(document).ready(function () {

        $('#assets-data-table').DataTable();
    });
</script>

<script type="text/javascript">
    $(document).ready(function () {

        $('#assets-data-tablex').DataTable();
    });
</script>
<script type="text/javascript">
    $(document).ready(function () {

        $('#tblEmpDetailxx').DataTable();
    });
</script>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app15").classList.add("active");
</script>
