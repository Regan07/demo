using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public interface IStralforsAPIConfiguration
    {
        string Username { get; set; }
        string Password { get; set; }
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string Scope { get; set; }
        string ActionId { get; set; }
        string CertificatePFXPath { get; set; }
        string CertificatePFXPassword { get; set; }
        bool isTest { get; set; }
        string SwiftCode { get; set; }
    }

    public class StralforsAPIConfiguration : IStralforsAPIConfiguration
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string Scope { get; set; }
        public string ActionId { get; set; }
        public string CertificatePFXPath { get; set; }
        public string CertificatePFXPassword { get; set; }
        public bool isTest { get; set; }
        public string SwiftCode { get; set; }
    }
}
