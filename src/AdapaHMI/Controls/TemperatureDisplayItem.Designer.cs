namespace AdapaHMI.Controls
{
    partial class TemperatureDisplayItem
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
            this.temperatureLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.temperatureStatePictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.temperatureStatePictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // temperatureLabel
            // 
            this.temperatureLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.temperatureLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.temperatureLabel.ForeColor = System.Drawing.Color.Black;
            this.temperatureLabel.Location = new System.Drawing.Point(438, 12);
            this.temperatureLabel.Name = "temperatureLabel";
            this.temperatureLabel.Size = new System.Drawing.Size(200, 25);
            this.temperatureLabel.TabIndex = 61;
            this.temperatureLabel.Text = "- °C";
            this.temperatureLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.Location = new System.Drawing.Point(12, 12);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(62, 25);
            this.nameLabel.TabIndex = 63;
            this.nameLabel.Text = "Name";
            // 
            // temperatureStatePictureBox
            // 
            this.temperatureStatePictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.temperatureStatePictureBox.Image = global::AdapaHMI.Properties.Resources.question_mark_icon;
            this.temperatureStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.temperatureStatePictureBox.Name = "temperatureStatePictureBox";
            this.temperatureStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.temperatureStatePictureBox.TabIndex = 62;
            this.temperatureStatePictureBox.TabStop = false;
            // 
            // TemperatureDisplayItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.temperatureStatePictureBox);
            this.Controls.Add(this.temperatureLabel);
            this.Controls.Add(this.nameLabel);
            this.Name = "TemperatureDisplayItem";
            this.Size = new System.Drawing.Size(700, 50);
            ((System.ComponentModel.ISupportInitialize)(this.temperatureStatePictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox temperatureStatePictureBox;
        private System.Windows.Forms.Label temperatureLabel;
        private System.Windows.Forms.Label nameLabel;
    }
}
