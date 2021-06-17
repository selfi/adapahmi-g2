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
            this.laserProjectorOnButton = new System.Windows.Forms.Button();
            this.projectionLabel = new System.Windows.Forms.Label();
            this.laserProjectorOffButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelCalibrationAccuracy = new System.Windows.Forms.Label();
            this.textBoxCalibrationAccuracy = new System.Windows.Forms.TextBox();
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
            this.laserProjectorCalibrateButton.Size = new System.Drawing.Size(189, 50);
            this.laserProjectorCalibrateButton.TabIndex = 50;
            this.laserProjectorCalibrateButton.Text = "Calibrate";
            this.laserProjectorCalibrateButton.UseVisualStyleBackColor = false;
            this.laserProjectorCalibrateButton.Click += new System.EventHandler(this.laserProjectorCalibrateButton_Click);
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
            this.panel1.Controls.Add(this.labelCalibrationAccuracy);
            this.panel1.Controls.Add(this.textBoxCalibrationAccuracy);
            this.panel1.Controls.Add(this.laserProjectorCalibrateButton);
            this.panel1.Controls.Add(this.laserProjectorOnButton);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.laserProjectorOffButton);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1024, 94);
            this.panel1.TabIndex = 52;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // labelCalibrationAccuracy
            // 
            this.labelCalibrationAccuracy.AutoSize = true;
            this.labelCalibrationAccuracy.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCalibrationAccuracy.ForeColor = System.Drawing.SystemColors.Desktop;
            this.labelCalibrationAccuracy.Location = new System.Drawing.Point(580, 37);
            this.labelCalibrationAccuracy.Name = "labelCalibrationAccuracy";
            this.labelCalibrationAccuracy.Size = new System.Drawing.Size(184, 25);
            this.labelCalibrationAccuracy.TabIndex = 54;
            this.labelCalibrationAccuracy.Text = "Calibration accuracy";
            this.labelCalibrationAccuracy.Click += new System.EventHandler(this.labelCalibrationAccuracy_Click);
            // 
            // textBoxCalibrationAccuracy
            // 
            this.textBoxCalibrationAccuracy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCalibrationAccuracy.BackColor = System.Drawing.Color.White;
            this.textBoxCalibrationAccuracy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxCalibrationAccuracy.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCalibrationAccuracy.Location = new System.Drawing.Point(785, 37);
            this.textBoxCalibrationAccuracy.Name = "textBoxCalibrationAccuracy";
            this.textBoxCalibrationAccuracy.ReadOnly = true;
            this.textBoxCalibrationAccuracy.Size = new System.Drawing.Size(185, 26);
            this.textBoxCalibrationAccuracy.TabIndex = 53;
            this.textBoxCalibrationAccuracy.Text = "Calibration requreddddd";
            this.textBoxCalibrationAccuracy.TextChanged += new System.EventHandler(this.textBoxCalibrationAccuracy_TextChanged);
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
            this.Size = new System.Drawing.Size(1280, 835);
            this.Load += new System.EventHandler(this.LaserProjectorPage_Load);
            this.panel1.ResumeLayout(false);
            this.laserTableLayoutPanel.ResumeLayout(false);
            this.laserTableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button laserProjectorCalibrateButton;
        private System.Windows.Forms.Button laserProjectorOnButton;
        private System.Windows.Forms.Label projectionLabel;
        private System.Windows.Forms.Button laserProjectorOffButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelCalibrationAccuracy;
        public System.Windows.Forms.TextBox textBoxCalibrationAccuracy;
    }
}
