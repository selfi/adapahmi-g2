namespace AdapaHMI.Controls
{
    partial class MenuListBox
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
            this.Projects = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.touchListBox = new AdapaHMI.Controls.TouchListBox();
            this.scrollDownButton = new System.Windows.Forms.Button();
            this.scrollUpButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.titleLabel = new AdapaHMI.Controls.TitleLabel();
            this.SuspendLayout();
            // 
            // Projects
            // 
            this.Projects.AutoSize = true;
            this.Projects.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Projects.Location = new System.Drawing.Point(-311, -133);
            this.Projects.Name = "Projects";
            this.Projects.Size = new System.Drawing.Size(89, 30);
            this.Projects.TabIndex = 16;
            this.Projects.Text = "Projects";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.Location = new System.Drawing.Point(-323, -91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1024, 1);
            this.label1.TabIndex = 15;
            // 
            // touchListBox
            // 
            this.touchListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.touchListBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.touchListBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.touchListBox.ForeColor = System.Drawing.Color.Black;
            this.touchListBox.FormattingEnabled = true;
            this.touchListBox.ItemHeight = 50;
            this.touchListBox.Location = new System.Drawing.Point(0, 55);
            this.touchListBox.Margin = new System.Windows.Forms.Padding(12);
            this.touchListBox.Name = "touchListBox";
            this.touchListBox.ShowScrollbar = false;
            this.touchListBox.Size = new System.Drawing.Size(200, 50);
            this.touchListBox.TabIndex = 21;
            // 
            // scrollDownButton
            // 
            this.scrollDownButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.scrollDownButton.FlatAppearance.BorderSize = 0;
            this.scrollDownButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollDownButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollDownButton.Image = global::AdapaHMI.Properties.Resources.arrow_down_icon;
            this.scrollDownButton.Location = new System.Drawing.Point(100, 105);
            this.scrollDownButton.Name = "scrollDownButton";
            this.scrollDownButton.Size = new System.Drawing.Size(100, 100);
            this.scrollDownButton.TabIndex = 18;
            this.scrollDownButton.UseVisualStyleBackColor = true;
            this.scrollDownButton.Click += new System.EventHandler(this.scrollDownButton_Click);
            // 
            // scrollUpButton
            // 
            this.scrollUpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.scrollUpButton.FlatAppearance.BorderSize = 0;
            this.scrollUpButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.scrollUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scrollUpButton.Image = global::AdapaHMI.Properties.Resources.arrow_up_icon;
            this.scrollUpButton.Location = new System.Drawing.Point(0, 105);
            this.scrollUpButton.Name = "scrollUpButton";
            this.scrollUpButton.Size = new System.Drawing.Size(100, 100);
            this.scrollUpButton.TabIndex = 17;
            this.scrollUpButton.UseVisualStyleBackColor = true;
            this.scrollUpButton.Click += new System.EventHandler(this.scrollUpButton_Click);
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::AdapaHMI.Properties.Resources.arrow_up_icon;
            this.button2.Location = new System.Drawing.Point(-323, 405);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(115, 100);
            this.button2.TabIndex = 14;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::AdapaHMI.Properties.Resources.arrow_down_icon;
            this.button1.Location = new System.Drawing.Point(-208, 405);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(115, 100);
            this.button1.TabIndex = 13;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.White;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(200, 43);
            this.titleLabel.TabIndex = 22;
            this.titleLabel.Title = "Title";
            // 
            // MenuListBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.touchListBox);
            this.Controls.Add(this.scrollDownButton);
            this.Controls.Add(this.scrollUpButton);
            this.Controls.Add(this.Projects);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MenuListBox";
            this.Size = new System.Drawing.Size(200, 205);
            this.SizeChanged += new System.EventHandler(this.MenuListBox_SizeChanged);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Projects;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button scrollUpButton;
        private System.Windows.Forms.Button scrollDownButton;
        private TouchListBox touchListBox;
        private TitleLabel titleLabel;
    }
}
