namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Appointment_Services
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int appointment_id { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int service_id { get; set; }

        public int technician_id { get; set; }

        public decimal price_at_booking { get; set; }

        public virtual Appointment Appointment { get; set; }

        public virtual Service Service { get; set; }

        [ForeignKey("technician_id")]
        public virtual User Technician { get; set; }
    }
}