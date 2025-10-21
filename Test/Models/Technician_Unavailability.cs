namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Technician_Unavailability
    {
        public int id { get; set; }

        public int technician_id { get; set; }

        public DateTime start_time { get; set; }

        public DateTime end_time { get; set; }

        [StringLength(255)]
        public string reason { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("technician_id")]
        public virtual User Technician { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }
    }
}