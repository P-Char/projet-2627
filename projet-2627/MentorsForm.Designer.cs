namespace HeroAcademy.Presentation
{
    partial class MentorsForm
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
            mentorsGrid = new DataGridView();
            namesMentors = new DataGridViewTextBoxColumn();
            nicknamesMentors = new DataGridViewTextBoxColumn();
            classesMentors = new DataGridViewTextBoxColumn();
            levelsMentors = new DataGridViewTextBoxColumn();
            endurancesMentors = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            classCB = new ComboBox();
            enduranceNum = new NumericUpDown();
            LevelNum = new NumericUpDown();
            nicknameBox = new TextBox();
            nameBox = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnDelete = new Button();
            btnSave = new Button();
            btnNew = new Button();
            lblTitreMentors = new Label();
            label2 = new Label();
            searchFilter = new TextBox();
            emblem = new HeroAcademy.Presentation.Controls.Emblem();
            gaugeEndurance = new HeroAcademy.Presentation.Controls.Gauge();
            ((System.ComponentModel.ISupportInitialize)mentorsGrid).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)enduranceNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LevelNum).BeginInit();
            SuspendLayout();
            // 
            // mentorsGrid
            // 
            mentorsGrid.AllowUserToAddRows = false;
            mentorsGrid.AllowUserToDeleteRows = false;
            mentorsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mentorsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            mentorsGrid.BackgroundColor = SystemColors.Window;
            mentorsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            mentorsGrid.Columns.AddRange(new DataGridViewColumn[] { namesMentors, nicknamesMentors, classesMentors, levelsMentors, endurancesMentors });
            mentorsGrid.Location = new Point(43, 152);
            mentorsGrid.MultiSelect = false;
            mentorsGrid.Name = "mentorsGrid";
            mentorsGrid.ReadOnly = true;
            mentorsGrid.RowHeadersVisible = false;
            mentorsGrid.RowHeadersWidth = 51;
            mentorsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            mentorsGrid.Size = new Size(824, 488);
            mentorsGrid.TabIndex = 0;
            mentorsGrid.SelectionChanged += mentorsGrid_SelectionChanged;
            mentorsGrid.CellFormatting += mentorsGrid_CellFormatting;
            // 
            // namesMentors
            // 
            namesMentors.DataPropertyName = "Name";
            namesMentors.HeaderText = "Name";
            namesMentors.MinimumWidth = 6;
            namesMentors.Name = "namesMentors";
            namesMentors.ReadOnly = true;
            // 
            // nicknamesMentors
            // 
            nicknamesMentors.DataPropertyName = "Nickname";
            nicknamesMentors.HeaderText = "Nickname";
            nicknamesMentors.MinimumWidth = 6;
            nicknamesMentors.Name = "nicknamesMentors";
            nicknamesMentors.ReadOnly = true;
            // 
            // classesMentors
            // 
            classesMentors.DataPropertyName = "ClassText";
            classesMentors.HeaderText = "Class";
            classesMentors.MinimumWidth = 6;
            classesMentors.Name = "classesMentors";
            classesMentors.ReadOnly = true;
            // 
            // levelsMentors
            // 
            levelsMentors.DataPropertyName = "Level";
            levelsMentors.HeaderText = "Level";
            levelsMentors.MinimumWidth = 6;
            levelsMentors.Name = "levelsMentors";
            levelsMentors.ReadOnly = true;
            // 
            // endurancesMentors
            // 
            endurancesMentors.DataPropertyName = "MaxEndurance";
            endurancesMentors.HeaderText = "Endurance (h)";
            endurancesMentors.MinimumWidth = 6;
            endurancesMentors.Name = "endurancesMentors";
            endurancesMentors.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(emblem);
            groupBox1.Controls.Add(gaugeEndurance);
            groupBox1.Controls.Add(classCB);
            groupBox1.Controls.Add(enduranceNum);
            groupBox1.Controls.Add(LevelNum);
            groupBox1.Controls.Add(nicknameBox);
            groupBox1.Controls.Add(nameBox);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Location = new Point(940, 152);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(357, 496);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Mentor details";
            // 
            // classCB
            // 
            classCB.AllowDrop = true;
            classCB.DropDownStyle = ComboBoxStyle.DropDownList;
            classCB.FormattingEnabled = true;
            classCB.Location = new Point(152, 207);
            classCB.Name = "classCB";
            classCB.Size = new Size(186, 28);
            classCB.TabIndex = 12;
            classCB.SelectedIndexChanged += classCB_SelectedIndexChanged;
            // 
            // enduranceNum
            // 
            enduranceNum.Location = new Point(152, 296);
            enduranceNum.Name = "enduranceNum";
            enduranceNum.Size = new Size(61, 27);
            enduranceNum.TabIndex = 11;
            enduranceNum.DecimalPlaces = 1;
            enduranceNum.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            enduranceNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            enduranceNum.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            enduranceNum.Value = new decimal(new int[] { 20, 0, 0, 0 });
            enduranceNum.ValueChanged += enduranceNum_ValueChanged;
            // 
            // LevelNum
            // 
            LevelNum.Location = new Point(152, 252);
            LevelNum.Name = "LevelNum";
            LevelNum.Size = new Size(61, 27);
            LevelNum.TabIndex = 10;
            LevelNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            LevelNum.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            LevelNum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            LevelNum.ValueChanged += LevelNum_ValueChanged;
            // 
            // nicknameBox
            // 
            nicknameBox.Location = new Point(152, 161);
            nicknameBox.Name = "nicknameBox";
            nicknameBox.Size = new Size(186, 27);
            nicknameBox.TabIndex = 9;
            // 
            // nameBox
            // 
            nameBox.Location = new Point(152, 116);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(186, 27);
            nameBox.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(40, 298);
            label7.Name = "label7";
            label7.Size = new Size(100, 20);
            label7.TabIndex = 7;
            label7.Text = "Endurance (h)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 254);
            label6.Name = "label6";
            label6.Size = new Size(43, 20);
            label6.TabIndex = 6;
            label6.Text = "Level";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 206);
            label5.Name = "label5";
            label5.Size = new Size(42, 20);
            label5.TabIndex = 5;
            label5.Text = "Class";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 161);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 4;
            label4.Text = "Nickname";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 116);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 3;
            label3.Text = "Name";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(127, 431);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(199, 370);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(54, 370);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(94, 29);
            btnNew.TabIndex = 0;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // lblTitreMentors
            // 
            lblTitreMentors.AutoSize = true;
            lblTitreMentors.Location = new Point(43, 33);
            lblTitreMentors.Name = "lblTitreMentors";
            lblTitreMentors.Size = new Size(129, 20);
            lblTitreMentors.TabIndex = 2;
            lblTitreMentors.Text = "Academy mentors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 93);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 3;
            label2.Text = "Search:";
            // 
            // searchFilter
            // 
            searchFilter.Location = new Point(140, 90);
            searchFilter.Name = "searchFilter";
            searchFilter.Size = new Size(292, 27);
            searchFilter.TabIndex = 4;
            searchFilter.TextChanged += searchFilter_TextChanged;
            // 
            // emblem
            // 
            emblem.Location = new Point(22, 16);
            emblem.Name = "emblem";
            emblem.Size = new Size(86, 94);
            emblem.TabIndex = 13;
            // 
            // gaugeEndurance
            // 
            gaugeEndurance.Caption = "Endurance used";
            gaugeEndurance.Location = new Point(124, 44);
            gaugeEndurance.Name = "gaugeEndurance";
            gaugeEndurance.Size = new Size(214, 42);
            gaugeEndurance.TabIndex = 14;
            // 
            // MentorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1324, 701);
            Controls.Add(searchFilter);
            Controls.Add(label2);
            Controls.Add(lblTitreMentors);
            Controls.Add(groupBox1);
            Controls.Add(mentorsGrid);
            Name = "MentorsForm";
            Text = "MentorsForm";
            Load += MentorsForm_Load;
            ((System.ComponentModel.ISupportInitialize)mentorsGrid).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)enduranceNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LevelNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView mentorsGrid;
        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnSave;
        private Button btnNew;
        private Label lblTitreMentors;
        private Label label2;
        private TextBox searchFilter;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private ComboBox classCB;
        private NumericUpDown enduranceNum;
        private NumericUpDown LevelNum;
        private TextBox nicknameBox;
        private TextBox nameBox;
        private DataGridViewTextBoxColumn namesMentors;
        private DataGridViewTextBoxColumn nicknamesMentors;
        private DataGridViewTextBoxColumn classesMentors;
        private DataGridViewTextBoxColumn levelsMentors;
        private DataGridViewTextBoxColumn endurancesMentors;
        private HeroAcademy.Presentation.Controls.Emblem emblem;
        private HeroAcademy.Presentation.Controls.Gauge gaugeEndurance;
    }
}