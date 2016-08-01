namespace AdapaHMI.Pages.Projects
{
    partial class PanelPage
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
            this.shapingTimeLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.minutesInputTextBox = new System.Windows.Forms.TextBox();
            this.minutesLabel = new System.Windows.Forms.Label();
            this.secondsLabel = new System.Windows.Forms.Label();
            this.secondsInputTextBox = new System.Windows.Forms.TextBox();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.membraneTravelLabel = new System.Windows.Forms.Label();
            this.maxShapingTimeLabel = new System.Windows.Forms.Label();
            this.minShapingTimeLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.titleLabel1 = new AdapaHMI.Controls.TitleLabel();
            this.projectionsListBox = new AdapaHMI.Controls.MenuListBox();
            this.panelHeader = new AdapaHMI.Controls.TitleLabel();
            this.contentPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // shapingTimeLabel
            // 
            this.shapingTimeLabel.AutoSize = true;
            this.shapingTimeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingTimeLabel.Location = new System.Drawing.Point(18, 305);
            this.shapingTimeLabel.Name = "shapingTimeLabel";
            this.shapingTimeLabel.Size = new System.Drawing.Size(139, 30);
            this.shapingTimeLabel.TabIndex = 23;
            this.shapingTimeLabel.Text = "Shaping time";
            // 
            // backButton
            // 
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.backButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Image = global::AdapaHMI.Properties.Resources.arrow_left_icon;
            this.backButton.Location = new System.Drawing.Point(0, 74);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(83, 83);
            this.backButton.TabIndex = 18;
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // minutesInputTextBox
            // 
            this.minutesInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesInputTextBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minutesInputTextBox.Location = new System.Drawing.Point(18, 355);
            this.minutesInputTextBox.Name = "minutesInputTextBox";
            this.minutesInputTextBox.Size = new System.Drawing.Size(100, 35);
            this.minutesInputTextBox.TabIndex = 31;
            this.minutesInputTextBox.Text = "0";
            this.minutesInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // minutesLabel
            // 
            this.minutesLabel.AutoSize = true;
            this.minutesLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minutesLabel.Location = new System.Drawing.Point(124, 357);
            this.minutesLabel.Name = "minutesLabel";
            this.minutesLabel.Size = new System.Drawing.Size(88, 30);
            this.minutesLabel.TabIndex = 32;
            this.minutesLabel.Text = "Minutes";
            // 
            // secondsLabel
            // 
            this.secondsLabel.AutoSize = true;
            this.secondsLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondsLabel.Location = new System.Drawing.Point(324, 357);
            this.secondsLabel.Name = "secondsLabel";
            this.secondsLabel.Size = new System.Drawing.Size(90, 30);
            this.secondsLabel.TabIndex = 33;
            this.secondsLabel.Text = "Seconds";
            // 
            // secondsInputTextBox
            // 
            this.secondsInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.secondsInputTextBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondsInputTextBox.Location = new System.Drawing.Point(218, 355);
            this.secondsInputTextBox.Name = "secondsInputTextBox";
            this.secondsInputTextBox.Size = new System.Drawing.Size(100, 35);
            this.secondsInputTextBox.TabIndex = 34;
            this.secondsInputTextBox.Text = "0";
            this.secondsInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.button3);
            this.contentPanel.Controls.Add(this.membraneTravelLabel);
            this.contentPanel.Controls.Add(this.maxShapingTimeLabel);
            this.contentPanel.Controls.Add(this.button1);
            this.contentPanel.Controls.Add(this.minShapingTimeLabel);
            this.contentPanel.Controls.Add(this.label3);
            this.contentPanel.Controls.Add(this.button2);
            this.contentPanel.Controls.Add(this.label2);
            this.contentPanel.Controls.Add(this.label1);
            this.contentPanel.Controls.Add(this.shapingTimeLabel);
            this.contentPanel.Controls.Add(this.secondsInputTextBox);
            this.contentPanel.Controls.Add(this.secondsLabel);
            this.contentPanel.Controls.Add(this.minutesLabel);
            this.contentPanel.Controls.Add(this.minutesInputTextBox);
            this.contentPanel.Location = new System.Drawing.Point(83, 74);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(617, 594);
            this.contentPanel.TabIndex = 35;
            // 
            // membraneTravelLabel
            // 
            this.membraneTravelLabel.AutoSize = true;
            this.membraneTravelLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.membraneTravelLabel.Location = new System.Drawing.Point(206, 498);
            this.membraneTravelLabel.Name = "membraneTravelLabel";
            this.membraneTravelLabel.Size = new System.Drawing.Size(66, 30);
            this.membraneTravelLabel.TabIndex = 41;
            this.membraneTravelLabel.Text = "0 mm";
            // 
            // maxShapingTimeLabel
            // 
            this.maxShapingTimeLabel.AutoSize = true;
            this.maxShapingTimeLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxShapingTimeLabel.Location = new System.Drawing.Point(206, 456);
            this.maxShapingTimeLabel.Name = "maxShapingTimeLabel";
            this.maxShapingTimeLabel.Size = new System.Drawing.Size(210, 30);
            this.maxShapingTimeLabel.TabIndex = 40;
            this.maxShapingTimeLabel.Text = "0 Minutes, 0 Seconds";
            // 
            // minShapingTimeLabel
            // 
            this.minShapingTimeLabel.AutoSize = true;
            this.minShapingTimeLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minShapingTimeLabel.Location = new System.Drawing.Point(206, 414);
            this.minShapingTimeLabel.Name = "minShapingTimeLabel";
            this.minShapingTimeLabel.Size = new System.Drawing.Size(210, 30);
            this.minShapingTimeLabel.TabIndex = 39;
            this.minShapingTimeLabel.Text = "0 Minutes, 0 Seconds";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(18, 498);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 30);
            this.label3.TabIndex = 38;
            this.label3.Text = "Membrane travel:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 456);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 30);
            this.label2.TabIndex = 37;
            this.label2.Text = "Max. shaping time:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 414);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 30);
            this.label1.TabIndex = 36;
            this.label1.Text = "Min. shaping time:";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.button2.Location = new System.Drawing.Point(70, 120);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(396, 92);
            this.button2.TabIndex = 51;
            this.button2.Text = "Shape";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.button1.Location = new System.Drawing.Point(443, 218);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(119, 86);
            this.button1.TabIndex = 52;
            this.button1.Text = "Home";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(482, 327);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(119, 92);
            this.button3.TabIndex = 53;
            this.button3.Text = "Stop";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // titleLabel1
            // 
            this.titleLabel1.BackColor = System.Drawing.Color.White;
            this.titleLabel1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel1.Location = new System.Drawing.Point(724, 24);
            this.titleLabel1.Name = "titleLabel1";
            this.titleLabel1.Size = new System.Drawing.Size(300, 38);
            this.titleLabel1.TabIndex = 36;
            this.titleLabel1.Title = "Projections";
            // 
            // projectionsListBox
            // 
            this.projectionsListBox.BackColor = System.Drawing.Color.White;
            this.projectionsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectionsListBox.Location = new System.Drawing.Point(724, 74);
            this.projectionsListBox.Name = "projectionsListBox";
            this.projectionsListBox.ScrollButtonsAnchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.projectionsListBox.ScrollButtonsVisible = true;
            this.projectionsListBox.Size = new System.Drawing.Size(300, 594);
            this.projectionsListBox.TabIndex = 19;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelHeader.Location = new System.Drawing.Point(0, 24);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(724, 38);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Title = "Panel X | Kuwait Intl Airport";
            // 
            // PanelPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.titleLabel1);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.projectionsListBox);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.panelHeader);
            this.Name = "PanelPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.TitleLabel panelHeader;
        private System.Windows.Forms.Button backButton;
        private Controls.MenuListBox projectionsListBox;
        private System.Windows.Forms.Label shapingTimeLabel;
        private System.Windows.Forms.TextBox minutesInputTextBox;
        private System.Windows.Forms.Label minutesLabel;
        private System.Windows.Forms.Label secondsLabel;
        private System.Windows.Forms.TextBox secondsInputTextBox;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label membraneTravelLabel;
        private System.Windows.Forms.Label maxShapingTimeLabel;
        private System.Windows.Forms.Label minShapingTimeLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Controls.TitleLabel titleLabel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
    }
}
