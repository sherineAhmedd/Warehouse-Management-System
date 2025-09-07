namespace ProgrammingData_project
{
    partial class ItemForm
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
            listBoxItem = new ListBox();
            btnDisplay = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtItemId = new TextBox();
            txtItemName = new TextBox();
            txtMeasurment = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            cmbWarehouse = new ComboBox();
            SuspendLayout();
            // 
            // listBoxItem
            // 
            listBoxItem.FormattingEnabled = true;
            listBoxItem.ItemHeight = 15;
            listBoxItem.Location = new Point(571, 42);
            listBoxItem.Name = "listBoxItem";
            listBoxItem.Size = new Size(159, 259);
            listBoxItem.TabIndex = 0;
            listBoxItem.SelectedIndexChanged += listBoxItem_SelectedIndexChanged;
            // 
            // btnDisplay
            // 
            btnDisplay.Location = new Point(616, 353);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(75, 23);
            btnDisplay.TabIndex = 1;
            btnDisplay.Text = "Display";
            btnDisplay.UseVisualStyleBackColor = true;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 57);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 2;
            label1.Text = "ItemID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 100);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 147);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 4;
            label3.Text = "MeasurmentUnit";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 193);
            label4.Name = "label4";
            label4.Size = new Size(77, 15);
            label4.TabIndex = 5;
            label4.Text = "WarehouseID";
            // 
            // txtItemId
            // 
            txtItemId.Location = new Point(147, 54);
            txtItemId.Name = "txtItemId";
            txtItemId.Size = new Size(100, 23);
            txtItemId.TabIndex = 6;
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(147, 100);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(100, 23);
            txtItemName.TabIndex = 7;
            // 
            // txtMeasurment
            // 
            txtMeasurment.Location = new Point(147, 144);
            txtMeasurment.Name = "txtMeasurment";
            txtMeasurment.Size = new Size(100, 23);
            txtMeasurment.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(63, 322);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(213, 327);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(360, 330);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(147, 185);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(121, 23);
            cmbWarehouse.TabIndex = 13;
            // 
            // ItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbWarehouse);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtMeasurment);
            Controls.Add(txtItemName);
            Controls.Add(txtItemId);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDisplay);
            Controls.Add(listBoxItem);
            Name = "ItemForm";
            Text = "ItemForm";
            Load += ItemForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxItem;
        private Button btnDisplay;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtItemId;
        private TextBox txtItemName;
        private TextBox txtMeasurment;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private ComboBox cmbWarehouse;
    }
}