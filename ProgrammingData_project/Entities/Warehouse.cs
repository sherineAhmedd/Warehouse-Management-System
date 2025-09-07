using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class Warehouse
    {
        public int WarehouseID { get; set; }
        public String Name { get; set; }
        public String Location { get; set; }
        public String ResposiblePerson { get; set; }

        public virtual ICollection<Item> Items { get; set; }
        public virtual ICollection<SupplierWarehouse> SupplierWarehouses { get; set; }

        public virtual ICollection<SupplyOrder> SupplyOrders{ get; set; }
        public virtual ICollection<ReleaseOrder> ReleaseOrders { get; set; }
        public virtual ICollection<StockTransfer> StockTransfersFrom { get; set; }
        public virtual ICollection<StockTransfer> StockTransfersTo { get; set; }
        public virtual ICollection<Customer> customers { get; set; }

      


    }
}
