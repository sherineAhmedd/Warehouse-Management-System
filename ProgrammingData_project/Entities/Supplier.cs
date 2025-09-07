using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class Supplier
    {
        public int SupplierID { get; set; }
        public String Name { get; set; }
        public String Mobile { get; set; }
        public String Phone { get; set; }
        public String Email { get; set; }

        public String Website { get; set; }
        public String fax { get; set; }

        public virtual ICollection<SupplierWarehouse> SupplierWarehouses { get; set; }
        public virtual ICollection<SupplyOrder> SupplyOrders { get; set; }
        public virtual ICollection<ReleaseOrder> ReleaseOrders { get; set; }
        public virtual ICollection<StockTransfer> StockOrders{ get; set; }

    }
}
