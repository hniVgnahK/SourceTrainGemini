namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Feedback
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Feedback()
        {
            Feedback_Technicians = new HashSet<Feedback_Technicians>();
        }

        public int id { get; set; }

        public int appointment_id { get; set; }

        public int customer_id { get; set; }

        public int? rating_spa { get; set; }

        public string comment_spa { get; set; }

        public DateTime created_at { get; set; }

        public virtual Appointment Appointment { get; set; }

        public virtual Customer Customer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Feedback_Technicians> Feedback_Technicians { get; set; }
    }
}
