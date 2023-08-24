using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Avalia.Urdal.DAL.CustomerPortalModels
{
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
        public virtual string Tenants { get; set; }
        public virtual string DigitoolAuthToken { get; set; }
        public virtual bool IsActive { get; set; }
    }
}
