// using System;
// using System.ComponentModel.DataAnnotations.Schema;
// using System.Xml;
// namespace api.Models
// {
//     public class Stock
//     {
//         public int Id { get; set; }
//         public string Symbol { get; set; } = string.Empty;
//         public string CompanyName { get; set; } =string.Empty;
//         [Column(TypeName = "decimal18,2)")]
//         public decimal Purchase { get; set; }
//           [Column(TypeName = "decimal18,2)")]

//    public decimal LastDiv { get; set; }

//    public string Industry { get; set; } = string.Empty;
//    public int MarketCap { get; set; }

//    public List<Comment> Comments { get; set; } = new List<Comment>
//    //     public decimal Price { get; set; }
//     //    public DateTime Date { get; set; }
//     }
// }






using System;
using System.Collections.Generic; // 1. Added for List<T>
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public class Stock
    {
        public int Id { get; set; }
        
        public string Symbol { get; set; } = string.Empty;
        
        public string CompanyName { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(18,2)")] // 2. Fixed the SQL syntax typo
        public decimal Purchase { get; set; }
        
        [Column(TypeName = "decimal(18,2)")] // 2. Fixed the SQL syntax typo
        public decimal LastDiv { get; set; }

        public string Industry { get; set; } = string.Empty;
        
        // 3. Changed to long to prevent database overflow for massive numbers
        public long MarketCap { get; set; } 

        // 4. Fixed the missing semicolon and initialized properly
        public List<Comment> Comments { get; set; } = new List<Comment>(); 
    }
}