namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Invoice_Tip_Distribution
    {
        public int id { get; set; }

        public int invoice_id { get; set; }

        public int technician_id { get; set; }

        public decimal amount { get; set; }

        public virtual Invoice Invoice { get; set; }

        [ForeignKey("technician_id")]
        public virtual User Technician { get; set; }
    }
}