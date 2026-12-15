namespace HeroAcademy.Presentation
{
    partial class CalendarForm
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
            lblTitreCalendar = new Label();
            label2 = new Label();
            academyFilterCB = new ComboBox();
            everythingFilterCB = new ComboBox();
            cancelCkBox = new CheckBox();
            weekCalendar = new HeroAcademy.Presentation.Controls.WeekCalendar();
            lblSousSummary = new Label();
            SuspendLayout();
            // 
            // lblTitreCalendar
            // 
            lblTitreCalendar.AutoSize = true;
            lblTitreCalendar.Location = new Point(43, 26);
            lblTitreCalendar.Name = "lblTitreCalendar";
            lblTitreCalendar.Size = new Size(117, 20);
            lblTitreCalendar.TabIndex = 0;
            lblTitreCalendar.Text = "Weekly calendar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 91);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 1;
            label2.Text = "Show:";
            // 
            // academyFilterCB
            // 
            academyFilterCB.DropDownStyle = ComboBoxStyle.DropDownList;
            academyFilterCB.FormattingEnabled = true;
            academyFilterCB.Location = new Point(124, 91);
            academyFilterCB.Name = "academyFilterCB";
            academyFilterCB.Size = new Size(151, 28);
            academyFilterCB.TabIndex = 2;
            academyFilterCB.SelectedIndexChanged += academyFilterCB_SelectedIndexChanged;
            // 
            // everythingFilterCB
            // 
            everythingFilterCB.DropDownStyle = ComboBoxStyle.DropDownList;
            everythingFilterCB.FormattingEnabled = true;
            everythingFilterCB.Location = new Point(310, 91);
            everythingFilterCB.Name = "everythingFilterCB";
            everythingFilterCB.Size = new Size(235, 28);
            everythingFilterCB.TabIndex = 3;
            everythingFilterCB.SelectedIndexChanged += everythingFilterCB_SelectedIndexChanged;
            // 
            // cancelCkBox
            // 
            cancelCkBox.AutoSize = true;
            cancelCkBox.Location = new Point(600, 95);
            cancelCkBox.Name = "cancelCkBox";
            cancelCkBox.Size = new Size(191, 24);
            cancelCkBox.TabIndex = 4;
            cancelCkBox.Text = "Show cancelled sessions";
            cancelCkBox.UseVisualStyleBackColor = true;
            cancelCkBox.CheckedChanged += cancelCkBox_CheckedChanged;
            // 
            // weekCalendar
            // 
            weekCalendar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            weekCalendar.Location = new Point(0, 160);
            weekCalendar.Name = "weekCalendar";
            weekCalendar.Size = new Size(1392, 592);
            weekCalendar.TabIndex = 5;
            // 
            // lblSousSummary
            // 
            lblSousSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSousSummary.Location = new Point(830, 93);
            lblSousSummary.Name = "lblSousSummary";
            lblSousSummary.Size = new Size(540, 24);
            lblSousSummary.TabIndex = 6;
            lblSousSummary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CalendarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1392, 752);
            Controls.Add(weekCalendar);
            Controls.Add(lblSousSummary);
            Controls.Add(cancelCkBox);
            Controls.Add(everythingFilterCB);
            Controls.Add(academyFilterCB);
            Controls.Add(label2);
            Controls.Add(lblTitreCalendar);
            Name = "CalendarForm";
            Text = "CalendarForm";
            Load += CalendarForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitreCalendar;
        private Label label2;
        private ComboBox academyFilterCB;
        private ComboBox everythingFilterCB;
        private CheckBox cancelCkBox;
        private HeroAcademy.Presentation.Controls.WeekCalendar weekCalendar;
        private Label lblSousSummary;
    }
}