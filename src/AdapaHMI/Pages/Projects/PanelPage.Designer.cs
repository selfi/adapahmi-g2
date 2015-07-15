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
            this.shapeButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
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
            this.projectionsListBox = new AdapaHMI.MenuListBox();
            this.panelHeader = new AdapaHMI.TitleLabel();
            this.contentPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // shapeButton
            // 
            this.shapeButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.shapeButton.FlatAppearance.BorderSize = 0;
            this.shapeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.shapeButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapeButton.ForeColor = System.Drawing.Color.White;
            this.shapeButton.Location = new System.Drawing.Point(12, 287);
            this.shapeButton.Name = "shapeButton";
            this.shapeButton.Size = new System.Drawing.Size(554, 70);
            this.shapeButton.TabIndex = 20;
            this.shapeButton.Text = "Shape";
            this.shapeButton.UseVisualStyleBackColor = false;
            this.shapeButton.Visible = false;
            this.shapeButton.Click += new System.EventHandler(this.shapeButton_Click);
            // 
            // homeButton
            // 
            this.homeButton.BackColor = System.Drawing.SystemColors.Highlight;
            this.homeButton.FlatAppearance.BorderSize = 0;
            this.homeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeButton.ForeColor = System.Drawing.Color.White;
            this.homeButton.Location = new System.Drawing.Point(12, 369);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(554, 70);
            this.homeButton.TabIndex = 21;
            this.homeButton.Text = "Home";
            this.homeButton.UseVisualStyleBackColor = false;
            this.homeButton.Visible = false;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.Red;
            this.stopButton.FlatAppearance.BorderSize = 0;
            this.stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stopButton.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stopButton.ForeColor = System.Drawing.Color.White;
            this.stopButton.Location = new System.Drawing.Point(12, 451);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(554, 70);
            this.stopButton.TabIndex = 22;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Visible = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // shapingTimeLabel
            // 
            this.shapingTimeLabel.AutoSize = true;
            this.shapingTimeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingTimeLabel.Location = new System.Drawing.Point(12, 0);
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
            this.backButton.Location = new System.Drawing.Point(0, 0);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(85, 85);
            this.backButton.TabIndex = 18;
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // minutesInputTextBox
            // 
            this.minutesInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesInputTextBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minutesInputTextBox.Location = new System.Drawing.Point(12, 54);
            this.minutesInputTextBox.Name = "minutesInputTextBox";
            this.minutesInputTextBox.Size = new System.Drawing.Size(100, 35);
            this.minutesInputTextBox.TabIndex = 31;
            this.minutesInputTextBox.Text = "0";
            this.minutesInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.minutesInputTextBox.Click += new System.EventHandler(this.minutesInputTextBox_Click);
            this.minutesInputTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.minutesInputTextBox_KeyPress);
            this.minutesInputTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.minutesInputTextBox_Validating);
            // 
            // minutesLabel
            // 
            this.minutesLabel.AutoSize = true;
            this.minutesLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minutesLabel.Location = new System.Drawing.Point(118, 56);
            this.minutesLabel.Name = "minutesLabel";
            this.minutesLabel.Size = new System.Drawing.Size(88, 30);
            this.minutesLabel.TabIndex = 32;
            this.minutesLabel.Text = "Minutes";
            // 
            // secondsLabel
            // 
            this.secondsLabel.AutoSize = true;
            this.secondsLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondsLabel.Location = new System.Drawing.Point(318, 56);
            this.secondsLabel.Name = "secondsLabel";
            this.secondsLabel.Size = new System.Drawing.Size(90, 30);
            this.secondsLabel.TabIndex = 33;
            this.secondsLabel.Text = "Seconds";
            // 
            // secondsInputTextBox
            // 
            this.secondsInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.secondsInputTextBox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.secondsInputTextBox.Location = new System.Drawing.Point(212, 54);
            this.secondsInputTextBox.Name = "secondsInputTextBox";
            this.secondsInputTextBox.Size = new System.Drawing.Size(100, 35);
            this.secondsInputTextBox.TabIndex = 34;
            this.secondsInputTextBox.Text = "0";
            this.secondsInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.secondsInputTextBox.Click += new System.EventHandler(this.secondsInputTextBox_Click);
            this.secondsInputTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.secondsInputTextBox_KeyPress);
            this.secondsInputTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.secondsInputTextBox_Validating);
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.membraneTravelLabel);
            this.contentPanel.Controls.Add(this.maxShapingTimeLabel);
            this.contentPanel.Controls.Add(this.minShapingTimeLabel);
            this.contentPanel.Controls.Add(this.label3);
            this.contentPanel.Controls.Add(this.label2);
            this.contentPanel.Controls.Add(this.label1);
            this.contentPanel.Controls.Add(this.shapingTimeLabel);
            this.contentPanel.Controls.Add(this.secondsInputTextBox);
            this.contentPanel.Controls.Add(this.shapeButton);
            this.contentPanel.Controls.Add(this.secondsLabel);
            this.contentPanel.Controls.Add(this.homeButton);
            this.contentPanel.Controls.Add(this.minutesLabel);
            this.contentPanel.Controls.Add(this.stopButton);
            this.contentPanel.Controls.Add(this.minutesInputTextBox);
            this.contentPanel.Location = new System.Drawing.Point(85, 55);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(578, 593);
            this.contentPanel.TabIndex = 35;
            // 
            // membraneTravelLabel
            // 
            this.membraneTravelLabel.AutoSize = true;
            this.membraneTravelLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.membraneTravelLabel.Location = new System.Drawing.Point(200, 197);
            this.membraneTravelLabel.Name = "membraneTravelLabel";
            this.membraneTravelLabel.Size = new System.Drawing.Size(66, 30);
            this.membraneTravelLabel.TabIndex = 41;
            this.membraneTravelLabel.Text = "0 mm";
            // 
            // maxShapingTimeLabel
            // 
            this.maxShapingTimeLabel.AutoSize = true;
            this.maxShapingTimeLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxShapingTimeLabel.Location = new System.Drawing.Point(200, 155);
            this.maxShapingTimeLabel.Name = "maxShapingTimeLabel";
            this.maxShapingTimeLabel.Size = new System.Drawing.Size(210, 30);
            this.maxShapingTimeLabel.TabIndex = 40;
            this.maxShapingTimeLabel.Text = "0 Minutes, 0 Seconds";
            // 
            // minShapingTimeLabel
            // 
            this.minShapingTimeLabel.AutoSize = true;
            this.minShapingTimeLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minShapingTimeLabel.Location = new System.Drawing.Point(200, 113);
            this.minShapingTimeLabel.Name = "minShapingTimeLabel";
            this.minShapingTimeLabel.Size = new System.Drawing.Size(210, 30);
            this.minShapingTimeLabel.TabIndex = 39;
            this.minShapingTimeLabel.Text = "0 Minutes, 0 Seconds";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 30);
            this.label3.TabIndex = 38;
            this.label3.Text = "Membrane travel:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 30);
            this.label2.TabIndex = 37;
            this.label2.Text = "Max. shaping time:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 30);
            this.label1.TabIndex = 36;
            this.label1.Text = "Min. shaping time:";
            // 
            // projectionsListBox
            // 
            this.projectionsListBox.BackColor = System.Drawing.Color.White;
            this.projectionsListBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectionsListBox.Location = new System.Drawing.Point(704, 0);
            this.projectionsListBox.Name = "projectionsListBox";
            this.projectionsListBox.Size = new System.Drawing.Size(320, 648);
            this.projectionsListBox.TabIndex = 19;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelHeader.Location = new System.Drawing.Point(85, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(578, 43);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Title = "panelHeader";
            // 
            // PanelPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.projectionsListBox);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.panelHeader);
            this.Name = "PanelPage";
            this.Size = new System.Drawing.Size(1024, 648);
            this.VisibleChanged += new System.EventHandler(this.PanelPage_VisibleChanged);
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TitleLabel panelHeader;
        private System.Windows.Forms.Button backButton;
        private MenuListBox projectionsListBox;
        private System.Windows.Forms.Button shapeButton;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button stopButton;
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

    }
}
