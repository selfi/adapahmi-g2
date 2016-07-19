namespace AdapaHMI.Pages.Projects
{
    partial class PanelSelectPage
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
            this.panelsListBox = new AdapaHMI.Controls.MenuListBox();
            this.projectsListBox = new AdapaHMI.Controls.MenuListBox();
            this.SuspendLayout();
            // 
            // panelsListBox
            // 
            this.panelsListBox.BackColor = System.Drawing.Color.White;
            this.panelsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelsListBox.Location = new System.Drawing.Point(824, 0);
            this.panelsListBox.Name = "panelsListBox";
            this.panelsListBox.Size = new System.Drawing.Size(200, 648);
            this.panelsListBox.TabIndex = 2;
            // 
            // projectsListBox
            // 
            this.projectsListBox.BackColor = System.Drawing.Color.White;
            this.projectsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectsListBox.Location = new System.Drawing.Point(0, 0);
            this.projectsListBox.Name = "projectsListBox";
            this.projectsListBox.Size = new System.Drawing.Size(824, 648);
            this.projectsListBox.TabIndex = 1;
            // 
            // PanelSelectPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelsListBox);
            this.Controls.Add(this.projectsListBox);
            this.Name = "PanelSelectPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.Load += new System.EventHandler(this.PanelSelectPage_Load);
            this.VisibleChanged += new System.EventHandler(this.PanelSelectPage_VisibleChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.MenuListBox projectsListBox;
        private Controls.MenuListBox panelsListBox;
    }
}
