using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Helpers
{
    public static class InvoiceHelper
    {
        public static string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo)
        {
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            //if (customerAccNo == null)
            //{
            //    customerAccNo = string.Empty;
            //}
            //int customerAccLength = 6;
            //customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            //if (customerAccNo.Length > customerAccLength)
            //{
            //    customerAccNo = customerAccNo.Substring(0, customerAccLength);
            //}
            //int invoiceNumLength = 9;

            //invoiceNumber = invoiceNumber.PadRight(invoiceNumLength, '0');//11.4.2022 CHANGING THE KID NUMBER GENERATION WITH JUST 0s AS SUGGESTED BY KENT #14456
            //if (invoiceNumber.Length > invoiceNumLength)
            //{
            //    invoiceNumber = invoiceNumber.Substring(0, invoiceNumLength);
            //}
            //invoiceNumber = customerAccNo + invoiceNumber;//as informed by Vitali on 30.8.2021, task#11795

            invoiceNumber = invoiceNumber + "1";//as informed by Kent on 30.4.22
            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        public static string CreateInvoiceKIDNumberForTruckTech(string invoiceNumber, string customerAccNo)//ex: invoice=112600 , kid=9097200112600003, customeracc = 0972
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
