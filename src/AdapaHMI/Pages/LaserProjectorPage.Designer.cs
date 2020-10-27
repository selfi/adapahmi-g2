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
            this.label1 = new System.Windows.Forms.Label();
            this.laserProjectorOffButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelCalibrationAccuracy = new System.Windows.Forms.Label();
            this.textBoxCalibrationAccuracy = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // laserProjectorCalibrateButton
            // 
            this.laserProjectorCalibrateButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorCalibrateButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorCalibrateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorCalibrateButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorCalibrateButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorCalibrateButton.Location = new System.Drawing.Point(370, 24);
            this.laserProjectorCalibrateButton.Name = "laserProjectorCalibrateButton";
            this.laserProjectorCalibrateButton.Size = new System.Drawing.Size(189, 50);
            this.laserProjectorCalibrateButton.TabIndex = 50;
            this.laserProjectorCalibrateButton.Text = "Calibrate";
            this.laserProjectorCalibrateButton.UseVisualStyleBackColor = false;
            this.laserProjectorCalibrateButton.Click += new System.EventHandler(this.laserProjectorCalibrateButton_Click);
            // 
            // laserProjectorOnButton
            // 
            this.laserProjectorOnButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOnButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorOnButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorOnButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorOnButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOnButton.Location = new System.Drawing.Point(134, 24);
            this.laserProjectorOnButton.Name = "laserProjectorOnButton";
            this.laserProjectorOnButton.Size = new System.Drawing.Size(100, 50);
            this.laserProjectorOnButton.TabIndex = 48;
            this.laserProjectorOnButton.Text = "On";
            this.laserProjectorOnButton.UseVisualStyleBackColor = false;
            this.laserProjectorOnButton.Click += new System.EventHandler(this.laserProjectorOnButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(24, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 25);
            this.label1.TabIndex = 47;
            this.label1.Text = "Projection";
            // 
            // laserProjectorOffButton
            // 
            this.laserProjectorOffButton.BackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOffButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.laserProjectorOffButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.laserProjectorOffButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laserProjectorOffButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.laserProjectorOffButton.Location = new System.Drawing.Point(246, 24);
            this.laserProjectorOffButton.Name = "laserProjectorOffButton";
            this.laserProjectorOffButton.Size = new System.Drawing.Size(100, 50);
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
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel1);
            this.Name = "LaserProjectorPage";
            this.Size = new System.Drawing.Size(1280, 835);
            this.Load += new System.EventHandler(this.LaserProjectorPage_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button laserProjectorCalibrateButton;
        private System.Windows.Forms.Button laserProjectorOnButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button laserProjectorOffButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelCalibrationAccuracy;
        public System.Windows.Forms.TextBox textBoxCalibrationAccuracy;
    }
}
