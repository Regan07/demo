using System;
using System.ComponentModel.DataAnnotations;

namespace Avalia.Urdal.DTO;

public class ApiTokenRequest
{
    [Required]
    public string ClientId { get; set; }
    
    [Required]
    public string ClientSecret { get; set; }
    
    public string Scope { get; set; } // Optional: specific permissions
}

public class ApiTokenResponse
{
    public string AccessToken { get; set; }
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresIn { get; set; }
    public string Scope { get; set; }
}
