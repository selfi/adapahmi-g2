namespace AdapaHMI.Pages
{
    partial class LaserProjectorPage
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
            this.laserProjectorCalibrateButton = new System.Windows.Forms.Button();
            this.laserProjectorOpenLpmButton = new System.Windows.Forms.Button();
            this.laserProjectorOnButton = new System.Windows.Forms.Button();
            this.projectionLabel = new System.Windows.Forms.Label();
            this.laserProjectorOffButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.laserTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.panel1.SuspendLayout();
            this.laserTableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // laserProjectorCalibrateButton
            // 
            this.laserProjectorCalibrateButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.laserProjectorCalibrateButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.laserProjectorCalibrateButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorCalibrateButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorCalibrateButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorCalibrateButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorCalibrateButton.Location = new System.Drawing.Point(429, 3);
            this.laserProjectorCalibrateButton.Name = "laserProjectorCalibrateButton";
            this.laserProjectorCalibrateButton.Size = new System.Drawing.Size(255, 50);
            this.laserProjectorCalibrateButton.TabIndex = 50;
            this.laserProjectorCalibrateButton.Text = "Calibrate";
            this.laserProjectorCalibrateButton.UseVisualStyleBackColor = false;
            this.laserProjectorCalibrateButton.Click += new System.EventHandler(this.laserProjectorCalibrateButton_Click);
            // 
            // laserProjectorOpenLpmButton
            // 
            this.laserProjectorOpenLpmButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.laserProjectorOpenLpmButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.laserProjectorOpenLpmButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorOpenLpmButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOpenLpmButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorOpenLpmButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorOpenLpmButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorOpenLpmButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorOpenLpmButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOpenLpmButton.Location = new System.Drawing.Point(690, 3);
            this.laserProjectorOpenLpmButton.Name = "laserProjectorOpenLpmButton";
            this.laserProjectorOpenLpmButton.Size = new System.Drawing.Size(255, 50);
            this.laserProjectorOpenLpmButton.TabIndex = 51;
            this.laserProjectorOpenLpmButton.Text = "Open LPM";
            this.laserProjectorOpenLpmButton.UseVisualStyleBackColor = false;
            this.laserProjectorOpenLpmButton.Click += new System.EventHandler(this.laserProjectorOpenLpmButton_Click);
            // 
            // laserProjectorOnButton
            // 
            this.laserProjectorOnButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.laserProjectorOnButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.laserProjectorOnButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOnButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorOnButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorOnButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOnButton.Location = new System.Drawing.Point(226, 3);
            this.laserProjectorOnButton.Name = "laserProjectorOnButton";
            this.laserProjectorOnButton.Size = new System.Drawing.Size(94, 50);
            this.laserProjectorOnButton.TabIndex = 48;
            this.laserProjectorOnButton.Text = "On";
            this.laserProjectorOnButton.UseVisualStyleBackColor = false;
            this.laserProjectorOnButton.Click += new System.EventHandler(this.laserProjectorOnButton_Click);
            // 
            // projectionLabel
            // 
            this.projectionLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.projectionLabel.AutoSize = true;
            this.projectionLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectionLabel.ForeColor = System.Drawing.Color.Black;
            this.projectionLabel.Location = new System.Drawing.Point(121, 15);
            this.projectionLabel.Name = "projectionLabel";
            this.projectionLabel.Size = new System.Drawing.Size(98, 25);
            this.projectionLabel.TabIndex = 47;
            this.projectionLabel.Text = "Projection";
            // 
            // laserProjectorOffButton
            // 
            this.laserProjectorOffButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.laserProjectorOffButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.laserProjectorOffButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOffButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorOffButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorOffButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOffButton.Location = new System.Drawing.Point(326, 3);
            this.laserProjectorOffButton.Name = "laserProjectorOffButton";
            this.laserProjectorOffButton.Size = new System.Drawing.Size(94, 50);
            this.laserProjectorOffButton.TabIndex = 49;
            this.laserProjectorOffButton.Text = "Off";
            this.laserProjectorOffButton.UseVisualStyleBackColor = false;
            this.laserProjectorOffButton.Click += new System.EventHandler(this.laserProjectorOffButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.laserTableLayoutPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1024, 98);
            this.panel1.TabIndex = 52;
            // 
            // laserTableLayoutPanel
            // 
            this.laserTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.laserTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.laserTableLayoutPanel.ColumnCount = 5;
            this.laserTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.73065F));
            this.laserTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.26935F));
            this.laserTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            this.laserTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 262F));
            this.laserTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 336F));
            this.laserTableLayoutPanel.Controls.Add(this.laserProjectorOpenLpmButton, 4, 0);
            this.laserTableLayoutPanel.Controls.Add(this.laserProjectorCalibrateButton, 3, 0);
            this.laserTableLayoutPanel.Controls.Add(this.laserProjectorOffButton, 2, 0);
            this.laserTableLayoutPanel.Controls.Add(this.laserProjectorOnButton, 1, 0);
            this.laserTableLayoutPanel.Controls.Add(this.projectionLabel, 0, 0);
            this.laserTableLayoutPanel.Location = new System.Drawing.Point(0, 22);
            this.laserTableLayoutPanel.Name = "laserTableLayoutPanel";
            this.laserTableLayoutPanel.RowCount = 1;
            this.laserTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.laserTableLayoutPanel.Size = new System.Drawing.Size(1024, 56);
            this.laserTableLayoutPanel.TabIndex = 53;
            // 
            // LaserProjectorPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel1);
            this.Name = "LaserProjectorPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.Load += new System.EventHandler(this.LaserProjectorPage_Load);
            this.panel1.ResumeLayout(false);
            this.laserTableLayoutPanel.ResumeLayout(false);
            this.laserTableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button laserProjectorCalibrateButton;
        private System.Windows.Forms.Button laserProjectorOpenLpmButton;
        private System.Windows.Forms.Button laserProjectorOnButton;
        private System.Windows.Forms.Label projectionLabel;
        private System.Windows.Forms.Button laserProjectorOffButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel laserTableLayoutPanel;
    }
}
