namespace AdapaHMI.Pages.SystemStatus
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
            this.laserProjectorPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.powerStatePictureBox = new System.Windows.Forms.PictureBox();
            this.checkRespondingButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.respondingStatePictureBox = new System.Windows.Forms.PictureBox();
            this.laserProjectorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.powerStatePictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.respondingStatePictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // laserProjectorPanel
            // 
            this.laserProjectorPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.laserProjectorPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.laserProjectorPanel.Controls.Add(this.label1);
            this.laserProjectorPanel.Controls.Add(this.powerStatePictureBox);
            this.laserProjectorPanel.Location = new System.Drawing.Point(0, 0);
            this.laserProjectorPanel.Name = "laserProjectorPanel";
            this.laserProjectorPanel.Size = new System.Drawing.Size(700, 50);
            this.laserProjectorPanel.TabIndex = 45;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 25);
            this.label1.TabIndex = 35;
            this.label1.Text = "Power";
            // 
            // powerStatePictureBox
            // 
            this.powerStatePictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.powerStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.powerStatePictureBox.Location = new System.Drawing.Point(644, 9);
            this.powerStatePictureBox.Name = "powerStatePictureBox";
            this.powerStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.powerStatePictureBox.TabIndex = 36;
            this.powerStatePictureBox.TabStop = false;
            // 
            // checkRespondingButton
            // 
            this.checkRespondingButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkRespondingButton.BackColor = System.Drawing.Color.White;
            this.checkRespondingButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.checkRespondingButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.checkRespondingButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.checkRespondingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkRespondingButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRespondingButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.checkRespondingButton.Location = new System.Drawing.Point(532, 55);
            this.checkRespondingButton.Name = "checkRespondingButton";
            this.checkRespondingButton.Size = new System.Drawing.Size(100, 40);
            this.checkRespondingButton.TabIndex = 50;
            this.checkRespondingButton.Text = "Check";
            this.checkRespondingButton.UseVisualStyleBackColor = false;
            this.checkRespondingButton.Click += new System.EventHandler(this.checkRespondingButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 25);
            this.label2.TabIndex = 51;
            this.label2.Text = "Responding";
            // 
            // respondingStatePictureBox
            // 
            this.respondingStatePictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.respondingStatePictureBox.Image = global::AdapaHMI.Properties.Resources.green_check_mark_icon;
            this.respondingStatePictureBox.Location = new System.Drawing.Point(644, 59);
            this.respondingStatePictureBox.Name = "respondingStatePictureBox";
            this.respondingStatePictureBox.Size = new System.Drawing.Size(32, 32);
            this.respondingStatePictureBox.TabIndex = 51;
            this.respondingStatePictureBox.TabStop = false;
            // 
            // LaserProjectorPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.checkRespondingButton);
            this.Controls.Add(this.respondingStatePictureBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.laserProjectorPanel);
            this.Name = "LaserProjectorPage";
            this.Size = new System.Drawing.Size(700, 668);
            this.Load += new System.EventHandler(this.LaserProjectorPage_Load);
            this.laserProjectorPanel.ResumeLayout(false);
            this.laserProjectorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.powerStatePictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.respondingStatePictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel laserProjectorPanel;
        private System.Windows.Forms.Button checkRespondingButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox powerStatePictureBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox respondingStatePictureBox;
    }
}
