namespace Scorer
{
    partial class frmScorer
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
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnVerify = new System.Windows.Forms.Button();
            this.tbLat = new System.Windows.Forms.TextBox();
            this.tbLong = new System.Windows.Forms.TextBox();
            this.lblLat = new System.Windows.Forms.Label();
            this.lblLong = new System.Windows.Forms.Label();
            this.gbCurrentGPS = new System.Windows.Forms.GroupBox();
            this.gbCellWifi = new System.Windows.Forms.GroupBox();
            this.gbCurrentGPS.SuspendLayout();
            this.gbCellWifi.SuspendLayout();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(6, 19);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(333, 359);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // btnVerify
            // 
            this.btnVerify.Location = new System.Drawing.Point(261, 19);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(96, 79);
            this.btnVerify.TabIndex = 1;
            this.btnVerify.Text = "Verify";
            this.btnVerify.UseVisualStyleBackColor = true;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // tbLat
            // 
            this.tbLat.Location = new System.Drawing.Point(51, 23);
            this.tbLat.Name = "tbLat";
            this.tbLat.Size = new System.Drawing.Size(174, 20);
            this.tbLat.TabIndex = 2;
            this.tbLat.Text = "1.282247";
            // 
            // tbLong
            // 
            this.tbLong.Location = new System.Drawing.Point(51, 49);
            this.tbLong.Name = "tbLong";
            this.tbLong.Size = new System.Drawing.Size(174, 20);
            this.tbLong.TabIndex = 3;
            this.tbLong.Text = "103.852604";
            // 
            // lblLat
            // 
            this.lblLat.AutoSize = true;
            this.lblLat.Location = new System.Drawing.Point(20, 26);
            this.lblLat.Name = "lblLat";
            this.lblLat.Size = new System.Drawing.Size(25, 13);
            this.lblLat.TabIndex = 4;
            this.lblLat.Text = "Lat:";
            // 
            // lblLong
            // 
            this.lblLong.AutoSize = true;
            this.lblLong.Location = new System.Drawing.Point(11, 52);
            this.lblLong.Name = "lblLong";
            this.lblLong.Size = new System.Drawing.Size(34, 13);
            this.lblLong.TabIndex = 5;
            this.lblLong.Text = "Long:";
            // 
            // gbCurrentGPS
            // 
            this.gbCurrentGPS.Controls.Add(this.tbLong);
            this.gbCurrentGPS.Controls.Add(this.lblLong);
            this.gbCurrentGPS.Controls.Add(this.tbLat);
            this.gbCurrentGPS.Controls.Add(this.lblLat);
            this.gbCurrentGPS.Location = new System.Drawing.Point(12, 12);
            this.gbCurrentGPS.Name = "gbCurrentGPS";
            this.gbCurrentGPS.Size = new System.Drawing.Size(243, 86);
            this.gbCurrentGPS.TabIndex = 6;
            this.gbCurrentGPS.TabStop = false;
            this.gbCurrentGPS.Text = "Current GPS";
            // 
            // gbCellWifi
            // 
            this.gbCellWifi.Controls.Add(this.richTextBox1);
            this.gbCellWifi.Location = new System.Drawing.Point(12, 104);
            this.gbCellWifi.Name = "gbCellWifi";
            this.gbCellWifi.Size = new System.Drawing.Size(345, 384);
            this.gbCellWifi.TabIndex = 7;
            this.gbCellWifi.TabStop = false;
            this.gbCellWifi.Text = "Cell and Wifi data";
            // 
            // frmScorer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(373, 500);
            this.Controls.Add(this.gbCellWifi);
            this.Controls.Add(this.gbCurrentGPS);
            this.Controls.Add(this.btnVerify);
            this.Name = "frmScorer";
            this.Text = "Scorer";
            this.gbCurrentGPS.ResumeLayout(false);
            this.gbCurrentGPS.PerformLayout();
            this.gbCellWifi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.TextBox tbLat;
        private System.Windows.Forms.TextBox tbLong;
        private System.Windows.Forms.Label lblLat;
        private System.Windows.Forms.Label lblLong;
        private System.Windows.Forms.GroupBox gbCurrentGPS;
        private System.Windows.Forms.GroupBox gbCellWifi;
    }
}

