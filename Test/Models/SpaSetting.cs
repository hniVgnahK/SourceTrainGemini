namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SpaSetting
    {
        [Key]
        [StringLength(100)]
        public string setting_key { get; set; }

        [Required]
        [StringLength(255)]
        public string display_name { get; set; }

        [Required]
        [StringLength(255)]
        public string setting_value { get; set; }

        public string description { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }
    }
}