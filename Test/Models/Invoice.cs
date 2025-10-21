namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Invoice
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Invoice()
        {
            Invoice_Tip_Distribution = new HashSet<Invoice_Tip_Distribution>();
        }

        public int id { get; set; }

        public int appointment_id { get; set; }

        public decimal subtotal { get; set; }

        public decimal discount_amount { get; set; }

        public int? applied_promotion_id { get; set; }

        public decimal? deposit_applied_amount { get; set; }

        public decimal total_amount { get; set; }

        public decimal? tip_amount { get; set; }

        [StringLength(50)]
        public string payment_method { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public virtual Appointment Appointment { get; set; }

        [ForeignKey("applied_promotion_id")]
        public virtual Promotion Promotion { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Invoice_Tip_Distribution> Invoice_Tip_Distribution { get; set; }
    }
}