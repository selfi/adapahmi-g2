namespace AdapaHMI.Pages
{
    partial class EventLogPage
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
            this.eventLogTextBox = new System.Windows.Forms.TextBox();
            this.scrollDownButton = new System.Windows.Forms.Button();
            this.scrollUpButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // eventLogTextBox
            // 
            this.eventLogTextBox.BackColor = System.Drawing.Color.White;
            this.eventLogTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.eventLogTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventLogTextBox.ForeColor = System.Drawing.Color.Black;
            this.eventLogTextBox.Location = new System.Drawing.Point(24, 24);
            this.eventLogTextBox.Multiline = true;
            this.eventLogTextBox.Name = "eventLogTextBox";
            this.eventLogTextBox.ReadOnly = true;
            this.eventLogTextBox.Size = new System.Drawing.Size(876, 643);
            this.eventLogTextBox.TabIndex = 2;
            // 
            // scrollDownButton
            // 
            this.scrollDownButton.FlatAppearance.BorderSize = 0;
            this.scrollDownButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollDownButton.Image = global::AdapaHMI.Properties.Resources.arrow_down_icon;
            this.scrollDownButton.Location = new System.Drawing.Point(924, 567);
            this.scrollDownButton.Name = "scrollDownButton";
            this.scrollDownButton.Size = new System.Drawing.Size(100, 100);
            this.scrollDownButton.TabIndex = 20;
            this.scrollDownButton.UseVisualStyleBackColor = true;
            // 
            // scrollUpButton
            // 
            this.scrollUpButton.FlatAppearance.BorderSize = 0;
            this.scrollUpButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollUpButton.Image = global::AdapaHMI.Properties.Resources.arrow_up_icon;
            this.scrollUpButton.Location = new System.Drawing.Point(924, 24);
            this.scrollUpButton.Name = "scrollUpButton";
            this.scrollUpButton.Size = new System.Drawing.Size(100, 100);
            this.scrollUpButton.TabIndex = 21;
            this.scrollUpButton.UseVisualStyleBackColor = true;
            // 
            // EventLogPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.scrollUpButton);
            this.Controls.Add(this.scrollDownButton);
            this.Controls.Add(this.eventLogTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "EventLogPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox eventLogTextBox;
        private System.Windows.Forms.Button scrollDownButton;
        private System.Windows.Forms.Button scrollUpButton;
    }
}
