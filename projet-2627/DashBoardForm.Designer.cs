using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace HeroAcademy.Presentation
{
    partial class DashBoardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitreGuild = new Label();
            lblTitrePrestige = new Label();
            lblSousPrestige = new Label();
            lblSectionAchievements = new Label();
            achievementsPanel = new FlowLayoutPanel();
            lblSectionMentors = new Label();
            mentorsPanel = new FlowLayoutPanel();
            lblSectionVenues = new Label();
            venuesPanel = new FlowLayoutPanel();
            lblSectionDisciplines = new Label();
            lblSousDisciplines = new Label();
            disciplinesPanel = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblTitreGuild
            // 
            lblTitreGuild.AutoSize = true;
            lblTitreGuild.Location = new Point(23, 13);
            lblTitreGuild.Name = "lblTitreGuild";
            lblTitreGuild.Size = new Size(88, 20);
            lblTitreGuild.TabIndex = 0;
            lblTitreGuild.Text = "Guild board";
            // 
            // lblTitrePrestige
            // 
            lblTitrePrestige.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTitrePrestige.Location = new Point(1197, 13);
            lblTitrePrestige.Name = "lblTitrePrestige";
            lblTitrePrestige.Size = new Size(274, 60);
            lblTitrePrestige.TabIndex = 1;
            lblTitrePrestige.Text = "✦ 0";
            lblTitrePrestige.TextAlign = ContentAlignment.TopRight;
            // 
            // lblSousPrestige
            // 
            lblSousPrestige.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSousPrestige.Location = new Point(1197, 77);
            lblSousPrestige.Name = "lblSousPrestige";
            lblSousPrestige.Size = new Size(274, 27);
            lblSousPrestige.TabIndex = 2;
            lblSousPrestige.Text = "prestige points";
            lblSousPrestige.TextAlign = ContentAlignment.TopRight;
            // 
            // lblSectionAchievements
            // 
            lblSectionAchievements.AutoSize = true;
            lblSectionAchievements.Location = new Point(25, 127);
            lblSectionAchievements.Name = "lblSectionAchievements";
            lblSectionAchievements.Size = new Size(101, 20);
            lblSectionAchievements.TabIndex = 3;
            lblSectionAchievements.Text = "Achievements";
            // 
            // achievementsPanel
            // 
            achievementsPanel.Location = new Point(23, 176);
            achievementsPanel.Margin = new Padding(3, 4, 3, 4);
            achievementsPanel.Name = "achievementsPanel";
            achievementsPanel.Size = new Size(1467, 153);
            achievementsPanel.TabIndex = 4;
            achievementsPanel.WrapContents = false;
            // 
            // lblSectionMentors
            // 
            lblSectionMentors.AutoSize = true;
            lblSectionMentors.Location = new Point(25, 353);
            lblSectionMentors.Name = "lblSectionMentors";
            lblSectionMentors.Size = new Size(130, 20);
            lblSectionMentors.TabIndex = 5;
            lblSectionMentors.Text = "Mentor endurance";
            // 
            // mentorsPanel
            // 
            mentorsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            mentorsPanel.AutoScroll = true;
            mentorsPanel.FlowDirection = FlowDirection.TopDown;
            mentorsPanel.Location = new Point(23, 407);
            mentorsPanel.Margin = new Padding(3, 4, 3, 4);
            mentorsPanel.Name = "mentorsPanel";
            mentorsPanel.Size = new Size(469, 532);
            mentorsPanel.TabIndex = 6;
            mentorsPanel.WrapContents = false;
            // 
            // lblSectionVenues
            // 
            lblSectionVenues.AutoSize = true;
            lblSectionVenues.Location = new Point(535, 353);
            lblSectionVenues.Name = "lblSectionVenues";
            lblSectionVenues.Size = new Size(123, 20);
            lblSectionVenues.TabIndex = 7;
            lblSectionVenues.Text = "Venue occupancy";
            // 
            // venuesPanel
            // 
            venuesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            venuesPanel.AutoScroll = true;
            venuesPanel.FlowDirection = FlowDirection.TopDown;
            venuesPanel.Location = new Point(533, 407);
            venuesPanel.Margin = new Padding(3, 4, 3, 4);
            venuesPanel.Name = "venuesPanel";
            venuesPanel.Size = new Size(469, 532);
            venuesPanel.TabIndex = 8;
            venuesPanel.WrapContents = false;
            // 
            // lblSectionDisciplines
            // 
            lblSectionDisciplines.AutoSize = true;
            lblSectionDisciplines.Location = new Point(1046, 353);
            lblSectionDisciplines.Name = "lblSectionDisciplines";
            lblSectionDisciplines.Size = new Size(165, 20);
            lblSectionDisciplines.TabIndex = 9;
            lblSectionDisciplines.Text = "Disciplines to complete";
            // 
            // lblSousDisciplines
            // 
            lblSousDisciplines.AutoSize = true;
            lblSousDisciplines.Location = new Point(1048, 404);
            lblSousDisciplines.Name = "lblSousDisciplines";
            lblSousDisciplines.Size = new Size(212, 20);
            lblSousDisciplines.TabIndex = 10;
            lblSousDisciplines.Text = "Planned hours / required hours";
            // 
            // disciplinesPanel
            // 
            disciplinesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            disciplinesPanel.AutoScroll = true;
            disciplinesPanel.FlowDirection = FlowDirection.TopDown;
            disciplinesPanel.Location = new Point(1042, 440);
            disciplinesPanel.Margin = new Padding(3, 4, 3, 4);
            disciplinesPanel.Name = "disciplinesPanel";
            disciplinesPanel.Size = new Size(448, 499);
            disciplinesPanel.TabIndex = 11;
            disciplinesPanel.WrapContents = false;
            // 
            // DashBoardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1535, 959);
            Controls.Add(disciplinesPanel);
            Controls.Add(lblSousDisciplines);
            Controls.Add(lblSectionDisciplines);
            Controls.Add(venuesPanel);
            Controls.Add(lblSectionVenues);
            Controls.Add(mentorsPanel);
            Controls.Add(lblSectionMentors);
            Controls.Add(achievementsPanel);
            Controls.Add(lblSectionAchievements);
            Controls.Add(lblSousPrestige);
            Controls.Add(lblTitrePrestige);
            Controls.Add(lblTitreGuild);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashBoardForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Guild board";
            Load += DashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitreGuild;
        private Label lblTitrePrestige;
        private Label lblSousPrestige;
        private Label lblSectionAchievements;
        private FlowLayoutPanel achievementsPanel;
        private Label lblSectionMentors;
        private FlowLayoutPanel mentorsPanel;
        private Label lblSectionVenues;
        private FlowLayoutPanel venuesPanel;
        private Label lblSectionDisciplines;
        private Label lblSousDisciplines;
        private FlowLayoutPanel disciplinesPanel;
    }
}
