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
            this.contentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.contentPanel.Location = new System.Drawing.Point(324, 24);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(700, 644);
            this.contentPanel.TabIndex = 5;
            // 
            // categoryListBox
            // 
            this.categoryListBox.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.categoryListBox.BackColor = System.Drawing.Color.White;
            this.categoryListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.categoryListBox.Location = new System.Drawing.Point(0, 24);
            this.categoryListBox.Name = "categoryListBox";
            this.categoryListBox.ScrollButtonsAnchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.categoryListBox.ScrollButtonsVisible = false;
            this.categoryListBox.Size = new System.Drawing.Size(300, 644);
            this.categoryListBox.TabIndex = 0;
            // 
            // SystemStatusPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.categoryListBox);
            this.Name = "SystemStatusPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.MenuListBox categoryListBox;
        private System.Windows.Forms.Panel contentPanel;
    }
}
