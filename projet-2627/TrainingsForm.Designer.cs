namespace HeroAcademy.Presentation
{
    partial class TrainingsForm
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
            dayCB = new ComboBox();
            label9 = new Label();
            endCB = new ComboBox();
            startCB = new ComboBox();
            venueCB = new ComboBox();
            mentorCB = new ComboBox();
            disciplineCB = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            btnNew = new Button();
            trainingGrid = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            btnDelete = new Button();
            btnReactivate = new Button();
            reasonBox = new TextBox();
            label1 = new Label();
            lblTitreTrainings = new Label();
            label3 = new Label();
            mentorFilterCB = new ComboBox();
            cancelledCkBox = new CheckBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trainingGrid).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dayCB);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(endCB);
            groupBox1.Controls.Add(startCB);
            groupBox1.Controls.Add(venueCB);
            groupBox1.Controls.Add(mentorCB);
            groupBox1.Controls.Add(disciplineCB);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(994, 133);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(388, 326);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Training";
            // 
            // dayCB
            // 
            dayCB.DropDownStyle = ComboBoxStyle.DropDownList;
            dayCB.FormattingEnabled = true;
            dayCB.Location = new Point(121, 193);
            dayCB.Name = "dayCB";
            dayCB.Size = new Size(160, 28);
            dayCB.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 193);
            label9.Name = "label9";
            label9.Size = new Size(35, 20);
            label9.TabIndex = 14;
            label9.Text = "Day";
            // 
            // endCB
            // 
            endCB.DropDownStyle = ComboBoxStyle.DropDownList;
            endCB.FormattingEnabled = true;
            endCB.Location = new Point(121, 283);
            endCB.Name = "endCB";
            endCB.Size = new Size(109, 28);
            endCB.TabIndex = 13;
            // 
            // startCB
            // 
            startCB.DropDownStyle = ComboBoxStyle.DropDownList;
            startCB.FormattingEnabled = true;
            startCB.Location = new Point(121, 240);
            startCB.MaxDropDownItems = 21;
            startCB.Name = "startCB";
            startCB.Size = new Size(109, 28);
            startCB.TabIndex = 12;
            // 
            // venueCB
            // 
            venueCB.DropDownStyle = ComboBoxStyle.DropDownList;
            venueCB.FormattingEnabled = true;
            venueCB.Location = new Point(121, 145);
            venueCB.Name = "venueCB";
            venueCB.Size = new Size(235, 28);
            venueCB.TabIndex = 11;
            // 
            // mentorCB
            // 
            mentorCB.DropDownStyle = ComboBoxStyle.DropDownList;
            mentorCB.FormattingEnabled = true;
            mentorCB.Location = new Point(121, 93);
            mentorCB.Name = "mentorCB";
            mentorCB.Size = new Size(235, 28);
            mentorCB.TabIndex = 10;
            // 
            // disciplineCB
            // 
            disciplineCB.DropDownStyle = ComboBoxStyle.DropDownList;
            disciplineCB.FormattingEnabled = true;
            disciplineCB.Location = new Point(121, 46);
            disciplineCB.Name = "disciplineCB";
            disciplineCB.Size = new Size(235, 28);
            disciplineCB.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 283);
            label8.Name = "label8";
            label8.Size = new Size(34, 20);
            label8.TabIndex = 4;
            label8.Text = "End";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 243);
            label7.Name = "label7";
            label7.Size = new Size(40, 20);
            label7.TabIndex = 3;
            label7.Text = "Start";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 148);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 2;
            label6.Text = "Venue";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 96);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 1;
            label5.Text = "Mentor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 49);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 0;
            label4.Text = "Discipline";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(15, 100);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(105, 29);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(1244, 480);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(1010, 480);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(183, 29);
            btnNew.TabIndex = 0;
            btnNew.Text = "New training session";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // trainingGrid
            // 
            trainingGrid.AllowUserToAddRows = false;
            trainingGrid.AllowUserToDeleteRows = false;
            trainingGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            trainingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            trainingGrid.BackgroundColor = SystemColors.Window;
            trainingGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            trainingGrid.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            trainingGrid.Location = new Point(25, 133);
            trainingGrid.MultiSelect = false;
            trainingGrid.Name = "trainingGrid";
            trainingGrid.ReadOnly = true;
            trainingGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            trainingGrid.RowHeadersVisible = false;
            trainingGrid.RowHeadersWidth = 51;
            trainingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            trainingGrid.Size = new Size(940, 571);
            trainingGrid.TabIndex = 2;
            trainingGrid.SelectionChanged += trainingGrid_SelectionChanged;
            trainingGrid.CellFormatting += trainingGrid_CellFormatting;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "DayText";
            Column1.HeaderText = "Day";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "TimeText";
            Column2.HeaderText = "Time";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "DisciplineName";
            Column3.HeaderText = "Discipline";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "MentorName";
            Column4.HeaderText = "Mentor";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "VenueName";
            Column5.HeaderText = "Venue";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "StatusText";
            Column6.HeaderText = "Status";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "CancellationReason";
            Column7.HeaderText = "Reason";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnReactivate);
            groupBox2.Controls.Add(reasonBox);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(btnCancel);
            groupBox2.Location = new Point(994, 546);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(388, 144);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cancellation";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(253, 100);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReactivate
            // 
            btnReactivate.Location = new Point(142, 100);
            btnReactivate.Name = "btnReactivate";
            btnReactivate.Size = new Size(94, 29);
            btnReactivate.TabIndex = 5;
            btnReactivate.Text = "Reactivate";
            btnReactivate.UseVisualStyleBackColor = true;
            btnReactivate.Click += btnReactivate_Click;
            // 
            // reasonBox
            // 
            reasonBox.Location = new Point(93, 45);
            reasonBox.Name = "reasonBox";
            reasonBox.Size = new Size(254, 27);
            reasonBox.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 45);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 3;
            label1.Text = "Reason:";
            // 
            // lblTitreTrainings
            // 
            lblTitreTrainings.AutoSize = true;
            lblTitreTrainings.Location = new Point(25, 28);
            lblTitreTrainings.Name = "lblTitreTrainings";
            lblTitreTrainings.Size = new Size(194, 20);
            lblTitreTrainings.TabIndex = 5;
            lblTitreTrainings.Text = "This week's training sessions";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 83);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 6;
            label3.Text = "Mentor:";
            // 
            // mentorFilterCB
            // 
            mentorFilterCB.DropDownStyle = ComboBoxStyle.DropDownList;
            mentorFilterCB.FormattingEnabled = true;
            mentorFilterCB.Location = new Point(125, 80);
            mentorFilterCB.Name = "mentorFilterCB";
            mentorFilterCB.Size = new Size(243, 28);
            mentorFilterCB.TabIndex = 7;
            mentorFilterCB.SelectedIndexChanged += mentorFilterCB_SelectedIndexChanged;
            // 
            // cancelledCkBox
            // 
            cancelledCkBox.AutoSize = true;
            cancelledCkBox.Location = new Point(411, 82);
            cancelledCkBox.Name = "cancelledCkBox";
            cancelledCkBox.Size = new Size(191, 24);
            cancelledCkBox.TabIndex = 8;
            cancelledCkBox.Text = "Show cancelled sessions";
            cancelledCkBox.UseVisualStyleBackColor = true;
            cancelledCkBox.CheckedChanged += cancelledCkBox_CheckedChanged;
            // 
            // TrainingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1405, 748);
            Controls.Add(cancelledCkBox);
            Controls.Add(mentorFilterCB);
            Controls.Add(label3);
            Controls.Add(lblTitreTrainings);
            Controls.Add(groupBox2);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(groupBox1);
            Controls.Add(trainingGrid);
            Name = "TrainingsForm";
            Text = "TrainingsForm";
            Load += TrainingsForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trainingGrid).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnCancel;
        private Button btnSave;
        private Button btnNew;
        private DataGridView trainingGrid;
        private GroupBox groupBox2;
        private Button btnDelete;
        private Button btnReactivate;
        private TextBox reasonBox;
        private Label label1;
        private Label lblTitreTrainings;
        private Label label3;
        private ComboBox mentorFilterCB;
        private CheckBox cancelledCkBox;
        private Label label4;
        private ComboBox endCB;
        private ComboBox startCB;
        private ComboBox venueCB;
        private ComboBox mentorCB;
        private ComboBox disciplineCB;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private ComboBox dayCB;
        private Label label9;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
    }
}