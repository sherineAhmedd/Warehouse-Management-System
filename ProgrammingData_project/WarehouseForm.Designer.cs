namespace ProgrammingData_project
{
    partial class WarehouseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxWarehouse = new ListBox();
            btnDisplay = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label1 = new Label();
            txtId = new TextBox();
            label2 = new Label();
            txtName = new TextBox();
            label3 = new Label();
            txtLocation = new TextBox();
            label4 = new Label();
            txtResponsible = new TextBox();
            SuspendLayout();
            // 
            // listBoxWarehouse
            // 
            listBoxWarehouse.FormattingEnabled = true;
            listBoxWarehouse.ItemHeight = 15;
            listBoxWarehouse.Location = new Point(529, 56);
            listBoxWarehouse.Name = "listBoxWarehouse";
            listBoxWarehouse.Size = new Size(161, 244);
            listBoxWarehouse.TabIndex = 0;
            listBoxWarehouse.SelectedIndexChanged += listBoxWarehouse_SelectedIndexChanged;
            // 
            // btnDisplay
            // 
            btnDisplay.Location = new Point(587, 350);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(75, 23);
            btnDisplay.TabIndex = 1;
            btnDisplay.Text = "Display";
            btnDisplay.UseVisualStyleBackColor = true;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(95, 333);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(210, 333);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(336, 333);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 63);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 5;
            label1.Text = "WarehouseID";
            // 
            // txtId
            // 
            txtId.Location = new Point(185, 63);
            txtId.Name = "txtId";
            txtId.Size = new Size(132, 23);
            txtId.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 111);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 7;
            label2.Text = "Warehouse Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(185, 108);
            txtName.Name = "txtName";
            txtName.Size = new Size(132, 23);
            txtName.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(63, 162);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 9;
            label3.Text = "Location";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(185, 159);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(132, 23);
            txtLocation.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 212);
            label4.Name = "label4";
            label4.Size = new Size(105, 15);
            label4.TabIndex = 11;
            label4.Text = "Responsible Name";
            // 
            // txtResponsible
            // 
            txtResponsible.Location = new Point(185, 209);
            txtResponsible.Name = "txtResponsible";
            txtResponsible.Size = new Size(132, 23);
            txtResponsible.TabIndex = 12;
            // 
            // WarehouseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtResponsible);
            Controls.Add(label4);
            Controls.Add(txtLocation);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(label1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnDisplay);
            Controls.Add(listBoxWarehouse);
            Name = "WarehouseForm";
            Text = "WarehouseForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxWarehouse;
        private Button btnDisplay;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label1;
        private TextBox txtId;
        private Label label2;
        private TextBox txtName;
        private Label label3;
        private TextBox txtLocation;
        private Label label4;
        private TextBox txtResponsible;
    }
}