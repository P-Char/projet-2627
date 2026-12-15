namespace HeroAcademy.Presentation
{
    partial class VenuesForm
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
            groupBox1 = new GroupBox();
            gaugeOccupancy = new HeroAcademy.Presentation.Controls.Gauge();
            capacityNum = new NumericUpDown();
            typeVenueCB = new ComboBox();
            nameBox = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnDelete = new Button();
            btnSave = new Button();
            btnNew = new Button();
            venuesGrid = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            lblTitreVenues = new Label();
            label2 = new Label();
            venueFilterCB = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)capacityNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)venuesGrid).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gaugeOccupancy);
            groupBox1.Controls.Add(capacityNum);
            groupBox1.Controls.Add(typeVenueCB);
            groupBox1.Controls.Add(nameBox);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Location = new Point(937, 124);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(335, 399);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Venue details";
            // 
            // gaugeOccupancy
            // 
            gaugeOccupancy.Caption = "Weekly occupancy";
            gaugeOccupancy.Location = new Point(33, 40);
            gaugeOccupancy.Name = "gaugeOccupancy";
            gaugeOccupancy.Size = new Size(278, 44);
            gaugeOccupancy.TabIndex = 9;
            // 
            // capacityNum
            // 
            capacityNum.Location = new Point(142, 216);
            capacityNum.Name = "capacityNum";
            capacityNum.Size = new Size(73, 27);
            capacityNum.TabIndex = 8;
            capacityNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            capacityNum.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            capacityNum.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // typeVenueCB
            // 
            typeVenueCB.DropDownStyle = ComboBoxStyle.DropDownList;
            typeVenueCB.FormattingEnabled = true;
            typeVenueCB.Location = new Point(121, 169);
            typeVenueCB.Name = "typeVenueCB";
            typeVenueCB.Size = new Size(190, 28);
            typeVenueCB.TabIndex = 7;
            // 
            // nameBox
            // 
            nameBox.Location = new Point(121, 110);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(190, 27);
            nameBox.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 218);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 5;
            label5.Text = "Capacity";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 169);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 4;
            label4.Text = "Type";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 113);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 3;
            label3.Text = "Name";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(121, 336);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(193, 275);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(48, 275);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(94, 29);
            btnNew.TabIndex = 0;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // venuesGrid
            // 
            venuesGrid.AllowUserToAddRows = false;
            venuesGrid.AllowUserToDeleteRows = false;
            venuesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            venuesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            venuesGrid.BackgroundColor = SystemColors.Window;
            venuesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            venuesGrid.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            venuesGrid.Location = new Point(49, 124);
            venuesGrid.MultiSelect = false;
            venuesGrid.Name = "venuesGrid";
            venuesGrid.ReadOnly = true;
            venuesGrid.RowHeadersVisible = false;
            venuesGrid.RowHeadersWidth = 51;
            venuesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            venuesGrid.Size = new Size(824, 464);
            venuesGrid.TabIndex = 2;
            venuesGrid.SelectionChanged += venuesGrid_SelectionChanged;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Name";
            Column1.HeaderText = "Name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Type";
            Column2.HeaderText = "Type";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Capacity";
            Column3.HeaderText = "Capacity";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // lblTitreVenues
            // 
            lblTitreVenues.AutoSize = true;
            lblTitreVenues.Location = new Point(49, 26);
            lblTitreVenues.Name = "lblTitreVenues";
            lblTitreVenues.Size = new Size(111, 20);
            lblTitreVenues.TabIndex = 4;
            lblTitreVenues.Text = "Training venues";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 78);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 5;
            label2.Text = "Type:";
            // 
            // venueFilterCB
            // 
            venueFilterCB.DropDownStyle = ComboBoxStyle.DropDownList;
            venueFilterCB.FormattingEnabled = true;
            venueFilterCB.Items.AddRange(new object[] { "(All types)", "Arena", "Library", "Forest", "Forge", "Sanctuary" });
            venueFilterCB.Location = new Point(123, 75);
            venueFilterCB.Name = "venueFilterCB";
            venueFilterCB.Size = new Size(223, 28);
            venueFilterCB.TabIndex = 6;
            venueFilterCB.SelectedIndexChanged += venueFilterCB_SelectedIndexChanged;
            // 
            // VenuesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 653);
            Controls.Add(venueFilterCB);
            Controls.Add(label2);
            Controls.Add(lblTitreVenues);
            Controls.Add(groupBox1);
            Controls.Add(venuesGrid);
            Name = "VenuesForm";
            Text = "VenuesFormcs";
            Load += VenuesForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)capacityNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)venuesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnSave;
        private Button btnNew;
        private DataGridView venuesGrid;
        private Label lblTitreVenues;
        private Label label2;
        private ComboBox venueFilterCB;
        private HeroAcademy.Presentation.Controls.Gauge gaugeOccupancy;
        private NumericUpDown capacityNum;
        private ComboBox typeVenueCB;
        private TextBox nameBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
    }
}