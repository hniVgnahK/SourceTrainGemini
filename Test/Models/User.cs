namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class User
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public User()
        {
            // --- S?a l?i tên các Collection cho rõ ràng ---
            ServicesAsTechnician = new HashSet<Appointment_Services>();
            CreatedAppointments = new HashSet<Appointment>();
            ProcessedRefundAppointments = new HashSet<Appointment>();
            UpdatedAppointments = new HashSet<Appointment>();
            AuthoredBlogPosts = new HashSet<Blog_Posts>();
            UpdatedBlogPosts = new HashSet<Blog_Posts>();
            CreatedCombos = new HashSet<Combo>();
            UpdatedCombos = new HashSet<Combo>();
            CreatedCustomers = new HashSet<Customer>();
            UpdatedCustomers = new HashSet<Customer>();
            FeedbacksForTechnician = new HashSet<Feedback_Technicians>();
            TipDistributionsForTechnician = new HashSet<Invoice_Tip_Distribution>();
            CreatedInvoices = new HashSet<Invoice>();
            UpdatedInvoices = new HashSet<Invoice>();
            CreatedMembershipTiers = new HashSet<Membership_Tiers>();
            UpdatedMembershipTiers = new HashSet<Membership_Tiers>();
            PayrollsForEmployee = new HashSet<Payroll>();
            CreatedPayrolls = new HashSet<Payroll>();
            UpdatedPayrolls = new HashSet<Payroll>();
            ProcessedPaymentPayrolls = new HashSet<Payroll>();
            CreatedProducts = new HashSet<Product>();
            UpdatedProducts = new HashSet<Product>();
            CreatedPromotions = new HashSet<Promotion>();
            UpdatedPromotions = new HashSet<Promotion>();
            CreatedServices = new HashSet<Service>();
            UpdatedServices = new HashSet<Service>();
            UpdatedSpaSettings = new HashSet<SpaSetting>();
            SkillsAsTechnician = new HashSet<Technician_Skills>();
            UnavailabilitiesAsTechnician = new HashSet<Technician_Unavailability>();
            CreatedUnavailabilities = new HashSet<Technician_Unavailability>();
            UpdatedUnavailabilities = new HashSet<Technician_Unavailability>();
            AttendancesForEmployee = new HashSet<User_Attendance>();
            CreatedAttendances = new HashSet<User_Attendance>();
            UpdatedAttendances = new HashSet<User_Attendance>();
            CreatedUsers = new HashSet<User>();
            UpdatedUsers = new HashSet<User>();
        }

        public int id { get; set; }

        [Required]
        [StringLength(100)]
        public string full_name { get; set; }

        [Required]
        [StringLength(50)]
        public string role { get; set; }

        [Required]
        [StringLength(50)]
        public string username { get; set; }

        [Required]
        [StringLength(255)]
        public string password_hash { get; set; }

        public decimal hourly_rate { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [System.ComponentModel.DefaultValue(true)]
        public bool is_active { get; set; } = true;

        // --- Navigation Properties ---
        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }

        // --- Collections ?ã s?a (v?i InverseProperty) ---
        [InverseProperty("Technician")]
        public virtual ICollection<Appointment_Services> ServicesAsTechnician { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Appointment> CreatedAppointments { get; set; }

        [InverseProperty("RefundProcessedByUser")]
        public virtual ICollection<Appointment> ProcessedRefundAppointments { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Appointment> UpdatedAppointments { get; set; }

        [InverseProperty("Author")]
        public virtual ICollection<Blog_Posts> AuthoredBlogPosts { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Blog_Posts> UpdatedBlogPosts { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Combo> CreatedCombos { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Combo> UpdatedCombos { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Customer> CreatedCustomers { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Customer> UpdatedCustomers { get; set; }

        [InverseProperty("Technician")]
        public virtual ICollection<Feedback_Technicians> FeedbacksForTechnician { get; set; }

        [InverseProperty("Technician")]
        public virtual ICollection<Invoice_Tip_Distribution> TipDistributionsForTechnician { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Invoice> CreatedInvoices { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Invoice> UpdatedInvoices { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Membership_Tiers> CreatedMembershipTiers { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Membership_Tiers> UpdatedMembershipTiers { get; set; }

        [InverseProperty("Employee")]
        public virtual ICollection<Payroll> PayrollsForEmployee { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Payroll> CreatedPayrolls { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Payroll> UpdatedPayrolls { get; set; }

        [InverseProperty("PaymentProcessedByUser")]
        public virtual ICollection<Payroll> ProcessedPaymentPayrolls { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Product> CreatedProducts { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Product> UpdatedProducts { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Promotion> CreatedPromotions { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Promotion> UpdatedPromotions { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Service> CreatedServices { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Service> UpdatedServices { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<SpaSetting> UpdatedSpaSettings { get; set; }

        [InverseProperty("Technician")]
        public virtual ICollection<Technician_Skills> SkillsAsTechnician { get; set; }

        [InverseProperty("Technician")]
        public virtual ICollection<Technician_Unavailability> UnavailabilitiesAsTechnician { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<Technician_Unavailability> CreatedUnavailabilities { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<Technician_Unavailability> UpdatedUnavailabilities { get; set; }

        [InverseProperty("Employee")]
        public virtual ICollection<User_Attendance> AttendancesForEmployee { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<User_Attendance> CreatedAttendances { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<User_Attendance> UpdatedAttendances { get; set; }

        [InverseProperty("CreatedByUser")]
        public virtual ICollection<User> CreatedUsers { get; set; }

        [InverseProperty("UpdatedByUser")]
        public virtual ICollection<User> UpdatedUsers { get; set; }
    }
}