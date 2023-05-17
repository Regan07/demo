using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Avalia.Urdal.API.Services
{
    public class OpenCallbackServices : IOpenCallbackServices
    {
        public List<OrderProduct> ConstructOrderProducts(string productsHtml)
        {
            List<OrderProduct> products = new List<OrderProduct>();
            HtmlDocument htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(productsHtml);
            var rows = htmlDoc.DocumentNode.SelectNodes("//table//tr");

            var lastRowIndex = rows.Count - 1;
            var lastInvoiceRowIndex = lastRowIndex - 1;

            for (int j = 0; j < rows.Count; j++)
            {
                OrderProduct product = new OrderProduct();
                if (j == 0 || j == lastRowIndex) continue; // Skipping the header section and total row!
                var row = rows[j];
                var cells = row.SelectNodes("td");
                if (j == lastInvoiceRowIndex && cells != null && cells.Count <= 2) // Frakt row, adding cells.Count <= 2 since that row will only have 2 columns(it uses colspan)
                {
                    for (int i = 0; i < cells.Count; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                product.Product_Text = cells[i].InnerText;
                                break;
                            case 1:
                                string totalPrice = cells[i].InnerText;
                                product.Price = removeCharactersFromString(totalPrice);
                                break;
                        }
                        product.Qty = 1;
                    }
                    products.Add(product);
                }
                else
                {
                    if (cells != null)
                    {
                        for (int i = 0; i < cells.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    product.Product_Text = cells[i].InnerText;
                                    break;
                                case 1:
                                    string totalQty = cells[i].InnerText;
                                    product.Qty = removeCharactersFromString(totalQty);
                                    break;
                                case 2:
                                    string totalPrice = cells[i].InnerText;
                                    product.Price = removeCharactersFromString(totalPrice);
                                    break;
                            }
                        }
                        products.Add(product);
                    }
                }
            }
            return products;
        }

        private decimal removeCharactersFromString(string value)
        {
            string priceNumberOnly = Regex.Replace(value, "[^0-9.,+-]", "");
            priceNumberOnly = Regex.Replace(priceNumberOnly, "[,]", ".");
            priceNumberOnly = Regex.Replace(priceNumberOnly, "[.-]", "");
            decimal formattedPrice = CommonHelper.ParseStringToDecimal(priceNumberOnly);
            return formattedPrice;
        }
    }
}
