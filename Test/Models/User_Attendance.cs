namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class User_Attendance
    {
        public int id { get; set; }

        public int user_id { get; set; }

        [Column(TypeName = "date")]
        public DateTime attendance_date { get; set; }

        public TimeSpan? clock_in_time { get; set; }

        public TimeSpan? clock_out_time { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? created_by_user_id { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("user_id")]
        public virtual User Employee { get; set; }

        [ForeignKey("created_by_user_id")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }
    }
}