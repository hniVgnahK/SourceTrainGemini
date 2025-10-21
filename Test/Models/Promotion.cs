namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Promotion
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Promotion()
        {
            Invoices = new HashSet<Invoice>();
        }

        public int id { get; set; }

        [Required]
        [StringLength(100)]
        public string name { get; set; }

        public string description { get; set; }

        [Required]
        [StringLength(50)]
        public string promotion_type { get; set; }

        [Required]
        [StringLength(50)]
        public string discount_type { get; set; }

        public decimal discount_value { get; set; }

        [StringLength(50)]
        public string voucher_code { get; set; }

        public int? membership_tier_id { get; set; }

        public int? applicable_service_id { get; set; }

        public int? applicable_combo_id { get; set; }

        public DateTime start_date { get; set; }

        public DateTime end_date { get; set; }

        public bool is_active { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("applicable_combo_id")]
        public virtual Combo Combo { get; set; }

        [ForeignKey("membership_tier_id")]
        public virtual Membership_Tiers Membership_Tiers { get; set; }

        [ForeignKey("applicable_service_id")]
        public virtual Service Service { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Invoice> Invoices { get; set; }
    }
}