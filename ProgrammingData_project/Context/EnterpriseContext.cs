using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProgrammingData_project.Context
{
    public class EnterpriseContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
              => optionsBuilder.UseSqlServer("Data Source=DESKTOP-DL3M71H;Initial Catalog = WarehouseDB; Integrated Security = true;");

        //here i will get role of DbSet<T>
        /// to enable lazy loading by add DbSet<T> for each table in your model
        /// each one provide number of core services to each table like create, read, update, and delete (CRUD).

        public virtual DbSet<Warehouse> warehouse{ get; set; }
        public virtual DbSet<Item> item { get; set; }
        public virtual DbSet<Supplier> Supplier { get; set; }

        public virtual DbSet<SupplierWarehouse> SupplierWarehouses { get; set; }
        public virtual DbSet<Customer> customer { get; set; }
        public virtual DbSet<SupplyOrder> supplyOrder { get; set; }
        public virtual DbSet<SupplyOrderItem> SupplyOrderItems { get; set; }
        public virtual DbSet<ReleaseOrder> ReleaseOrder { get; set; }
        public virtual DbSet<ReleaseOrderItem> releaseOrdeItems { get; set; }
        public virtual DbSet<StockTransfer> StockTransfer { get; set; }
        public virtual DbSet<StockTransferItem> StockTransferItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)// method (FluentApi) to configure entity relationships
        {
            modelBuilder.Entity<Item>()
                        .HasOne(i => i.warehouse)  // Item has one Warehouse
                        .WithMany(w => w.Items)    // Warehouse has many Items
                        .HasForeignKey(i => i.WarehouseID)  // FK should be WarehouseId
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SupplierWarehouse>()
                        .HasKey(sw => new { sw.SupplierID, sw.WarehouseID });

            modelBuilder.Entity<SupplierWarehouse>()
                .HasOne(sw => sw.Supplier)
                .WithMany(s => s.SupplierWarehouses)
                .HasForeignKey(sw => sw.SupplierID);

            modelBuilder.Entity<SupplierWarehouse>()
                .HasOne(sw => sw.warehouse)
                .WithMany(w => w.SupplierWarehouses)
                .HasForeignKey(sw => sw.WarehouseID);


            modelBuilder.Entity<SupplyOrder>()
                        .HasOne(so => so.supplier)         // Each SupplyOrder has 1 Supplier
                         .WithMany(s => s.SupplyOrders)     // Each Supplier has many SupplyOrders
                         .HasForeignKey(so => so.SupplierId) // FK column in SupplyOrder table
                         .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete

            modelBuilder.Entity<SupplyOrder>()
                .HasOne(so => so.warehouse)         // Each SupplyOrder has 1 Warehouse
                .WithMany(w => w.SupplyOrders)      // Each Warehouse has many SupplyOrders
                .HasForeignKey(so => so.WarehouseId) // FK column in SupplyOrder table
                .OnDelete(DeleteBehavior.Restrict);  // Prevent cascading delete
 //-----------------------------------------------------------------------------------------------------
          
//---------------------------------------------------------------------------------------------------------

            modelBuilder.Entity<SupplyOrderItem>()
                .HasOne(soi => soi.supplyOrder)  // Each SupplyOrderItem belongs to one SupplyOrder
                .WithMany(so => so.supplyOrderItems)  // A SupplyOrder has many SupplyOrderItems
                .HasForeignKey(soi => soi.SupplyOrderId);  // FK in SupplyOrderItem

            modelBuilder.Entity<SupplyOrderItem>()
                .HasOne(soi => soi.Item)  // Each SupplyOrderItem belongs to one Item
                .WithMany(i => i.supplyOrderItems)  // An Item can be in many SupplyOrderItems
                .HasForeignKey(soi => soi.ItemId);  // FK in SupplyOrderItem
 //-----------------------------------------------------------------------------------------------------------

            modelBuilder.Entity<ReleaseOrder>()
               .HasOne(so => so.supplier) // relation with entity
               .WithMany(s => s.ReleaseOrders)
               .HasForeignKey(soi => soi.SupplierId);

            modelBuilder.Entity<ReleaseOrderItem>()
                .HasOne(so => so.releaseOrder)//entity
                .WithMany(i => i.releaseOrderItems) // relation in this entity according it 
                .HasForeignKey(soi => soi.ReleaseOrderID)// take fk from entity
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReleaseOrderItem>()
                .HasOne(so => so.Item)//entity
                .WithMany(i => i.releaseOrderItems) // relation in this entity according it 
                .HasForeignKey(soi => soi.ItemId)// take fk from entity
                .OnDelete(DeleteBehavior.Restrict);

            //------------------------------------------------------------------------------------------------------

            modelBuilder.Entity<StockTransfer>()
                .HasOne(st => st.fromWarehouse)
                .WithMany(w => w.StockTransfersFrom)
                .HasForeignKey(st => st.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete issues

            modelBuilder.Entity<StockTransfer>()
                .HasOne(st => st.toWarehouse)
                .WithMany(w => w.StockTransfersTo)
                .HasForeignKey(st => st.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
            //----------------------------------------------------------------------------------------------------------

            modelBuilder.Entity<StockTransferItem>()
                .HasOne(s => s.StockTransfer)
                .WithMany(si => si.StockTransferItems)
                .HasForeignKey(w => w.StockTransferId);

            modelBuilder.Entity<StockTransferItem>()
               .HasOne(s => s.Item)
               .WithMany(si => si.StockTransferItems)
               .HasForeignKey(w => w.ItemId);


        }


    }
}
