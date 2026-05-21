using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storage
{
    public  class Item
    {
        public long Article { get; set; } 
        public string Name { get; set; } = string.Empty;
        public long?  Amount { get; set; }
        public long? CompanyId { get; set; }     
    }
}
