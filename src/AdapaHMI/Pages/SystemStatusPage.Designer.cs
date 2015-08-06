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
            this.safetyStopButton = new System.Windows.Forms.Button();
            this.connectedLabel = new System.Windows.Forms.Label();
            this.initializedLabel = new System.Windows.Forms.Label();
            this.errorsLabel = new System.Windows.Forms.Label();
            this.homeCalibrationNeededLabel = new System.Windows.Forms.Label();
            this.safetyStopEngagedLabel = new System.Windows.Forms.Label();
            this.pageHeader = new AdapaHMI.TitleLabel();
            this.powerButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // calibrateHomePositionButton
            // 
            this.calibrateHomePositionButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.calibrateHomePositionButton.FlatAppearance.BorderSize = 0;
            this.calibrateHomePositionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calibrateHomePositionButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calibrateHomePositionButton.ForeColor = System.Drawing.Color.White;
            this.calibrateHomePositionButton.Location = new System.Drawing.Point(224, 353);
            this.calibrateHomePositionButton.Name = "calibrateHomePositionButton";
            this.calibrateHomePositionButton.Size = new System.Drawing.Size(200, 100);
            this.calibrateHomePositionButton.TabIndex = 24;
            this.calibrateHomePositionButton.Text = "Calibrate Home Position";
            this.calibrateHomePositionButton.UseVisualStyleBackColor = false;
            this.calibrateHomePositionButton.Click += new System.EventHandler(this.calibrateHomePositionButton_Click);
            // 
            // safetyStopButton
            // 
            this.safetyStopButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.safetyStopButton.FlatAppearance.BorderSize = 0;
            this.safetyStopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.safetyStopButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.safetyStopButton.ForeColor = System.Drawing.Color.White;
            this.safetyStopButton.Location = new System.Drawing.Point(224, 241);
            this.safetyStopButton.Name = "safetyStopButton";
            this.safetyStopButton.Size = new System.Drawing.Size(200, 100);
            this.safetyStopButton.TabIndex = 33;
            this.safetyStopButton.Text = "Disengage Safety Stop";
            this.safetyStopButton.UseVisualStyleBackColor = false;
            this.safetyStopButton.Click += new System.EventHandler(this.safetyStopButton_Click);
            // 
            // connectedLabel
            // 
            this.connectedLabel.BackColor = System.Drawing.Color.Red;
            this.connectedLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.connectedLabel.ForeColor = System.Drawing.Color.White;
            this.connectedLabel.Location = new System.Drawing.Point(12, 55);
            this.connectedLabel.Name = "connectedLabel";
            this.connectedLabel.Size = new System.Drawing.Size(200, 50);
            this.connectedLabel.TabIndex = 34;
            this.connectedLabel.Text = "Disconnected";
            this.connectedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // initializedLabel
            // 
            this.initializedLabel.BackColor = System.Drawing.Color.Red;
            this.initializedLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.initializedLabel.ForeColor = System.Drawing.Color.White;
            this.initializedLabel.Location = new System.Drawing.Point(12, 117);
            this.initializedLabel.Name = "initializedLabel";
            this.initializedLabel.Size = new System.Drawing.Size(200, 50);
            this.initializedLabel.TabIndex = 35;
            this.initializedLabel.Text = "Not Initialized";
            this.initializedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorsLabel
            // 
            this.errorsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(201)))), ((int)(((byte)(67)))));
            this.errorsLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorsLabel.ForeColor = System.Drawing.Color.White;
            this.errorsLabel.Location = new System.Drawing.Point(12, 179);
            this.errorsLabel.Name = "errorsLabel";
            this.errorsLabel.Size = new System.Drawing.Size(200, 50);
            this.errorsLabel.TabIndex = 36;
            this.errorsLabel.Text = "No Errors";
            this.errorsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // homeCalibrationNeededLabel
            // 
            this.homeCalibrationNeededLabel.BackColor = System.Drawing.Color.Gold;
            this.homeCalibrationNeededLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeCalibrationNeededLabel.ForeColor = System.Drawing.Color.White;
            this.homeCalibrationNeededLabel.Location = new System.Drawing.Point(12, 353);
            this.homeCalibrationNeededLabel.Name = "homeCalibrationNeededLabel";
            this.homeCalibrationNeededLabel.Size = new System.Drawing.Size(200, 100);
            this.homeCalibrationNeededLabel.TabIndex = 37;
            this.homeCalibrationNeededLabel.Text = "Home Calibration Needed";
            this.homeCalibrationNeededLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // safetyStopEngagedLabel
            // 
            this.safetyStopEngagedLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(201)))), ((int)(((byte)(67)))));
            this.safetyStopEngagedLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.safetyStopEngagedLabel.ForeColor = System.Drawing.Color.White;
            this.safetyStopEngagedLabel.Location = new System.Drawing.Point(12, 241);
            this.safetyStopEngagedLabel.Name = "safetyStopEngagedLabel";
            this.safetyStopEngagedLabel.Size = new System.Drawing.Size(200, 100);
            this.safetyStopEngagedLabel.TabIndex = 39;
            this.safetyStopEngagedLabel.Text = "Safety Stop Disengaged";
            this.safetyStopEngagedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // powerButton
            // 
            this.powerButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.powerButton.FlatAppearance.BorderSize = 0;
            this.powerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.powerButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.powerButton.ForeColor = System.Drawing.Color.White;
            this.powerButton.Location = new System.Drawing.Point(224, 55);
            this.powerButton.Name = "powerButton";
            this.powerButton.Size = new System.Drawing.Size(200, 50);
            this.powerButton.TabIndex = 40;
            this.powerButton.Text = "Power off";
            this.powerButton.UseVisualStyleBackColor = false;
            this.powerButton.Click += new System.EventHandler(this.powerButton_Click);
            // 
            // SystemStatusPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.powerButton);
            this.Controls.Add(this.safetyStopEngagedLabel);
            this.Controls.Add(this.homeCalibrationNeededLabel);
            this.Controls.Add(this.errorsLabel);
            this.Controls.Add(this.initializedLabel);
            this.Controls.Add(this.connectedLabel);
            this.Controls.Add(this.safetyStopButton);
            this.Controls.Add(this.calibrateHomePositionButton);
            this.Controls.Add(this.pageHeader);
            this.Name = "SystemStatusPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.ResumeLayout(false);

        }

        #endregion

        private TitleLabel pageHeader;
        private System.Windows.Forms.Button calibrateHomePositionButton;
        private System.Windows.Forms.Button safetyStopButton;
        private System.Windows.Forms.Label connectedLabel;
        private System.Windows.Forms.Label initializedLabel;
        private System.Windows.Forms.Label errorsLabel;
        private System.Windows.Forms.Label homeCalibrationNeededLabel;
        private System.Windows.Forms.Label safetyStopEngagedLabel;
        private System.Windows.Forms.Button powerButton;
    }
}
