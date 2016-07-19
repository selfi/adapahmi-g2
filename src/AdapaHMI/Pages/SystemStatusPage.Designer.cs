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
            this.motorNotRespondingLabel = new System.Windows.Forms.Label();
            this.motorDrivePowerLossLabel = new System.Windows.Forms.Label();
            this.motorOverTemperatureLabel = new System.Windows.Forms.Label();
            this.motorDriverFault = new System.Windows.Forms.Label();
            this.motorDriverOverCurrentLabel = new System.Windows.Forms.Label();
            this.motorEncoderMisalignmentLabel = new System.Windows.Forms.Label();
            this.movementControllerNotRespondingLabel = new System.Windows.Forms.Label();
            this.errorsInfoButton = new System.Windows.Forms.Button();
            this.pageHeader = new AdapaHMI.Controls.TitleLabel();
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
            this.errorsLabel.Size = new System.Drawing.Size(364, 100);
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
            // motorNotRespondingLabel
            // 
            this.motorNotRespondingLabel.BackColor = System.Drawing.Color.Red;
            this.motorNotRespondingLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorNotRespondingLabel.ForeColor = System.Drawing.Color.White;
            this.motorNotRespondingLabel.Location = new System.Drawing.Point(436, 331);
            this.motorNotRespondingLabel.Name = "motorNotRespondingLabel";
            this.motorNotRespondingLabel.Size = new System.Drawing.Size(364, 40);
            this.motorNotRespondingLabel.TabIndex = 40;
            this.motorNotRespondingLabel.Text = "Motor Not Responding";
            this.motorNotRespondingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // motorDrivePowerLossLabel
            // 
            this.motorDrivePowerLossLabel.BackColor = System.Drawing.Color.Red;
            this.motorDrivePowerLossLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorDrivePowerLossLabel.ForeColor = System.Drawing.Color.White;
            this.motorDrivePowerLossLabel.Location = new System.Drawing.Point(436, 279);
            this.motorDrivePowerLossLabel.Name = "motorDrivePowerLossLabel";
            this.motorDrivePowerLossLabel.Size = new System.Drawing.Size(364, 40);
            this.motorDrivePowerLossLabel.TabIndex = 41;
            this.motorDrivePowerLossLabel.Text = "Motor Drive Power Loss";
            this.motorDrivePowerLossLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // motorOverTemperatureLabel
            // 
            this.motorOverTemperatureLabel.BackColor = System.Drawing.Color.Red;
            this.motorOverTemperatureLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorOverTemperatureLabel.ForeColor = System.Drawing.Color.White;
            this.motorOverTemperatureLabel.Location = new System.Drawing.Point(436, 539);
            this.motorOverTemperatureLabel.Name = "motorOverTemperatureLabel";
            this.motorOverTemperatureLabel.Size = new System.Drawing.Size(364, 40);
            this.motorOverTemperatureLabel.TabIndex = 42;
            this.motorOverTemperatureLabel.Text = "Motor Over Temperature";
            this.motorOverTemperatureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // motorDriverFault
            // 
            this.motorDriverFault.BackColor = System.Drawing.Color.Red;
            this.motorDriverFault.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorDriverFault.ForeColor = System.Drawing.Color.White;
            this.motorDriverFault.Location = new System.Drawing.Point(436, 591);
            this.motorDriverFault.Name = "motorDriverFault";
            this.motorDriverFault.Size = new System.Drawing.Size(364, 40);
            this.motorDriverFault.TabIndex = 43;
            this.motorDriverFault.Text = "Motor Driver Fault";
            this.motorDriverFault.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // motorDriverOverCurrentLabel
            // 
            this.motorDriverOverCurrentLabel.BackColor = System.Drawing.Color.Red;
            this.motorDriverOverCurrentLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorDriverOverCurrentLabel.ForeColor = System.Drawing.Color.White;
            this.motorDriverOverCurrentLabel.Location = new System.Drawing.Point(436, 487);
            this.motorDriverOverCurrentLabel.Name = "motorDriverOverCurrentLabel";
            this.motorDriverOverCurrentLabel.Size = new System.Drawing.Size(364, 40);
            this.motorDriverOverCurrentLabel.TabIndex = 44;
            this.motorDriverOverCurrentLabel.Text = "Motor Driver Over Current";
            this.motorDriverOverCurrentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // motorEncoderMisalignmentLabel
            // 
            this.motorEncoderMisalignmentLabel.BackColor = System.Drawing.Color.Red;
            this.motorEncoderMisalignmentLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorEncoderMisalignmentLabel.ForeColor = System.Drawing.Color.White;
            this.motorEncoderMisalignmentLabel.Location = new System.Drawing.Point(436, 435);
            this.motorEncoderMisalignmentLabel.Name = "motorEncoderMisalignmentLabel";
            this.motorEncoderMisalignmentLabel.Size = new System.Drawing.Size(364, 40);
            this.motorEncoderMisalignmentLabel.TabIndex = 45;
            this.motorEncoderMisalignmentLabel.Text = "Motor Encoder Misalignment";
            this.motorEncoderMisalignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // movementControllerNotRespondingLabel
            // 
            this.movementControllerNotRespondingLabel.BackColor = System.Drawing.Color.Red;
            this.movementControllerNotRespondingLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.movementControllerNotRespondingLabel.ForeColor = System.Drawing.Color.White;
            this.movementControllerNotRespondingLabel.Location = new System.Drawing.Point(436, 383);
            this.movementControllerNotRespondingLabel.Name = "movementControllerNotRespondingLabel";
            this.movementControllerNotRespondingLabel.Size = new System.Drawing.Size(364, 40);
            this.movementControllerNotRespondingLabel.TabIndex = 46;
            this.movementControllerNotRespondingLabel.Text = "MovementController Not Responding";
            this.movementControllerNotRespondingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorsInfoButton
            // 
            this.errorsInfoButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.errorsInfoButton.FlatAppearance.BorderSize = 0;
            this.errorsInfoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.errorsInfoButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorsInfoButton.ForeColor = System.Drawing.Color.White;
            this.errorsInfoButton.Location = new System.Drawing.Point(436, 167);
            this.errorsInfoButton.Name = "errorsInfoButton";
            this.errorsInfoButton.Size = new System.Drawing.Size(364, 100);
            this.errorsInfoButton.TabIndex = 47;
            this.errorsInfoButton.Text = "Errors Info";
            this.errorsInfoButton.UseVisualStyleBackColor = false;
            this.errorsInfoButton.Click += new System.EventHandler(this.errorsInfoButton_Click);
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
            this.Controls.Add(this.errorsInfoButton);
            this.Controls.Add(this.movementControllerNotRespondingLabel);
            this.Controls.Add(this.motorEncoderMisalignmentLabel);
            this.Controls.Add(this.motorDriverOverCurrentLabel);
            this.Controls.Add(this.motorDriverFault);
            this.Controls.Add(this.motorOverTemperatureLabel);
            this.Controls.Add(this.motorDrivePowerLossLabel);
            this.Controls.Add(this.motorNotRespondingLabel);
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

        private Controls.TitleLabel pageHeader;
        private System.Windows.Forms.Button calibrateHomePositionButton;
        private System.Windows.Forms.Button drivePowerButton;
        private System.Windows.Forms.Label errorsLabel;
        private System.Windows.Forms.Label homeCalibrationNeededLabel;
        private System.Windows.Forms.Label drivePowerLabel;
        private System.Windows.Forms.Label motorNotRespondingLabel;
        private System.Windows.Forms.Label motorDrivePowerLossLabel;
        private System.Windows.Forms.Label motorOverTemperatureLabel;
        private System.Windows.Forms.Label motorDriverFault;
        private System.Windows.Forms.Label motorDriverOverCurrentLabel;
        private System.Windows.Forms.Label motorEncoderMisalignmentLabel;
        private System.Windows.Forms.Label movementControllerNotRespondingLabel;
        private System.Windows.Forms.Button errorsInfoButton;
    }
}
