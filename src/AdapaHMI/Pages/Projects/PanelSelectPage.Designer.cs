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
            this.titleLabel2 = new AdapaHMI.Controls.TitleLabel();
            this.titleLabel1 = new AdapaHMI.Controls.TitleLabel();
            this.panelsListBox = new AdapaHMI.Controls.MenuListBox();
            this.projectsListBox = new AdapaHMI.Controls.MenuListBox();
            this.SuspendLayout();
            // 
            // titleLabel2
            // 
            this.titleLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.titleLabel2.BackColor = System.Drawing.Color.White;
            this.titleLabel2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel2.Location = new System.Drawing.Point(649, 24);
            this.titleLabel2.Name = "titleLabel2";
            this.titleLabel2.Size = new System.Drawing.Size(374, 38);
            this.titleLabel2.TabIndex = 4;
            this.titleLabel2.Title = "Panels";
            // 
            // titleLabel1
            // 
            this.titleLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel1.BackColor = System.Drawing.Color.White;
            this.titleLabel1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel1.Location = new System.Drawing.Point(0, 24);
            this.titleLabel1.Name = "titleLabel1";
            this.titleLabel1.Size = new System.Drawing.Size(650, 38);
            this.titleLabel1.TabIndex = 3;
            this.titleLabel1.Title = "Projects";
            // 
            // panelsListBox
            // 
            this.panelsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelsListBox.BackColor = System.Drawing.Color.White;
            this.panelsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelsListBox.Location = new System.Drawing.Point(649, 74);
            this.panelsListBox.Name = "panelsListBox";
            this.panelsListBox.ScrollButtonsAnchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.panelsListBox.ScrollButtonsVisible = true;
            this.panelsListBox.Size = new System.Drawing.Size(374, 594);
            this.panelsListBox.TabIndex = 2;
            // 
            // projectsListBox
            // 
            this.projectsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.projectsListBox.BackColor = System.Drawing.Color.White;
            this.projectsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectsListBox.Location = new System.Drawing.Point(0, 74);
            this.projectsListBox.Name = "projectsListBox";
            this.projectsListBox.ScrollButtonsAnchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.projectsListBox.ScrollButtonsVisible = true;
            this.projectsListBox.Size = new System.Drawing.Size(650, 594);
            this.projectsListBox.TabIndex = 1;
            // 
            // PanelSelectPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.titleLabel2);
            this.Controls.Add(this.titleLabel1);
            this.Controls.Add(this.panelsListBox);
            this.Controls.Add(this.projectsListBox);
            this.Name = "PanelSelectPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.Load += new System.EventHandler(this.PanelSelectPage_Load);
            this.VisibleChanged += new System.EventHandler(this.PanelSelectPage_VisibleChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.MenuListBox projectsListBox;
        private Controls.MenuListBox panelsListBox;
        private Controls.TitleLabel titleLabel1;
        private Controls.TitleLabel titleLabel2;
    }
}
