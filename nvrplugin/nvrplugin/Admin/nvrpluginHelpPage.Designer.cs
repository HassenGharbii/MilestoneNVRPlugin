namespace nvrplugin.Admin
{
    partial class HelpPage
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 21);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(494, 373);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "NVR Embarqué Plugin\r\n\r\nThis plugin integrates an embedded NVR (Network Video Recorder) with Milestone XProtect VMS.\r\n\r\nFeatures:\r\n- Live video streaming on demand from the NVR\r\n- Remote playback of NVR recordings within a selected time range\r\n- Multi-channel camera support\r\n\r\nConfiguration:\r\n1. Right-click 'NVR Devices' in the tree and select 'Add NVR Device'\r\n2. Enter the NVR IP address, port, and credentials\r\n3. Specify the number of video channels available on the NVR\r\n4. Configure the RTSP URL pattern (use {IP}, {PORT}, {CHANNEL} placeholders)\r\n5. Configure the HTTP API base URL for recordings access\r\n\r\nThe NVR cameras will appear in the Smart Client and can be added to views.\r\nLive streams are only requested when a user opens a view (on-demand streaming).\r\nPlayback mode allows browsing recordings stored on the NVR within a time range.";
            // 
            // HelpPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.textBox1);
            this.Name = "HelpPage";
            this.Size = new System.Drawing.Size(544, 428);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
    }
}
