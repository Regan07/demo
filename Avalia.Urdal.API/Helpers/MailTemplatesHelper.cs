using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public static class MailTemplatesHelper
    {

        public static string GetInfoShareMailTemplate(string content)
        {
            string companyInfo = getCompanyInfoFooter();

            string body = @"<div>
                          <table style=""width: 100%"" cellspacing=""0"" cellpadding=""0"" border=""0"">
                            <tbody>
                              <tr>
                                <td style=""max-width:600px; border:solid; border-width:1px; border-color:#e6e6e6; border-radius:2px"">
                                  <h4 style=""color:#323130; line-height:32px; padding-top: 20px; padding-left: 20px"">
                                    " + content + @"
                                  </h4>
                                </td>
                              </tr>
                            </tbody>
                          </table>
                        </div>";

            return body;
        }

        public static string GetFileShareMailTemplate(string content)
        {
            string companyInfo = getCompanyInfoFooter();

            string body = @"<div>
                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" align=""center"">
                      <tbody>
                        <tr>
                          <td style=""max-width:600px; border:solid; border-width:1px; border-color:#e6e6e6; border-radius:2px"">
                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" align=""center""
                              style=""background-color:#ffffff; object-fit:contain; max-width:600px; border-color:#e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding-left:22px; padding-top:24px; padding-right:32px"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" style=""min-width:150px"">
                                      <tbody>
                                        <tr>
                                          <td width=""14"" style=""width:14px""></td>
                                          <td width=""20"" style=""width:20px""></td>
                                          <td>
                                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                              style=""width:100%; max-width:500px; font-size:14px; font-style:normal; font-stretch:normal; letter-spacing:normal; font-stretch:normal; font-weight:normal"">
                                              <tbody>
                                                <tr>
                                                  <td width=""100%""
                                                    style=""width:100%; color:#5c5b5b; font-size:14px; font-weight:normal"">
                                                    <div
                                                      style=""text-decoration:none; max-width:100%; background-color:#f7f7f7; padding-top:12px; padding-left:19px; padding-right:33px; padding-bottom:16px; word-break:break-word; border-radius:4px"">
                                      
                                      
                                                      <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0""
                                                        style=""width:100%; margin:0 auto; max-width:640px; border:1px solid #c8c8c8; border-radius:8px; overflow:hidden; background-color:#ffffff"">
                                                        <tbody>
                                                          <tr>
                                                            <td colspan=""3"" align=""middle""
                                                              style=""padding-top:36px; padding-right:36px; padding-left:36px""><img
                                                                data-imagetype=""External""
                                                                src=""https://www.downloadclipart.net/large/share-png-file.png""
                                                                width=""40"" height=""auto""
                                                                style=""display:block; min-height:auto; min-width:auto""> </td>
                                                          </tr>
                                                          <tr>
                                                            <td colspan=""3"" align=""center""
                                                              style=""padding-top:20px; padding-right:36px; padding-left:36px; padding-bottom:36px"">
                                                              <h4
                                                                style=""color:#323130; line-height:32px; margin:0; max-width:400px; padding:0; text-align:center"">
                                                                " + content + @"
                                                              </h4>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>
                                                    </div>
                                                  </td>
                                                </tr>
                                              </tbody>
                                            </table>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                                <tr>
                                  <td height=""22"" style=""height:22px""></td>
                                </tr>
                                <tr>
                                  <td height=""50"" style=""height:50px""></td>
                                </tr>
                              </tbody>
                            </table>
                             " + companyInfo + @"
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </div>";

            return body;
        }

        private static string getCompanyInfoFooter ()
        {
            string companyInfo = @"<table width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""border:1px solid #e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding:33px; padding-top:10px; background-color:#f8f8f8"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                      style=""font-size:12px; line-height:16px"">
                                      <tbody>
                                        <tr>
                                          <td style=""padding-top:16px; font-size:10px; color:#6e6d6d"">
                                            <div style=""font-size:10px; color:#6e6d6d"">©Avalia 2025
                                                <br aria-hidden=""true"">
                                                <!-- Read our 
                                                <a href=""https://processdrive.com/privacy-policy"" target=""_blank"" rel=""noopener noreferrer""
                                                data-auth=""NotApplicable"" style=""text-decoration:underline; color:#6e6d6d""
                                                data-linkindex=""0"">privacy policy</a> -->
                                            </div>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>";

            return companyInfo;

        }

    }
}
