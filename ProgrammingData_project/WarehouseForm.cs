using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProgrammingData_project.Context;

namespace ProgrammingData_project
{
    public partial class WarehouseForm : Form
    {
        public WarehouseForm()
        {
            InitializeComponent();
            LoadWarehouses();
        }
        private void LoadWarehouses()
        {
            using (var context = new EnterpriseContext())
            {
                var warehouses = context.warehouse
                      .Select(w => new { w.WarehouseID, w.Name }) // Ensure WarehouseId is used
                      .ToList();

                listBoxWarehouse.DataSource = context.warehouse.ToList();
                listBoxWarehouse.DisplayMember = "Name";  // Show warehouse name
                listBoxWarehouse.ValueMember = "WarehouseID"; //store 
            }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            LoadWarehouses(); // Refresh data in listBox
            MessageBox.Show("Data Refreshed!", "Display");

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var context = new EnterpriseContext())
            {
                var warehouse = new Warehouse
                {
                    Name = txtName.Text,
                    Location = txtLocation.Text,
                    ResposiblePerson = txtResponsible.Text
                };

                context.warehouse.Add(warehouse);
                context.SaveChanges();
            }
            MessageBox.Show("Warehouse Added Successfully!", "Success");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (listBoxWarehouse.SelectedItem is Warehouse selectedWarehouse) {
                using (var context = new EnterpriseContext())
                {
                    var warehouse = context.warehouse.Find(selectedWarehouse.WarehouseID);
                    if (warehouse != null)
                    {
                        warehouse.Name = txtName.Text;
                        warehouse.Location = txtLocation.Text;
                        warehouse.ResposiblePerson = txtResponsible.Text;

                        context.SaveChanges();
                    }
                }
                MessageBox.Show("Warehouse Updated Successfully!", "Success");
            }
        }

        private void listBoxWarehouse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxWarehouse.SelectedIndex != -1) // Ensure something is selected
            {
                // Get the selected warehouse
                var selectedWarehouse = (Warehouse)listBoxWarehouse.SelectedItem;

                // Use data binding for better synchronization
                txtName.DataBindings.Clear();
                txtLocation.DataBindings.Clear();
                txtResponsible.DataBindings.Clear();

                txtName.DataBindings.Add("Text", selectedWarehouse, "Name");
                txtLocation.DataBindings.Add("Text", selectedWarehouse, "Location");
                txtResponsible.DataBindings.Add("Text", selectedWarehouse, "ResposiblePerson");
            }
        }
    }
}
