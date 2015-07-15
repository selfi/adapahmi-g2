namespace AdapaHMI
{
    partial class TouchNumericUpDown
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.scrollUpButton = new System.Windows.Forms.Button();
            this.scrollDownButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(200, 36);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(150, 28);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // scrollUpButton
            // 
            this.scrollUpButton.FlatAppearance.BorderSize = 0;
            this.scrollUpButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollUpButton.Image = global::AdapaHMI.Properties.Resources.arrow_up_icon;
            this.scrollUpButton.Location = new System.Drawing.Point(0, 0);
            this.scrollUpButton.Name = "scrollUpButton";
            this.scrollUpButton.Size = new System.Drawing.Size(100, 100);
            this.scrollUpButton.TabIndex = 18;
            this.scrollUpButton.UseVisualStyleBackColor = true;
            // 
            // scrollDownButton
            // 
            this.scrollDownButton.FlatAppearance.BorderSize = 0;
            this.scrollDownButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollDownButton.Image = global::AdapaHMI.Properties.Resources.arrow_down_icon;
            this.scrollDownButton.Location = new System.Drawing.Point(100, 0);
            this.scrollDownButton.Name = "scrollDownButton";
            this.scrollDownButton.Size = new System.Drawing.Size(100, 100);
            this.scrollDownButton.TabIndex = 19;
            this.scrollDownButton.UseVisualStyleBackColor = true;
            // 
            // TouchNumericUpDown
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.scrollDownButton);
            this.Controls.Add(this.scrollUpButton);
            this.Controls.Add(this.textBox1);
            this.Name = "TouchNumericUpDown";
            this.Size = new System.Drawing.Size(350, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button scrollUpButton;
        private System.Windows.Forms.Button scrollDownButton;
    }
}
