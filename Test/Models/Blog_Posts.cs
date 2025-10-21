namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Blog_Posts
    {
        public int id { get; set; }

        [Required]
        [StringLength(255)]
        public string title { get; set; }

        [Required]
        public string content { get; set; }

        [Required]
        [StringLength(255)]
        public string slug { get; set; }

        public int author_id { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public int? updated_by_user_id { get; set; }

        [ForeignKey("author_id")]
        public virtual User Author { get; set; }

        [ForeignKey("updated_by_user_id")]
        public virtual User UpdatedByUser { get; set; }
    }
}