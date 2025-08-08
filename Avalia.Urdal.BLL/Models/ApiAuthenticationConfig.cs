using System;

namespace Avalia.Urdal.BLL.Models;

public class ApiAuthenticationConfig
{
    public SystemUserConfig SystemUser { get; set; }
}

public class SystemUserConfig
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Initial { get; set; }
}
