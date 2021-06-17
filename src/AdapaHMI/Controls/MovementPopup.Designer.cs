namespace AdapaHMI.Controls
{
    partial class MovementPopup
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
            this.titleLabel = new AdapaHMI.Controls.TitleLabel();
            this.timeRemainingLabel = new System.Windows.Forms.Label();
            this.progressBarBackgroundPanel = new System.Windows.Forms.Panel();
            this.progressBarPanel = new System.Windows.Forms.Panel();
            this.stopButton = new System.Windows.Forms.Button();
            this.progressBarBackgroundPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.White;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(0, 15);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(667, 47);
            this.titleLabel.TabIndex = 11;
            this.titleLabel.Title = "Shaping... 67%";
            // 
            // timeRemainingLabel
            // 
            this.timeRemainingLabel.AutoSize = true;
            this.timeRemainingLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timeRemainingLabel.Location = new System.Drawing.Point(16, 82);
            this.timeRemainingLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.timeRemainingLabel.MaximumSize = new System.Drawing.Size(635, 0);
            this.timeRemainingLabel.Name = "timeRemainingLabel";
            this.timeRemainingLabel.Size = new System.Drawing.Size(445, 32);
            this.timeRemainingLabel.TabIndex = 12;
            this.timeRemainingLabel.Text = "Time remaining: 15 minutes, 53 seconds";
            // 
            // progressBarBackgroundPanel
            // 
            this.progressBarBackgroundPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.progressBarBackgroundPanel.Controls.Add(this.progressBarPanel);
            this.progressBarBackgroundPanel.Location = new System.Drawing.Point(23, 128);
            this.progressBarBackgroundPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBarBackgroundPanel.Name = "progressBarBackgroundPanel";
            this.progressBarBackgroundPanel.Size = new System.Drawing.Size(619, 62);
            this.progressBarBackgroundPanel.TabIndex = 13;
            // 
            // progressBarPanel
            // 
            this.progressBarPanel.BackColor = System.Drawing.SystemColors.Highlight;
            this.progressBarPanel.Location = new System.Drawing.Point(0, 0);
            this.progressBarPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBarPanel.Name = "progressBarPanel";
            this.progressBarPanel.Size = new System.Drawing.Size(0, 62);
            this.progressBarPanel.TabIndex = 14;
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.White;
            this.stopButton.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.stopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.stopButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stopButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stopButton.ForeColor = System.Drawing.Color.Red;
            this.stopButton.Location = new System.Drawing.Point(23, 210);
            this.stopButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(619, 62);
            this.stopButton.TabIndex = 80;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // MovementPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(667, 293);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.progressBarBackgroundPanel);
            this.Controls.Add(this.timeRemainingLabel);
            this.Controls.Add(this.titleLabel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MovementPopup";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MovementPopup";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MovementPopup_FormClosing);
            this.Load += new System.EventHandler(this.MovementPopup_Load);
            this.progressBarBackgroundPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TitleLabel titleLabel;
        private System.Windows.Forms.Label timeRemainingLabel;
        private System.Windows.Forms.Panel progressBarBackgroundPanel;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Panel progressBarPanel;
    }
}