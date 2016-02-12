namespace AdapaHMI.Pages
{
    partial class SystemStatusPage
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
            this.calibrateHomePositionButton = new System.Windows.Forms.Button();
            this.drivePowerButton = new System.Windows.Forms.Button();
            this.errorsLabel = new System.Windows.Forms.Label();
            this.homeCalibrationNeededLabel = new System.Windows.Forms.Label();
            this.drivePowerLabel = new System.Windows.Forms.Label();
            this.pageHeader = new AdapaHMI.TitleLabel();
            this.SuspendLayout();
            // 
            // calibrateHomePositionButton
            // 
            this.calibrateHomePositionButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.calibrateHomePositionButton.FlatAppearance.BorderSize = 0;
            this.calibrateHomePositionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calibrateHomePositionButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calibrateHomePositionButton.ForeColor = System.Drawing.Color.White;
            this.calibrateHomePositionButton.Location = new System.Drawing.Point(12, 167);
            this.calibrateHomePositionButton.Name = "calibrateHomePositionButton";
            this.calibrateHomePositionButton.Size = new System.Drawing.Size(200, 100);
            this.calibrateHomePositionButton.TabIndex = 24;
            this.calibrateHomePositionButton.Text = "Calibrate Home Position";
            this.calibrateHomePositionButton.UseVisualStyleBackColor = false;
            this.calibrateHomePositionButton.Click += new System.EventHandler(this.calibrateHomePositionButton_Click);
            // 
            // drivePowerButton
            // 
            this.drivePowerButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.drivePowerButton.FlatAppearance.BorderSize = 0;
            this.drivePowerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.drivePowerButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.drivePowerButton.ForeColor = System.Drawing.Color.White;
            this.drivePowerButton.Location = new System.Drawing.Point(224, 167);
            this.drivePowerButton.Name = "drivePowerButton";
            this.drivePowerButton.Size = new System.Drawing.Size(200, 100);
            this.drivePowerButton.TabIndex = 33;
            this.drivePowerButton.Text = "Turn Drive Power Off";
            this.drivePowerButton.UseVisualStyleBackColor = false;
            this.drivePowerButton.Click += new System.EventHandler(this.drivePowerButton_Click);
            // 
            // errorsLabel
            // 
            this.errorsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(201)))), ((int)(((byte)(67)))));
            this.errorsLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorsLabel.ForeColor = System.Drawing.Color.White;
            this.errorsLabel.Location = new System.Drawing.Point(436, 55);
            this.errorsLabel.Name = "errorsLabel";
            this.errorsLabel.Size = new System.Drawing.Size(200, 100);
            this.errorsLabel.TabIndex = 36;
            this.errorsLabel.Text = "No Errors";
            this.errorsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // homeCalibrationNeededLabel
            // 
            this.homeCalibrationNeededLabel.BackColor = System.Drawing.Color.Gold;
            this.homeCalibrationNeededLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeCalibrationNeededLabel.ForeColor = System.Drawing.Color.White;
            this.homeCalibrationNeededLabel.Location = new System.Drawing.Point(12, 55);
            this.homeCalibrationNeededLabel.Name = "homeCalibrationNeededLabel";
            this.homeCalibrationNeededLabel.Size = new System.Drawing.Size(200, 100);
            this.homeCalibrationNeededLabel.TabIndex = 37;
            this.homeCalibrationNeededLabel.Text = "Home Calibration Needed";
            this.homeCalibrationNeededLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // drivePowerLabel
            // 
            this.drivePowerLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(201)))), ((int)(((byte)(67)))));
            this.drivePowerLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.drivePowerLabel.ForeColor = System.Drawing.Color.White;
            this.drivePowerLabel.Location = new System.Drawing.Point(224, 55);
            this.drivePowerLabel.Name = "drivePowerLabel";
            this.drivePowerLabel.Size = new System.Drawing.Size(200, 100);
            this.drivePowerLabel.TabIndex = 39;
            this.drivePowerLabel.Text = "Drive Power On";
            this.drivePowerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.White;
            this.pageHeader.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pageHeader.Location = new System.Drawing.Point(0, 0);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(1024, 43);
            this.pageHeader.TabIndex = 2;
            this.pageHeader.Title = "System Status";
            // 
            // SystemStatusPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.drivePowerLabel);
            this.Controls.Add(this.homeCalibrationNeededLabel);
            this.Controls.Add(this.errorsLabel);
            this.Controls.Add(this.drivePowerButton);
            this.Controls.Add(this.calibrateHomePositionButton);
            this.Controls.Add(this.pageHeader);
            this.Name = "SystemStatusPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.ResumeLayout(false);

        }

        #endregion

        private TitleLabel pageHeader;
        private System.Windows.Forms.Button calibrateHomePositionButton;
        private System.Windows.Forms.Button drivePowerButton;
        private System.Windows.Forms.Label errorsLabel;
        private System.Windows.Forms.Label homeCalibrationNeededLabel;
        private System.Windows.Forms.Label drivePowerLabel;
    }
}
