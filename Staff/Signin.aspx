<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Signin.aspx.cs" Inherits="Staff_Signin" %>

<!-- Favicon icon -->
<link rel="icon" type="image/png" sizes="16x16" href="/images/favicon.png">
<!-- Pignose Calender -->
<link href="/plugins/pg-calendar/css/pignose.calendar.min.css" rel="stylesheet">
<!-- Chartist -->
<link rel="stylesheet" href="/plugins/chartist/css/chartist.min.css">
<link rel="stylesheet" href="/plugins/chartist-plugin-tooltips/css/chartist-plugin-tooltip.css">
<!-- Custom Stylesheet -->
<link href="/css/style.css" rel="stylesheet">
<form runat="server">
    <div class="login-form-bg h-100 mt-3">
        <asp:label runat="server" id="MessageLabel" forecolor="Red"></asp:label>
        <div class="container h-100">
            <div class="row justify-content-center h-100">
                <div class="col-xl-6">
                    <div class="form-input-content">
                        <div class="card login-form mb-0">
                            <div class="card-body pt-5">
                                <a class="text-center" href="#">
                                    <h4>Welcome</h4>
                                </a>

                                <div class="mt-5 mb-5 login-input">

                                    <div class="form-group col-sm-6">
                                        <label>Staff Category<span class="text-danger">*</span></label>
                                        <asp:dropdownlist id="ddlStaffCategory" runat="server" class="form-control"></asp:dropdownlist>
                                    </div>

                                    <div class="form-group col-sm-6">
                                        <label>First Name</label>
                                        <asp:textbox id="txtFirstName" class="form-control" runat="server" required></asp:textbox>
                                    </div>

                                    <div class="form-group col-sm-6">
                                        <label>Last Name</label>
                                            <asp:textbox id="txtLastName" class="form-control" runat="server" required></asp:textbox>
                                        </div>

                                    <div class="form-group col-sm-6">
                                        <label>User Name</label>
                                        <asp:textbox id="txtUserName" class="form-control" runat="server" required></asp:textbox>
                                    </div>

                                <div class="col-sm-12">
                                    <label>Phone Number</label>
                                    <asp:textbox id="txtPhoneNo" class="form-group form-control" runat="server" required></asp:textbox>
                                </div>

                                <div class="col-sm-12">
                                    <label>Password</label>
                                    <asp:textbox id="txtPassword" class="form-group form-control" runat="server" required></asp:textbox>
                                </div>
                            </div>
                                </div>
                        </div>
                        
                </div>
            </div>
        </div>
        <%--<asp:Button runat="server" ID="btnSubmit" class="btn btn-primary" Text="Sign Up" OnClick="btnSubmit_Click" />--%>
    </div>

    <p class="mt-5 login-form__footer">Already have an account? <a href="Login.aspx" class="text-primary">Sign In</a> now</p>
    </div>
    <script src="/plugins/common/common.min.js"></script>


    <!--**********************************
        Scripts
    ***********************************-->
    <script src="/plugins/common/common.min.js"></script>
    <script src="/js/custom.min.js"></script>
    <script src="/js/settings.js"></script>
    <script src="/js/gleek.js"></script>
    <script src="/js/styleSwitcher.js"></script>

    <!-- Chartjs -->
    <script src="/plugins/chart.js/Chart.bundle.min.js"></script>
    <!-- Circle progress -->
    <script src="/plugins/circle-progress/circle-progress.min.js"></script>
    <!-- Datamap -->
    <script src="/plugins/d3v3/index.js"></script>
    <script src="/plugins/topojson/topojson.min.js"></script>
    <script src="/plugins/datamaps/datamaps.world.min.js"></script>
    <!-- Morrisjs -->
    <script src="/plugins/raphael/raphael.min.js"></script>
    <script src="/plugins/morris/morris.min.js"></script>
    <!-- Pignose Calender -->
    <script src="/plugins/moment/moment.min.js"></script>
    <script src="/plugins/pg-calendar/js/pignose.calendar.min.js"></script>
    <!-- ChartistJS -->
    <script src="/plugins/chartist/js/chartist.min.js"></script>
    <script src="/plugins/chartist-plugin-tooltips/js/chartist-plugin-tooltip.min.js"></script>



    <script src="/js/dashboard/dashboard-1.js"></script>

</form>
<%-- <div class="login-form-bg h-100">
        <div class="container h-100">
            <div class="row justify-content-center h-100">
                <div class="col-xl-6">
                    <div class="form-input-content">
                        <div class="card login-form mb-0">
                            <div class="card-body pt-5">
                                <a class="text-center" href="#"> <h4>Welcome</h4></a>
        
                                <div class="mt-5 mb-5 login-input">     
                                                                   
                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">First Name</label>
                                        <div class="col-lg-6">
                                            <input type="firstname" class="form-control" placeholder="Enter First Name"/>
                                        </div>                                        
                                    </div>
                                        
                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">Last Name</label>
                                        <div class="col-lg-6">
                                            <input type="lastname" class="form-control" placeholder="Enter Last Name"/>
                                        </div>                                        
                                    </div>
                                        
                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label"> SurName</label>
                                        <div class="col-lg-6">
                                            <input type="surname" class="form-control" placeholder="Enter SurName"/>
                                        </div>                                        
                                    </div>

                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">Phone Number</label>
                                        <div class="col-lg-6">
                                            <input type="phonenumber" class="form-control" placeholder="Enter Phone Number"/>
                                        </div>                                        
                                    </div>

                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">Home Address</label>
                                        <div class="col-lg-6">
                                            <input type="address" class="form-control" placeholder="Enter Home Address"/>
                                        </div>                                        
                                    </div>

                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">Email</label>
                                        <div class="col-lg-6">
                                            <input type="email" class="form-control" placeholder="Enter Email"/>
                                        </div>                                        
                                    </div>

                                    <div class="form-group row">
                                        <label class="col-lg-4 col-form-label">Password</label>
                                        <div class="col-lg-6">
                                            <input type="password" class="form-control" placeholder="Enter Password"/>
                                        </div>                                        
                                    </div>

                                    <button class="btn login-form__btn submit w-100">Sign Up</button>
                                </div>
                                
                                <p class="mt-5 login-form__footer">Already have an account? <a href="LoginPage.aspx" class="text-primary">Sign In</a> now</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>


