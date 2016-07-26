namespace AdapaHMI.Pages
{
    partial class NavigationPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NavigationPage));
            this.laserProjectorButton = new System.Windows.Forms.Button();
            this.projectsButton = new System.Windows.Forms.Button();
            this.optionsButton = new System.Windows.Forms.Button();
            this.systemStatusButton = new System.Windows.Forms.Button();
            this.eventLogButton = new System.Windows.Forms.Button();
            this.horizontalRuleLabel = new System.Windows.Forms.Label();
            this.pagePanel = new System.Windows.Forms.Panel();
            this.powerButton = new System.Windows.Forms.Button();
            this.selectedPageIndicatorLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // laserProjectorButton
            // 
            this.laserProjectorButton.FlatAppearance.BorderSize = 0;
            this.laserProjectorButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorButton.ForeColor = System.Drawing.Color.Black;
            this.laserProjectorButton.Image = ((System.Drawing.Image)(resources.GetObject("laserProjectorButton.Image")));
            this.laserProjectorButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.laserProjectorButton.Location = new System.Drawing.Point(87, 0);
            this.laserProjectorButton.Margin = new System.Windows.Forms.Padding(0);
            this.laserProjectorButton.Name = "laserProjectorButton";
            this.laserProjectorButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.laserProjectorButton.Size = new System.Drawing.Size(138, 100);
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
            this.projectsButton.Image = global::AdapaHMI.Properties.Resources.layers_icon;
            this.projectsButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.projectsButton.Location = new System.Drawing.Point(0, 0);
            this.projectsButton.Margin = new System.Windows.Forms.Padding(0);
            this.projectsButton.Name = "projectsButton";
            this.projectsButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.projectsButton.Size = new System.Drawing.Size(87, 100);
            this.projectsButton.TabIndex = 9;
            this.projectsButton.TabStop = false;
            this.projectsButton.Text = "Projects";
            this.projectsButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.projectsButton.UseVisualStyleBackColor = false;
            this.projectsButton.Click += new System.EventHandler(this.projectsButton_Click);
            // 
            // optionsButton
            // 
            this.optionsButton.FlatAppearance.BorderSize = 0;
            this.optionsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.optionsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.optionsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.optionsButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optionsButton.ForeColor = System.Drawing.Color.Black;
            this.optionsButton.Image = global::AdapaHMI.Properties.Resources.sliders_icon;
            this.optionsButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.optionsButton.Location = new System.Drawing.Point(865, 0);
            this.optionsButton.Margin = new System.Windows.Forms.Padding(0);
            this.optionsButton.Name = "optionsButton";
            this.optionsButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.optionsButton.Size = new System.Drawing.Size(86, 100);
            this.optionsButton.TabIndex = 14;
            this.optionsButton.TabStop = false;
            this.optionsButton.Text = "Options";
            this.optionsButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.optionsButton.UseVisualStyleBackColor = false;
            this.optionsButton.Click += new System.EventHandler(this.optionsButton_Click);
            // 
            // systemStatusButton
            // 
            this.systemStatusButton.FlatAppearance.BorderSize = 0;
            this.systemStatusButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.systemStatusButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemStatusButton.ForeColor = System.Drawing.Color.Black;
            this.systemStatusButton.Image = global::AdapaHMI.Properties.Resources.red_cross_icon;
            this.systemStatusButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.systemStatusButton.Location = new System.Drawing.Point(325, 0);
            this.systemStatusButton.Margin = new System.Windows.Forms.Padding(0);
            this.systemStatusButton.Name = "systemStatusButton";
            this.systemStatusButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.systemStatusButton.Size = new System.Drawing.Size(130, 100);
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
            this.eventLogButton.Location = new System.Drawing.Point(225, 0);
            this.eventLogButton.Margin = new System.Windows.Forms.Padding(0);
            this.eventLogButton.Name = "eventLogButton";
            this.eventLogButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.eventLogButton.Size = new System.Drawing.Size(100, 100);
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
            this.horizontalRuleLabel.Location = new System.Drawing.Point(0, 100);
            this.horizontalRuleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.horizontalRuleLabel.Name = "horizontalRuleLabel";
            this.horizontalRuleLabel.Size = new System.Drawing.Size(1024, 1);
            this.horizontalRuleLabel.TabIndex = 15;
            // 
            // pagePanel
            // 
            this.pagePanel.Location = new System.Drawing.Point(0, 120);
            this.pagePanel.Margin = new System.Windows.Forms.Padding(0);
            this.pagePanel.Name = "pagePanel";
            this.pagePanel.Size = new System.Drawing.Size(1024, 648);
            this.pagePanel.TabIndex = 1;
            // 
            // powerButton
            // 
            this.powerButton.FlatAppearance.BorderSize = 0;
            this.powerButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.powerButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.powerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.powerButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.powerButton.ForeColor = System.Drawing.Color.Black;
            this.powerButton.Image = global::AdapaHMI.Properties.Resources.power_icon;
            this.powerButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.powerButton.Location = new System.Drawing.Point(951, 0);
            this.powerButton.Margin = new System.Windows.Forms.Padding(0);
            this.powerButton.Name = "powerButton";
            this.powerButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.powerButton.Size = new System.Drawing.Size(73, 100);
            this.powerButton.TabIndex = 16;
            this.powerButton.TabStop = false;
            this.powerButton.Text = "Power";
            this.powerButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.powerButton.UseVisualStyleBackColor = false;
            this.powerButton.Click += new System.EventHandler(this.powerButton_Click);
            // 
            // selectedPageIndicatorLabel
            // 
            this.selectedPageIndicatorLabel.BackColor = System.Drawing.SystemColors.Highlight;
            this.selectedPageIndicatorLabel.Location = new System.Drawing.Point(0, 92);
            this.selectedPageIndicatorLabel.Name = "selectedPageIndicatorLabel";
            this.selectedPageIndicatorLabel.Size = new System.Drawing.Size(87, 8);
            this.selectedPageIndicatorLabel.TabIndex = 17;
            // 
            // NavigationPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.selectedPageIndicatorLabel);
            this.Controls.Add(this.powerButton);
            this.Controls.Add(this.pagePanel);
            this.Controls.Add(this.horizontalRuleLabel);
            this.Controls.Add(this.laserProjectorButton);
            this.Controls.Add(this.projectsButton);
            this.Controls.Add(this.optionsButton);
            this.Controls.Add(this.systemStatusButton);
            this.Controls.Add(this.eventLogButton);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "NavigationPage";
            this.Size = new System.Drawing.Size(1024, 768);
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button laserProjectorButton;
        private System.Windows.Forms.Button projectsButton;
        private System.Windows.Forms.Button optionsButton;
        private System.Windows.Forms.Button systemStatusButton;
        private System.Windows.Forms.Button eventLogButton;
        private System.Windows.Forms.Label horizontalRuleLabel;
        private System.Windows.Forms.Panel pagePanel;
        private System.Windows.Forms.Button powerButton;
        private System.Windows.Forms.Label selectedPageIndicatorLabel;
    }
}
