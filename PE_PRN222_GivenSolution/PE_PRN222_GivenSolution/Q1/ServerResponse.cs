using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1
{
    public class ServerResponse
    {
        public bool BookExists { get; set; }
        public List<BorrowerRecord> BorrowerRecords { get; set; }

        // Nếu BookExists -> False -> ID các em nhập ko tồn tại sách

        // Nếu BookExists -> True -> List Borrower -> Nó có data ko -> Null
        //                              ->   List Borrower -> Nó có data ko -> Có value
    }
}
        