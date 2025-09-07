using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class ReleaseOrder
    {
        public int ReleaseOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public int SupplierId { get; set; }  //  Explicit Foreign Key
        public int WarehouseId { get; set; }  //  Explicit Foreign Key

       
        public virtual Warehouse warehouse { get; set; }//1 to m relation
        public virtual Supplier supplier { get; set; }

        public virtual ICollection<ReleaseOrderItem> releaseOrderItems { get; set; }
    }
}
