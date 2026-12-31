namespace projet_2627
{
    partial class MainForm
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
            lblTitle = new Label();
            btnMentors = new HeroAcademy.Presentation.Controls.Tile();
            btnDisciplines = new HeroAcademy.Presentation.Controls.Tile();
            btnVenues = new HeroAcademy.Presentation.Controls.Tile();
            btnTraining = new HeroAcademy.Presentation.Controls.Tile();
            btnCalendar = new HeroAcademy.Presentation.Controls.Tile();
            btnDashBoard = new HeroAcademy.Presentation.Controls.Tile();
            btnMentorSchedules = new HeroAcademy.Presentation.Controls.Tile();
            btnMusic = new Button();
            lblPrestige = new Label();
            lblSubtitle = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Palatino Linotype", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(25, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(275, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Hero Academy";
            // 
            // btnMentors
            // 
            btnMentors.BackColor = Color.Transparent;
            btnMentors.Description = "Recruit and train the masters";
            btnMentors.Location = new Point(52, 187);
            btnMentors.Name = "btnMentors";
            btnMentors.Size = new Size(252, 171);
            btnMentors.Symbol = "⚔";
            btnMentors.TabIndex = 1;
            btnMentors.Title = "Mentors";
            btnMentors.Click += btnMentors_Click;
            // 
            // btnDisciplines
            // 
            btnDisciplines.BackColor = Color.Transparent;
            btnDisciplines.Description = "Sword, magic, archery...";
            btnDisciplines.Location = new Point(351, 190);
            btnDisciplines.Name = "btnDisciplines";
            btnDisciplines.Size = new Size(263, 170);
            btnDisciplines.Symbol = "❖";
            btnDisciplines.TabIndex = 2;
            btnDisciplines.Title = "Disciplines";
            btnDisciplines.Click += btnDisciplines_Click;
            // 
            // btnVenues
            // 
            btnVenues.BackColor = Color.Transparent;
            btnVenues.Description = "Arenas, forests, sanctuaries";
            btnVenues.Location = new Point(671, 190);
            btnVenues.Name = "btnVenues";
            btnVenues.Size = new Size(263, 170);
            btnVenues.Symbol = "♜";
            btnVenues.TabIndex = 3;
            btnVenues.Title = "Venues";
            btnVenues.Click += btnVenues_Click;
            // 
            // btnTraining
            // 
            btnTraining.BackColor = Color.Transparent;
            btnTraining.Description = "Plan the week";
            btnTraining.Location = new Point(976, 190);
            btnTraining.Name = "btnTraining";
            btnTraining.Size = new Size(260, 170);
            btnTraining.Symbol = "⌛";
            btnTraining.TabIndex = 4;
            btnTraining.Title = "Training sessions";
            btnTraining.Click += btnTraining_Click;
            // 
            // btnCalendar
            // 
            btnCalendar.BackColor = Color.Transparent;
            btnCalendar.Description = "The week at a glance";
            btnCalendar.Location = new Point(196, 407);
            btnCalendar.Name = "btnCalendar";
            btnCalendar.Size = new Size(252, 170);
            btnCalendar.Symbol = "☼";
            btnCalendar.TabIndex = 5;
            btnCalendar.Title = "Calendar";
            btnCalendar.Click += btnCalendar_Click;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.Transparent;
            btnDashBoard.Description = "Prestige and achievements";
            btnDashBoard.Location = new Point(506, 407);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(263, 170);
            btnDashBoard.Symbol = "★";
            btnDashBoard.TabIndex = 6;
            btnDashBoard.Title = "Guild board";
            btnDashBoard.Click += btnDashBoard_Click;
            // 
            // btnMentorSchedules
            // 
            btnMentorSchedules.BackColor = Color.Transparent;
            btnMentorSchedules.Description = "Export to CSV";
            btnMentorSchedules.Location = new Point(825, 407);
            btnMentorSchedules.Name = "btnMentorSchedules";
            btnMentorSchedules.Size = new Size(263, 170);
            btnMentorSchedules.Symbol = "✉";
            btnMentorSchedules.TabIndex = 7;
            btnMentorSchedules.Title = "Mentor schedules";
            btnMentorSchedules.Click += btnMentorSchedules_Click;
            // 
            // btnMusic
            // 
            btnMusic.Location = new Point(1115, 108);
            btnMusic.Name = "btnMusic";
            btnMusic.Size = new Size(131, 39);
            btnMusic.TabIndex = 8;
            btnMusic.Text = "Sound : on";
            btnMusic.UseVisualStyleBackColor = true;
            btnMusic.Click += btnMusic_Click;
            // 
            // lblPrestige
            // 
            lblPrestige.AutoSize = true;
            lblPrestige.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrestige.Location = new Point(1013, 43);
            lblPrestige.Name = "lblPrestige";
            lblPrestige.Size = new Size(233, 31);
            lblPrestige.TabIndex = 9;
            lblPrestige.Text = "✦ 100 prestige points";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Palatino Linotype", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(35, 120);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(216, 27);
            lblSubtitle.TabIndex = 10;
            lblSubtitle.Text = "Train tomorrow's heroes";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1316, 697);
            Controls.Add(lblSubtitle);
            Controls.Add(lblPrestige);
            Controls.Add(btnMusic);
            Controls.Add(btnMentorSchedules);
            Controls.Add(btnDashBoard);
            Controls.Add(btnCalendar);
            Controls.Add(btnTraining);
            Controls.Add(btnVenues);
            Controls.Add(btnDisciplines);
            Controls.Add(btnMentors);
            Controls.Add(lblTitle);
            Name = "MainForm";
            Text = "Hero Academy";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private HeroAcademy.Presentation.Controls.Tile btnMentors;
        private HeroAcademy.Presentation.Controls.Tile btnDisciplines;
        private HeroAcademy.Presentation.Controls.Tile btnVenues;
        private HeroAcademy.Presentation.Controls.Tile btnTraining;
        private HeroAcademy.Presentation.Controls.Tile btnCalendar;
        private HeroAcademy.Presentation.Controls.Tile btnDashBoard;
        private HeroAcademy.Presentation.Controls.Tile btnMentorSchedules;
        private Button btnMusic;
        private Label lblPrestige;
        private Label lblSubtitle;
    }
}
