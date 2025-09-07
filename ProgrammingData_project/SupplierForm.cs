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
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
            LoadWarehouses();
            LoadSupplier();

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
        private void LoadSupplier()
        {
            using (var context = new EnterpriseContext())
            {
                listBoxSupplier.DataSource = context.Supplier.ToList();
                listBoxSupplier.DisplayMember = "Name";  // item name
                listBoxSupplier.ValueMember = "SupplierId";  // Store ItemID
            }

        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            LoadSupplier();
            MessageBox.Show("Data Refreshed!", "Display");

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var context = new EnterpriseContext())
            {

                var selectedWarehouseId = (int)cmbWarehouse.SelectedValue; // get warehouseID

                var supplier = new Supplier
                {
                    Name = textBox1.Text,
                    Phone = textBox2.Text,
                    Mobile = textBox3.Text,
                    Email = textBox4.Text,
                    Website = textBox5.Text,
                    fax = textBox6.Text,
                    SupplierWarehouses = new List<SupplierWarehouse>
                    {
                        new SupplierWarehouse {
                            WarehouseID = selectedWarehouseId
                        }
                    }


                };

                context.Supplier.Add(supplier);
                context.SaveChanges();
            }
            MessageBox.Show("Supplier Added Successfully!", "Success");




        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (listBoxSupplier.SelectedItem is Supplier selectedSupplier)
            {
                using (var context = new EnterpriseContext())
                {
                    var supplier = context.Supplier.Find(selectedSupplier.SupplierID);
                    if (supplier != null)
                    {
                        supplier.Name = textBox1.Text;
                        supplier.Phone = textBox2.Text;
                        supplier.Mobile = textBox3.Text;
                        supplier.Email = textBox4.Text;
                        supplier.Website = textBox5.Text;
                        supplier.fax = textBox6.Text;

                        context.SaveChanges();
                        MessageBox.Show("Supplier Updated Successfully!", "Success");

                        LoadSupplier(); // Refresh
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a supplier to update!", "Error");
            }

        }

        private void listBoxSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSupplier.SelectedIndex != -1) // Ensure something is selected
            {
                // Get the selected warehouse
                var selectedSupplier = (Supplier)listBoxSupplier.SelectedItem;

                // Use data binding for better synchronization
                textBox1.DataBindings.Clear();
                textBox2.DataBindings.Clear();
                textBox3.DataBindings.Clear();
                textBox4.DataBindings.Clear();
                textBox5.DataBindings.Clear();
                textBox6.DataBindings.Clear();


                textBox1.DataBindings.Add("Text", selectedSupplier, "Name");
                textBox2.DataBindings.Add("Text", selectedSupplier, "Phone");
                textBox3.DataBindings.Add("Text", selectedSupplier, "Mobile");
                textBox4.DataBindings.Add("Text", selectedSupplier, "Email");
                textBox5.DataBindings.Add("Text", selectedSupplier, "Website");
                textBox6.DataBindings.Add("Text", selectedSupplier, "fax");

            }

        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();
            LoadSupplier();
        }
    }
}
