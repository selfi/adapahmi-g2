namespace AdapaHMI
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.selectedPageIndicatorLabel = new System.Windows.Forms.Label();
            this.pagePanel = new System.Windows.Forms.Panel();
            this.horizontalRuleLabel = new System.Windows.Forms.Label();
            this.laserProjectorButton = new System.Windows.Forms.Button();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.projectsButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.systemStatusButton = new System.Windows.Forms.Button();
            this.eventLogButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // selectedPageIndicatorLabel
            // 
            this.selectedPageIndicatorLabel.BackColor = System.Drawing.SystemColors.Highlight;
            this.selectedPageIndicatorLabel.Location = new System.Drawing.Point(260, 92);
            this.selectedPageIndicatorLabel.Name = "selectedPageIndicatorLabel";
            this.selectedPageIndicatorLabel.Size = new System.Drawing.Size(87, 8);
            this.selectedPageIndicatorLabel.TabIndex = 3;
            // 
            // pagePanel
            // 
            this.pagePanel.Location = new System.Drawing.Point(0, 120);
            this.pagePanel.Name = "pagePanel";
            this.pagePanel.Size = new System.Drawing.Size(1024, 648);
            this.pagePanel.TabIndex = 1;
            // 
            // horizontalRuleLabel
            // 
            this.horizontalRuleLabel.BackColor = System.Drawing.Color.Silver;
            this.horizontalRuleLabel.Location = new System.Drawing.Point(0, 100);
            this.horizontalRuleLabel.Name = "horizontalRuleLabel";
            this.horizontalRuleLabel.Size = new System.Drawing.Size(1024, 1);
            this.horizontalRuleLabel.TabIndex = 9;
            // 
            // laserProjectorButton
            // 
            this.laserProjectorButton.FlatAppearance.BorderSize = 0;
            this.laserProjectorButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorButton.ForeColor = System.Drawing.Color.Black;
            this.laserProjectorButton.Image = global::AdapaHMI.Properties.Resources.laserprojector_icon;
            this.laserProjectorButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.laserProjectorButton.Location = new System.Drawing.Point(347, 0);
            this.laserProjectorButton.Margin = new System.Windows.Forms.Padding(0);
            this.laserProjectorButton.Name = "laserProjectorButton";
            this.laserProjectorButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.laserProjectorButton.Size = new System.Drawing.Size(138, 100);
            this.laserProjectorButton.TabIndex = 4;
            this.laserProjectorButton.TabStop = false;
            this.laserProjectorButton.Text = "Laser Projector";
            this.laserProjectorButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.laserProjectorButton.UseVisualStyleBackColor = false;
            this.laserProjectorButton.Click += new System.EventHandler(this.laserProjectorButton_Click);
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("logoPictureBox.Image")));
            this.logoPictureBox.Location = new System.Drawing.Point(0, 0);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(230, 100);
            this.logoPictureBox.TabIndex = 2;
            this.logoPictureBox.TabStop = false;
            // 
            // projectsButton
            // 
            this.projectsButton.FlatAppearance.BorderSize = 0;
            this.projectsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.projectsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.projectsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.projectsButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.projectsButton.ForeColor = System.Drawing.Color.Black;
            this.projectsButton.Image = global::AdapaHMI.Properties.Resources.projects_icon;
            this.projectsButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.projectsButton.Location = new System.Drawing.Point(260, 0);
            this.projectsButton.Margin = new System.Windows.Forms.Padding(0);
            this.projectsButton.Name = "projectsButton";
            this.projectsButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.projectsButton.Size = new System.Drawing.Size(87, 100);
            this.projectsButton.TabIndex = 1;
            this.projectsButton.TabStop = false;
            this.projectsButton.Text = "Projects";
            this.projectsButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.projectsButton.UseVisualStyleBackColor = false;
            this.projectsButton.Click += new System.EventHandler(this.projectsButton_Click);
            // 
            // settingsButton
            // 
            this.settingsButton.FlatAppearance.BorderSize = 0;
            this.settingsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.settingsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.settingsButton.ForeColor = System.Drawing.Color.Black;
            this.settingsButton.Image = global::AdapaHMI.Properties.Resources.settings_icon;
            this.settingsButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.settingsButton.Location = new System.Drawing.Point(936, 0);
            this.settingsButton.Margin = new System.Windows.Forms.Padding(0);
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.settingsButton.Size = new System.Drawing.Size(88, 100);
            this.settingsButton.TabIndex = 8;
            this.settingsButton.TabStop = false;
            this.settingsButton.Text = "Settings";
            this.settingsButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.settingsButton.UseVisualStyleBackColor = false;
            this.settingsButton.Click += new System.EventHandler(this.settingsButton_Click);
            // 
            // systemStatusButton
            // 
            this.systemStatusButton.FlatAppearance.BorderSize = 0;
            this.systemStatusButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.systemStatusButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemStatusButton.ForeColor = System.Drawing.Color.Black;
            this.systemStatusButton.Image = global::AdapaHMI.Properties.Resources.status_error_icon;
            this.systemStatusButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.systemStatusButton.Location = new System.Drawing.Point(806, 0);
            this.systemStatusButton.Margin = new System.Windows.Forms.Padding(0);
            this.systemStatusButton.Name = "systemStatusButton";
            this.systemStatusButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.systemStatusButton.Size = new System.Drawing.Size(130, 100);
            this.systemStatusButton.TabIndex = 6;
            this.systemStatusButton.TabStop = false;
            this.systemStatusButton.Text = "System Status";
            this.systemStatusButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.systemStatusButton.UseVisualStyleBackColor = false;
            this.systemStatusButton.Click += new System.EventHandler(this.systemStatusButton_Click);
            // 
            // eventLogButton
            // 
            this.eventLogButton.FlatAppearance.BorderSize = 0;
            this.eventLogButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.eventLogButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.eventLogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eventLogButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventLogButton.ForeColor = System.Drawing.Color.Black;
            this.eventLogButton.Image = ((System.Drawing.Image)(resources.GetObject("eventLogButton.Image")));
            this.eventLogButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.eventLogButton.Location = new System.Drawing.Point(706, 0);
            this.eventLogButton.Margin = new System.Windows.Forms.Padding(0);
            this.eventLogButton.Name = "eventLogButton";
            this.eventLogButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.eventLogButton.Size = new System.Drawing.Size(100, 100);
            this.eventLogButton.TabIndex = 7;
            this.eventLogButton.TabStop = false;
            this.eventLogButton.Text = "Event Log";
            this.eventLogButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.eventLogButton.UseVisualStyleBackColor = false;
            this.eventLogButton.Click += new System.EventHandler(this.eventLogButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.selectedPageIndicatorLabel);
            this.Controls.Add(this.horizontalRuleLabel);
            this.Controls.Add(this.laserProjectorButton);
            this.Controls.Add(this.pagePanel);
            this.Controls.Add(this.logoPictureBox);
            this.Controls.Add(this.projectsButton);
            this.Controls.Add(this.settingsButton);
            this.Controls.Add(this.systemStatusButton);
            this.Controls.Add(this.eventLogButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label selectedPageIndicatorLabel;
        private System.Windows.Forms.Panel pagePanel;
        private System.Windows.Forms.Button eventLogButton;
        private System.Windows.Forms.Button systemStatusButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button projectsButton;
        private System.Windows.Forms.Button laserProjectorButton;
        private System.Windows.Forms.Label horizontalRuleLabel;
    }
}