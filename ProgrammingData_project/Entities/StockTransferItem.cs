using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class StockTransferItem
    {
        public int StockTransferItemId { get; set; } //pk
        public int Quantity { get; set; }
        public DateTime ProductionDate { get; set; }
        public DateTime ExpireDate { get; set; }

        public int StockTransferId { get; set; } // fk to StockTransfer
        public virtual StockTransfer StockTransfer { get; set; }


        public int ItemId { get; set; }// fk to item
        public virtual Item Item { get; set; }


    }
}
