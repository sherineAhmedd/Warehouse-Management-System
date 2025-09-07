using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class Item
    {
        public int ItemId { get; set; }
        public String Name { get; set; }
        public decimal? MeasurementUnit { get; set; }

        public int WarehouseID;
        public virtual Warehouse warehouse { get; set; }
        public virtual ICollection<SupplyOrderItem> supplyOrderItems { get; set; }
        public virtual ICollection<ReleaseOrderItem> releaseOrderItems { get; set; }

        public virtual ICollection<StockTransferItem> StockTransferItems { get; set; }
    }
}
