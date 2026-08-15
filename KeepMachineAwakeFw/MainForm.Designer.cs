namespace KeepMachineAwakeFw
{
    partial class MainForm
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
            this.TrayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.TrayIconContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TrayIconActive = new System.Windows.Forms.ToolStripMenuItem();
            this.TrayIconSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.TrayIconExit = new System.Windows.Forms.ToolStripMenuItem();
            this.TrayIconContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // TrayIcon
            // 
            this.TrayIcon.ContextMenuStrip = this.TrayIconContextMenu;
            this.TrayIcon.Text = "KeepMachineAwake";
            this.TrayIcon.Visible = true;
            this.TrayIcon.DoubleClick += new System.EventHandler(this.TrayIcon_DoubleClick);
            // 
            // TrayIconContextMenu
            // 
            this.TrayIconContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TrayIconActive,
            this.TrayIconSeparator,
            this.TrayIconExit});
            this.TrayIconContextMenu.Name = "TrayIconContextMenu";
            this.TrayIconContextMenu.Size = new System.Drawing.Size(108, 54);
            // 
            // TrayIconActive
            // 
            this.TrayIconActive.Name = "TrayIconActive";
            this.TrayIconActive.Size = new System.Drawing.Size(107, 22);
            this.TrayIconActive.Text = "Active";
            this.TrayIconActive.Click += new System.EventHandler(this.TrayIconActive_Click);
            // 
            // TrayIconSeparator
            // 
            this.TrayIconSeparator.Name = "TrayIconSeparator";
            this.TrayIconSeparator.Size = new System.Drawing.Size(104, 6);
            // 
            // TrayIconExit
            // 
            this.TrayIconExit.Name = "TrayIconExit";
            this.TrayIconExit.Size = new System.Drawing.Size(107, 22);
            this.TrayIconExit.Text = "Exit";
            this.TrayIconExit.Click += new System.EventHandler(this.TrayIconExit_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "MainForm";
            this.ShowInTaskbar = false;
            this.Text = "MainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.TrayIconContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NotifyIcon TrayIcon;
        private System.Windows.Forms.ContextMenuStrip TrayIconContextMenu;
        private System.Windows.Forms.ToolStripMenuItem TrayIconActive;
        private System.Windows.Forms.ToolStripSeparator TrayIconSeparator;
        private System.Windows.Forms.ToolStripMenuItem TrayIconExit;
    }
}

