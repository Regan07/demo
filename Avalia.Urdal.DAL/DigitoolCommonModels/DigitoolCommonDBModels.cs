
namespace Avalia.Urdal.DAL.DigitoolCommonModels
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;

    /// <summary>
    /// A class which represents the PeppolOffline table.
    /// </summary>
    [Table("PeppolOffline", Schema = "dbo")]
    public partial class PeppolOffline
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int Id { get; set; }

        [MaxLength(50)]
        public virtual string OrganizationNumber { get; set; }

        [MaxLength(500)]
        public virtual string OrganizationName { get; set; }

        public virtual DateTime LastUpdated { get; set; }
    }
}