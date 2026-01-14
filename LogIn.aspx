<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LogIn" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width,initial-scale=1" />
    <title>Login - AutoNotification</title>
    <link rel="icon" type="image/png" sizes="16x16" href="../../assets/images/favicon.png" />
    <link href="css/style.css" rel="stylesheet" />
    <style>
        .blurry-image {
            filter: blur(5px);
            height: 100vh;
        }

        .main-image-div {
            position: relative;
        }
    </style>
    <script type="text/javascript">
        function redirectToDashboard() {
            window.location.href = 'Default.aspx';
        }
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <div class="main-image-div">
            <img class="blurry-image" src="images/imgs/1.jpg" />
            <div class="login-form-bg h-100 w-100" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%)">
                <div class="container h-100">
                    <div class="row justify-content-center h-100">
                        <div class="col-xl-6">
                            <div class="form-input-content">
                                <div class="card login-form mb-0">
                                    <div class="card-body pt-5 text-center">
                                        <a href="#">
                                            <img src="/images/20241113_155557_0000.png" style="object-fit: contain; display: block; margin: auto;" />
                                            <%--<img src="images/femish%20logo2.png" alt="logo" />--%>
                                        </a>
                                        <%--<div><h4 runat="server">WORKERS ATTENDANCE REGISTER</h4></div>--%>
                                        <div><h4 runat="server">LIFE OF FREEDOM MINISTRY</h4></div>
                                        

                                        <asp:Panel runat="server">
                                            <div class="mt-5 mb-5 login-input">
                                                <div class="form-group">
                                                    <input type="text" runat="server" id="txtUsername" class="form-control" placeholder="Username" />
                                                </div>
                                                <div class="form-group">
                                                    <input type="password" runat="server" id="txtPassword" class="form-control" placeholder="Password" />
                                                </div>
                                                <asp:Button runat="server" ID="btnSubmit" CssClass="btn login-form__btn submit w-100" OnClick="btnSubmit_Click" Text="Sign In" />
                                                <div class="text-center">
                                                    <asp:Label runat="server" ID="lblMessage" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <%-- <p class="mt-5 login-form__footer">Don't have an account? <a href="page-register.html" class="text-primary">Sign Up</a> now</p> --%>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </form>

    <!--**********************************
        Scripts
    ***********************************-->
    <script src="plugins/common/common.min.js"></script>
    <script src="js/custom.min.js"></script>
    <script src="js/settings.js"></script>
    <script src="js/gleek.js"></script>
    <script src="js/styleSwitcher.js"></script>
</body>
</html>
