namespace AdapaHMI.Controls
{
    partial class ShapeSettingsBox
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
            this.acceptButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelShapingDistanceLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.shapingTimePanel = new System.Windows.Forms.Panel();
            this.shapingTimeMinutesInputPanel = new System.Windows.Forms.Panel();
            this.shapingDistancePercentageInputTextBox = new System.Windows.Forms.TextBox();
            this.shapingTimeSecondsInputPanel = new System.Windows.Forms.Panel();
            this.shapingDistancemmInputTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.titleLabel = new AdapaHMI.Controls.TitleLabel();
            this.panel1.SuspendLayout();
            this.shapingTimePanel.SuspendLayout();
            this.shapingTimeMinutesInputPanel.SuspendLayout();
            this.shapingTimeSecondsInputPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // acceptButton
            // 
            this.acceptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.acceptButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acceptButton.ForeColor = System.Drawing.Color.LimeGreen;
            this.acceptButton.Location = new System.Drawing.Point(29, 179);
            this.acceptButton.Name = "acceptButton";
            this.acceptButton.Size = new System.Drawing.Size(274, 62);
            this.acceptButton.TabIndex = 0;
            this.acceptButton.Text = "Accept";
            this.acceptButton.UseVisualStyleBackColor = true;
            this.acceptButton.Click += new System.EventHandler(this.acceptButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.ForeColor = System.Drawing.Color.Red;
            this.cancelButton.Location = new System.Drawing.Point(343, 179);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(274, 62);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panelShapingDistanceLabel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(12, 56);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(617, 50);
            this.panel1.TabIndex = 78;
            // 
            // panelShapingDistanceLabel
            // 
            this.panelShapingDistanceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelShapingDistanceLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelShapingDistanceLabel.Location = new System.Drawing.Point(417, 12);
            this.panelShapingDistanceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.panelShapingDistanceLabel.Name = "panelShapingDistanceLabel";
            this.panelShapingDistanceLabel.Size = new System.Drawing.Size(101, 25);
            this.panelShapingDistanceLabel.TabIndex = 76;
            this.panelShapingDistanceLabel.Text = "0";
            this.panelShapingDistanceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(205, 25);
            this.label3.TabIndex = 35;
            this.label3.Text = "Panel shaping distance";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(523, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 25);
            this.label4.TabIndex = 71;
            this.label4.Text = "mm";
            // 
            // shapingTimePanel
            // 
            this.shapingTimePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.shapingTimePanel.Controls.Add(this.shapingTimeMinutesInputPanel);
            this.shapingTimePanel.Controls.Add(this.shapingTimeSecondsInputPanel);
            this.shapingTimePanel.Controls.Add(this.label6);
            this.shapingTimePanel.Controls.Add(this.label16);
            this.shapingTimePanel.Controls.Add(this.label17);
            this.shapingTimePanel.Location = new System.Drawing.Point(12, 112);
            this.shapingTimePanel.Name = "shapingTimePanel";
            this.shapingTimePanel.Size = new System.Drawing.Size(617, 50);
            this.shapingTimePanel.TabIndex = 79;
            // 
            // shapingTimeMinutesInputPanel
            // 
            this.shapingTimeMinutesInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.shapingTimeMinutesInputPanel.BackColor = System.Drawing.Color.White;
            this.shapingTimeMinutesInputPanel.Controls.Add(this.shapingDistancePercentageInputTextBox);
            this.shapingTimeMinutesInputPanel.Location = new System.Drawing.Point(275, 9);
            this.shapingTimeMinutesInputPanel.Name = "shapingTimeMinutesInputPanel";
            this.shapingTimeMinutesInputPanel.Size = new System.Drawing.Size(100, 32);
            this.shapingTimeMinutesInputPanel.TabIndex = 73;
            // 
            // shapingDistancePercentageInputTextBox
            // 
            this.shapingDistancePercentageInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shapingDistancePercentageInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingDistancePercentageInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shapingDistancePercentageInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.shapingDistancePercentageInputTextBox.Name = "shapingDistancePercentageInputTextBox";
            this.shapingDistancePercentageInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.shapingDistancePercentageInputTextBox.TabIndex = 72;
            this.shapingDistancePercentageInputTextBox.Text = "0";
            this.shapingDistancePercentageInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.shapingDistancePercentageInputTextBox.Click += new System.EventHandler(this.shapingDistancePercentageInputTextBox_Click);
            // 
            // shapingTimeSecondsInputPanel
            // 
            this.shapingTimeSecondsInputPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.shapingTimeSecondsInputPanel.BackColor = System.Drawing.Color.White;
            this.shapingTimeSecondsInputPanel.Controls.Add(this.shapingDistancemmInputTextBox);
            this.shapingTimeSecondsInputPanel.Location = new System.Drawing.Point(417, 9);
            this.shapingTimeSecondsInputPanel.Name = "shapingTimeSecondsInputPanel";
            this.shapingTimeSecondsInputPanel.Size = new System.Drawing.Size(100, 32);
            this.shapingTimeSecondsInputPanel.TabIndex = 69;
            // 
            // shapingDistancemmInputTextBox
            // 
            this.shapingDistancemmInputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shapingDistancemmInputTextBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.shapingDistancemmInputTextBox.ForeColor = System.Drawing.SystemColors.Highlight;
            this.shapingDistancemmInputTextBox.Location = new System.Drawing.Point(6, 3);
            this.shapingDistancemmInputTextBox.Name = "shapingDistancemmInputTextBox";
            this.shapingDistancemmInputTextBox.Size = new System.Drawing.Size(88, 26);
            this.shapingDistancemmInputTextBox.TabIndex = 72;
            this.shapingDistancemmInputTextBox.Text = "0";
            this.shapingDistancemmInputTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.shapingDistancemmInputTextBox.Click += new System.EventHandler(this.shapingDistancemmInputTextBox_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(199, 25);
            this.label6.TabIndex = 35;
            this.label6.Text = "Max. shaping distance";
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(523, 12);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(44, 25);
            this.label16.TabIndex = 71;
            this.label16.Text = "mm";
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(380, 12);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(28, 25);
            this.label17.TabIndex = 70;
            this.label17.Text = "%";
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.White;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(0, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(645, 38);
            this.titleLabel.TabIndex = 2;
            this.titleLabel.Title = "Shape Settings";
            // 
            // ShapeSettingsBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(644, 258);
            this.Controls.Add(this.shapingTimePanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.acceptButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ShapeSettingsBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShapeSettingsBox";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ShapeSettingsBox_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.shapingTimePanel.ResumeLayout(false);
            this.shapingTimePanel.PerformLayout();
            this.shapingTimeMinutesInputPanel.ResumeLayout(false);
            this.shapingTimeMinutesInputPanel.PerformLayout();
            this.shapingTimeSecondsInputPanel.ResumeLayout(false);
            this.shapingTimeSecondsInputPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button acceptButton;
        private System.Windows.Forms.Button cancelButton;
        private TitleLabel titleLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label panelShapingDistanceLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel shapingTimePanel;
        private System.Windows.Forms.Panel shapingTimeMinutesInputPanel;
        private System.Windows.Forms.TextBox shapingDistancePercentageInputTextBox;
        private System.Windows.Forms.Panel shapingTimeSecondsInputPanel;
        private System.Windows.Forms.TextBox shapingDistancemmInputTextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
    }
}