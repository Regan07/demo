using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Avalia.Urdal.DAL.CustomerPortalModels
{
    [Table("PortalUserLogin", Schema = "dbo")]
    public partial class PortalUserLogin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int Id { get; set; }
        public virtual string Name { get; set; }
        public virtual string UserName { get; set; }
        public virtual string Password { get; set; }
        public virtual string Phone { get; set; }
        public virtual string Email { get; set; }
        // public virtual string Tenants { get; set; }
        public virtual string DigitoolAuthToken { get; set; }
        public virtual bool IsActive { get; set; }
        public virtual DateTime? LastLoggedInAt { get; set; }
        // public virtual string CustomerIds { get; set; }
        public virtual string AvailableTenants { get; set; }
    }
}
