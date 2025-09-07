using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingData_project
{
    public class Customer
    {

        public int CustomerID { get; set; }
        public String Name { get; set; }
        public String Mobile { get; set; }
        public String Phone { get; set; }
        public String Email { get; set; }

        public String Website { get; set; }
        public String fax { get; set; }
        public int WarehouseID { get; set; } // Foreign Key

        public virtual Warehouse warehouse { get; set; }


    }
}
