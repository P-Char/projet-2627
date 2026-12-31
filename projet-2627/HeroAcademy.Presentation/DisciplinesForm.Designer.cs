namespace HeroAcademy.Presentation
{
    partial class DisciplinesForm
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
            nameBox = new TextBox();
            requiredVenueCB = new ComboBox();
            classCB = new ComboBox();
            apprenticeNum = new NumericUpDown();
            hoursNum = new NumericUpDown();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            gaugePlanned = new HeroAcademy.Presentation.Controls.Gauge();
            btnDelete = new Button();
            btnSave = new Button();
            btnNew = new Button();
            disciplinesGrid = new DataGridView();
            namesDisciplines = new DataGridViewTextBoxColumn();
            classesDisciplines = new DataGridViewTextBoxColumn();
            apprenticesDisciplines = new DataGridViewTextBoxColumn();
            requiredVenuesDisciplines = new DataGridViewTextBoxColumn();
            hoursDisciplines = new DataGridViewTextBoxColumn();
            lblTitreDisciplines = new Label();
            label2 = new Label();
            venuesFilterCB = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)apprenticeNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hoursNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)disciplinesGrid).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nameBox);
            groupBox1.Controls.Add(requiredVenueCB);
            groupBox1.Controls.Add(classCB);
            groupBox1.Controls.Add(apprenticeNum);
            groupBox1.Controls.Add(hoursNum);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(gaugePlanned);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Location = new Point(955, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(384, 464);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Discipline details";
            // 
            // nameBox
            // 
            nameBox.Location = new Point(154, 106);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(212, 27);
            nameBox.TabIndex = 13;
            // 
            // requiredVenueCB
            // 
            requiredVenueCB.DropDownStyle = ComboBoxStyle.DropDownList;
            requiredVenueCB.FormattingEnabled = true;
            requiredVenueCB.Location = new Point(152, 236);
            requiredVenueCB.Name = "requiredVenueCB";
            requiredVenueCB.Size = new Size(214, 28);
            requiredVenueCB.TabIndex = 12;
            // 
            // classCB
            // 
            classCB.DropDownStyle = ComboBoxStyle.DropDownList;
            classCB.FormattingEnabled = true;
            classCB.Location = new Point(154, 155);
            classCB.Name = "classCB";
            classCB.Size = new Size(212, 28);
            classCB.TabIndex = 11;
            // 
            // apprenticeNum
            // 
            apprenticeNum.Location = new Point(154, 198);
            apprenticeNum.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            apprenticeNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            apprenticeNum.Name = "apprenticeNum";
            apprenticeNum.Size = new Size(88, 27);
            apprenticeNum.TabIndex = 10;
            apprenticeNum.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // hoursNum
            // 
            hoursNum.DecimalPlaces = 1;
            hoursNum.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            hoursNum.Location = new Point(154, 281);
            hoursNum.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            hoursNum.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            hoursNum.Name = "hoursNum";
            hoursNum.Size = new Size(88, 27);
            hoursNum.TabIndex = 9;
            hoursNum.Value = new decimal(new int[] { 2, 0, 0, 0 });
            hoursNum.ValueChanged += hoursNum_ValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 283);
            label7.Name = "label7";
            label7.Size = new Size(96, 20);
            label7.TabIndex = 8;
            label7.Text = "Hours / week";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 236);
            label6.Name = "label6";
            label6.Size = new Size(112, 20);
            label6.TabIndex = 7;
            label6.Text = "Required venue";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 200);
            label5.Name = "label5";
            label5.Size = new Size(88, 20);
            label5.TabIndex = 6;
            label5.Text = "Apprentices";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 158);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 5;
            label4.Text = "Class";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 113);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 4;
            label3.Text = "Name";
            // 
            // gaugePlanned
            // 
            gaugePlanned.BackColor = Color.Transparent;
            gaugePlanned.Caption = "Planned hours";
            gaugePlanned.Font = new Font("Segoe UI", 9.5F);
            gaugePlanned.Location = new Point(21, 34);
            gaugePlanned.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            gaugePlanned.Mode = Presentation.Controls.GaugeMode.Progress;
            gaugePlanned.Name = "gaugePlanned";
            gaugePlanned.Size = new Size(345, 44);
            gaugePlanned.TabIndex = 3;
            gaugePlanned.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(135, 406);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(209, 357);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(62, 357);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(94, 29);
            btnNew.TabIndex = 0;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // disciplinesGrid
            // 
            disciplinesGrid.AllowUserToAddRows = false;
            disciplinesGrid.AllowUserToDeleteRows = false;
            disciplinesGrid.AllowUserToOrderColumns = true;
            disciplinesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            disciplinesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            disciplinesGrid.BackgroundColor = SystemColors.Window;
            disciplinesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            disciplinesGrid.Columns.AddRange(new DataGridViewColumn[] { namesDisciplines, classesDisciplines, apprenticesDisciplines, requiredVenuesDisciplines, hoursDisciplines });
            disciplinesGrid.Location = new Point(62, 136);
            disciplinesGrid.MultiSelect = false;
            disciplinesGrid.Name = "disciplinesGrid";
            disciplinesGrid.ReadOnly = true;
            disciplinesGrid.RowHeadersVisible = false;
            disciplinesGrid.RowHeadersWidth = 51;
            disciplinesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            disciplinesGrid.Size = new Size(860, 477);
            disciplinesGrid.TabIndex = 2;
            disciplinesGrid.CellFormatting += disciplinesGrid_CellFormatting;
            disciplinesGrid.SelectionChanged += disciplinesGrid_SelectionChanged;
            // 
            // namesDisciplines
            // 
            namesDisciplines.DataPropertyName = "Name";
            namesDisciplines.HeaderText = "Name";
            namesDisciplines.MinimumWidth = 6;
            namesDisciplines.Name = "namesDisciplines";
            namesDisciplines.ReadOnly = true;
            // 
            // classesDisciplines
            // 
            classesDisciplines.DataPropertyName = "HeroClass";
            classesDisciplines.HeaderText = "Class";
            classesDisciplines.MinimumWidth = 6;
            classesDisciplines.Name = "classesDisciplines";
            classesDisciplines.ReadOnly = true;
            // 
            // apprenticesDisciplines
            // 
            apprenticesDisciplines.DataPropertyName = "Apprentices";
            apprenticesDisciplines.HeaderText = "Apprentices";
            apprenticesDisciplines.MinimumWidth = 6;
            apprenticesDisciplines.Name = "apprenticesDisciplines";
            apprenticesDisciplines.ReadOnly = true;
            // 
            // requiredVenuesDisciplines
            // 
            requiredVenuesDisciplines.DataPropertyName = "RequiredVenueText";
            requiredVenuesDisciplines.HeaderText = "Required venue";
            requiredVenuesDisciplines.MinimumWidth = 6;
            requiredVenuesDisciplines.Name = "requiredVenuesDisciplines";
            requiredVenuesDisciplines.ReadOnly = true;
            // 
            // hoursDisciplines
            // 
            hoursDisciplines.DataPropertyName = "HoursPerWeek";
            hoursDisciplines.HeaderText = "Hours / wk";
            hoursDisciplines.MinimumWidth = 6;
            hoursDisciplines.Name = "hoursDisciplines";
            hoursDisciplines.ReadOnly = true;
            // 
            // lblTitreDisciplines
            // 
            lblTitreDisciplines.AutoSize = true;
            lblTitreDisciplines.Location = new Point(62, 23);
            lblTitreDisciplines.Name = "lblTitreDisciplines";
            lblTitreDisciplines.Size = new Size(127, 20);
            lblTitreDisciplines.TabIndex = 4;
            lblTitreDisciplines.Text = "Disciplines taught";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 85);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 5;
            label2.Text = "Required venue";
            // 
            // venuesFilterCB
            // 
            venuesFilterCB.DropDownStyle = ComboBoxStyle.DropDownList;
            venuesFilterCB.FormattingEnabled = true;
            venuesFilterCB.Items.AddRange(new object[] { "(All venues)", "Arena", "Library", "Forest", "Forge", "Sanctuary" });
            venuesFilterCB.Location = new Point(189, 82);
            venuesFilterCB.Name = "venuesFilterCB";
            venuesFilterCB.Size = new Size(168, 28);
            venuesFilterCB.TabIndex = 6;
            venuesFilterCB.SelectedIndexChanged += venuesFilterCB_SelectedIndexChanged;
            // 
            // DisciplinesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1368, 729);
            Controls.Add(venuesFilterCB);
            Controls.Add(label2);
            Controls.Add(lblTitreDisciplines);
            Controls.Add(groupBox1);
            Controls.Add(disciplinesGrid);
            Name = "DisciplinesForm";
            Text = "DisciplineForm";
            Load += DisciplinesForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)apprenticeNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)hoursNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)disciplinesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnSave;
        private Button btnNew;
        private DataGridView disciplinesGrid;
        private Label lblTitreDisciplines;
        private Label label2;
        private ComboBox venuesFilterCB;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private HeroAcademy.Presentation.Controls.Gauge gaugePlanned;
        private TextBox nameBox;
        private ComboBox requiredVenueCB;
        private ComboBox classCB;
        private NumericUpDown apprenticeNum;
        private NumericUpDown hoursNum;
        private Label label7;
        private DataGridViewTextBoxColumn namesDisciplines;
        private DataGridViewTextBoxColumn classesDisciplines;
        private DataGridViewTextBoxColumn apprenticesDisciplines;
        private DataGridViewTextBoxColumn requiredVenuesDisciplines;
        private DataGridViewTextBoxColumn hoursDisciplines;
    }
}