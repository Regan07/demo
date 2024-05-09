using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class InvoiceUniWrapper
    {
    }

    public class InvoiceUniCustomerInfo
    {
        public int Type { get; set; }
        public string Customer_Number { get; set; }
        public string Customer_Name { get; set; }
        public string Address { get; set; }
        public string Address_2 { get; set; }
        public string Post_Code { get; set; }
        public string City { get; set; }
        public string Saldo_i_fjor { get; set; }
        public string Gironr { get; set; }
        public string Kredittdager { get; set; }
        public string Kjedenr { get; set; }
        public string Kategori { get; set; }
        public string øk_kategori { get; set; }
        public string Telefon { get; set; }
        public string Telefaks { get; set; }
        public string BLANK { get; set; }
        public string Omsetning_i_år { get; set; }
        public string Rabatt { get; set; }
        public string Telefaks_2 { get; set; }
        public string MVA_nummer { get; set; }
        public string Landkode { get; set; }
        public string Land { get; set; }
        public string Valutakode { get; set; }
    }

    public class InvoiceUniInvoiceInfo
    {
        public int Type { get; set; }
        public string Fakturanr { get; set; }
        public string Kundenr { get; set; }
        public int Status { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Totalsum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Innbet_sum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Kred_Tillegsfakt_sum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sum_moms { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Ant_purringer { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Selgernr { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sum_dekningsbidrag { get; set; }
        public string Navn { get; set; }
        public string Adresse { get; set; }
        public string Adresse_2 { get; set; }
        public string Postnr { get; set; }
        public string Poststed { get; set; }
        public string Referanse { get; set; }
        public string Innbet_dato { get; set; }
        public string Fakt_dato { get; set; }
        public string Forfalls_dato { get; set; }
        public string BLANK { get; set; }
        public string BLANK2 { get; set; }
        public string Rekvisisjon { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float Factoring { get; set; }
        public string Avtalegirostatus { get; set; }
        public string Prosjekt_dim1 { get; set; }
        public string Avdeling_dim2 { get; set; }
        public string Funksjon_Ansvar_dim3 { get; set; }
        public string Område_dim4 { get; set; }
    }

    public class InvoiceUniLine
    {
        public int Type { get; set; }
        public string Kundenr { get; set; }
        public string Varenr { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Antall { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Pris { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Rabatt { get; set; }
        public string kontonr { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal momskode { get; set; }
        public string Varetekst { get; set; }
        public string BLANK { get; set; }
        public string BLANK10 { get; set; }
        public string BLANK11 { get; set; }
        public string BLANK12 { get; set; }
        public string BLANK13 { get; set; }
        public string BLANK14 { get; set; }
        public string BLANK15 { get; set; }
        public string BLANK16 { get; set; }
        public string BLANK17 { get; set; }
        public string BLANK18 { get; set; }
        public string BLANK19 { get; set; }
        public string BLANK20 { get; set; }
        public string BLANK21 { get; set; }
        public string BLANK22 { get; set; }
        public string BLANK23 { get; set; }
        public string BLANKLAST { get; set; }
    }
}
