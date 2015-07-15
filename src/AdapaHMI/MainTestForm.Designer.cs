namespace AdapaHMI
{
    partial class MainTestForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.homeButton = new System.Windows.Forms.Button();
            this.shape1Button = new System.Windows.Forms.Button();
            this.shape2Button = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.homeCalibrationButton = new System.Windows.Forms.Button();
            this.connectButton = new System.Windows.Forms.Button();
            this.disconnectButton = new System.Windows.Forms.Button();
            this.initializeButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.eventLogTextBox = new System.Windows.Forms.TextBox();
            this.motorErrorListView = new System.Windows.Forms.ListView();
            this.addressColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.errorColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.connectedLabel = new System.Windows.Forms.Label();
            this.initializedLabel = new System.Windows.Forms.Label();
            this.errorsLabel = new System.Windows.Forms.Label();
            this.movementControllerRespondingLabel = new System.Windows.Forms.Label();
            this.safetyStopEngagedLabel = new System.Windows.Forms.Label();
            this.homeCalibrationNeededLabel = new System.Windows.Forms.Label();
            this.atPositionLabel = new System.Windows.Forms.Label();
            this.atHomeLabel = new System.Windows.Forms.Label();
            this.movingLabel = new System.Windows.Forms.Label();
            this.stalledLabel = new System.Windows.Forms.Label();
            this.positionReachedLabel = new System.Windows.Forms.Label();
            this.toggleSafetyStopButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // homeButton
            // 
            this.homeButton.Enabled = false;
            this.homeButton.Location = new System.Drawing.Point(12, 236);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(120, 50);
            this.homeButton.TabIndex = 0;
            this.homeButton.Text = "Home";
            this.homeButton.UseVisualStyleBackColor = true;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // shape1Button
            // 
            this.shape1Button.Enabled = false;
            this.shape1Button.Location = new System.Drawing.Point(12, 292);
            this.shape1Button.Name = "shape1Button";
            this.shape1Button.Size = new System.Drawing.Size(120, 50);
            this.shape1Button.TabIndex = 1;
            this.shape1Button.Text = "Shape 1";
            this.shape1Button.UseVisualStyleBackColor = true;
            this.shape1Button.Click += new System.EventHandler(this.shape1Button_Click);
            // 
            // shape2Button
            // 
            this.shape2Button.Enabled = false;
            this.shape2Button.Location = new System.Drawing.Point(12, 348);
            this.shape2Button.Name = "shape2Button";
            this.shape2Button.Size = new System.Drawing.Size(120, 50);
            this.shape2Button.TabIndex = 2;
            this.shape2Button.Text = "Shape 2";
            this.shape2Button.UseVisualStyleBackColor = true;
            this.shape2Button.Click += new System.EventHandler(this.shape2Button_Click);
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.Red;
            this.stopButton.Enabled = false;
            this.stopButton.Location = new System.Drawing.Point(12, 180);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(120, 50);
            this.stopButton.TabIndex = 3;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // homeCalibrationButton
            // 
            this.homeCalibrationButton.Enabled = false;
            this.homeCalibrationButton.Location = new System.Drawing.Point(12, 404);
            this.homeCalibrationButton.Name = "homeCalibrationButton";
            this.homeCalibrationButton.Size = new System.Drawing.Size(120, 50);
            this.homeCalibrationButton.TabIndex = 4;
            this.homeCalibrationButton.Text = "Home Calibration";
            this.homeCalibrationButton.UseVisualStyleBackColor = true;
            this.homeCalibrationButton.Click += new System.EventHandler(this.homeCalibrationButton_Click);
            // 
            // connectButton
            // 
            this.connectButton.Location = new System.Drawing.Point(12, 12);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(120, 50);
            this.connectButton.TabIndex = 5;
            this.connectButton.Text = "Connect";
            this.connectButton.UseVisualStyleBackColor = false;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            // 
            // disconnectButton
            // 
            this.disconnectButton.Enabled = false;
            this.disconnectButton.Location = new System.Drawing.Point(12, 68);
            this.disconnectButton.Name = "disconnectButton";
            this.disconnectButton.Size = new System.Drawing.Size(120, 50);
            this.disconnectButton.TabIndex = 6;
            this.disconnectButton.Text = "Disconnect";
            this.disconnectButton.UseVisualStyleBackColor = true;
            this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            // 
            // initializeButton
            // 
            this.initializeButton.Enabled = false;
            this.initializeButton.Location = new System.Drawing.Point(12, 124);
            this.initializeButton.Name = "initializeButton";
            this.initializeButton.Size = new System.Drawing.Size(120, 50);
            this.initializeButton.TabIndex = 7;
            this.initializeButton.Text = "Initialize";
            this.initializeButton.UseVisualStyleBackColor = true;
            this.initializeButton.Click += new System.EventHandler(this.initializeButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(153, 233);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Event Log";
            // 
            // eventLogTextBox
            // 
            this.eventLogTextBox.Location = new System.Drawing.Point(156, 249);
            this.eventLogTextBox.Multiline = true;
            this.eventLogTextBox.Name = "eventLogTextBox";
            this.eventLogTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.eventLogTextBox.Size = new System.Drawing.Size(500, 205);
            this.eventLogTextBox.TabIndex = 9;
            // 
            // motorErrorListView
            // 
            this.motorErrorListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.addressColumn,
            this.errorColumn});
            this.motorErrorListView.Location = new System.Drawing.Point(156, 30);
            this.motorErrorListView.Name = "motorErrorListView";
            this.motorErrorListView.Size = new System.Drawing.Size(500, 200);
            this.motorErrorListView.TabIndex = 10;
            this.motorErrorListView.UseCompatibleStateImageBehavior = false;
            this.motorErrorListView.View = System.Windows.Forms.View.Details;
            // 
            // addressColumn
            // 
            this.addressColumn.Text = "Address";
            this.addressColumn.Width = 50;
            // 
            // errorColumn
            // 
            this.errorColumn.Text = "Error";
            this.errorColumn.Width = 350;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(153, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Motor Error List";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(668, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Initialized:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(668, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Connected:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(668, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Errors:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(668, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "MovementControllerResponding:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(668, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(105, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "SafetyStopEngaged:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(668, 103);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "HomeCalibrationNeeded:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(668, 141);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "AtPosition:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(668, 159);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 13);
            this.label10.TabIndex = 19;
            this.label10.Text = "AtHome:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(668, 178);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(45, 13);
            this.label11.TabIndex = 20;
            this.label11.Text = "Moving:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(668, 197);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(42, 13);
            this.label12.TabIndex = 21;
            this.label12.Text = "Stalled:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(668, 215);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(91, 13);
            this.label13.TabIndex = 22;
            this.label13.Text = "PositionReached:";
            // 
            // connectedLabel
            // 
            this.connectedLabel.AutoSize = true;
            this.connectedLabel.Location = new System.Drawing.Point(843, 12);
            this.connectedLabel.Name = "connectedLabel";
            this.connectedLabel.Size = new System.Drawing.Size(32, 13);
            this.connectedLabel.TabIndex = 24;
            this.connectedLabel.Text = "False";
            // 
            // initializedLabel
            // 
            this.initializedLabel.AutoSize = true;
            this.initializedLabel.Location = new System.Drawing.Point(843, 29);
            this.initializedLabel.Name = "initializedLabel";
            this.initializedLabel.Size = new System.Drawing.Size(32, 13);
            this.initializedLabel.TabIndex = 23;
            this.initializedLabel.Text = "False";
            // 
            // errorsLabel
            // 
            this.errorsLabel.AutoSize = true;
            this.errorsLabel.Location = new System.Drawing.Point(843, 47);
            this.errorsLabel.Name = "errorsLabel";
            this.errorsLabel.Size = new System.Drawing.Size(32, 13);
            this.errorsLabel.TabIndex = 25;
            this.errorsLabel.Text = "False";
            // 
            // movementControllerRespondingLabel
            // 
            this.movementControllerRespondingLabel.AutoSize = true;
            this.movementControllerRespondingLabel.Location = new System.Drawing.Point(843, 66);
            this.movementControllerRespondingLabel.Name = "movementControllerRespondingLabel";
            this.movementControllerRespondingLabel.Size = new System.Drawing.Size(32, 13);
            this.movementControllerRespondingLabel.TabIndex = 26;
            this.movementControllerRespondingLabel.Text = "False";
            // 
            // safetyStopEngagedLabel
            // 
            this.safetyStopEngagedLabel.AutoSize = true;
            this.safetyStopEngagedLabel.Location = new System.Drawing.Point(843, 85);
            this.safetyStopEngagedLabel.Name = "safetyStopEngagedLabel";
            this.safetyStopEngagedLabel.Size = new System.Drawing.Size(32, 13);
            this.safetyStopEngagedLabel.TabIndex = 27;
            this.safetyStopEngagedLabel.Text = "False";
            // 
            // homeCalibrationNeededLabel
            // 
            this.homeCalibrationNeededLabel.AutoSize = true;
            this.homeCalibrationNeededLabel.Location = new System.Drawing.Point(843, 103);
            this.homeCalibrationNeededLabel.Name = "homeCalibrationNeededLabel";
            this.homeCalibrationNeededLabel.Size = new System.Drawing.Size(32, 13);
            this.homeCalibrationNeededLabel.TabIndex = 28;
            this.homeCalibrationNeededLabel.Text = "False";
            // 
            // atPositionLabel
            // 
            this.atPositionLabel.AutoSize = true;
            this.atPositionLabel.Location = new System.Drawing.Point(843, 141);
            this.atPositionLabel.Name = "atPositionLabel";
            this.atPositionLabel.Size = new System.Drawing.Size(32, 13);
            this.atPositionLabel.TabIndex = 29;
            this.atPositionLabel.Text = "False";
            // 
            // atHomeLabel
            // 
            this.atHomeLabel.AutoSize = true;
            this.atHomeLabel.Location = new System.Drawing.Point(843, 159);
            this.atHomeLabel.Name = "atHomeLabel";
            this.atHomeLabel.Size = new System.Drawing.Size(32, 13);
            this.atHomeLabel.TabIndex = 30;
            this.atHomeLabel.Text = "False";
            // 
            // movingLabel
            // 
            this.movingLabel.AutoSize = true;
            this.movingLabel.Location = new System.Drawing.Point(843, 178);
            this.movingLabel.Name = "movingLabel";
            this.movingLabel.Size = new System.Drawing.Size(32, 13);
            this.movingLabel.TabIndex = 31;
            this.movingLabel.Text = "False";
            // 
            // stalledLabel
            // 
            this.stalledLabel.AutoSize = true;
            this.stalledLabel.Location = new System.Drawing.Point(843, 197);
            this.stalledLabel.Name = "stalledLabel";
            this.stalledLabel.Size = new System.Drawing.Size(32, 13);
            this.stalledLabel.TabIndex = 32;
            this.stalledLabel.Text = "False";
            // 
            // positionReachedLabel
            // 
            this.positionReachedLabel.AutoSize = true;
            this.positionReachedLabel.Location = new System.Drawing.Point(843, 215);
            this.positionReachedLabel.Name = "positionReachedLabel";
            this.positionReachedLabel.Size = new System.Drawing.Size(32, 13);
            this.positionReachedLabel.TabIndex = 33;
            this.positionReachedLabel.Text = "False";
            // 
            // toggleSafetyStopButton
            // 
            this.toggleSafetyStopButton.Location = new System.Drawing.Point(673, 249);
            this.toggleSafetyStopButton.Name = "toggleSafetyStopButton";
            this.toggleSafetyStopButton.Size = new System.Drawing.Size(120, 50);
            this.toggleSafetyStopButton.TabIndex = 34;
            this.toggleSafetyStopButton.Text = "Toggle SafetyStop";
            this.toggleSafetyStopButton.UseVisualStyleBackColor = true;
            this.toggleSafetyStopButton.Click += new System.EventHandler(this.toggleSafetyStopButton_Click);
            // 
            // MainTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(917, 469);
            this.Controls.Add(this.toggleSafetyStopButton);
            this.Controls.Add(this.positionReachedLabel);
            this.Controls.Add(this.stalledLabel);
            this.Controls.Add(this.movingLabel);
            this.Controls.Add(this.atHomeLabel);
            this.Controls.Add(this.atPositionLabel);
            this.Controls.Add(this.homeCalibrationNeededLabel);
            this.Controls.Add(this.safetyStopEngagedLabel);
            this.Controls.Add(this.movementControllerRespondingLabel);
            this.Controls.Add(this.errorsLabel);
            this.Controls.Add(this.connectedLabel);
            this.Controls.Add(this.initializedLabel);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.motorErrorListView);
            this.Controls.Add(this.eventLogTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.initializeButton);
            this.Controls.Add(this.disconnectButton);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.homeCalibrationButton);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.shape2Button);
            this.Controls.Add(this.shape1Button);
            this.Controls.Add(this.homeButton);
            this.Name = "MainTestForm";
            this.Text = "AdapaHMI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button shape1Button;
        private System.Windows.Forms.Button shape2Button;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button homeCalibrationButton;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Button disconnectButton;
        private System.Windows.Forms.Button initializeButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox eventLogTextBox;
        private System.Windows.Forms.ListView motorErrorListView;
        private System.Windows.Forms.ColumnHeader addressColumn;
        private System.Windows.Forms.ColumnHeader errorColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label connectedLabel;
        private System.Windows.Forms.Label initializedLabel;
        private System.Windows.Forms.Label errorsLabel;
        private System.Windows.Forms.Label movementControllerRespondingLabel;
        private System.Windows.Forms.Label safetyStopEngagedLabel;
        private System.Windows.Forms.Label homeCalibrationNeededLabel;
        private System.Windows.Forms.Label atPositionLabel;
        private System.Windows.Forms.Label atHomeLabel;
        private System.Windows.Forms.Label movingLabel;
        private System.Windows.Forms.Label stalledLabel;
        private System.Windows.Forms.Label positionReachedLabel;
        private System.Windows.Forms.Button toggleSafetyStopButton;
    }
}

