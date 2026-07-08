namespace nvrplugin.Admin
{
    partial class nvrpluginUserControl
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
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelIP = new System.Windows.Forms.Label();
            this.textBoxIP = new System.Windows.Forms.TextBox();
            this.labelPort = new System.Windows.Forms.Label();
            this.textBoxPort = new System.Windows.Forms.TextBox();
            this.labelUsername = new System.Windows.Forms.Label();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelChannels = new System.Windows.Forms.Label();
            this.textBoxChannels = new System.Windows.Forms.TextBox();
            this.labelRtspUrl = new System.Windows.Forms.Label();
            this.textBoxRtspUrl = new System.Windows.Forms.TextBox();
            this.labelHttpUrl = new System.Windows.Forms.Label();
            this.textBoxHttpUrl = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name:";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(120, 14);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(279, 20);
            this.textBoxName.TabIndex = 1;
            this.textBoxName.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelIP
            // 
            this.labelIP.AutoSize = true;
            this.labelIP.Location = new System.Drawing.Point(13, 47);
            this.labelIP.Name = "labelIP";
            this.labelIP.Size = new System.Drawing.Size(58, 13);
            this.labelIP.TabIndex = 2;
            this.labelIP.Text = "IP Address:";
            // 
            // textBoxIP
            // 
            this.textBoxIP.Location = new System.Drawing.Point(120, 44);
            this.textBoxIP.Name = "textBoxIP";
            this.textBoxIP.Size = new System.Drawing.Size(279, 20);
            this.textBoxIP.TabIndex = 3;
            this.textBoxIP.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelPort
            // 
            this.labelPort.AutoSize = true;
            this.labelPort.Location = new System.Drawing.Point(13, 77);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(32, 13);
            this.labelPort.TabIndex = 4;
            this.labelPort.Text = "Port:";
            // 
            // textBoxPort
            // 
            this.textBoxPort.Location = new System.Drawing.Point(120, 74);
            this.textBoxPort.Name = "textBoxPort";
            this.textBoxPort.Size = new System.Drawing.Size(80, 20);
            this.textBoxPort.TabIndex = 5;
            this.textBoxPort.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Location = new System.Drawing.Point(13, 107);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(58, 13);
            this.labelUsername.TabIndex = 6;
            this.labelUsername.Text = "Username:";
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Location = new System.Drawing.Point(120, 104);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(279, 20);
            this.textBoxUsername.TabIndex = 7;
            this.textBoxUsername.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(13, 137);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(56, 13);
            this.labelPassword.TabIndex = 8;
            this.labelPassword.Text = "Password:";
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Location = new System.Drawing.Point(120, 134);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(279, 20);
            this.textBoxPassword.TabIndex = 9;
            this.textBoxPassword.UseSystemPasswordChar = true;
            this.textBoxPassword.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelChannels
            // 
            this.labelChannels.AutoSize = true;
            this.labelChannels.Location = new System.Drawing.Point(13, 167);
            this.labelChannels.Name = "labelChannels";
            this.labelChannels.Size = new System.Drawing.Size(82, 13);
            this.labelChannels.TabIndex = 10;
            this.labelChannels.Text = "Channel Count:";
            // 
            // textBoxChannels
            // 
            this.textBoxChannels.Location = new System.Drawing.Point(120, 164);
            this.textBoxChannels.Name = "textBoxChannels";
            this.textBoxChannels.Size = new System.Drawing.Size(80, 20);
            this.textBoxChannels.TabIndex = 11;
            this.textBoxChannels.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelRtspUrl
            // 
            this.labelRtspUrl.AutoSize = true;
            this.labelRtspUrl.Location = new System.Drawing.Point(13, 197);
            this.labelRtspUrl.Name = "labelRtspUrl";
            this.labelRtspUrl.Size = new System.Drawing.Size(92, 13);
            this.labelRtspUrl.TabIndex = 12;
            this.labelRtspUrl.Text = "RTSP URL Pattern:";
            // 
            // textBoxRtspUrl
            // 
            this.textBoxRtspUrl.Location = new System.Drawing.Point(120, 194);
            this.textBoxRtspUrl.Name = "textBoxRtspUrl";
            this.textBoxRtspUrl.Size = new System.Drawing.Size(400, 20);
            this.textBoxRtspUrl.TabIndex = 13;
            this.textBoxRtspUrl.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // labelHttpUrl
            // 
            this.labelHttpUrl.AutoSize = true;
            this.labelHttpUrl.Location = new System.Drawing.Point(13, 227);
            this.labelHttpUrl.Name = "labelHttpUrl";
            this.labelHttpUrl.Size = new System.Drawing.Size(86, 13);
            this.labelHttpUrl.TabIndex = 14;
            this.labelHttpUrl.Text = "HTTP API Base URL:";
            // 
            // textBoxHttpUrl
            // 
            this.textBoxHttpUrl.Location = new System.Drawing.Point(120, 224);
            this.textBoxHttpUrl.Name = "textBoxHttpUrl";
            this.textBoxHttpUrl.Size = new System.Drawing.Size(400, 20);
            this.textBoxHttpUrl.TabIndex = 15;
            this.textBoxHttpUrl.TextChanged += new System.EventHandler(this.OnUserChange);
            // 
            // nvrpluginUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.labelHttpUrl);
            this.Controls.Add(this.textBoxHttpUrl);
            this.Controls.Add(this.labelRtspUrl);
            this.Controls.Add(this.textBoxRtspUrl);
            this.Controls.Add(this.labelChannels);
            this.Controls.Add(this.textBoxChannels);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.textBoxPassword);
            this.Controls.Add(this.labelUsername);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.labelPort);
            this.Controls.Add(this.textBoxPort);
            this.Controls.Add(this.labelIP);
            this.Controls.Add(this.textBoxIP);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label1);
            this.Name = "nvrpluginUserControl";
            this.Size = new System.Drawing.Size(718, 534);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion


        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelIP;
        private System.Windows.Forms.TextBox textBoxIP;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.TextBox textBoxPort;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelChannels;
        private System.Windows.Forms.TextBox textBoxChannels;
        private System.Windows.Forms.Label labelRtspUrl;
        private System.Windows.Forms.TextBox textBoxRtspUrl;
        private System.Windows.Forms.Label labelHttpUrl;
        private System.Windows.Forms.TextBox textBoxHttpUrl;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
