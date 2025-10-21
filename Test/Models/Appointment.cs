namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Appointment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Appointment()
        {
            Appointment_Combos = new HashSet<Appointment_Combos>();
            Appointment_Services = new HashSet<Appointment_Services>();
            Feedbacks = new HashSet<Feedback>();
            Invoices = new HashSet<Invoice>();
        }

        public int id { get; set; }

        public int customer_id { get; set; }

        public DateTime start_time { get; set; }

        public DateTime end_time { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public string notes { get; set; }

        public DateTime? actual_check_in_time { get; set; }

        public DateTime? actual_check_out_time { get; set; }

        public bool deposit_required { get; set; }

        public decimal? deposit_amount { get; set; }

        [StringLength(50)]
        public string deposit_status { get; set; }

        public DateTime? refund_date { get; set; }

        public int? refund_processed_by_user_id { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        // --- Navigation Properties đã sửa ---
        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("customer_id")]
        public virtual Customer Customer { get; set; }

        [ForeignKey("refund_processed_by_user_id")]
        public virtual User RefundProcessedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        // --- Collections ---
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Appointment_Combos> Appointment_Combos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Appointment_Services> Appointment_Services { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Feedback> Feedbacks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Invoice> Invoices { get; set; }
    }
}