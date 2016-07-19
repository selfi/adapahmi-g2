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
            this.pageHeader = new AdapaHMI.Controls.TitleLabel();
            this.projectorOnButton = new System.Windows.Forms.Button();
            this.projectorOffButton = new System.Windows.Forms.Button();
            this.openLPMButton = new System.Windows.Forms.Button();
            this.calibrateProjectorLabel = new System.Windows.Forms.Label();
            this.toggleProjectorLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.calibrateButton = new System.Windows.Forms.Button();
            this.openLPMLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pageHeader
            // 
            this.pageHeader.BackColor = System.Drawing.Color.White;
            this.pageHeader.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pageHeader.Location = new System.Drawing.Point(0, 0);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(1024, 43);
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Laser Projector";
            // 
            // projectorOnButton
            // 
            this.projectorOnButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.projectorOnButton.FlatAppearance.BorderSize = 0;
            this.projectorOnButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.projectorOnButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectorOnButton.ForeColor = System.Drawing.Color.White;
            this.projectorOnButton.Location = new System.Drawing.Point(356, 237);
            this.projectorOnButton.Name = "projectorOnButton";
            this.projectorOnButton.Size = new System.Drawing.Size(150, 50);
            this.projectorOnButton.TabIndex = 21;
            this.projectorOnButton.Text = "On";
            this.projectorOnButton.UseVisualStyleBackColor = false;
            this.projectorOnButton.Click += new System.EventHandler(this.projectorOnButton_Click);
            // 
            // projectorOffButton
            // 
            this.projectorOffButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.projectorOffButton.FlatAppearance.BorderSize = 0;
            this.projectorOffButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.projectorOffButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectorOffButton.ForeColor = System.Drawing.Color.White;
            this.projectorOffButton.Location = new System.Drawing.Point(518, 237);
            this.projectorOffButton.Name = "projectorOffButton";
            this.projectorOffButton.Size = new System.Drawing.Size(150, 50);
            this.projectorOffButton.TabIndex = 22;
            this.projectorOffButton.Text = "Off";
            this.projectorOffButton.UseVisualStyleBackColor = false;
            this.projectorOffButton.Click += new System.EventHandler(this.projectorOffButton_Click);
            // 
            // openLPMButton
            // 
            this.openLPMButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.openLPMButton.FlatAppearance.BorderSize = 0;
            this.openLPMButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openLPMButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.openLPMButton.ForeColor = System.Drawing.Color.White;
            this.openLPMButton.Location = new System.Drawing.Point(359, 407);
            this.openLPMButton.Name = "openLPMButton";
            this.openLPMButton.Size = new System.Drawing.Size(312, 50);
            this.openLPMButton.TabIndex = 23;
            this.openLPMButton.Text = "Open LPM";
            this.openLPMButton.UseVisualStyleBackColor = false;
            this.openLPMButton.Click += new System.EventHandler(this.openLPMButton_Click);
            // 
            // calibrateProjectorLabel
            // 
            this.calibrateProjectorLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calibrateProjectorLabel.Location = new System.Drawing.Point(0, 55);
            this.calibrateProjectorLabel.Name = "calibrateProjectorLabel";
            this.calibrateProjectorLabel.Size = new System.Drawing.Size(1024, 30);
            this.calibrateProjectorLabel.TabIndex = 24;
            this.calibrateProjectorLabel.Text = "Calibrate Projector";
            this.calibrateProjectorLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // toggleProjectorLabel
            // 
            this.toggleProjectorLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toggleProjectorLabel.Location = new System.Drawing.Point(0, 183);
            this.toggleProjectorLabel.Name = "toggleProjectorLabel";
            this.toggleProjectorLabel.Size = new System.Drawing.Size(1024, 30);
            this.toggleProjectorLabel.TabIndex = 25;
            this.toggleProjectorLabel.Text = "Toggle Projector";
            this.toggleProjectorLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 365);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1024, 30);
            this.label1.TabIndex = 26;
            this.label1.Text = "Will open calibration software in new window.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // calibrateButton
            // 
            this.calibrateButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.calibrateButton.FlatAppearance.BorderSize = 0;
            this.calibrateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calibrateButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calibrateButton.ForeColor = System.Drawing.Color.White;
            this.calibrateButton.Location = new System.Drawing.Point(359, 109);
            this.calibrateButton.Name = "calibrateButton";
            this.calibrateButton.Size = new System.Drawing.Size(312, 50);
            this.calibrateButton.TabIndex = 27;
            this.calibrateButton.Text = "Calibrate";
            this.calibrateButton.UseVisualStyleBackColor = false;
            this.calibrateButton.Click += new System.EventHandler(this.calibrateButton_Click);
            // 
            // openLPMLabel
            // 
            this.openLPMLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.openLPMLabel.Location = new System.Drawing.Point(0, 311);
            this.openLPMLabel.Name = "openLPMLabel";
            this.openLPMLabel.Size = new System.Drawing.Size(1024, 30);
            this.openLPMLabel.TabIndex = 28;
            this.openLPMLabel.Text = "Open LPM";
            this.openLPMLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LaserProjectorPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.openLPMLabel);
            this.Controls.Add(this.calibrateButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.toggleProjectorLabel);
            this.Controls.Add(this.calibrateProjectorLabel);
            this.Controls.Add(this.openLPMButton);
            this.Controls.Add(this.projectorOffButton);
            this.Controls.Add(this.projectorOnButton);
            this.Controls.Add(this.pageHeader);
            this.Name = "LaserProjectorPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.TitleLabel pageHeader;
        private System.Windows.Forms.Button projectorOnButton;
        private System.Windows.Forms.Button projectorOffButton;
        private System.Windows.Forms.Button openLPMButton;
        private System.Windows.Forms.Label calibrateProjectorLabel;
        private System.Windows.Forms.Label toggleProjectorLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button calibrateButton;
        private System.Windows.Forms.Label openLPMLabel;
    }
}
