using Avalia.Urdal.DTO;
using Avalia.Urdal.Extensions;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Net;

namespace Avalia.Urdal.BLL.Models
{
    public class StralforsWrapper
    {

    }

    public class StralforsAuthTokenResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
    }

    public class StralforsErrorResponse
    {
        public string message { get; set; }
        public StralforsErrorCompositeFault compositeFault { get; set; }
    }

    public class StralforsErrorCompositeFault
    {
        public List<StralforsErrorParamValues> faults { get; set; }
    }

    public class StralforsErrorParamValues
    {
        public List<StralforsErrorParamValue> paramValues { get; set; }
    }

    public class StralforsErrorParamValue
    {
        public string param { get; set; }
        public string value { get; set; }
    }

    public class StralforsResponse
    {
        public bool Status { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string Text { get; set; }
    }

    public class StralforsValidationErrorList
    {
        public bool Disabled { get; set; }
        public List<string> Messages { get; set; }
    }

    public class StralforsValidationRequest
    {
        public int? Type { get; set; }
        public bool? IsEInvoice { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
