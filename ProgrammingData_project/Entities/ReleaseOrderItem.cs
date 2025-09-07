using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class ReleaseOrderItem
    {
        public int ReleaseOrderItemId { get; set; }//pk
        public int Quantity { get; set; }
        public DateTime ProductionDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public int ReleaseOrderID { get; set; } // explicit fk for supplyOrder 
        public virtual ReleaseOrder releaseOrder { get; set; }

        public int ItemId { get; set; } // explicit Fk for Item to get 1 item
        public virtual Item Item { get; set; }
    }
}
