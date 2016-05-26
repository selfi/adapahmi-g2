namespace AdapaHMI
{
    partial class MainPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPage));
            this.selectedPageIndicatorLabel = new System.Windows.Forms.Label();
            this.laserProjectorButton = new System.Windows.Forms.Button();
            this.projectsButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.systemStatusButton = new System.Windows.Forms.Button();
            this.eventLogButton = new System.Windows.Forms.Button();
            this.horizontalRuleLabel = new System.Windows.Forms.Label();
            this.pagePanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // selectedPageIndicatorLabel
            // 
            this.selectedPageIndicatorLabel.BackColor = System.Drawing.SystemColors.Highlight;
            this.selectedPageIndicatorLabel.Location = new System.Drawing.Point(353, 112);
            this.selectedPageIndicatorLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.selectedPageIndicatorLabel.Name = "selectedPageIndicatorLabel";
            this.selectedPageIndicatorLabel.Size = new System.Drawing.Size(116, 10);
            this.selectedPageIndicatorLabel.TabIndex = 10;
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
            this.laserProjectorButton.Location = new System.Drawing.Point(471, -1);
            this.laserProjectorButton.Margin = new System.Windows.Forms.Padding(0);
            this.laserProjectorButton.Name = "laserProjectorButton";
            this.laserProjectorButton.Padding = new System.Windows.Forms.Padding(7, 27, 7, 12);
            this.laserProjectorButton.Size = new System.Drawing.Size(184, 123);
            this.laserProjectorButton.TabIndex = 11;
            this.laserProjectorButton.TabStop = false;
            this.laserProjectorButton.Text = "Laser Projector";
            this.laserProjectorButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.laserProjectorButton.UseVisualStyleBackColor = false;
            this.laserProjectorButton.Click += new System.EventHandler(this.laserProjectorButton_Click);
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
            this.projectsButton.Location = new System.Drawing.Point(353, -1);
            this.projectsButton.Margin = new System.Windows.Forms.Padding(0);
            this.projectsButton.Name = "projectsButton";
            this.projectsButton.Padding = new System.Windows.Forms.Padding(7, 27, 7, 12);
            this.projectsButton.Size = new System.Drawing.Size(116, 123);
            this.projectsButton.TabIndex = 9;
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
            this.settingsButton.Location = new System.Drawing.Point(1255, -1);
            this.settingsButton.Margin = new System.Windows.Forms.Padding(0);
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Padding = new System.Windows.Forms.Padding(7, 27, 7, 12);
            this.settingsButton.Size = new System.Drawing.Size(117, 123);
            this.settingsButton.TabIndex = 14;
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
            this.systemStatusButton.Location = new System.Drawing.Point(1081, -1);
            this.systemStatusButton.Margin = new System.Windows.Forms.Padding(0);
            this.systemStatusButton.Name = "systemStatusButton";
            this.systemStatusButton.Padding = new System.Windows.Forms.Padding(7, 27, 7, 12);
            this.systemStatusButton.Size = new System.Drawing.Size(173, 123);
            this.systemStatusButton.TabIndex = 12;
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
            this.eventLogButton.Location = new System.Drawing.Point(948, -1);
            this.eventLogButton.Margin = new System.Windows.Forms.Padding(0);
            this.eventLogButton.Name = "eventLogButton";
            this.eventLogButton.Padding = new System.Windows.Forms.Padding(7, 27, 7, 12);
            this.eventLogButton.Size = new System.Drawing.Size(133, 123);
            this.eventLogButton.TabIndex = 13;
            this.eventLogButton.TabStop = false;
            this.eventLogButton.Text = "Event Log";
            this.eventLogButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.eventLogButton.UseVisualStyleBackColor = false;
            this.eventLogButton.Click += new System.EventHandler(this.eventLogButton_Click);
            // 
            // horizontalRuleLabel
            // 
            this.horizontalRuleLabel.BackColor = System.Drawing.Color.Silver;
            this.horizontalRuleLabel.Location = new System.Drawing.Point(349, 122);
            this.horizontalRuleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.horizontalRuleLabel.Name = "horizontalRuleLabel";
            this.horizontalRuleLabel.Size = new System.Drawing.Size(1023, 1);
            this.horizontalRuleLabel.TabIndex = 15;
            // 
            // pagePanel
            // 
            this.pagePanel.Location = new System.Drawing.Point(8, 126);
            this.pagePanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pagePanel.Name = "pagePanel";
            this.pagePanel.Size = new System.Drawing.Size(1365, 798);
            this.pagePanel.TabIndex = 16;
            // 
            // MainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pagePanel);
            this.Controls.Add(this.horizontalRuleLabel);
            this.Controls.Add(this.selectedPageIndicatorLabel);
            this.Controls.Add(this.laserProjectorButton);
            this.Controls.Add(this.projectsButton);
            this.Controls.Add(this.settingsButton);
            this.Controls.Add(this.systemStatusButton);
            this.Controls.Add(this.eventLogButton);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "MainPage";
            this.Size = new System.Drawing.Size(1739, 926);
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label selectedPageIndicatorLabel;
        private System.Windows.Forms.Button laserProjectorButton;
        private System.Windows.Forms.Button projectsButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button systemStatusButton;
        private System.Windows.Forms.Button eventLogButton;
        private System.Windows.Forms.Label horizontalRuleLabel;
        private System.Windows.Forms.Panel pagePanel;
    }
}
