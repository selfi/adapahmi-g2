namespace AdapaHMI.Pages.SystemStatus
{
    partial class MotorsPage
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
            this.panel4 = new System.Windows.Forms.Panel();
            this.motorsDriverCurrentClearErrorButton = new System.Windows.Forms.Button();
            this.motorsDriverOverCurrentLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.motorsLowDriveVoltageLabel = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.motorsPositionCalibrationNeededLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.motorsPositionCalibrateButton = new System.Windows.Forms.Button();
            this.motorsNotRespondingLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.motorsPositionLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.motorsEncoderMisalignedLabel = new System.Windows.Forms.Label();
            this.motorsDriverOverTemperatureLabel = new System.Windows.Forms.Label();
            this.motorsPreDriverFaultLabel = new System.Windows.Forms.Label();
            this.motorsPreDriverClearErrorButton = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.motorDrivePowerToggleButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.motorDrivePowerStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorLogicPowerStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsPreDriverStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsDriverTemperatureStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsDriverCurrentStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsDriveVoltageStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsPositionCalibrationStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsRespondingStatePictureBox = new System.Windows.Forms.PictureBox();
            this.motorsEncoderAlignmentStatePictureBox = new System.Windows.Forms.PictureBox();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorDrivePowerStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorLogicPowerStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsPreDriverStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriverTemperatureStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriverCurrentStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriveVoltageStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsPositionCalibrationStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsRespondingStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsEncoderAlignmentStatePictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.Controls.Add(this.motorsDriverCurrentClearErrorButton);
            this.panel4.Controls.Add(this.motorsDriverOverCurrentLabel);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.motorsDriverCurrentStatePictureBox);
            this.panel4.Location = new System.Drawing.Point(0, 446);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(700, 50);
            this.panel4.TabIndex = 53;
            // 
            // motorsDriverCurrentClearErrorButton
            // 
            this.motorsDriverCurrentClearErrorButton.BackColor = System.Drawing.Color.White;
            this.motorsDriverCurrentClearErrorButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.motorsDriverCurrentClearErrorButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.motorsDriverCurrentClearErrorButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.motorsDriverCurrentClearErrorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.motorsDriverCurrentClearErrorButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsDriverCurrentClearErrorButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.motorsDriverCurrentClearErrorButton.Location = new System.Drawing.Point(512, 5);
            this.motorsDriverCurrentClearErrorButton.Name = "motorsDriverCurrentClearErrorButton";
            this.motorsDriverCurrentClearErrorButton.Size = new System.Drawing.Size(120, 40);
            this.motorsDriverCurrentClearErrorButton.TabIndex = 61;
            this.motorsDriverCurrentClearErrorButton.Text = "Clear Error";
            this.motorsDriverCurrentClearErrorButton.UseVisualStyleBackColor = false;
            // 
            // motorsDriverOverCurrentLabel
            // 
            this.motorsDriverOverCurrentLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsDriverOverCurrentLabel.Location = new System.Drawing.Point(150, 12);
            this.motorsDriverOverCurrentLabel.Name = "motorsDriverOverCurrentLabel";
            this.motorsDriverOverCurrentLabel.Size = new System.Drawing.Size(356, 25);
            this.motorsDriverOverCurrentLabel.TabIndex = 58;
            this.motorsDriverOverCurrentLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsDriverOverCurrentLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 25);
            this.label2.TabIndex = 54;
            this.label2.Text = "Driver Current";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 408);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(174, 25);
            this.label9.TabIndex = 35;
            this.label9.Text = "Driver Temperature";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.motorsLowDriveVoltageLabel);
            this.panel3.Controls.Add(this.motorsDriveVoltageStatePictureBox);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Location = new System.Drawing.Point(0, 346);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(700, 50);
            this.panel3.TabIndex = 52;
            // 
            // motorsLowDriveVoltageLabel
            // 
            this.motorsLowDriveVoltageLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsLowDriveVoltageLabel.Location = new System.Drawing.Point(143, 12);
            this.motorsLowDriveVoltageLabel.Name = "motorsLowDriveVoltageLabel";
            this.motorsLowDriveVoltageLabel.Size = new System.Drawing.Size(495, 25);
            this.motorsLowDriveVoltageLabel.TabIndex = 56;
            this.motorsLowDriveVoltageLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsLowDriveVoltageLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 25);
            this.label8.TabIndex = 47;
            this.label8.Text = "Drive Voltage";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 308);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 25);
            this.label7.TabIndex = 30;
            this.label7.Text = "Encoder Alignment";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.motorsPositionCalibrationNeededLabel);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.motorsPositionCalibrationStatePictureBox);
            this.panel2.Controls.Add(this.motorsPositionCalibrateButton);
            this.panel2.Location = new System.Drawing.Point(0, 246);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(700, 50);
            this.panel2.TabIndex = 51;
            // 
            // motorsPositionCalibrationNeededLabel
            // 
            this.motorsPositionCalibrationNeededLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsPositionCalibrationNeededLabel.Location = new System.Drawing.Point(194, 12);
            this.motorsPositionCalibrationNeededLabel.Name = "motorsPositionCalibrationNeededLabel";
            this.motorsPositionCalibrationNeededLabel.Size = new System.Drawing.Size(332, 25);
            this.motorsPositionCalibrationNeededLabel.TabIndex = 61;
            this.motorsPositionCalibrationNeededLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsPositionCalibrationNeededLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(176, 25);
            this.label5.TabIndex = 26;
            this.label5.Text = "Positions calibrated";
            // 
            // motorsPositionCalibrateButton
            // 
            this.motorsPositionCalibrateButton.BackColor = System.Drawing.Color.White;
            this.motorsPositionCalibrateButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.motorsPositionCalibrateButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.motorsPositionCalibrateButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.motorsPositionCalibrateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.motorsPositionCalibrateButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsPositionCalibrateButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.motorsPositionCalibrateButton.Location = new System.Drawing.Point(532, 5);
            this.motorsPositionCalibrateButton.Name = "motorsPositionCalibrateButton";
            this.motorsPositionCalibrateButton.Size = new System.Drawing.Size(100, 40);
            this.motorsPositionCalibrateButton.TabIndex = 61;
            this.motorsPositionCalibrateButton.Text = "Calibrate";
            this.motorsPositionCalibrateButton.UseVisualStyleBackColor = false;
            // 
            // motorsNotRespondingLabel
            // 
            this.motorsNotRespondingLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsNotRespondingLabel.Location = new System.Drawing.Point(129, 12);
            this.motorsNotRespondingLabel.Name = "motorsNotRespondingLabel";
            this.motorsNotRespondingLabel.Size = new System.Drawing.Size(509, 25);
            this.motorsNotRespondingLabel.TabIndex = 46;
            this.motorsNotRespondingLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsNotRespondingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 25);
            this.label6.TabIndex = 46;
            this.label6.Text = "Responding";
            // 
            // motorsPositionLabel
            // 
            this.motorsPositionLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsPositionLabel.Location = new System.Drawing.Point(105, 209);
            this.motorsPositionLabel.Name = "motorsPositionLabel";
            this.motorsPositionLabel.Size = new System.Drawing.Size(571, 25);
            this.motorsPositionLabel.TabIndex = 45;
            this.motorsPositionLabel.Text = "AtZero";
            this.motorsPositionLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 25);
            this.label3.TabIndex = 44;
            this.label3.Text = "Positions";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.motorsNotRespondingLabel);
            this.panel1.Controls.Add(this.motorsRespondingStatePictureBox);
            this.panel1.Location = new System.Drawing.Point(0, 146);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(700, 50);
            this.panel1.TabIndex = 50;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(12, 508);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 25);
            this.label10.TabIndex = 55;
            this.label10.Text = "Pre-driver";
            // 
            // motorsEncoderMisalignedLabel
            // 
            this.motorsEncoderMisalignedLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsEncoderMisalignedLabel.Location = new System.Drawing.Point(191, 308);
            this.motorsEncoderMisalignedLabel.Name = "motorsEncoderMisalignedLabel";
            this.motorsEncoderMisalignedLabel.Size = new System.Drawing.Size(447, 25);
            this.motorsEncoderMisalignedLabel.TabIndex = 50;
            this.motorsEncoderMisalignedLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsEncoderMisalignedLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // motorsDriverOverTemperatureLabel
            // 
            this.motorsDriverOverTemperatureLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsDriverOverTemperatureLabel.Location = new System.Drawing.Point(192, 408);
            this.motorsDriverOverTemperatureLabel.Name = "motorsDriverOverTemperatureLabel";
            this.motorsDriverOverTemperatureLabel.Size = new System.Drawing.Size(446, 25);
            this.motorsDriverOverTemperatureLabel.TabIndex = 57;
            this.motorsDriverOverTemperatureLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsDriverOverTemperatureLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // motorsPreDriverFaultLabel
            // 
            this.motorsPreDriverFaultLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsPreDriverFaultLabel.Location = new System.Drawing.Point(115, 508);
            this.motorsPreDriverFaultLabel.Name = "motorsPreDriverFaultLabel";
            this.motorsPreDriverFaultLabel.Size = new System.Drawing.Size(391, 25);
            this.motorsPreDriverFaultLabel.TabIndex = 59;
            this.motorsPreDriverFaultLabel.Text = "(1-4, 25, 52, 64-56, 202-242)";
            this.motorsPreDriverFaultLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // motorsPreDriverClearErrorButton
            // 
            this.motorsPreDriverClearErrorButton.BackColor = System.Drawing.Color.White;
            this.motorsPreDriverClearErrorButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.motorsPreDriverClearErrorButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.motorsPreDriverClearErrorButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.motorsPreDriverClearErrorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.motorsPreDriverClearErrorButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorsPreDriverClearErrorButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.motorsPreDriverClearErrorButton.Location = new System.Drawing.Point(512, 501);
            this.motorsPreDriverClearErrorButton.Name = "motorsPreDriverClearErrorButton";
            this.motorsPreDriverClearErrorButton.Size = new System.Drawing.Size(120, 40);
            this.motorsPreDriverClearErrorButton.TabIndex = 60;
            this.motorsPreDriverClearErrorButton.Text = "Clear Error";
            this.motorsPreDriverClearErrorButton.UseVisualStyleBackColor = false;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel5.Controls.Add(this.title);
            this.panel5.Controls.Add(this.motorLogicPowerStatePictureBox);
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(700, 50);
            this.panel5.TabIndex = 63;
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(12, 12);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(114, 25);
            this.title.TabIndex = 22;
            this.title.Text = "Logic Power";
            // 
            // motorDrivePowerToggleButton
            // 
            this.motorDrivePowerToggleButton.BackColor = System.Drawing.Color.White;
            this.motorDrivePowerToggleButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.motorDrivePowerToggleButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.motorDrivePowerToggleButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.motorDrivePowerToggleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.motorDrivePowerToggleButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motorDrivePowerToggleButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.motorDrivePowerToggleButton.Location = new System.Drawing.Point(532, 52);
            this.motorDrivePowerToggleButton.Name = "motorDrivePowerToggleButton";
            this.motorDrivePowerToggleButton.Size = new System.Drawing.Size(100, 40);
            this.motorDrivePowerToggleButton.TabIndex = 66;
            this.motorDrivePowerToggleButton.Text = "Turn Off";
            this.motorDrivePowerToggleButton.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 25);
            this.label1.TabIndex = 64;
            this.label1.Text = "Drive Power";
            // 
            // motorDrivePowerStatePictureBox
            // 
            this.motorDrivePowerStatePictureBox.Image = global::AdapaHMI.Properties.Resources.yellow_exclamation_mark_icon;
            this.motorDrivePowerStatePictureBox.Location = new System.Drawing.Point(644, 56);
            this.motorDrivePowerStatePictureBox.Name = "motorDrivePowerStatePictureBox";
            this.motorDrivePowerStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorDrivePowerStatePictureBox.TabIndex = 65;
            this.motorDrivePowerStatePictureBox.TabStop = false;
            // 
            // motorLogicPowerStatePictureBox
            // 
            this.motorLogicPowerStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.motorLogicPowerStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.motorLogicPowerStatePictureBox.Name = "motorLogicPowerStatePictureBox";
            this.motorLogicPowerStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorLogicPowerStatePictureBox.TabIndex = 23;
            this.motorLogicPowerStatePictureBox.TabStop = false;
            // 
            // motorsPreDriverStatePictureBox
            // 
            this.motorsPreDriverStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.motorsPreDriverStatePictureBox.Location = new System.Drawing.Point(644, 505);
            this.motorsPreDriverStatePictureBox.Name = "motorsPreDriverStatePictureBox";
            this.motorsPreDriverStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsPreDriverStatePictureBox.TabIndex = 55;
            this.motorsPreDriverStatePictureBox.TabStop = false;
            // 
            // motorsDriverTemperatureStatePictureBox
            // 
            this.motorsDriverTemperatureStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.motorsDriverTemperatureStatePictureBox.Location = new System.Drawing.Point(644, 405);
            this.motorsDriverTemperatureStatePictureBox.Name = "motorsDriverTemperatureStatePictureBox";
            this.motorsDriverTemperatureStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsDriverTemperatureStatePictureBox.TabIndex = 36;
            this.motorsDriverTemperatureStatePictureBox.TabStop = false;
            // 
            // motorsDriverCurrentStatePictureBox
            // 
            this.motorsDriverCurrentStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.motorsDriverCurrentStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.motorsDriverCurrentStatePictureBox.Name = "motorsDriverCurrentStatePictureBox";
            this.motorsDriverCurrentStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsDriverCurrentStatePictureBox.TabIndex = 54;
            this.motorsDriverCurrentStatePictureBox.TabStop = false;
            // 
            // motorsDriveVoltageStatePictureBox
            // 
            this.motorsDriveVoltageStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.motorsDriveVoltageStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.motorsDriveVoltageStatePictureBox.Name = "motorsDriveVoltageStatePictureBox";
            this.motorsDriveVoltageStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsDriveVoltageStatePictureBox.TabIndex = 31;
            this.motorsDriveVoltageStatePictureBox.TabStop = false;
            // 
            // motorsPositionCalibrationStatePictureBox
            // 
            this.motorsPositionCalibrationStatePictureBox.Image = global::AdapaHMI.Properties.Resources.yellow_exclamation_mark_icon;
            this.motorsPositionCalibrationStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.motorsPositionCalibrationStatePictureBox.Name = "motorsPositionCalibrationStatePictureBox";
            this.motorsPositionCalibrationStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsPositionCalibrationStatePictureBox.TabIndex = 39;
            this.motorsPositionCalibrationStatePictureBox.TabStop = false;
            // 
            // motorsRespondingStatePictureBox
            // 
            this.motorsRespondingStatePictureBox.Image = global::AdapaHMI.Properties.Resources.red_cross_icon;
            this.motorsRespondingStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.motorsRespondingStatePictureBox.Name = "motorsRespondingStatePictureBox";
            this.motorsRespondingStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsRespondingStatePictureBox.TabIndex = 49;
            this.motorsRespondingStatePictureBox.TabStop = false;
            // 
            // motorsEncoderAlignmentStatePictureBox
            // 
            this.motorsEncoderAlignmentStatePictureBox.Image = global::AdapaHMI.Properties.Resources.question_mark_icon;
            this.motorsEncoderAlignmentStatePictureBox.Location = new System.Drawing.Point(644, 305);
            this.motorsEncoderAlignmentStatePictureBox.Name = "motorsEncoderAlignmentStatePictureBox";
            this.motorsEncoderAlignmentStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.motorsEncoderAlignmentStatePictureBox.TabIndex = 48;
            this.motorsEncoderAlignmentStatePictureBox.TabStop = false;
            // 
            // MotorsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.motorDrivePowerToggleButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.motorDrivePowerStatePictureBox);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.motorsPositionLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.motorsPreDriverClearErrorButton);
            this.Controls.Add(this.motorsPreDriverFaultLabel);
            this.Controls.Add(this.motorsDriverOverTemperatureLabel);
            this.Controls.Add(this.motorsEncoderMisalignedLabel);
            this.Controls.Add(this.motorsPreDriverStatePictureBox);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.motorsDriverTemperatureStatePictureBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.motorsEncoderAlignmentStatePictureBox);
            this.Name = "MotorsPage";
            this.Size = new System.Drawing.Size(700, 668);
            this.Load += new System.EventHandler(this.MotorsPage_Load);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorDrivePowerStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorLogicPowerStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsPreDriverStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriverTemperatureStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriverCurrentStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsDriveVoltageStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsPositionCalibrationStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsRespondingStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorsEncoderAlignmentStatePictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox motorsDriverTemperatureStatePictureBox;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox motorsDriveVoltageStatePictureBox;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox motorsPositionCalibrationStatePictureBox;
        private System.Windows.Forms.Label motorsPositionLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox motorsRespondingStatePictureBox;
        private System.Windows.Forms.PictureBox motorsEncoderAlignmentStatePictureBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox motorsDriverCurrentStatePictureBox;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox motorsPreDriverStatePictureBox;
        private System.Windows.Forms.Label motorsDriverOverCurrentLabel;
        private System.Windows.Forms.Label motorsLowDriveVoltageLabel;
        private System.Windows.Forms.Label motorsNotRespondingLabel;
        private System.Windows.Forms.Label motorsEncoderMisalignedLabel;
        private System.Windows.Forms.Label motorsDriverOverTemperatureLabel;
        private System.Windows.Forms.Label motorsPreDriverFaultLabel;
        private System.Windows.Forms.Button motorsPreDriverClearErrorButton;
        private System.Windows.Forms.Button motorsDriverCurrentClearErrorButton;
        private System.Windows.Forms.Button motorsPositionCalibrateButton;
        private System.Windows.Forms.Label motorsPositionCalibrationNeededLabel;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.PictureBox motorLogicPowerStatePictureBox;
        private System.Windows.Forms.Button motorDrivePowerToggleButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox motorDrivePowerStatePictureBox;
    }
}
