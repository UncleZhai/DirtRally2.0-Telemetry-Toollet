namespace DiRT2TelemetryWinForm
{
    partial class Form3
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
            lblSteer = new System.Windows.Forms.Label();
            grpSteer = new System.Windows.Forms.GroupBox();
            lblThrottle = new System.Windows.Forms.Label();
            grpThrottle = new System.Windows.Forms.GroupBox();
            lblBrake = new System.Windows.Forms.Label();
            grpBrake = new System.Windows.Forms.GroupBox();
            btnExit = new System.Windows.Forms.Button();
            lblClutch = new System.Windows.Forms.Label();
            lblGear = new System.Windows.Forms.Label();
            grpGear = new System.Windows.Forms.GroupBox();
            lblRpm = new System.Windows.Forms.Label();
            grpRpm = new System.Windows.Forms.GroupBox();
            lblSpeed = new System.Windows.Forms.Label();
            grpSpeed = new System.Windows.Forms.GroupBox();
            grpClutch = new System.Windows.Forms.GroupBox();
            grpSteer.SuspendLayout();
            grpThrottle.SuspendLayout();
            grpBrake.SuspendLayout();
            grpGear.SuspendLayout();
            grpRpm.SuspendLayout();
            grpSpeed.SuspendLayout();
            grpClutch.SuspendLayout();
            SuspendLayout();
            // 
            // lblSteer
            // 
            lblSteer.BackColor = System.Drawing.Color.Transparent;
            lblSteer.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSteer.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblSteer.ForeColor = System.Drawing.Color.White;
            lblSteer.Location = new System.Drawing.Point(4, 31);
            lblSteer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSteer.Name = "lblSteer";
            lblSteer.Size = new System.Drawing.Size(213, 56);
            lblSteer.TabIndex = 0;
            lblSteer.Text = "0";
            lblSteer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpSteer
            // 
            grpSteer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpSteer.Controls.Add(lblSteer);
            grpSteer.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpSteer.ForeColor = System.Drawing.Color.White;
            grpSteer.Location = new System.Drawing.Point(1620, 13);
            grpSteer.Margin = new System.Windows.Forms.Padding(4);
            grpSteer.Name = "grpSteer";
            grpSteer.Padding = new System.Windows.Forms.Padding(4);
            grpSteer.Size = new System.Drawing.Size(221, 91);
            grpSteer.TabIndex = 25;
            grpSteer.TabStop = false;
            grpSteer.Text = "Steer";
            // 
            // lblThrottle
            // 
            lblThrottle.BackColor = System.Drawing.Color.Transparent;
            lblThrottle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblThrottle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblThrottle.ForeColor = System.Drawing.Color.White;
            lblThrottle.Location = new System.Drawing.Point(4, 31);
            lblThrottle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblThrottle.Name = "lblThrottle";
            lblThrottle.Size = new System.Drawing.Size(213, 56);
            lblThrottle.TabIndex = 0;
            lblThrottle.Text = "0%";
            lblThrottle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpThrottle
            // 
            grpThrottle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpThrottle.Controls.Add(lblThrottle);
            grpThrottle.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpThrottle.ForeColor = System.Drawing.Color.White;
            grpThrottle.Location = new System.Drawing.Point(1391, 13);
            grpThrottle.Margin = new System.Windows.Forms.Padding(4);
            grpThrottle.Name = "grpThrottle";
            grpThrottle.Padding = new System.Windows.Forms.Padding(4);
            grpThrottle.Size = new System.Drawing.Size(221, 91);
            grpThrottle.TabIndex = 24;
            grpThrottle.TabStop = false;
            grpThrottle.Text = "Throttle";
            // 
            // lblBrake
            // 
            lblBrake.BackColor = System.Drawing.Color.Transparent;
            lblBrake.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBrake.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblBrake.ForeColor = System.Drawing.Color.White;
            lblBrake.Location = new System.Drawing.Point(4, 31);
            lblBrake.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblBrake.Name = "lblBrake";
            lblBrake.Size = new System.Drawing.Size(213, 56);
            lblBrake.TabIndex = 0;
            lblBrake.Text = "0%";
            lblBrake.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpBrake
            // 
            grpBrake.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpBrake.Controls.Add(lblBrake);
            grpBrake.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpBrake.ForeColor = System.Drawing.Color.White;
            grpBrake.Location = new System.Drawing.Point(1163, 13);
            grpBrake.Margin = new System.Windows.Forms.Padding(4);
            grpBrake.Name = "grpBrake";
            grpBrake.Padding = new System.Windows.Forms.Padding(4);
            grpBrake.Size = new System.Drawing.Size(221, 91);
            grpBrake.TabIndex = 23;
            grpBrake.TabStop = false;
            grpBrake.Text = "Brake";
            // 
            // btnExit
            // 
            btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExit.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExit.Font = new System.Drawing.Font("Segoe UI", 12F);
            btnExit.ForeColor = System.Drawing.Color.White;
            btnExit.Location = new System.Drawing.Point(1849, 25);
            btnExit.Margin = new System.Windows.Forms.Padding(4);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(105, 78);
            btnExit.TabIndex = 29;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblClutch
            // 
            lblClutch.BackColor = System.Drawing.Color.Transparent;
            lblClutch.Dock = System.Windows.Forms.DockStyle.Fill;
            lblClutch.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblClutch.ForeColor = System.Drawing.Color.White;
            lblClutch.Location = new System.Drawing.Point(4, 31);
            lblClutch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblClutch.Name = "lblClutch";
            lblClutch.Size = new System.Drawing.Size(213, 56);
            lblClutch.TabIndex = 0;
            lblClutch.Text = "0%";
            lblClutch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGear
            // 
            lblGear.BackColor = System.Drawing.Color.Transparent;
            lblGear.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGear.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblGear.ForeColor = System.Drawing.Color.White;
            lblGear.Location = new System.Drawing.Point(4, 31);
            lblGear.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblGear.Name = "lblGear";
            lblGear.Size = new System.Drawing.Size(123, 56);
            lblGear.TabIndex = 0;
            lblGear.Text = "P";
            lblGear.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpGear
            // 
            grpGear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpGear.Controls.Add(lblGear);
            grpGear.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpGear.ForeColor = System.Drawing.Color.White;
            grpGear.Location = new System.Drawing.Point(796, 13);
            grpGear.Margin = new System.Windows.Forms.Padding(4);
            grpGear.Name = "grpGear";
            grpGear.Padding = new System.Windows.Forms.Padding(4);
            grpGear.Size = new System.Drawing.Size(131, 91);
            grpGear.TabIndex = 21;
            grpGear.TabStop = false;
            grpGear.Text = "Gear";
            // 
            // lblRpm
            // 
            lblRpm.BackColor = System.Drawing.Color.Transparent;
            lblRpm.Dock = System.Windows.Forms.DockStyle.Fill;
            lblRpm.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblRpm.ForeColor = System.Drawing.Color.White;
            lblRpm.Location = new System.Drawing.Point(4, 31);
            lblRpm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblRpm.Name = "lblRpm";
            lblRpm.Size = new System.Drawing.Size(318, 56);
            lblRpm.TabIndex = 0;
            lblRpm.Text = "0 rpm";
            lblRpm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpRpm
            // 
            grpRpm.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpRpm.Controls.Add(lblRpm);
            grpRpm.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpRpm.ForeColor = System.Drawing.Color.White;
            grpRpm.Location = new System.Drawing.Point(462, 13);
            grpRpm.Margin = new System.Windows.Forms.Padding(4);
            grpRpm.Name = "grpRpm";
            grpRpm.Padding = new System.Windows.Forms.Padding(4);
            grpRpm.Size = new System.Drawing.Size(326, 91);
            grpRpm.TabIndex = 20;
            grpRpm.TabStop = false;
            grpRpm.Text = "Engine";
            // 
            // lblSpeed
            // 
            lblSpeed.BackColor = System.Drawing.Color.Transparent;
            lblSpeed.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSpeed.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblSpeed.ForeColor = System.Drawing.Color.White;
            lblSpeed.Location = new System.Drawing.Point(4, 31);
            lblSpeed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new System.Drawing.Size(321, 56);
            lblSpeed.TabIndex = 0;
            lblSpeed.Text = "0 km/h";
            lblSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpSpeed
            // 
            grpSpeed.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpSpeed.Controls.Add(lblSpeed);
            grpSpeed.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpSpeed.ForeColor = System.Drawing.Color.White;
            grpSpeed.Location = new System.Drawing.Point(126, 13);
            grpSpeed.Margin = new System.Windows.Forms.Padding(4);
            grpSpeed.Name = "grpSpeed";
            grpSpeed.Padding = new System.Windows.Forms.Padding(4);
            grpSpeed.Size = new System.Drawing.Size(329, 91);
            grpSpeed.TabIndex = 18;
            grpSpeed.TabStop = false;
            grpSpeed.Text = "Speed";
            // 
            // grpClutch
            // 
            grpClutch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            grpClutch.Controls.Add(lblClutch);
            grpClutch.Font = new System.Drawing.Font("Segoe UI", 10F);
            grpClutch.ForeColor = System.Drawing.Color.White;
            grpClutch.Location = new System.Drawing.Point(934, 13);
            grpClutch.Margin = new System.Windows.Forms.Padding(4);
            grpClutch.Name = "grpClutch";
            grpClutch.Padding = new System.Windows.Forms.Padding(4);
            grpClutch.Size = new System.Drawing.Size(221, 91);
            grpClutch.TabIndex = 22;
            grpClutch.TabStop = false;
            grpClutch.Text = "Clutch";
            // 
            // Form3
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            CancelButton = btnExit;
            ClientSize = new System.Drawing.Size(1970, 121);
            ControlBox = false;
            Controls.Add(grpSteer);
            Controls.Add(grpThrottle);
            Controls.Add(grpBrake);
            Controls.Add(btnExit);
            Controls.Add(grpGear);
            Controls.Add(grpRpm);
            Controls.Add(grpSpeed);
            Controls.Add(grpClutch);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Margin = new System.Windows.Forms.Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form3";
            ShowIcon = false;
            TopMost = true;
            grpSteer.ResumeLayout(false);
            grpThrottle.ResumeLayout(false);
            grpBrake.ResumeLayout(false);
            grpGear.ResumeLayout(false);
            grpRpm.ResumeLayout(false);
            grpSpeed.ResumeLayout(false);
            grpClutch.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblSteer;
        private System.Windows.Forms.GroupBox grpSteer;
        private System.Windows.Forms.Label lblThrottle;
        private System.Windows.Forms.GroupBox grpThrottle;
        private System.Windows.Forms.Label lblBrake;
        private System.Windows.Forms.GroupBox grpBrake;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblClutch;
        private System.Windows.Forms.Label lblGear;
        private System.Windows.Forms.GroupBox grpGear;
        private System.Windows.Forms.Label lblRpm;
        private System.Windows.Forms.GroupBox grpRpm;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.GroupBox grpSpeed;
        private System.Windows.Forms.GroupBox grpClutch;
    }
}
