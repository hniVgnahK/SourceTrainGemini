namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Customer
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Customer()
        {
            Appointments = new HashSet<Appointment>();
            Feedbacks = new HashSet<Feedback>();
        }

        public int id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string full_name { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string phone_number { get; set; }

        [StringLength(100)]
        public string email { get; set; }

        public string notes { get; set; }

        public int? membership_tier_id { get; set; }

        public decimal total_spend { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        [ForeignKey("membership_tier_id")]
        public virtual Membership_Tiers Membership_Tiers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Appointment> Appointments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Feedback> Feedbacks { get; set; }
    }
}