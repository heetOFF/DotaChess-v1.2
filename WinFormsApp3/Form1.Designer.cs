using WinFormsApp3;

namespace DOTA_CHESS__release_v1._0_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLeftAbilities;
        private System.Windows.Forms.Panel panelCenterMap;
        private System.Windows.Forms.Panel panelRightLogs;
        private System.Windows.Forms.Panel panelBottomHeroes;
        private System.Windows.Forms.Button btnEndTurn;
        private System.Windows.Forms.Button btnGiveTurn;

        private void InitializeComponent()
        {
            panelLeftAbilities = new Panel();
            btnEndTurn = new Button();
            btnGiveTurn = new Button();
            panelCenterMap = new DoubleBufferedPanel();
            panelRightLogs = new Panel();
            panelBottomHeroes = new Panel();
            panelLeftAbilities.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeftAbilities
            // 
            panelLeftAbilities.BackColor = Color.LightGray;
            panelLeftAbilities.Controls.Add(btnEndTurn);
            panelLeftAbilities.Controls.Add(btnGiveTurn);
            panelLeftAbilities.Dock = DockStyle.Left;
            panelLeftAbilities.Location = new Point(0, 0);
            panelLeftAbilities.Name = "panelLeftAbilities";
            panelLeftAbilities.Size = new Size(270, 800);
            panelLeftAbilities.TabIndex = 3;
            panelLeftAbilities.Paint += PanelLeftAbilities_Paint;
            panelLeftAbilities.MouseClick += PanelLeftAbilities_MouseClick;
            // 
            // btnEndTurn
            // 
            btnEndTurn.BackColor = Color.LightGreen;
            btnEndTurn.FlatAppearance.BorderSize = 2;
            btnEndTurn.FlatStyle = FlatStyle.Flat;
            btnEndTurn.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnEndTurn.ForeColor = Color.Black;
            btnEndTurn.Location = new Point(10, 650);
            btnEndTurn.Name = "btnEndTurn";
            btnEndTurn.Size = new Size(130, 45);
            btnEndTurn.TabIndex = 0;
            btnEndTurn.Text = "Конец хода";
            btnEndTurn.UseVisualStyleBackColor = false;
            btnEndTurn.Click += BtnEndTurn_Click;
            // 
            // btnGiveTurn
            // 
            btnGiveTurn.BackColor = Color.LightBlue;
            btnGiveTurn.FlatAppearance.BorderSize = 2;
            btnGiveTurn.FlatStyle = FlatStyle.Flat;
            btnGiveTurn.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnGiveTurn.ForeColor = Color.Black;
            btnGiveTurn.Location = new Point(150, 650);
            btnGiveTurn.Name = "btnGiveTurn";
            btnGiveTurn.Size = new Size(120, 45);
            btnGiveTurn.TabIndex = 1;
            btnGiveTurn.Text = "Give Turn";
            btnGiveTurn.UseVisualStyleBackColor = false;
            btnGiveTurn.Click += BtnGiveTurn_Click;
            // 
            // panelCenterMap
            // 
            panelCenterMap.BackColor = Color.Transparent;
            panelCenterMap.Dock = DockStyle.Fill;
            panelCenterMap.Location = new Point(270, 0);
            panelCenterMap.Name = "panelCenterMap";
            panelCenterMap.Size = new Size(850, 620);
            panelCenterMap.TabIndex = 0;
            panelCenterMap.Paint += PanelCenterMap_Paint;
            panelCenterMap.MouseClick += PanelCenterMap_MouseClick;
            // 
            // panelRightLogs
            // 
            panelRightLogs.BackColor = Color.DarkGray;
            panelRightLogs.Dock = DockStyle.Right;
            panelRightLogs.Location = new Point(1120, 0);
            panelRightLogs.Name = "panelRightLogs";
            panelRightLogs.Size = new Size(280, 800);
            panelRightLogs.TabIndex = 2;
            panelRightLogs.Paint += PanelRightLogs_Paint;
            // 
            // panelBottomHeroes
            // 
            panelBottomHeroes.BackColor = Color.LightGray;
            panelBottomHeroes.Dock = DockStyle.Bottom;
            panelBottomHeroes.Location = new Point(270, 620);
            panelBottomHeroes.Name = "panelBottomHeroes";
            panelBottomHeroes.Size = new Size(850, 180);
            panelBottomHeroes.TabIndex = 1;
            panelBottomHeroes.Paint += PanelBottomHeroes_Paint;
            panelBottomHeroes.MouseClick += PanelBottomHeroes_MouseClick;
            // 
            // Form1
            // 
            ClientSize = new Size(1400, 800);
            Controls.Add(panelCenterMap);
            Controls.Add(panelBottomHeroes);
            Controls.Add(panelRightLogs);
            Controls.Add(panelLeftAbilities);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DOTA Chess Game - Dev 0.6";
            panelLeftAbilities.ResumeLayout(false);
            ResumeLayout(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
    }
}
