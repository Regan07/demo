using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Helpers
{
    public static class InvoiceHelper
    {

        public static CommonSettingDataForInvoiceDetails GetCommonSettingDataForInvoiceDetails(CommonSetting commonSetting, string locale)
        {
            if(string.IsNullOrEmpty(locale))
            {
                locale = "No";
            }
            CommonSettingDataForInvoiceDetails commonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if(commonSetting != null)
            {
                commonSettingDataForInvoiceDetails.Financial_Institution_Branch = commonSetting.Financial_Institution_Branch;
                commonSettingDataForInvoiceDetails.Financial_Payment_Identifier = commonSetting.Financial_Payment_Identifier;
                commonSettingDataForInvoiceDetails.Financial_Payment_Identifier_International = commonSetting.Financial_Payment_Identifier_International;
                commonSettingDataForInvoiceDetails.Swift = commonSetting.Swift;
                if(locale.ToLower() != "no")
                {
                    if(!string.IsNullOrEmpty(commonSetting.Financial_Institution_Branch_English) && !string.IsNullOrWhiteSpace(commonSetting.Financial_Institution_Branch_English))
                    {
                        commonSettingDataForInvoiceDetails.Financial_Institution_Branch = commonSetting.Financial_Institution_Branch_English;
                    }
                    if(!string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier_English) && !string.IsNullOrWhiteSpace(commonSetting.Financial_Payment_Identifier_English))
                    {
                        commonSettingDataForInvoiceDetails.Financial_Payment_Identifier = commonSetting.Financial_Payment_Identifier_English;
                    }
                    if(!string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier_International_English) && !string.IsNullOrWhiteSpace(commonSetting.Financial_Payment_Identifier_International_English))
                    {
                        commonSettingDataForInvoiceDetails.Financial_Payment_Identifier_International = commonSetting.Financial_Payment_Identifier_International_English;
                    }
                    if(!string.IsNullOrEmpty(commonSetting.Swift_English) && !string.IsNullOrWhiteSpace(commonSetting.Swift_English))
                    {
                        commonSettingDataForInvoiceDetails.Swift = commonSetting.Swift_English;
                    }
                }
            }
            return commonSettingDataForInvoiceDetails;
        }

        public static void ValidateCommonSettingDataForInvoiceDetails(CommonSetting commonSetting, string locale)
        {
            if (string.IsNullOrEmpty(locale))
            {
                locale = "No";
            }
            if (commonSetting != null)
            {
                if(locale.ToLower() == "no")
                {
                    if (string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier) || string.IsNullOrWhiteSpace(commonSetting.Financial_Payment_Identifier))
                    {
                        throw new Exception("Account number is missing in the 'Norwegian' invoice setting");
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier_English) || string.IsNullOrWhiteSpace(commonSetting.Financial_Payment_Identifier_English))
                    {
                        throw new Exception("Account number is missing in the 'English' invoice setting");
                    }
                }
            }
            else
            {
                throw new Exception("CommonSetting is missing.");
            }
        }

        public static string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo, SystemConfiguration systemConfiguration)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }

            if (systemConfiguration != null && systemConfiguration.KidNumberTemplate != null)
            {
                if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_TRUCKTECH && systemConfiguration.CustomerNumberForKidNumberGeneration != null)
                {
                    return createInvoiceKIDNumberForTruckTech(invoiceNumber, systemConfiguration.CustomerNumberForKidNumberGeneration.ToString());
                }
                if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_TRUCKTECH_NEW && systemConfiguration.CustomerNumberForKidNumberGeneration != null)
                {
                    return createInvoiceKIDNumberForTruckTechNewTemplate(invoiceNumber, systemConfiguration.CustomerNumberForKidNumberGeneration.ToString());
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_DBLIKK)
                {
                    return createInvoiceKIDNumberForDBlikk(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_6_DIGITS_KID)
                {
                    return create6DigitsKidNumber(invoiceNumber);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_FIKEN)
                {
                    return createFikenKidNumber(invoiceNumber);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_CUSTOMERNUM_INVOICENUM_CHECKDIGIT_11_DIGITS)
                {
                    return createKid_CustomerNum5_InvoiceNum5_CheckDigit_11Digits(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_16DIGIT_CUSTOMERNR_2LEADINGZEROS_INVOICENR_3LEADINGZEROS_CONTROLNR)
                {
                    return create_KID_16DIGIT_CUSTOMERNR_2LEADINGZEROS_INVOICENR_3LEADINGZEROS_CONTROLNR(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_10DIGIT_8DIGITINVOICENUMBER_CONSTANT1_CONTROLNR)
                {
                    return create10KIDNumberWithFixedNumberAsSuffix(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_16DIGIT_7CUSTOMERNR_8INVOICEDIGITS_CHECKDIGIT)
                {
                    return createKid_CustomerNum7_InvoiceNum8_CheckDigit_16Digits(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_15DIGIT_7INVOICEDIGITS_7CUSTOMERNR_CHECKDIGIT)
                {
                    return createKid_InvoiceNum7_CustomerNum7_CheckDigit_15Digits(invoiceNumber, customerAccNo);
                }
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_NOSO)
                {
                    string customerKidGeneration = $"0{systemConfiguration.CustomerNumberForKidNumberGeneration.ToString()}"; // Added 0, because 'CustomerNumberForKidNumberGeneration' stores only int!
                    return createInvoiceKIDNumberForNOSOTemplate(invoiceNumber, customerKidGeneration);
                } 
                else if (systemConfiguration.KidNumberTemplate == Constants.KID_9DIGIT)
                {
                    return create_9_DIGITSKid(invoiceNumber);
                }
                else if(systemConfiguration.KidNumberTemplate == Constants.KID_14DIGIT_6CUSTOMERNR_7INVOICENUMBER_1CHECKDIGIT)
                {
                    return createKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(invoiceNumber, customerAccNo);
                }
                else if(systemConfiguration.KidNumberTemplate == Constants.KID_TEMPLATE_GRONN_ENERGI)
                {
                    return createKidForGronnEnergiTemplate(invoiceNumber, customerAccNo);
                }
            }
            return createDefaultInvoiceKIDNumber(invoiceNumber, customerAccNo);
        }

        private static string createDefaultInvoiceKIDNumber(string invoiceNumber, string customerAccNo)//7 Digits
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            int invoiceNumberLength = 5;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumberLength, '0');
            invoiceNumber = invoiceNumber + "1";//as informed by Kent on 30.4.22
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string create10KIDNumberWithFixedNumberAsSuffix(string invoiceNumber, string customerAccNo)//(KID_10DIGIT_8DIGITINVOICENUMBER_CONSTANT1_CONTROLNR)ex: inv num: 1012122, KID: 0101212215
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            int invoiceNumberLength = 8;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumberLength, '0');
            invoiceNumber = invoiceNumber + "1";//as informed by Kent on #23240
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }


        private static string create6DigitsKidNumber(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            int invoiceNumberLength = 5;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumberLength, '0');
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createFikenKidNumber(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            int invoiceNumberLength = 9;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumberLength, '0');
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createInvoiceKIDNumberForTruckTech(string invoiceNumber, string customerAccNo)//ex: invoice=112600 , kid=9097200112600003, customeracc = 0972
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 4;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 8;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"9{customerAccNo}{invoiceNumber}00";//as informed by Kent in #17406
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createInvoiceKIDNumberForTruckTechNewTemplate(string invoiceNumber, string customerAccNo)//ex: invoice=112600 , kid=9097200112600003, customeracc = 0972
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 5;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 8;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{customerAccNo}0{invoiceNumber}";//as informed by Kent in #17406
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createInvoiceKIDNumberForDBlikk(string invoiceNumber, string customerAccNo)//sample : 003504400102107
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 7;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 7;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{invoiceNumber}{customerAccNo}";//as informed by Kent in #17794
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(string invoiceNumber, string customerAccNo)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 6;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 7;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{customerAccNo}{invoiceNumber}";//as informed by Kent in #17794
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createKid_CustomerNum7_InvoiceNum8_CheckDigit_16Digits(string invoiceNumber, string customerAccNo)//sample : 0010836000179676
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 7;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 8;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{customerAccNo}{invoiceNumber}";//as informed by Kent in #23903
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createKid_InvoiceNum7_CustomerNum7_CheckDigit_15Digits(string invoiceNumber, string customerAccNo)//sample : 0010836000179676
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 7;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 7;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{invoiceNumber}{customerAccNo}";//as informed by Kent in #27908
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }


        private static string createKid_CustomerNum5_InvoiceNum5_CheckDigit_11Digits(string invoiceNumber, string customerAccNo)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 5;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            int invoiceNumLength = 5;

            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{customerAccNo}{invoiceNumber}";//as informed by Kent in #21088
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string create_KID_16DIGIT_CUSTOMERNR_2LEADINGZEROS_INVOICENR_3LEADINGZEROS_CONTROLNR(string invoiceNumber, string customerAccNo)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }

            int customerAccLength = 5;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }

            int invoiceNumLength = 5;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"{customerAccNo}00{invoiceNumber}000";//as informed by Kent in #23093
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string createInvoiceKIDNumberForNOSOTemplate(string invoiceNumber, string customerNumberForKid)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            invoiceNumber = invoiceNumber.PadLeft(8, '0');
            string kidNumber = $"9{customerNumberForKid}{invoiceNumber}00";

            var value = checkKidDigit(kidNumber);
            kidNumber = kidNumber + value;
            return kidNumber;
        }

        private static string createKidForGronnEnergiTemplate(string invoiceNumber, string customerNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerNumber == null)
            {
                customerNumber = string.Empty;
            }

            int customerAccLength = 6;
            customerNumber = customerNumber.PadLeft(customerAccLength, '0');
            if (customerNumber.Length > customerAccLength)
            {
                customerNumber = customerNumber.Substring(0, customerAccLength);
            }

            int invoiceNumLength = 6;
            invoiceNumber = invoiceNumber.PadLeft(invoiceNumLength, '0');
            if (invoiceNumber.Length > invoiceNumLength)
            {
                invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            }
            invoiceNumber = $"079{customerNumber}{invoiceNumber}";//as informed by Kent in #26125
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private static string create_9_DIGITSKid(string invoiceNumber)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            invoiceNumber = invoiceNumber.PadLeft(6, '0');
            string kidNumber = $"10{invoiceNumber}";

            var value = checkKidDigit(kidNumber);
            kidNumber = kidNumber + value;
            return kidNumber;
        }

        private static int checkKidDigit(string _serialNumber)
        {
            List<int> serialNumberArray = new List<int>();
            var modCheck = _serialNumber.Length % 2;
            var loopCounter = 0;
            while (loopCounter < _serialNumber.Length)
            {
                var digit = Convert.ToInt32(_serialNumber.Substring(loopCounter, 1));
                serialNumberArray.Add(digit);
                loopCounter++;
            }

            for (var i = 0; i < serialNumberArray.Count; i++)
            {
                var check = i + 1;
                if ((check % 2) == modCheck)
                {
                    serialNumberArray[i] = serialNumberArray[i] * 2;
                }
            }

            loopCounter = 0;
            var additiveResult = 0;
            var arrayItemValue = 0;
            var checkSum = 0;

            while (loopCounter < _serialNumber.Length)
            {
                arrayItemValue = serialNumberArray[loopCounter];
                if (arrayItemValue > 9)
                {
                    additiveResult = 1 + (arrayItemValue % 10);
                }
                else
                {
                    additiveResult = arrayItemValue;
                }
                checkSum = checkSum + additiveResult;
                loopCounter++;
            }

            var checkDigit = 0;
            if ((checkSum % 10) > 0)
            {
                checkDigit = 10 - (checkSum % 10);
            }
            return checkDigit;
        }

    }
}
