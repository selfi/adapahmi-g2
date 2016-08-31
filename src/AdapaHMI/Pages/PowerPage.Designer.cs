namespace AdapaHMI.Pages
{
    partial class PowerPage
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.shutDownButton = new System.Windows.Forms.Button();
            this.drivePowerToggleButton = new System.Windows.Forms.Button();
            this.exitToWindowsButton = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.shutDownButton);
            this.panel2.Controls.Add(this.drivePowerToggleButton);
            this.panel2.Controls.Add(this.exitToWindowsButton);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1024, 98);
            this.panel2.TabIndex = 51;
            // 
            // shutDownButton
            // 
            this.shutDownButton.BackColor = System.Drawing.Color.White;
            this.shutDownButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.shutDownButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.shutDownButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.shutDownButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.shutDownButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shutDownButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shutDownButton.Location = new System.Drawing.Point(691, 24);
            this.shutDownButton.Name = "shutDownButton";
            this.shutDownButton.Size = new System.Drawing.Size(309, 50);
            this.shutDownButton.TabIndex = 47;
            this.shutDownButton.Text = "Shut Down";
            this.shutDownButton.UseVisualStyleBackColor = false;
            this.shutDownButton.Click += new System.EventHandler(this.shutDownButton_Click);
            // 
            // drivePowerToggleButton
            // 
            this.drivePowerToggleButton.BackColor = System.Drawing.Color.White;
            this.drivePowerToggleButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.drivePowerToggleButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.drivePowerToggleButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.drivePowerToggleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.drivePowerToggleButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.drivePowerToggleButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.drivePowerToggleButton.Location = new System.Drawing.Point(357, 24);
            this.drivePowerToggleButton.Name = "drivePowerToggleButton";
            this.drivePowerToggleButton.Size = new System.Drawing.Size(309, 50);
            this.drivePowerToggleButton.TabIndex = 49;
            this.drivePowerToggleButton.Text = "Turn Off Drive Power";
            this.drivePowerToggleButton.UseVisualStyleBackColor = false;
            this.drivePowerToggleButton.Click += new System.EventHandler(this.drivePowerToggleButton_Click);
            // 
            // exitToWindowsButton
            // 
            this.exitToWindowsButton.BackColor = System.Drawing.Color.White;
            this.exitToWindowsButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.exitToWindowsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.exitToWindowsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.exitToWindowsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitToWindowsButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitToWindowsButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.exitToWindowsButton.Location = new System.Drawing.Point(24, 24);
            this.exitToWindowsButton.Name = "exitToWindowsButton";
            this.exitToWindowsButton.Size = new System.Drawing.Size(309, 50);
            this.exitToWindowsButton.TabIndex = 48;
            this.exitToWindowsButton.Text = "Exit to Windows";
            this.exitToWindowsButton.UseVisualStyleBackColor = false;
            this.exitToWindowsButton.Click += new System.EventHandler(this.exitToWindowsButton_Click);
            // 
            // PowerPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel2);
            this.Name = "PowerPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.Load += new System.EventHandler(this.PowerPage_Load);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button shutDownButton;
        private System.Windows.Forms.Button drivePowerToggleButton;
        private System.Windows.Forms.Button exitToWindowsButton;
    }
}
