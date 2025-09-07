using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class SupplierWarehouse
    {
        public int SupplierID { get; set; }
        public Supplier Supplier { get; set; }

        public int WarehouseID { get; set; }
        public Warehouse warehouse { get; set; }
    }
}
