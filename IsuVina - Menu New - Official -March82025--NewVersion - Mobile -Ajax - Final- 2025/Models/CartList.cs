using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IsuVina.Models
{
    public class CartList
    {
         public int Id { get; set; }
        public string NameEn { get; set; }
        public DateTime ProductDate { get; set; }
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }

    }
}