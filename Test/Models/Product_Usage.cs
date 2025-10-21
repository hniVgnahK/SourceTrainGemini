namespace Test.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Product_Usage
    {
        public int id { get; set; }

        public int product_id { get; set; }

        public int service_id { get; set; }

        public int quantity_used { get; set; }

        public virtual Product Product { get; set; }

        public virtual Service Service { get; set; }
    }
}
