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
            this.tmrScreensplash = new System.Windows.Forms.Timer(this.components);
            this.pbScreensplash = new Guna.UI2.WinForms.Guna2ProgressBar();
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
            this.pbScreensplash.Location = new System.Drawing.Point(0, 242);
            this.pbScreensplash.Name = "pbScreensplash";
            this.pbScreensplash.ShadowDecoration.Parent = this.pbScreensplash;
            this.pbScreensplash.Size = new System.Drawing.Size(284, 19);
            this.pbScreensplash.TabIndex = 0;
            this.pbScreensplash.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // Screensplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.pbScreensplash);
            this.Name = "Screensplash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notepad";
            this.Load += new System.EventHandler(this.Screensplash_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer tmrScreensplash;
        private Guna.UI2.WinForms.Guna2ProgressBar pbScreensplash;
    }
}

