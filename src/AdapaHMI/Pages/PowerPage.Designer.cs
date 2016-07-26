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
            this.shutDownButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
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
            this.shutDownButton.Location = new System.Drawing.Point(432, 284);
            this.shutDownButton.Name = "shutDownButton";
            this.shutDownButton.Size = new System.Drawing.Size(160, 80);
            this.shutDownButton.TabIndex = 47;
            this.shutDownButton.Text = "Shut down";
            this.shutDownButton.UseVisualStyleBackColor = false;
            // 
            // PowerPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.shutDownButton);
            this.Name = "PowerPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button shutDownButton;
    }
}
