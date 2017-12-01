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
            this.contentPanel = new System.Windows.Forms.Panel();
            this.categoryListBox = new AdapaHMI.Controls.MenuListBox();
            this.SuspendLayout();
            // 
            // contentPanel
            // 
            this.contentPanel.Location = new System.Drawing.Point(432, 30);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(933, 793);
            this.contentPanel.TabIndex = 5;
            this.contentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.contentPanel_Paint);
            // 
            // categoryListBox
            // 
            this.categoryListBox.BackColor = System.Drawing.Color.White;
            this.categoryListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.categoryListBox.Location = new System.Drawing.Point(0, 30);
            this.categoryListBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.categoryListBox.Name = "categoryListBox";
            this.categoryListBox.ScrollButtonsAnchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.categoryListBox.ScrollButtonsVisible = false;
            this.categoryListBox.Size = new System.Drawing.Size(400, 793);
            this.categoryListBox.TabIndex = 0;
            // 
            // SystemStatusPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.categoryListBox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "SystemStatusPage";
            this.Size = new System.Drawing.Size(1365, 822);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.MenuListBox categoryListBox;
        private System.Windows.Forms.Panel contentPanel;
    }
}
