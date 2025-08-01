namespace Notepad
{
    partial class Screensplash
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Screensplash));
            this.tmrScreensplash = new System.Windows.Forms.Timer(this.components);
            this.pbScreensplash = new Guna.UI2.WinForms.Guna2ProgressBar();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrScreensplash
            // 
            this.tmrScreensplash.Tick += new System.EventHandler(this.tmrScreensplash_Tick);
            // 
            // pbScreensplash
            // 
            this.pbScreensplash.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pbScreensplash.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.pbScreensplash.Location = new System.Drawing.Point(0, 256);
            this.pbScreensplash.Name = "pbScreensplash";
            this.pbScreensplash.ProgressColor = System.Drawing.Color.DeepSkyBlue;
            this.pbScreensplash.ProgressColor2 = System.Drawing.Color.DeepSkyBlue;
            this.pbScreensplash.ShadowDecoration.Parent = this.pbScreensplash;
            this.pbScreensplash.Size = new System.Drawing.Size(284, 5);
            this.pbScreensplash.TabIndex = 0;
            this.pbScreensplash.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.Location = new System.Drawing.Point(48, 14);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.ShadowDecoration.Parent = this.guna2PictureBox1;
            this.guna2PictureBox1.Size = new System.Drawing.Size(224, 233);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 1;
            this.guna2PictureBox1.TabStop = false;
            // 
            // Screensplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.pbScreensplash);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Screensplash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notepad";
            this.Load += new System.EventHandler(this.Screensplash_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer tmrScreensplash;
        private Guna.UI2.WinForms.Guna2ProgressBar pbScreensplash;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}

