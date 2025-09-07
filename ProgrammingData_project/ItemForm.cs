using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ProgrammingData_project.Context;

namespace ProgrammingData_project
{
    public partial class ItemForm : Form
    {
        public ItemForm()
        {
            InitializeComponent();
            LoadItems();

        }
        private void LoadWarehouses()
        {
            using (var context = new EnterpriseContext())
            {
                var warehouses = context.warehouse
                    .Select(w => new { w.WarehouseID, w.Name })
                    .ToList();

                cmbWarehouse.DataSource = warehouses;
                cmbWarehouse.DisplayMember = "Name";  // Show Warehouse Name
                cmbWarehouse.ValueMember = "WarehouseId";  // Store WarehouseID
            }
        }
        private void LoadItems()
        {
            using (var context = new EnterpriseContext())
            {
                listBoxItem.DataSource = context.item.ToList();
                listBoxItem.DisplayMember = "Name";  // item name
                listBoxItem.ValueMember = "ItemId";  // Store ItemID
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var context = new EnterpriseContext())
            {

                var selectedWarehouseId = (int)cmbWarehouse.SelectedValue; // get warehouseID

                var item = new Item
                {
                    Name = txtItemName.Text,
                    MeasurementUnit = Convert.ToDecimal(txtMeasurment.Text),
                    WarehouseID = selectedWarehouseId,

                };

                context.item.Add(item);
                context.SaveChanges();
            }
            MessageBox.Show("Items Added Successfully!", "Success");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (listBoxItem.SelectedItem is Item selectedItem)
            {
                using (var context = new EnterpriseContext())
                {
                    var item = context.item.Find(selectedItem.ItemId);
                    if (item != null)
                    {
                        item.Name = txtItemName.Text;
                        item.MeasurementUnit = Convert.ToDecimal(txtMeasurment.Text);

                        context.SaveChanges();
                    }
                }
                MessageBox.Show("Warehouse Updated Successfully!", "Success");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            LoadItems(); // Refresh data in listBox
            MessageBox.Show("Data Refreshed!", "Display");

        }

        private void listBoxItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxItem.SelectedIndex != -1) // Ensure something is selected
            {
                // Get the selected warehouse
                var selectedItem = (Item)listBoxItem.SelectedItem;

                // Use data binding for better synchronization
                txtItemName.DataBindings.Clear();
                txtMeasurment.DataBindings.Clear();


                txtItemName.DataBindings.Add("Text", selectedItem, "Name");
                txtMeasurment.DataBindings.Add("Text", selectedItem, "MeasurementUnit");

            }
        }

        private void ItemForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();
        }
    }
}
