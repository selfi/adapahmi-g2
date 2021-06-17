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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NavigationPage));
            this.horizontalRuleLabel = new System.Windows.Forms.Label();
            this.pagePanel = new System.Windows.Forms.Panel();
            this.selectedPageIndicatorLabel = new System.Windows.Forms.Label();
            this.maximizeOrMinimizeButton = new System.Windows.Forms.Button();
            this.powerButton = new System.Windows.Forms.Button();
            this.laserProjectorButton = new System.Windows.Forms.Button();
            this.projectsButton = new System.Windows.Forms.Button();
            this.systemStatusButton = new System.Windows.Forms.Button();
            this.titleBar = new System.Windows.Forms.Panel();
            this.bunifuDragControl = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.titleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // horizontalRuleLabel
            // 
            this.horizontalRuleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.horizontalRuleLabel.BackColor = System.Drawing.Color.Silver;
            this.horizontalRuleLabel.Location = new System.Drawing.Point(0, 100);
            this.horizontalRuleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.horizontalRuleLabel.Name = "horizontalRuleLabel";
            this.horizontalRuleLabel.Size = new System.Drawing.Size(1024, 1);
            this.horizontalRuleLabel.TabIndex = 15;
            // 
            // pagePanel
            // 
            this.pagePanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pagePanel.Location = new System.Drawing.Point(0, 101);
            this.pagePanel.Margin = new System.Windows.Forms.Padding(0);
            this.pagePanel.Name = "pagePanel";
            this.pagePanel.Size = new System.Drawing.Size(1027, 668);
            this.pagePanel.TabIndex = 1;
            // 
            // selectedPageIndicatorLabel
            // 
            this.selectedPageIndicatorLabel.BackColor = System.Drawing.SystemColors.Highlight;
            this.selectedPageIndicatorLabel.Location = new System.Drawing.Point(0, 92);
            this.selectedPageIndicatorLabel.Name = "selectedPageIndicatorLabel";
            this.selectedPageIndicatorLabel.Size = new System.Drawing.Size(83, 8);
            this.selectedPageIndicatorLabel.TabIndex = 17;
            // 
            // maximizeOrMinimizeButton
            // 
            this.maximizeOrMinimizeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.maximizeOrMinimizeButton.FlatAppearance.BorderSize = 0;
            this.maximizeOrMinimizeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.maximizeOrMinimizeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.maximizeOrMinimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.maximizeOrMinimizeButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.maximizeOrMinimizeButton.ForeColor = System.Drawing.Color.Black;
            this.maximizeOrMinimizeButton.Image = global::AdapaHMI.Properties.Resources.minimize_window_icon;
            this.maximizeOrMinimizeButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.maximizeOrMinimizeButton.Location = new System.Drawing.Point(815, 0);
            this.maximizeOrMinimizeButton.Margin = new System.Windows.Forms.Padding(0);
            this.maximizeOrMinimizeButton.Name = "maximizeOrMinimizeButton";
            this.maximizeOrMinimizeButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.maximizeOrMinimizeButton.Size = new System.Drawing.Size(126, 100);
            this.maximizeOrMinimizeButton.TabIndex = 18;
            this.maximizeOrMinimizeButton.TabStop = false;
            this.maximizeOrMinimizeButton.Text = "Minimize";
            this.maximizeOrMinimizeButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.maximizeOrMinimizeButton.UseVisualStyleBackColor = false;
            this.maximizeOrMinimizeButton.Click += new System.EventHandler(this.maximizeOrMinimizeButton_Click);
            // 
            // powerButton
            // 
            this.powerButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.powerButton.FlatAppearance.BorderSize = 0;
            this.powerButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.powerButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.powerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.powerButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.powerButton.ForeColor = System.Drawing.Color.Black;
            this.powerButton.Image = global::AdapaHMI.Properties.Resources.power_icon;
            this.powerButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.powerButton.Location = new System.Drawing.Point(944, 0);
            this.powerButton.Margin = new System.Windows.Forms.Padding(0);
            this.powerButton.Name = "powerButton";
            this.powerButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.powerButton.Size = new System.Drawing.Size(80, 100);
            this.powerButton.TabIndex = 16;
            this.powerButton.TabStop = false;
            this.powerButton.Text = "Power";
            this.powerButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.powerButton.UseVisualStyleBackColor = false;
            this.powerButton.Click += new System.EventHandler(this.powerButton_Click);
            // 
            // laserProjectorButton
            // 
            this.laserProjectorButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.laserProjectorButton.FlatAppearance.BorderSize = 0;
            this.laserProjectorButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.laserProjectorButton.ForeColor = System.Drawing.Color.Black;
            this.laserProjectorButton.Image = ((System.Drawing.Image)(resources.GetObject("laserProjectorButton.Image")));
            this.laserProjectorButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.laserProjectorButton.Location = new System.Drawing.Point(209, 0);
            this.laserProjectorButton.Margin = new System.Windows.Forms.Padding(0);
            this.laserProjectorButton.Name = "laserProjectorButton";
            this.laserProjectorButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.laserProjectorButton.Size = new System.Drawing.Size(132, 101);
            this.laserProjectorButton.TabIndex = 11;
            this.laserProjectorButton.TabStop = false;
            this.laserProjectorButton.Text = "Laser Projector";
            this.laserProjectorButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.laserProjectorButton.UseVisualStyleBackColor = false;
            this.laserProjectorButton.Click += new System.EventHandler(this.laserProjectorButton_Click);
            // 
            // projectsButton
            // 
            this.projectsButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.projectsButton.FlatAppearance.BorderSize = 0;
            this.projectsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.projectsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.projectsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.projectsButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectsButton.ForeColor = System.Drawing.Color.Black;
            this.projectsButton.Image = global::AdapaHMI.Properties.Resources.layers_icon;
            this.projectsButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.projectsButton.Location = new System.Drawing.Point(0, 0);
            this.projectsButton.Margin = new System.Windows.Forms.Padding(0);
            this.projectsButton.Name = "projectsButton";
            this.projectsButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.projectsButton.Size = new System.Drawing.Size(83, 101);
            this.projectsButton.TabIndex = 9;
            this.projectsButton.TabStop = false;
            this.projectsButton.Text = "Projects";
            this.projectsButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.projectsButton.UseVisualStyleBackColor = false;
            this.projectsButton.Click += new System.EventHandler(this.projectsButton_Click);
            // 
            // systemStatusButton
            // 
            this.systemStatusButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.systemStatusButton.FlatAppearance.BorderSize = 0;
            this.systemStatusButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.systemStatusButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.systemStatusButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.systemStatusButton.ForeColor = System.Drawing.Color.Black;
            this.systemStatusButton.Image = global::AdapaHMI.Properties.Resources.yellow_exclamation_mark_icon;
            this.systemStatusButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.systemStatusButton.Location = new System.Drawing.Point(83, 0);
            this.systemStatusButton.Margin = new System.Windows.Forms.Padding(0);
            this.systemStatusButton.Name = "systemStatusButton";
            this.systemStatusButton.Padding = new System.Windows.Forms.Padding(5, 22, 5, 10);
            this.systemStatusButton.Size = new System.Drawing.Size(126, 101);
            this.systemStatusButton.TabIndex = 12;
            this.systemStatusButton.TabStop = false;
            this.systemStatusButton.Text = "System Status";
            this.systemStatusButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.systemStatusButton.UseVisualStyleBackColor = false;
            this.systemStatusButton.Click += new System.EventHandler(this.systemStatusButton_Click);
            // 
            // titleBar
            // 
            this.titleBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleBar.Controls.Add(this.laserProjectorButton);
            this.titleBar.Controls.Add(this.maximizeOrMinimizeButton);
            this.titleBar.Controls.Add(this.systemStatusButton);
            this.titleBar.Controls.Add(this.projectsButton);
            this.titleBar.Controls.Add(this.powerButton);
            this.titleBar.Location = new System.Drawing.Point(0, -1);
            this.titleBar.Name = "titleBar";
            this.titleBar.Size = new System.Drawing.Size(1024, 101);
            this.titleBar.TabIndex = 0;
            this.titleBar.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.titleBar_MouseDoubleClick);
            // 
            // bunifuDragControl
            // 
            this.bunifuDragControl.Fixed = true;
            this.bunifuDragControl.Horizontal = true;
            this.bunifuDragControl.TargetControl = this.titleBar;
            this.bunifuDragControl.Vertical = true;
            // 
            // NavigationPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.titleBar);
            this.Controls.Add(this.selectedPageIndicatorLabel);
            this.Controls.Add(this.pagePanel);
            this.Controls.Add(this.horizontalRuleLabel);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "NavigationPage";
            this.Size = new System.Drawing.Size(1027, 769);
            this.Load += new System.EventHandler(this.NavigationPage_Load);
            this.titleBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button laserProjectorButton;
        private System.Windows.Forms.Button projectsButton;
        private System.Windows.Forms.Button systemStatusButton;
        private System.Windows.Forms.Label horizontalRuleLabel;
        private System.Windows.Forms.Panel pagePanel;
        private System.Windows.Forms.Button powerButton;
        private System.Windows.Forms.Label selectedPageIndicatorLabel;
        private System.Windows.Forms.Button maximizeOrMinimizeButton;
        private System.Windows.Forms.Panel titleBar;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl;
    }
}
