// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using api.Data; 
// namespace api.Dtos.Stock
// {
//     public class StockDto
//     {
//          public int Id { get; set; }
        
//         public string Symbol { get; set; } = string.Empty;
        
//         public string CompanyName { get; set; } = string.Empty;
        
//         public decimal Purchase { get; set; }
        
//         public decimal LastDiv { get; set; }
        
//         public string Industry {get; set;} = string.Empty;

//         public long MarketCap {get; set;}

             
//     }
// }



using System;
using System.Collections.Generic;
using api.Dtos.Comment;

namespace api.Dtos.Stock
{
    public class StockDto
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public decimal Purchase { get; set; }
        public decimal LastDiv { get; set; }
        public string Industry { get; set; } = string.Empty;
        public long MarketCap { get; set; }
        
        // 🛠️ ADD THIS PROPERTY HERE:
        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
    }
}