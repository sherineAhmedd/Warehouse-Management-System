using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class StockTransfer
    {
        public int StockTransferId { get; set; }//pk
        public DateTime TransferDate { get; set; }

        [ForeignKey("fromWarehouse")]
        public int FromWarehouseId { get; set; }
        public virtual Warehouse fromWarehouse { get; set; }


        [ForeignKey("toWarehouse")]
        public int ToWarehouseId { get; set; }
        public virtual Warehouse toWarehouse { get; set; }

        public int SupplierId { get; set; }
        public virtual Supplier supplier { get; set; }

        public virtual ICollection<StockTransferItem> StockTransferItems { get; set; }



    }
}
