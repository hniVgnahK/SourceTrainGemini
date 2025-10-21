namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Feedback_Technicians
    {
        public int id { get; set; }

        public int feedback_id { get; set; }

        public int technician_id { get; set; }

        public int? rating_staff { get; set; }

        public string comment_staff { get; set; }

        public virtual Feedback Feedback { get; set; }

        [ForeignKey("technician_id")]
        public virtual User Technician { get; set; }
    }
}