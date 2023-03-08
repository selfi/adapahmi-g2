namespace AdapaHMI.Pages
{
    partial class ProjectorResultsControl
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
            this.ProjectorIDLabel = new System.Windows.Forms.Label();
            this.resultsTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // ProjectorIDLabel
            // 
            this.ProjectorIDLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProjectorIDLabel.Location = new System.Drawing.Point(3, 3);
            this.ProjectorIDLabel.Name = "ProjectorIDLabel";
            this.ProjectorIDLabel.Size = new System.Drawing.Size(176, 78);
            this.ProjectorIDLabel.TabIndex = 0;
            this.ProjectorIDLabel.Text = "Projector Id";
            this.ProjectorIDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // resultsTextBox
            // 
            this.resultsTextBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultsTextBox.Location = new System.Drawing.Point(185, 3);
            this.resultsTextBox.Multiline = true;
            this.resultsTextBox.Name = "resultsTextBox";
            this.resultsTextBox.Size = new System.Drawing.Size(595, 78);
            this.resultsTextBox.TabIndex = 1;
            this.resultsTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ProjectorResultsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.resultsTextBox);
            this.Controls.Add(this.ProjectorIDLabel);
            this.Name = "ProjectorResultsControl";
            this.Size = new System.Drawing.Size(783, 85);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ProjectorIDLabel;
        private System.Windows.Forms.TextBox resultsTextBox;
    }
}
