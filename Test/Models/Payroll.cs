namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Payroll")]
    public partial class Payroll
    {
        public int id { get; set; }

        public int user_id { get; set; }

        [Required]
        [StringLength(7)]
        public string period { get; set; }

        public decimal total_hours_worked { get; set; }

        public decimal hourly_rate_snapshot { get; set; }

        public decimal tips_total { get; set; }

        public decimal final_salary { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public DateTime created_at { get; set; }

        public int? created_by_user_id { get; set; }

        public DateTime updated_at { get; set; }

        public int? updated_by_user_id { get; set; }

        public DateTime? payment_date { get; set; }

        public int? payment_processed_by_user_id { get; set; }

        [ForeignKey("user_id")]
        public virtual User Employee { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        [ForeignKey("payment_processed_by_user_id")]
        public virtual User PaymentProcessedByUser { get; set; }
    }
}