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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PanelPage));
            this.backButton = new System.Windows.Forms.Button();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.mouldTravelPanel = new System.Windows.Forms.Panel();
            this.mouldTravelLabel = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.maxShapingTimePanel = new System.Windows.Forms.Panel();
            this.maxShapingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.maxShapingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.minShapingTimePanel = new System.Windows.Forms.Panel();
            this.minShapingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.minShapingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.shapingTimePanel = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.shapingTimeMinutesInputTextBox = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.shapingTimeSecondsInputTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.actionButton = new System.Windows.Forms.Button();
            this.projectionsTitleLabel = new AdapaHMI.Controls.TitleLabel();
            this.projectionsListBox = new AdapaHMI.Controls.MenuListBox();
            this.panelHeader = new AdapaHMI.Controls.TitleLabel();
            this.contentPanel.SuspendLayout();
            this.mouldTravelPanel.SuspendLayout();
            this.maxShapingTimePanel.SuspendLayout();
            this.minShapingTimePanel.SuspendLayout();
            this.shapingTimePanel.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // backButton
            // 
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke;
            this.backButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.WhiteSmoke;
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Image = ((System.Drawing.Image)(resources.GetObject("backButton.Image")));
            this.backButton.Location = new System.Drawing.Point(0, 62);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(83, 75);
            this.backButton.TabIndex = 18;
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.mouldTravelPanel);
            this.contentPanel.Controls.Add(this.maxShapingTimePanel);
            this.contentPanel.Controls.Add(this.minShapingTimePanel);
            this.contentPanel.Controls.Add(this.shapingTimePanel);
            this.contentPanel.Controls.Add(this.actionButton);
            this.contentPanel.Location = new System.Drawing.Point(83, 74);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(617, 594);
            this.contentPanel.TabIndex = 35;
            // 
            // mouldTravelPanel
            // 
            this.mouldTravelPanel.BackColor = System.Drawing.Color.White;
            this.mouldTravelPanel.Controls.Add(this.mouldTravelLabel);
            this.mouldTravelPanel.Controls.Add(this.label23);
            this.mouldTravelPanel.Controls.Add(this.label24);
            this.mouldTravelPanel.Location = new System.Drawing.Point(0, 200);
            this.mouldTravelPanel.Name = "mouldTravelPanel";
            this.mouldTravelPanel.Size = new System.Drawing.Size(617, 50);
            this.mouldTravelPanel.TabIndex = 75;
            // 
            // mouldTravelLabel
            // 
            this.mouldTravelLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mouldTravelLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mouldTravelLabel.Location = new System.Drawing.Point(417, 12);
            this.mouldTravelLabel.Margin = new System.Windows.Forms.Padding(0);
            this.mouldTravelLabel.Name = "mouldTravelLabel";
            this.mouldTravelLabel.Size = new System.Drawing.Size(101, 25);
            this.mouldTravelLabel.TabIndex = 78;
            this.mouldTravelLabel.Text = "0";
            this.mouldTravelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(12, 12);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(119, 25);
            this.label23.TabIndex = 35;
            this.label23.Text = "Mould travel";
            // 
            // label24
            // 
            this.label24.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(523, 12);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(44, 25);
            this.label24.TabIndex = 71;
            this.label24.Text = "mm";
            // 
            // maxShapingTimePanel
            // 
            this.maxShapingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.maxShapingTimePanel.Controls.Add(this.maxShapingTimeMinutesLabel);
            this.maxShapingTimePanel.Controls.Add(this.maxShapingTimeSecondsLabel);
            this.maxShapingTimePanel.Controls.Add(this.label4);
            this.maxShapingTimePanel.Controls.Add(this.label21);
            this.maxShapingTimePanel.Controls.Add(this.label22);
            this.maxShapingTimePanel.Location = new System.Drawing.Point(0, 150);
            this.maxShapingTimePanel.Name = "maxShapingTimePanel";
            this.maxShapingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.maxShapingTimePanel.TabIndex = 74;
            // 
            // maxShapingTimeMinutesLabel
            // 
            this.maxShapingTimeMinutesLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.maxShapingTimeMinutesLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxShapingTimeMinutesLabel.Location = new System.Drawing.Point(219, 12);
            this.maxShapingTimeMinutesLabel.Margin = new System.Windows.Forms.Padding(0);
            this.maxShapingTimeMinutesLabel.Name = "maxShapingTimeMinutesLabel";
            this.maxShapingTimeMinutesLabel.Size = new System.Drawing.Size(101, 25);
            this.maxShapingTimeMinutesLabel.TabIndex = 78;
            this.maxShapingTimeMinutesLabel.Text = "0";
            this.maxShapingTimeMinutesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // maxShapingTimeSecondsLabel
            // 
            this.maxShapingTimeSecondsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.maxShapingTimeSecondsLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxShapingTimeSecondsLabel.Location = new System.Drawing.Point(417, 12);
            this.maxShapingTimeSecondsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.maxShapingTimeSecondsLabel.Name = "maxShapingTimeSecondsLabel";
            this.maxShapingTimeSecondsLabel.Size = new System.Drawing.Size(101, 25);
            this.maxShapingTimeSecondsLabel.TabIndex = 77;
            this.maxShapingTimeSecondsLabel.Text = "0";
            this.maxShapingTimeSecondsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 25);
            this.label4.TabIndex = 35;
            this.label4.Text = "Max. shaping time";
            // 
            // label21
            // 
            this.label21.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(523, 12);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(82, 25);
            this.label21.TabIndex = 71;
            this.label21.Text = "Seconds";
            // 
            // label22
            // 
            this.label22.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(325, 12);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(80, 25);
            this.label22.TabIndex = 70;
            this.label22.Text = "Minutes";
            // 
            // minShapingTimePanel
            // 
            this.minShapingTimePanel.BackColor = System.Drawing.Color.White;
            this.minShapingTimePanel.Controls.Add(this.minShapingTimeMinutesLabel);
            this.minShapingTimePanel.Controls.Add(this.minShapingTimeSecondsLabel);
            this.minShapingTimePanel.Controls.Add(this.label18);
            this.minShapingTimePanel.Controls.Add(this.label19);
            this.minShapingTimePanel.Controls.Add(this.label20);
            this.minShapingTimePanel.Location = new System.Drawing.Point(0, 100);
            this.minShapingTimePanel.Name = "minShapingTimePanel";
            this.minShapingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.minShapingTimePanel.TabIndex = 74;
            // 
            // minShapingTimeMinutesLabel
            // 
            this.minShapingTimeMinutesLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minShapingTimeMinutesLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minShapingTimeMinutesLabel.Location = new System.Drawing.Point(219, 12);
            this.minShapingTimeMinutesLabel.Margin = new System.Windows.Forms.Padding(0);
            this.minShapingTimeMinutesLabel.Name = "minShapingTimeMinutesLabel";
            this.minShapingTimeMinutesLabel.Size = new System.Drawing.Size(101, 25);
            this.minShapingTimeMinutesLabel.TabIndex = 77;
            this.minShapingTimeMinutesLabel.Text = "0";
            this.minShapingTimeMinutesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // minShapingTimeSecondsLabel
            // 
            this.minShapingTimeSecondsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minShapingTimeSecondsLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minShapingTimeSecondsLabel.Location = new System.Drawing.Point(417, 12);
            this.minShapingTimeSecondsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.minShapingTimeSecondsLabel.Name = "minShapingTimeSecondsLabel";
            this.minShapingTimeSecondsLabel.Size = new System.Drawing.Size(101, 25);
            this.minShapingTimeSecondsLabel.TabIndex = 76;
            this.minShapingTimeSecondsLabel.Text = "0";
            this.minShapingTimeSecondsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(12, 12);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(163, 25);
            this.label18.TabIndex = 35;
            this.label18.Text = "Min. shaping time";
            // 
            // label19
            // 
            this.label19.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(523, 12);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(82, 25);
            this.label19.TabIndex = 71;
            this.label19.Text = "Seconds";
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(325, 12);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(80, 25);
            this.label20.TabIndex = 70;
            this.label20.Text = "Minutes";
            // 
            // shapingTimePanel
            // 
            this.shapingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.shapingTimePanel.Controls.Add(this.panel2);
            this.shapingTimePanel.Controls.Add(this.panel1);
            this.shapingTimePanel.Controls.Add(this.label6);
            this.shapingTimePanel.Controls.Add(this.label16);
            this.shapingTimePanel.Controls.Add(this.label17);
            this.shapingTimePanel.Location = new System.Drawing.Point(0, 50);
            this.shapingTimePanel.Name = "shapingTimePanel";
            this.shapingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.shapingTimePanel.TabIndex = 68;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.shapingTimeMinutesInputTextBox);
            this.panel2.Location = new System.Drawing.Point(219, 9);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(100, 32);
            this.panel2.TabIndex = 73;
            // 
            // shapingTimeMinutesInputTextBox
            // 
            this.shapingTimeMinutesInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shapingTimeMinutesInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingTimeMinutesInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shapingTimeMinutesInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.shapingTimeMinutesInputTextBox.Name = "shapingTimeMinutesInputTextBox";
            this.shapingTimeMinutesInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.shapingTimeMinutesInputTextBox.TabIndex = 72;
            this.shapingTimeMinutesInputTextBox.Text = "0";
            this.shapingTimeMinutesInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.shapingTimeMinutesInputTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.shapingTimeMinutesInputTextBox_KeyPress);
            this.shapingTimeMinutesInputTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.shapingTimeMinutesInputTextBox_Validating);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.shapingTimeSecondsInputTextBox);
            this.panel1.Location = new System.Drawing.Point(417, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(100, 32);
            this.panel1.TabIndex = 69;
            // 
            // shapingTimeSecondsInputTextBox
            // 
            this.shapingTimeSecondsInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shapingTimeSecondsInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingTimeSecondsInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shapingTimeSecondsInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.shapingTimeSecondsInputTextBox.Name = "shapingTimeSecondsInputTextBox";
            this.shapingTimeSecondsInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.shapingTimeSecondsInputTextBox.TabIndex = 72;
            this.shapingTimeSecondsInputTextBox.Text = "0";
            this.shapingTimeSecondsInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.shapingTimeSecondsInputTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.shapingTimeSecondsInputTextBox_KeyPress);
            this.shapingTimeSecondsInputTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.shapingTimeSecondsInputTextBox_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 25);
            this.label6.TabIndex = 35;
            this.label6.Text = "Shaping time";
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(523, 12);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(82, 25);
            this.label16.TabIndex = 71;
            this.label16.Text = "Seconds";
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(325, 12);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(80, 25);
            this.label17.TabIndex = 70;
            this.label17.Text = "Minutes";
            // 
            // actionButton
            // 
            this.actionButton.BackColor = System.Drawing.Color.White;
            this.actionButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.actionButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.actionButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.actionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.actionButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actionButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.actionButton.Location = new System.Drawing.Point(0, 0);
            this.actionButton.Name = "actionButton";
            this.actionButton.Size = new System.Drawing.Size(617, 50);
            this.actionButton.TabIndex = 51;
            this.actionButton.Text = "Shape";
            this.actionButton.UseVisualStyleBackColor = false;
            this.actionButton.Click += new System.EventHandler(this.actionButton_Click);
            // 
            // projectionsTitleLabel
            // 
            this.projectionsTitleLabel.BackColor = System.Drawing.Color.White;
            this.projectionsTitleLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projectionsTitleLabel.Location = new System.Drawing.Point(724, 24);
            this.projectionsTitleLabel.Name = "projectionsTitleLabel";
            this.projectionsTitleLabel.Size = new System.Drawing.Size(300, 38);
            this.projectionsTitleLabel.TabIndex = 36;
            this.projectionsTitleLabel.Title = "Projections";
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
            this.Controls.Add(this.projectionsTitleLabel);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.projectionsListBox);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.panelHeader);
            this.Name = "PanelPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.Load += new System.EventHandler(this.PanelPage_Load);
            this.contentPanel.ResumeLayout(false);
            this.mouldTravelPanel.ResumeLayout(false);
            this.mouldTravelPanel.PerformLayout();
            this.maxShapingTimePanel.ResumeLayout(false);
            this.maxShapingTimePanel.PerformLayout();
            this.minShapingTimePanel.ResumeLayout(false);
            this.minShapingTimePanel.PerformLayout();
            this.shapingTimePanel.ResumeLayout(false);
            this.shapingTimePanel.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.TitleLabel panelHeader;
        private System.Windows.Forms.Button backButton;
        private Controls.MenuListBox projectionsListBox;
        private System.Windows.Forms.Panel contentPanel;
        private Controls.TitleLabel projectionsTitleLabel;
        private System.Windows.Forms.Button actionButton;
        private System.Windows.Forms.Panel shapingTimePanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox shapingTimeSecondsInputTextBox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox shapingTimeMinutesInputTextBox;
        private System.Windows.Forms.Panel minShapingTimePanel;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Panel mouldTravelPanel;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Panel maxShapingTimePanel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label minShapingTimeSecondsLabel;
        private System.Windows.Forms.Label mouldTravelLabel;
        private System.Windows.Forms.Label maxShapingTimeMinutesLabel;
        private System.Windows.Forms.Label maxShapingTimeSecondsLabel;
        private System.Windows.Forms.Label minShapingTimeMinutesLabel;
    }
}
