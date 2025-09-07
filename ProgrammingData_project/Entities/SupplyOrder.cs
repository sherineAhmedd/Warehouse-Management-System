using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class SupplyOrder
    {
        public int SupplyOrderID { get; set; } //pk
        public DateTime OrderDate { get; set; }
        public int SupplierId { get; set; }  //  Explicit Foreign Key
        public int WarehouseId { get; set; }  //  Explicit Foreign Key

        //Should take fk from warehouse , supplier tp provide someone take item expired so should store it in stock

        public virtual Warehouse warehouse { get; set; }//1 to m relation
        public virtual Supplier supplier { get; set; }
        public virtual ICollection<SupplyOrderItem> supplyOrderItems { get; set; }


    }
}
