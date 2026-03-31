namespace Tinkering.Constants
{
    public static class EmailTemplates
    {
        public const string VerificationTemplate = @"<!DOCTYPE html>
<html>
<head>
    <meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title></title>

    <!--[if !mso]><!-->
    <style type=""text/css"">
        @import url('https://fonts.mailersend.com/css?family=Inter:400,600');
    </style>
    <!--<![endif]-->

    <style type=""text/css"" rel=""stylesheet"" media=""all"">
        @media only screen and (max-width: 640px) {
            .ms-header { display: none !important; }
            .ms-content { width: 100% !important; border-radius: 0; }
            .ms-content-body { padding: 30px !important; }
            .ms-footer { width: 100% !important; }
            .mobile-wide { width: 100% !important; }
            .info-lg { padding: 30px; }
        }
    </style>
    <!--[if mso]>
    <style type=""text/css"">
    body { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td * { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td p { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td a { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td span { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td div { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td ul li { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td ol li { font-family: Arial, Helvetica, sans-serif!important  !important; }
    td blockquote { font-family: Arial, Helvetica, sans-serif!important  !important; }
    th * { font-family: Arial, Helvetica, sans-serif!important  !important; }
    </style>
    <![endif]-->
</head>
<body style=""font-family:'Inter', Helvetica, Arial, sans-serif; width: 100% !important; height: 100%; margin: 0; padding: 0; -webkit-text-size-adjust: none; background-color: #f4f7fa; color: #4a5566;"" >

<div class=""preheader"" style=""display:none !important;visibility:hidden;mso-hide:all;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;"" ></div>

<table class=""ms-body"" width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;background-color:#f4f7fa;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
    <tr>
        <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

            <table class=""ms-container"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                <tr>
                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                        <table class=""ms-header"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;"" >
                            <tr>
                                <td height=""40"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                    &nbsp;
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr>
                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                        <table class=""ms-content"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;background-color:#FFFFFF;border-radius:6px;box-shadow:0 3px 6px 0 rgba(0,0,0,.05);"" >
                            <tr>
                                <td class=""ms-content-body"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >

                                    <p class=""logo"" style=""display:flex;align-items:center;justify-content:center;
  margin:0 0 40px 0;line-height:28px;font-weight:600;font-size:21px;color:#111111;"">
  <img src=""https://tinkering.vn/logo.webp"" 
       alt=""icon"" width=""30"" height=""30"" style=""margin-right:8px;"">
  <span style=""color:#0052e2;font-family:Arial, Helvetica, sans-serif;font-size:30px;"">Tinkering</span>
</p>


                                    <h1 style=""margin-top:0;color:#111111;font-size:24px;line-height:36px;font-weight:600;margin-bottom:24px;"" >Hi {1},</h1>

                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Xin chào {1} . Bạn vui lòng nhấm vào nút xác minh. <strong style=""font-weight:600;"" >Xác minh này chỉ có hiệu lực trong vòng 24h</strong>.</p>

                                    <table width=""100%"" align=""center"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                        <tr>
                                            <td align=""center"" style=""padding-top:20px;padding-bottom:20px;padding-right:0;padding-left:0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                                <table class=""mobile-wide"" border=""0"" cellspacing=""0"" cellpadding=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                    <tr>
                                                        <td align=""center"" class=""btn"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;background-color:#0052e2;box-shadow:0 4px 6px -1px rgba(0,0,0,.1), 0 2px 4px -1px rgba(0,0,0,.06);border-radius:3px;"" >
                                                            <a href=""{0}"" target=""_blank"" style=""background-color:#0052e2;padding-top:14px;padding-bottom:14px;padding-right:30px;padding-left:30px;display:inline-block;color:#FFF;text-decoration:none;border-radius:3px;-webkit-text-size-adjust:none;box-sizing:border-box;border-width:0px;border-style:solid;border-color:#0052e2;font-weight:600;font-size:15px;line-height:21px;letter-spacing:0.25px;"" >Xác minh</a>
                                                        </td>
                                                    </tr>
                                                </table>

                                            </td>
                                        </tr>
                                    </table>

                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Nếu bạn có vấn đề gì thắc mắc xin vui lòng liên hệ với chúng tôi <a href=""{{support_url}}"" style=""color:#0052e2;"" >support team</a> for help.</p>

                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Trân trọn,
                                        <br>Tinkering Team</p>

                                    <table width=""100%"" style=""border-collapse:collapse;"" >
                                        <tr>
                                            <td height=""20"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height=""20"" style=""font-size:0px;line-height:0px;border-top-width:1px;border-top-style:solid;border-top-color:#e2e8f0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>

                                    <p class=""small"" style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:14px;line-height:21px;"" >Đây là email tự động xin vui lòng bỏ qua</p>
                                    

                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr>
                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                        <table class=""ms-footer"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;"" >
                            <tr>
                                <td class=""ms-content-body"" align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >
                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >&copy; 2020 {{account_name}}. All rights reserved.</p>
                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >
                                        Khu Cong Nghe Cao Hoa Lac.
                                        <br>Hoa Lac
                                        <br>Ha Noi, 100000
                                    </p>
                                </td>
                            </tr>
                        </table>

                    </td>
                </tr>
            </table>

        </td>
    </tr>
</table>


</body>
</html>";

        public const string VerificationTemplateV2 = VerificationTemplate; // same structure currently

        public const string PasswordResetTemplate = @"<!DOCTYPE html>
                <html>
                <head>
                    <meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">
                    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title></title>

                    <!--[if !mso]><!-->
                    <style type=""text/css"">
                        @import url('https://fonts.mailersend.com/css?family=Inter:400,600');
                    </style>
                    <!--<![endif]-->

                    <style type=""text/css"" rel=""stylesheet"" media=""all"">
                        @media only screen and (max-width: 640px) {
                            .ms-header { display: none !important; }
                            .ms-content { width: 100% !important; border-radius: 0; }
                            .ms-content-body { padding: 30px !important; }
                            .ms-footer { width: 100% !important; }
                            .mobile-wide { width: 100% !important; }
                            .info-lg { padding: 30px; }
                        }
                    </style>
                    <!--[if mso]>
                    <style type=""text/css"">
                    body { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td p { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td a { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td span { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td div { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ul li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ol li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td blockquote { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    th * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    </style>
                    <![endif]-->
                </head>
                <body style=""font-family:'Inter', Helvetica, Arial, sans-serif; width: 100% !important; height: 100%; margin: 0; padding: 0; -webkit-text-size-adjust: none; background-color: #f4f7fa; color: #4a5566;"" >

                <div class=""preheader"" style=""display:none !important;visibility:hidden;mso-hide:all;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;"" ></div>

                <table class=""ms-body"" width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;background-color:#f4f7fa;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                    <tr>
                        <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                            <table class=""ms-container"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-header"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;"" >
                                            <tr>
                                                <td height=""40"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-content"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;background-color:#FFFFFF;border-radius:6px;box-shadow:0 3px 6px 0 rgba(0,0,0,.05);"" >
                                            <tr>
                                                <td class=""ms-content-body"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >

                                                    <p class=""logo"" style=""display:flex;align-items:center;justify-content:center;
                  margin:0 0 40px 0;line-height:28px;font-weight:600;font-size:21px;color:#111111;"">
                  <img src=""https://tinkering.vn/logo.webp"" 
                       alt=""icon"" width=""30"" height=""30"" style=""margin-right:8px;"">
                  <span style=""color:#0052e2;font-family:Arial, Helvetica, sans-serif;font-size:30px;"">Tinkering</span>
                </p>


                                                    <h1 style=""margin-top:0;color:#111111;font-size:24px;line-height:36px;font-weight:600;margin-bottom:24px;"" >Hi {1},</h1>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Xin chào {1} . Bạn vui lòng nhấm vào nút xác minh. <strong style=""font-weight:600;"" >Xác minh này chỉ có hiệu lực trong vòng 24h</strong>.</p>

                                                    <table width=""100%"" align=""center"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td align=""center"" style=""padding-top:20px;padding-bottom:20px;padding-right:0;padding-left:0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                                                <table class=""mobile-wide"" border=""0"" cellspacing=""0"" cellpadding=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                                    <tr>
                                                                        <td align=""center"" class=""btn"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;background-color:#0052e2;box-shadow:0 4px 6px -1px rgba(0,0,0,.1), 0 2px 4px -1px rgba(0,0,0,.06);border-radius:3px;"" >
                                                                            <a href=""{0}"" target=""_blank"" style=""background-color:#0052e2;padding-top:14px;padding-bottom:14px;padding-right:30px;padding-left:30px;display:inline-block;color:#FFF;text-decoration:none;border-radius:3px;-webkit-text-size-adjust:none;box-sizing:border-box;border-width:0px;border-style:solid;border-color:#0052e2;font-weight:600;font-size:15px;line-height:21px;letter-spacing:0.25px;"" >Xác minh</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Nếu bạn có vấn đề gì thắc mắc xin vui lòng liên hệ với chúng tôi <a href=""{{support_url}}"" style=""color:#0052e2;"" >support team</a> for help.</p>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Trân trọn,
                                                        <br>Tinkering Team</p>

                                                    <table width=""100%"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;border-top-width:1px;border-top-style:solid;border-top-color:#e2e8f0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p class=""small"" style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:14px;line-height:21px;"" >Đây là email tự động xin vui lòng bỏ qua</p>
                                    

                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-footer"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;"" >
                                            <tr>
                                                <td class=""ms-content-body"" align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >&copy; 2025 Tinkering. All rights reserved.</p>
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >
                                                        Khu Cong Nghe Cao Hoa Lac.
                                                        <br>Hoa Lac
                                                        <br>Ha Noi, 100000
                                                    </p>
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>

                </body>
                </html>";

        // Email template for SendEmailVerificationAsync method
        public const string SendEmailVerificationTemplate = @"<!DOCTYPE html>
                <html>
                <head>
                    <meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">
                    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title></title>

                    <!--[if !mso]><!-->
                    <style type=""text/css"">
                        @import url('https://fonts.mailersend.com/css?family=Inter:400,600');
                    </style>
                    <!--<![endif]-->

                    <style type=""text/css"" rel=""stylesheet"" media=""all"">
                        @media only screen and (max-width: 640px) {
                            .ms-header {
                                display: none !important;
                            }
                            .ms-content {
                                width: 100% !important;
                                border-radius: 0;
                            }
                            .ms-content-body {
                                padding: 30px !important;
                            }
                            .ms-footer {
                                width: 100% !important;
                            }
                            .mobile-wide {
                                width: 100% !important;
                            }
                            .info-lg {
                                padding: 30px;
                            }
                        }
                    </style>
                    <!--[if mso]>
                    <style type=""text/css"">
                    body { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td p { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td a { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td span { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td div { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ul li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ol li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td blockquote { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    th * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    </style>
                    <![endif]-->
                </head>
                <body style=""font-family:'Inter', Helvetica, Arial, sans-serif; width: 100% !important; height: 100%; margin: 0; padding: 0; -webkit-text-size-adjust: none; background-color: #f4f7fa; color: #4a5566;"" >

                <div class=""preheader"" style=""display:none !important;visibility:hidden;mso-hide:all;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;"" ></div>

                <table class=""ms-body"" width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;background-color:#f4f7fa;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                    <tr>
                        <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                            <table class=""ms-container"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-header"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;"" >
                                            <tr>
                                                <td height=""40"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-content"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;background-color:#FFFFFF;border-radius:6px;box-shadow:0 3px 6px 0 rgba(0,0,0,.05);"" >
                                            <tr>
                                                <td class=""ms-content-body"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >

                                                    <p class=""logo"" style=""display:flex;align-items:center;justify-content:center;
                  margin:0 0 40px 0;line-height:28px;font-weight:600;font-size:21px;color:#111111;"">
                  <img src=""https://tinkering.vn/logo.webp"" 
                       alt=""icon"" width=""30"" height=""30"" style=""margin-right:8px;"">
                  <span style=""color:#0052e2;font-family:Arial, Helvetica, sans-serif;font-size:30px;"">Tinkering</span>
                </p>


                                                    <h1 style=""margin-top:0;color:#111111;font-size:24px;line-height:36px;font-weight:600;margin-bottom:24px;"" >Hi {1},</h1>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Xin chào {1} . Bạn vui lòng nhấm vào nút xác minh. <strong style=""font-weight:600;"" >Xác minh này chỉ có hiệu lực trong vòng 24h</strong>.</p>

                                                    <table width=""100%"" align=""center"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td align=""center"" style=""padding-top:20px;padding-bottom:20px;padding-right:0;padding-left:0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                                                <table class=""mobile-wide"" border=""0"" cellspacing=""0"" cellpadding=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                                    <tr>
                                                                        <td align=""center"" class=""btn"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;background-color:#0052e2;box-shadow:0 4px 6px -1px rgba(0,0,0,.1), 0 2px 4px -1px rgba(0,0,0,.06);border-radius:3px;"" >
                                                                            <a href=""{0}"" target=""_blank"" style=""background-color:#0052e2;padding-top:14px;padding-bottom:14px;padding-right:30px;padding-left:30px;display:inline-block;color:#FFF;text-decoration:none;border-radius:3px;-webkit-text-size-adjust:none;box-sizing:border-box;border-width:0px;border-style:solid;border-color:#0052e2;font-weight:600;font-size:15px;line-height:21px;letter-spacing:0.25px;"" >Xác minh</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Nếu bạn có vấn đề gì thắc mắc xin vui lòng liên hệ với chúng tôi <a href=""{{support_url}}"" style=""color:#0052e2;"" >support team</a> for help.</p>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Trân trọn,
                                                        <br>Tinkering Team</p>

                                                    <table width=""100%"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;border-top-width:1px;border-top-style:solid;border-top-color:#e2e8f0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p class=""small"" style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:14px;line-height:21px;"" >Đây là email tự động xin vui lòng bỏ qua</p>
                                    

                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-footer"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;"" >
                                            <tr>
                                                <td class=""ms-content-body"" align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >&copy; 2020 {{account_name}}. All rights reserved.</p>
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >
                                                        Khu Cong Nghe Cao Hoa Lac.
                                                        <br>Hoa Lac
                                                        <br>Ha Noi, 100000
                                                    </p>
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>

                </body>
                </html>";

        // Email template for ForgotPasswordAsync method
        public const string ForgotPasswordTemplate = @"<!DOCTYPE html>
                <html>
                <head>
                    <meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">
                    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title></title>

                    <!--[if !mso]><!-->
                    <style type=""text/css"">
                        @import url('https://fonts.mailersend.com/css?family=Inter:400,600');
                    </style>
                    <!--<![endif]-->

                    <style type=""text/css"" rel=""stylesheet"" media=""all"">
                        @media only screen and (max-width: 640px) {
                            .ms-header {
                                display: none !important;
                            }
                            .ms-content {
                                width: 100% !important;
                                border-radius: 0;
                            }
                            .ms-content-body {
                                padding: 30px !important;
                            }
                            .ms-footer {
                                width: 100% !important;
                            }
                            .mobile-wide {
                                width: 100% !important;
                            }
                            .info-lg {
                                padding: 30px;
                            }
                        }
                    </style>
                    <!--[if mso]>
                    <style type=""text/css"">
                    body { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td p { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td a { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td span { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td div { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ul li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ol li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td blockquote { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    th * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    </style>
                    <![endif]-->
                </head>
                <body style=""font-family:'Inter', Helvetica, Arial, sans-serif; width: 100% !important; height: 100%; margin: 0; padding: 0; -webkit-text-size-adjust: none; background-color: #f4f7fa; color: #4a5566;"" >

                <div class=""preheader"" style=""display:none !important;visibility:hidden;mso-hide:all;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;"" ></div>

                <table class=""ms-body"" width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;background-color:#f4f7fa;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                    <tr>
                        <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                            <table class=""ms-container"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-header"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;"" >
                                            <tr>
                                                <td height=""40"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-content"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;background-color:#FFFFFF;border-radius:6px;box-shadow:0 3px 6px 0 rgba(0,0,0,.05);"" >
                                            <tr>
                                                <td class=""ms-content-body"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >

                                                    <p class=""logo"" style=""display:flex;align-items:center;justify-content:center;
                  margin:0 0 40px 0;line-height:28px;font-weight:600;font-size:21px;color:#111111;"">
                  <img src=""https://tinkering.vn/logo.webp"" 
                       alt=""icon"" width=""30"" height=""30"" style=""margin-right:8px;"">
                  <span style=""color:#0052e2;font-family:Arial, Helvetica, sans-serif;font-size:30px;"">Tinkering</span>
                </p>


                                                    <h1 style=""margin-top:0;color:#111111;font-size:24px;line-height:36px;font-weight:600;margin-bottom:24px;"" >Hi {1},</h1>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Xin chào {1} . Bạn vui lòng nhấm vào nút xác minh. <strong style=""font-weight:600;"" >Xác minh này chỉ có hiệu lực trong vòng 24h</strong>.</p>

                                                    <table width=""100%"" align=""center"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td align=""center"" style=""padding-top:20px;padding-bottom:20px;padding-right:0;padding-left:0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                                                <table class=""mobile-wide"" border=""0"" cellspacing=""0"" cellpadding=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                                    <tr>
                                                                        <td align=""center"" class=""btn"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;background-color:#0052e2;box-shadow:0 4px 6px -1px rgba(0,0,0,.1), 0 2px 4px -1px rgba(0,0,0,.06);border-radius:3px;"" >
                                                                            <a href=""{0}"" target=""_blank"" style=""background-color:#0052e2;padding-top:14px;padding-bottom:14px;padding-right:30px;padding-left:30px;display:inline-block;color:#FFF;text-decoration:none;border-radius:3px;-webkit-text-size-adjust:none;box-sizing:border-box;border-width:0px;border-style:solid;border-color:#0052e2;font-weight:600;font-size:15px;line-height:21px;letter-spacing:0.25px;"" >Xác minh</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Nếu bạn có vấn đề gì thắc mắc xin vui lòng liên hệ với chúng tôi <a href=""{{support_url}}"" style=""color:#0052e2;"" >support team</a> for help.</p>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Trân trọn,
                                                        <br>Tinkering Team</p>

                                                    <table width=""100%"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;border-top-width:1px;border-top-style:solid;border-top-color:#e2e8f0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p class=""small"" style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:14px;line-height:21px;"" >Đây là email tự động xin vui lòng bỏ qua</p>
                                    

                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-footer"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;"" >
                                            <tr>
                                                <td class=""ms-content-body"" align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >&copy; 2025 Tinkering. All rights reserved.</p>
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >
                                                        Khu Cong Nghe Cao Hoa Lac.
                                                        <br>Hoa Lac
                                                        <br>Ha Noi, 100000
                                                    </p>
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>

                </body>
                </html>";

        // Email template for payment success notification
        public const string PaymentSuccessTemplate = @"<!DOCTYPE html>
                <html>
                <head>
                    <meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">
                    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title></title>

                    <!--[if !mso]><!-->
                    <style type=""text/css"">
                        @import url('https://fonts.mailersend.com/css?family=Inter:400,600');
                    </style>
                    <!--<![endif]-->

                    <style type=""text/css"" rel=""stylesheet"" media=""all"">
                        @media only screen and (max-width: 640px) {
                            .ms-header {
                                display: none !important;
                            }
                            .ms-content {
                                width: 100% !important;
                                border-radius: 0;
                            }
                            .ms-content-body {
                                padding: 30px !important;
                            }
                            .ms-footer {
                                width: 100% !important;
                            }
                            .mobile-wide {
                                width: 100% !important;
                            }
                            .info-lg {
                                padding: 30px;
                            }
                        }
                    </style>
                    <!--[if mso]>
                    <style type=""text/css"">
                    body { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td p { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td a { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td span { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td div { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ul li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td ol li { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    td blockquote { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    th * { font-family: Arial, Helvetica, sans-serif!important  !important; }
                    </style>
                    <![endif]-->
                </head>
                <body style=""font-family:'Inter', Helvetica, Arial, sans-serif; width: 100% !important; height: 100%; margin: 0; padding: 0; -webkit-text-size-adjust: none; background-color: #f4f7fa; color: #4a5566;"" >

                <div class=""preheader"" style=""display:none !important;visibility:hidden;mso-hide:all;font-size:1px;line-height:1px;max-height:0;max-width:0;opacity:0;overflow:hidden;"" ></div>

                <table class=""ms-body"" width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;background-color:#f4f7fa;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                    <tr>
                        <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                            <table class=""ms-container"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;width:100%;margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;"" >
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-header"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""border-collapse:collapse;"" >
                                            <tr>
                                                <td height=""40"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-content"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;background-color:#FFFFFF;border-radius:6px;box-shadow:0 3px 6px 0 rgba(0,0,0,.05);"" >
                                            <tr>
                                                <td class=""ms-content-body"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >

                                                    <p class=""logo"" style=""display:flex;align-items:center;justify-content:center;
                  margin:0 0 40px 0;line-height:28px;font-weight:600;font-size:21px;color:#111111;"">
                  <img src=""https://tinkering.vn/logo.webp"" 
                       alt=""icon"" width=""30"" height=""30"" style=""margin-right:8px;"">
                  <span style=""color:#0052e2;font-family:Arial, Helvetica, sans-serif;font-size:30px;"">Tinkering</span>
                </p>


                                                    <h1 style=""margin-top:0;color:#111111;font-size:24px;line-height:36px;font-weight:600;margin-bottom:24px;"" >Chúc mừng {1}!</h1>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Cảm ơn bạn đã thanh toán thành công. Đơn hàng của bạn đã được xử lý và bạn đã được đăng ký vào khóa học.</p>

                                                    <div style=""background-color:#f7fafc;border-radius:6px;padding:20px;margin:20px 0;"">
                                                        <p style=""color:#4a5566;margin-top:0;margin-bottom:10px;font-size:16px;line-height:24px;"" ><strong style=""color:#111111;"">Khóa học:</strong> {0}</p>
                                                        <p style=""color:#4a5566;margin-top:0;margin-bottom:10px;font-size:16px;line-height:24px;"" ><strong style=""color:#111111;"">Mã đơn hàng:</strong> {2}</p>
                                                        <p style=""color:#4a5566;margin-top:0;margin-bottom:0;font-size:16px;line-height:24px;"" ><strong style=""color:#111111;"">Tổng tiền:</strong> {3} VNĐ</p>
                                                    </div>

                                                    <table width=""100%"" align=""center"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td align=""center"" style=""padding-top:20px;padding-bottom:20px;padding-right:0;padding-left:0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                                                <table class=""mobile-wide"" border=""0"" cellspacing=""0"" cellpadding=""0"" role=""presentation"" style=""border-collapse:collapse;"" >
                                                                    <tr>
                                                                        <td align=""center"" class=""btn"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;background-color:#0052e2;box-shadow:0 4px 6px -1px rgba(0,0,0,.1), 0 2px 4px -1px rgba(0,0,0,.06);border-radius:3px;"" >
                                                                            <a href=""{4}"" target=""_blank"" style=""background-color:#0052e2;padding-top:14px;padding-bottom:14px;padding-right:30px;padding-left:30px;display:inline-block;color:#FFF;text-decoration:none;border-radius:3px;-webkit-text-size-adjust:none;box-sizing:border-box;border-width:0px;border-style:solid;border-color:#0052e2;font-weight:600;font-size:15px;line-height:21px;letter-spacing:0.25px;"" >Truy cập khóa học</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Bạn có thể bắt đầu học ngay bây giờ. Chúc bạn học tập hiệu quả!</p>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Nếu bạn có vấn đề gì thắc mắc xin vui lòng liên hệ với chúng tôi <a href=""{{support_url}}"" style=""color:#0052e2;"" >support team</a> for help.</p>

                                                    <p style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:16px;line-height:28px;"" >Trân trọng,
                                                        <br>Tinkering Team</p>

                                                    <table width=""100%"" style=""border-collapse:collapse;"" >
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height=""20"" style=""font-size:0px;line-height:0px;border-top-width:1px;border-top-style:solid;border-top-color:#e2e8f0;word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;"" >
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <p class=""small"" style=""color:#4a5566;margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;font-size:14px;line-height:21px;"" >Đây là email tự động xin vui lòng bỏ qua</p>
                                    

                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;"" >

                                        <table class=""ms-footer"" width=""640"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""border-collapse:collapse;width:640px;margin-top:0;margin-bottom:0;margin-right:auto;margin-left:auto;"" >
                                            <tr>
                                                <td class=""ms-content-body"" align=""center"" style=""word-break:break-word;font-family:'Inter', Helvetica, Arial, sans-serif;font-size:16px;line-height:24px;padding-top:40px;padding-bottom:40px;padding-right:50px;padding-left:50px;"" >
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >&copy; 2025 Tinkering. All rights reserved.</p>
                                                    <p class=""small"" style=""margin-top:20px;margin-bottom:20px;margin-right:0;margin-left:0;color:#96a2b3;font-size:14px;line-height:21px;"" >
                                                        Khu Cong Nghe Cao Hoa Lac.
                                                        <br>Hoa Lac
                                                        <br>Ha Noi, 100000
                                                    </p>
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>

                </body>
                </html>";
    }
}