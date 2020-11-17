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
            this.homingPanel = new System.Windows.Forms.Panel();
            this.homePositionSelectPanel = new System.Windows.Forms.Panel();
            this.TopButton = new System.Windows.Forms.RadioButton();
            this.MidButton = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.homingTimePanel = new System.Windows.Forms.Panel();
            this.homingTimeMinutesInputPanel = new System.Windows.Forms.Panel();
            this.homingTimeMinutesInputTextBox = new System.Windows.Forms.TextBox();
            this.homingTimeSecondsInputPanel = new System.Windows.Forms.Panel();
            this.homingTimeSecondsInputTextBox = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.homeDistancePanel = new System.Windows.Forms.Panel();
            this.homeDistanceLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.homeButton = new System.Windows.Forms.Button();
            this.minHomingTimePanel = new System.Windows.Forms.Panel();
            this.minHomingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.minHomingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.maxHomingTimePanel = new System.Windows.Forms.Panel();
            this.maxHomingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.maxHomingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.shapingPanel = new System.Windows.Forms.Panel();
            this.shapeDistancePanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.completionPercentageTextBox = new System.Windows.Forms.TextBox();
            this.maxShapingDistanceButton = new System.Windows.Forms.Button();
            this.shapeDistanceLabel = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.shapingTimePanel = new System.Windows.Forms.Panel();
            this.shapingTimeMinutesInputPanel = new System.Windows.Forms.Panel();
            this.shapingTimeMinutesInputTextBox = new System.Windows.Forms.TextBox();
            this.shapingTimeSecondsInputPanel = new System.Windows.Forms.Panel();
            this.shapingTimeSecondsInputTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.maxShapingTimePanel = new System.Windows.Forms.Panel();
            this.maxShapingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.maxShapingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.shapeButton = new System.Windows.Forms.Button();
            this.minShapingTimePanel = new System.Windows.Forms.Panel();
            this.minShapingTimeMinutesLabel = new System.Windows.Forms.Label();
            this.minShapingTimeSecondsLabel = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.projectionsTitleLabel = new AdapaHMI.Controls.TitleLabel();
            this.projectionsListBox = new AdapaHMI.Controls.MenuListBox();
            this.panelHeader = new AdapaHMI.Controls.TitleLabel();
            this.reloadProjectionsButton = new System.Windows.Forms.Button();
            this.contentPanel.SuspendLayout();
            this.homingPanel.SuspendLayout();
            this.homePositionSelectPanel.SuspendLayout();
            this.homingTimePanel.SuspendLayout();
            this.homingTimeMinutesInputPanel.SuspendLayout();
            this.homingTimeSecondsInputPanel.SuspendLayout();
            this.homeDistancePanel.SuspendLayout();
            this.minHomingTimePanel.SuspendLayout();
            this.maxHomingTimePanel.SuspendLayout();
            this.shapingPanel.SuspendLayout();
            this.shapeDistancePanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.shapingTimePanel.SuspendLayout();
            this.shapingTimeMinutesInputPanel.SuspendLayout();
            this.shapingTimeSecondsInputPanel.SuspendLayout();
            this.maxShapingTimePanel.SuspendLayout();
            this.minShapingTimePanel.SuspendLayout();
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
            this.contentPanel.Controls.Add(this.homingPanel);
            this.contentPanel.Controls.Add(this.shapingPanel);
            this.contentPanel.Location = new System.Drawing.Point(83, 74);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(617, 594);
            this.contentPanel.TabIndex = 35;
            // 
            // homingPanel
            // 
            this.homingPanel.Controls.Add(this.homePositionSelectPanel);
            this.homingPanel.Controls.Add(this.homingTimePanel);
            this.homingPanel.Controls.Add(this.homeDistancePanel);
            this.homingPanel.Controls.Add(this.homeButton);
            this.homingPanel.Controls.Add(this.minHomingTimePanel);
            this.homingPanel.Controls.Add(this.maxHomingTimePanel);
            this.homingPanel.Location = new System.Drawing.Point(0, 250);
            this.homingPanel.Name = "homingPanel";
            this.homingPanel.Size = new System.Drawing.Size(617, 301);
            this.homingPanel.TabIndex = 84;
            // 
            // homePositionSelectPanel
            // 
            this.homePositionSelectPanel.BackColor = System.Drawing.Color.White;
            this.homePositionSelectPanel.Controls.Add(this.TopButton);
            this.homePositionSelectPanel.Controls.Add(this.MidButton);
            this.homePositionSelectPanel.Controls.Add(this.radioButton1);
            this.homePositionSelectPanel.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.homePositionSelectPanel.Location = new System.Drawing.Point(0, 50);
            this.homePositionSelectPanel.Name = "homePositionSelectPanel";
            this.homePositionSelectPanel.Size = new System.Drawing.Size(617, 50);
            this.homePositionSelectPanel.TabIndex = 84;
            // 
            // TopButton
            // 
            this.TopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TopButton.AutoSize = true;
            this.TopButton.Location = new System.Drawing.Point(515, 12);
            this.TopButton.Name = "TopButton";
            this.TopButton.Size = new System.Drawing.Size(60, 29);
            this.TopButton.TabIndex = 2;
            this.TopButton.Text = "Top";
            this.TopButton.UseVisualStyleBackColor = true;
            this.TopButton.CheckedChanged += new System.EventHandler(this.radioButtons_CheckedChanged);
            // 
            // MidButton
            // 
            this.MidButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.MidButton.AutoSize = true;
            this.MidButton.Location = new System.Drawing.Point(268, 12);
            this.MidButton.Name = "MidButton";
            this.MidButton.Size = new System.Drawing.Size(89, 29);
            this.MidButton.TabIndex = 1;
            this.MidButton.Text = "Middle";
            this.MidButton.UseVisualStyleBackColor = true;
            this.MidButton.CheckedChanged += new System.EventHandler(this.radioButtons_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(20, 12);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(91, 29);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Default";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButtons_CheckedChanged);
            // 
            // homingTimePanel
            // 
            this.homingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.homingTimePanel.Controls.Add(this.homingTimeMinutesInputPanel);
            this.homingTimePanel.Controls.Add(this.homingTimeSecondsInputPanel);
            this.homingTimePanel.Controls.Add(this.label25);
            this.homingTimePanel.Controls.Add(this.label26);
            this.homingTimePanel.Controls.Add(this.label27);
            this.homingTimePanel.Location = new System.Drawing.Point(0, 100);
            this.homingTimePanel.Name = "homingTimePanel";
            this.homingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.homingTimePanel.TabIndex = 80;
            // 
            // homingTimeMinutesInputPanel
            // 
            this.homingTimeMinutesInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.homingTimeMinutesInputPanel.BackColor = System.Drawing.Color.White;
            this.homingTimeMinutesInputPanel.Controls.Add(this.homingTimeMinutesInputTextBox);
            this.homingTimeMinutesInputPanel.Location = new System.Drawing.Point(219, 9);
            this.homingTimeMinutesInputPanel.Name = "homingTimeMinutesInputPanel";
            this.homingTimeMinutesInputPanel.Size = new System.Drawing.Size(100, 32);
            this.homingTimeMinutesInputPanel.TabIndex = 73;
            // 
            // homingTimeMinutesInputTextBox
            // 
            this.homingTimeMinutesInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.homingTimeMinutesInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homingTimeMinutesInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.homingTimeMinutesInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.homingTimeMinutesInputTextBox.Name = "homingTimeMinutesInputTextBox";
            this.homingTimeMinutesInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.homingTimeMinutesInputTextBox.TabIndex = 72;
            this.homingTimeMinutesInputTextBox.Text = "0";
            this.homingTimeMinutesInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.homingTimeMinutesInputTextBox.Click += new System.EventHandler(this.homingTimeMinutesInputTextBox_Click);
            // 
            // homingTimeSecondsInputPanel
            // 
            this.homingTimeSecondsInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.homingTimeSecondsInputPanel.BackColor = System.Drawing.Color.White;
            this.homingTimeSecondsInputPanel.Controls.Add(this.homingTimeSecondsInputTextBox);
            this.homingTimeSecondsInputPanel.Location = new System.Drawing.Point(417, 9);
            this.homingTimeSecondsInputPanel.Name = "homingTimeSecondsInputPanel";
            this.homingTimeSecondsInputPanel.Size = new System.Drawing.Size(100, 32);
            this.homingTimeSecondsInputPanel.TabIndex = 69;
            // 
            // homingTimeSecondsInputTextBox
            // 
            this.homingTimeSecondsInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.homingTimeSecondsInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homingTimeSecondsInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.homingTimeSecondsInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.homingTimeSecondsInputTextBox.Name = "homingTimeSecondsInputTextBox";
            this.homingTimeSecondsInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.homingTimeSecondsInputTextBox.TabIndex = 72;
            this.homingTimeSecondsInputTextBox.Text = "0";
            this.homingTimeSecondsInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.homingTimeSecondsInputTextBox.Click += new System.EventHandler(this.homingTimeSecondsInputTextBox_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(12, 12);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(121, 25);
            this.label25.TabIndex = 35;
            this.label25.Text = "Homing time";
            // 
            // label26
            // 
            this.label26.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(523, 12);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(82, 25);
            this.label26.TabIndex = 71;
            this.label26.Text = "Seconds";
            // 
            // label27
            // 
            this.label27.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(325, 12);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(80, 25);
            this.label27.TabIndex = 70;
            this.label27.Text = "Minutes";
            // 
            // homeDistancePanel
            // 
            this.homeDistancePanel.BackColor = System.Drawing.Color.White;
            this.homeDistancePanel.Controls.Add(this.homeDistanceLabel);
            this.homeDistancePanel.Controls.Add(this.label2);
            this.homeDistancePanel.Controls.Add(this.label3);
            this.homeDistancePanel.Location = new System.Drawing.Point(0, 250);
            this.homeDistancePanel.Name = "homeDistancePanel";
            this.homeDistancePanel.Size = new System.Drawing.Size(617, 50);
            this.homeDistancePanel.TabIndex = 83;
            // 
            // homeDistanceLabel
            // 
            this.homeDistanceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.homeDistanceLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeDistanceLabel.Location = new System.Drawing.Point(417, 12);
            this.homeDistanceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.homeDistanceLabel.Name = "homeDistanceLabel";
            this.homeDistanceLabel.Size = new System.Drawing.Size(101, 25);
            this.homeDistanceLabel.TabIndex = 78;
            this.homeDistanceLabel.Text = "0";
            this.homeDistanceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 25);
            this.label2.TabIndex = 35;
            this.label2.Text = "Home distance";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(523, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 25);
            this.label3.TabIndex = 71;
            this.label3.Text = "mm";
            // 
            // homeButton
            // 
            this.homeButton.BackColor = System.Drawing.Color.White;
            this.homeButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.homeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.homeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.homeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.homeButton.Location = new System.Drawing.Point(0, 0);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(617, 50);
            this.homeButton.TabIndex = 79;
            this.homeButton.Text = "Home";
            this.homeButton.UseVisualStyleBackColor = false;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // minHomingTimePanel
            // 
            this.minHomingTimePanel.BackColor = System.Drawing.Color.White;
            this.minHomingTimePanel.Controls.Add(this.minHomingTimeMinutesLabel);
            this.minHomingTimePanel.Controls.Add(this.minHomingTimeSecondsLabel);
            this.minHomingTimePanel.Controls.Add(this.label13);
            this.minHomingTimePanel.Controls.Add(this.label14);
            this.minHomingTimePanel.Controls.Add(this.label15);
            this.minHomingTimePanel.Location = new System.Drawing.Point(0, 150);
            this.minHomingTimePanel.Name = "minHomingTimePanel";
            this.minHomingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.minHomingTimePanel.TabIndex = 82;
            // 
            // minHomingTimeMinutesLabel
            // 
            this.minHomingTimeMinutesLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minHomingTimeMinutesLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minHomingTimeMinutesLabel.Location = new System.Drawing.Point(219, 12);
            this.minHomingTimeMinutesLabel.Margin = new System.Windows.Forms.Padding(0);
            this.minHomingTimeMinutesLabel.Name = "minHomingTimeMinutesLabel";
            this.minHomingTimeMinutesLabel.Size = new System.Drawing.Size(101, 25);
            this.minHomingTimeMinutesLabel.TabIndex = 77;
            this.minHomingTimeMinutesLabel.Text = "0";
            this.minHomingTimeMinutesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // minHomingTimeSecondsLabel
            // 
            this.minHomingTimeSecondsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minHomingTimeSecondsLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minHomingTimeSecondsLabel.Location = new System.Drawing.Point(417, 12);
            this.minHomingTimeSecondsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.minHomingTimeSecondsLabel.Name = "minHomingTimeSecondsLabel";
            this.minHomingTimeSecondsLabel.Size = new System.Drawing.Size(101, 25);
            this.minHomingTimeSecondsLabel.TabIndex = 76;
            this.minHomingTimeSecondsLabel.Text = "0";
            this.minHomingTimeSecondsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(12, 12);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(161, 25);
            this.label13.TabIndex = 35;
            this.label13.Text = "Min. homing time";
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(523, 12);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 25);
            this.label14.TabIndex = 71;
            this.label14.Text = "Seconds";
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(325, 12);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(80, 25);
            this.label15.TabIndex = 70;
            this.label15.Text = "Minutes";
            // 
            // maxHomingTimePanel
            // 
            this.maxHomingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.maxHomingTimePanel.Controls.Add(this.maxHomingTimeMinutesLabel);
            this.maxHomingTimePanel.Controls.Add(this.maxHomingTimeSecondsLabel);
            this.maxHomingTimePanel.Controls.Add(this.label8);
            this.maxHomingTimePanel.Controls.Add(this.label9);
            this.maxHomingTimePanel.Controls.Add(this.label10);
            this.maxHomingTimePanel.Location = new System.Drawing.Point(0, 200);
            this.maxHomingTimePanel.Name = "maxHomingTimePanel";
            this.maxHomingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.maxHomingTimePanel.TabIndex = 81;
            // 
            // maxHomingTimeMinutesLabel
            // 
            this.maxHomingTimeMinutesLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.maxHomingTimeMinutesLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxHomingTimeMinutesLabel.Location = new System.Drawing.Point(219, 12);
            this.maxHomingTimeMinutesLabel.Margin = new System.Windows.Forms.Padding(0);
            this.maxHomingTimeMinutesLabel.Name = "maxHomingTimeMinutesLabel";
            this.maxHomingTimeMinutesLabel.Size = new System.Drawing.Size(101, 25);
            this.maxHomingTimeMinutesLabel.TabIndex = 78;
            this.maxHomingTimeMinutesLabel.Text = "0";
            this.maxHomingTimeMinutesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // maxHomingTimeSecondsLabel
            // 
            this.maxHomingTimeSecondsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.maxHomingTimeSecondsLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxHomingTimeSecondsLabel.Location = new System.Drawing.Point(417, 12);
            this.maxHomingTimeSecondsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.maxHomingTimeSecondsLabel.Name = "maxHomingTimeSecondsLabel";
            this.maxHomingTimeSecondsLabel.Size = new System.Drawing.Size(101, 25);
            this.maxHomingTimeSecondsLabel.TabIndex = 77;
            this.maxHomingTimeSecondsLabel.Text = "0";
            this.maxHomingTimeSecondsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(164, 25);
            this.label8.TabIndex = 35;
            this.label8.Text = "Max. homing time";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(523, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 25);
            this.label9.TabIndex = 71;
            this.label9.Text = "Seconds";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(325, 12);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 25);
            this.label10.TabIndex = 70;
            this.label10.Text = "Minutes";
            // 
            // shapingPanel
            // 
            this.shapingPanel.Controls.Add(this.shapeDistancePanel);
            this.shapingPanel.Controls.Add(this.shapingTimePanel);
            this.shapingPanel.Controls.Add(this.maxShapingTimePanel);
            this.shapingPanel.Controls.Add(this.shapeButton);
            this.shapingPanel.Controls.Add(this.minShapingTimePanel);
            this.shapingPanel.Location = new System.Drawing.Point(0, 0);
            this.shapingPanel.Name = "shapingPanel";
            this.shapingPanel.Size = new System.Drawing.Size(617, 250);
            this.shapingPanel.TabIndex = 85;
            // 
            // shapeDistancePanel
            // 
            this.shapeDistancePanel.BackColor = System.Drawing.Color.White;
            this.shapeDistancePanel.Controls.Add(this.label1);
            this.shapeDistancePanel.Controls.Add(this.panel1);
            this.shapeDistancePanel.Controls.Add(this.maxShapingDistanceButton);
            this.shapeDistancePanel.Controls.Add(this.shapeDistanceLabel);
            this.shapeDistancePanel.Controls.Add(this.label24);
            this.shapeDistancePanel.Location = new System.Drawing.Point(0, 200);
            this.shapeDistancePanel.Name = "shapeDistancePanel";
            this.shapeDistancePanel.Size = new System.Drawing.Size(617, 50);
            this.shapeDistancePanel.TabIndex = 75;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(326, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 25);
            this.label1.TabIndex = 79;
            this.label1.Text = "% completion";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.completionPercentageTextBox);
            this.panel1.Location = new System.Drawing.Point(219, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(101, 38);
            this.panel1.TabIndex = 74;
            // 
            // completionPercentageTextBox
            // 
            this.completionPercentageTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.completionPercentageTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completionPercentageTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.completionPercentageTextBox.Location = new System.Drawing.Point(9, 6);
            this.completionPercentageTextBox.Name = "completionPercentageTextBox";
            this.completionPercentageTextBox.Size = new System.Drawing.Size(88, 26);
            this.completionPercentageTextBox.TabIndex = 72;
            this.completionPercentageTextBox.Text = "0";
            this.completionPercentageTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.completionPercentageTextBox.Click += new System.EventHandler(this.completionPercentageTextBox_Click);
            // 
            // maxShapingDistanceButton
            // 
            this.maxShapingDistanceButton.BackColor = System.Drawing.Color.White;
            this.maxShapingDistanceButton.Enabled = false;
            this.maxShapingDistanceButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.maxShapingDistanceButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.maxShapingDistanceButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.maxShapingDistanceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.maxShapingDistanceButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxShapingDistanceButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.maxShapingDistanceButton.Location = new System.Drawing.Point(3, 6);
            this.maxShapingDistanceButton.Name = "maxShapingDistanceButton";
            this.maxShapingDistanceButton.Size = new System.Drawing.Size(170, 41);
            this.maxShapingDistanceButton.TabIndex = 76;
            this.maxShapingDistanceButton.Text = "Shaping distance";
            this.maxShapingDistanceButton.UseVisualStyleBackColor = false;
            this.maxShapingDistanceButton.Click += new System.EventHandler(this.maxShapingDistanceButton_Click);
            // 
            // shapeDistanceLabel
            // 
            this.shapeDistanceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.shapeDistanceLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapeDistanceLabel.Location = new System.Drawing.Point(417, 12);
            this.shapeDistanceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.shapeDistanceLabel.Name = "shapeDistanceLabel";
            this.shapeDistanceLabel.Size = new System.Drawing.Size(101, 25);
            this.shapeDistanceLabel.TabIndex = 78;
            this.shapeDistanceLabel.Text = "0";
            this.shapeDistanceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            // shapingTimePanel
            // 
            this.shapingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.shapingTimePanel.Controls.Add(this.shapingTimeMinutesInputPanel);
            this.shapingTimePanel.Controls.Add(this.shapingTimeSecondsInputPanel);
            this.shapingTimePanel.Controls.Add(this.label6);
            this.shapingTimePanel.Controls.Add(this.label16);
            this.shapingTimePanel.Controls.Add(this.label17);
            this.shapingTimePanel.Location = new System.Drawing.Point(0, 50);
            this.shapingTimePanel.Name = "shapingTimePanel";
            this.shapingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.shapingTimePanel.TabIndex = 68;
            // 
            // shapingTimeMinutesInputPanel
            // 
            this.shapingTimeMinutesInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.shapingTimeMinutesInputPanel.BackColor = System.Drawing.Color.White;
            this.shapingTimeMinutesInputPanel.Controls.Add(this.shapingTimeMinutesInputTextBox);
            this.shapingTimeMinutesInputPanel.Location = new System.Drawing.Point(220, 9);
            this.shapingTimeMinutesInputPanel.Name = "shapingTimeMinutesInputPanel";
            this.shapingTimeMinutesInputPanel.Size = new System.Drawing.Size(100, 32);
            this.shapingTimeMinutesInputPanel.TabIndex = 73;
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
            this.shapingTimeMinutesInputTextBox.Click += new System.EventHandler(this.shapingTimeMinutesInputTextBox_Click);
            // 
            // shapingTimeSecondsInputPanel
            // 
            this.shapingTimeSecondsInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.shapingTimeSecondsInputPanel.BackColor = System.Drawing.Color.White;
            this.shapingTimeSecondsInputPanel.Controls.Add(this.shapingTimeSecondsInputTextBox);
            this.shapingTimeSecondsInputPanel.Location = new System.Drawing.Point(417, 9);
            this.shapingTimeSecondsInputPanel.Name = "shapingTimeSecondsInputPanel";
            this.shapingTimeSecondsInputPanel.Size = new System.Drawing.Size(100, 32);
            this.shapingTimeSecondsInputPanel.TabIndex = 69;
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
            this.shapingTimeSecondsInputTextBox.Click += new System.EventHandler(this.shapingTimeSecondsInputTextBox_Click);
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
            // shapeButton
            // 
            this.shapeButton.BackColor = System.Drawing.Color.White;
            this.shapeButton.FlatAppearance.BorderColor = System.Drawing.SystemColors.Highlight;
            this.shapeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.shapeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.shapeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.shapeButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapeButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shapeButton.Location = new System.Drawing.Point(0, 0);
            this.shapeButton.Name = "shapeButton";
            this.shapeButton.Size = new System.Drawing.Size(617, 50);
            this.shapeButton.TabIndex = 51;
            this.shapeButton.Text = "Shape";
            this.shapeButton.UseVisualStyleBackColor = false;
            this.shapeButton.Click += new System.EventHandler(this.shapeButton_Click);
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
            // reloadProjectionsButton
            // 
            this.reloadProjectionsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reloadProjectionsButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reloadProjectionsButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.reloadProjectionsButton.Location = new System.Drawing.Point(724, 602);
            this.reloadProjectionsButton.Name = "reloadProjectionsButton";
            this.reloadProjectionsButton.Size = new System.Drawing.Size(114, 36);
            this.reloadProjectionsButton.TabIndex = 37;
            this.reloadProjectionsButton.Text = "Reload projections";
            this.reloadProjectionsButton.UseVisualStyleBackColor = true;
            this.reloadProjectionsButton.Click += new System.EventHandler(this.reloadProjectionsButton_Click);
            // 
            // PanelPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.reloadProjectionsButton);
            this.Controls.Add(this.projectionsTitleLabel);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.projectionsListBox);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.panelHeader);
            this.Name = "PanelPage";
            this.Size = new System.Drawing.Size(1024, 668);
            this.Load += new System.EventHandler(this.PanelPage_Load);
            this.contentPanel.ResumeLayout(false);
            this.homingPanel.ResumeLayout(false);
            this.homePositionSelectPanel.ResumeLayout(false);
            this.homePositionSelectPanel.PerformLayout();
            this.homingTimePanel.ResumeLayout(false);
            this.homingTimePanel.PerformLayout();
            this.homingTimeMinutesInputPanel.ResumeLayout(false);
            this.homingTimeMinutesInputPanel.PerformLayout();
            this.homingTimeSecondsInputPanel.ResumeLayout(false);
            this.homingTimeSecondsInputPanel.PerformLayout();
            this.homeDistancePanel.ResumeLayout(false);
            this.homeDistancePanel.PerformLayout();
            this.minHomingTimePanel.ResumeLayout(false);
            this.minHomingTimePanel.PerformLayout();
            this.maxHomingTimePanel.ResumeLayout(false);
            this.maxHomingTimePanel.PerformLayout();
            this.shapingPanel.ResumeLayout(false);
            this.shapeDistancePanel.ResumeLayout(false);
            this.shapeDistancePanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.shapingTimePanel.ResumeLayout(false);
            this.shapingTimePanel.PerformLayout();
            this.shapingTimeMinutesInputPanel.ResumeLayout(false);
            this.shapingTimeMinutesInputPanel.PerformLayout();
            this.shapingTimeSecondsInputPanel.ResumeLayout(false);
            this.shapingTimeSecondsInputPanel.PerformLayout();
            this.maxShapingTimePanel.ResumeLayout(false);
            this.maxShapingTimePanel.PerformLayout();
            this.minShapingTimePanel.ResumeLayout(false);
            this.minShapingTimePanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.TitleLabel panelHeader;
        private System.Windows.Forms.Button backButton;
        private Controls.MenuListBox projectionsListBox;
        private System.Windows.Forms.Panel contentPanel;
        private Controls.TitleLabel projectionsTitleLabel;
        private System.Windows.Forms.Button shapeButton;
        private System.Windows.Forms.Panel shapingTimePanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox shapingTimeSecondsInputTextBox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel shapingTimeSecondsInputPanel;
        private System.Windows.Forms.Panel shapingTimeMinutesInputPanel;
        private System.Windows.Forms.TextBox shapingTimeMinutesInputTextBox;
        private System.Windows.Forms.Panel minShapingTimePanel;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Panel shapeDistancePanel;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Panel maxShapingTimePanel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label minShapingTimeSecondsLabel;
        private System.Windows.Forms.Label shapeDistanceLabel;
        private System.Windows.Forms.Label maxShapingTimeMinutesLabel;
        private System.Windows.Forms.Label maxShapingTimeSecondsLabel;
        private System.Windows.Forms.Label minShapingTimeMinutesLabel;
        private System.Windows.Forms.Panel homeDistancePanel;
        private System.Windows.Forms.Label homeDistanceLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel maxHomingTimePanel;
        private System.Windows.Forms.Label maxHomingTimeMinutesLabel;
        private System.Windows.Forms.Label maxHomingTimeSecondsLabel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel minHomingTimePanel;
        private System.Windows.Forms.Label minHomingTimeMinutesLabel;
        private System.Windows.Forms.Label minHomingTimeSecondsLabel;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel homingTimePanel;
        private System.Windows.Forms.Panel homingTimeMinutesInputPanel;
        private System.Windows.Forms.TextBox homingTimeMinutesInputTextBox;
        private System.Windows.Forms.Panel homingTimeSecondsInputPanel;
        private System.Windows.Forms.TextBox homingTimeSecondsInputTextBox;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Panel homingPanel;
        private System.Windows.Forms.Panel shapingPanel;
        private System.Windows.Forms.Panel homePositionSelectPanel;
        private System.Windows.Forms.RadioButton MidButton;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton TopButton;
        private System.Windows.Forms.Button maxShapingDistanceButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox completionPercentageTextBox;
        private System.Windows.Forms.Button reloadProjectionsButton;
    }
}
