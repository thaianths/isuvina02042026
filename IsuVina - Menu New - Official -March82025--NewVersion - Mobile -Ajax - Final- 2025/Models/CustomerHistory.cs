using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IsuVina.Models
{
    public class CustomerHistory
    {
        public int? userId { get; set; }
        public string user { get; set; }
        public string product { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int Quantity { get; set; }
    }
}