namespace 小满的网址管理器.Forms
{
    partial class BrowserSelectionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSelectBrowser = new System.Windows.Forms.Label();
            this.cmbBrowsers = new System.Windows.Forms.ComboBox();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblSelectBrowser
            //
            this.lblSelectBrowser.AutoSize = true;
            this.lblSelectBrowser.Location = new System.Drawing.Point(20, 20);
            this.lblSelectBrowser.Name = "lblSelectBrowser";
            this.lblSelectBrowser.Size = new System.Drawing.Size(103, 18);
            this.lblSelectBrowser.TabIndex = 0;
            this.lblSelectBrowser.Text = "选择浏览器:";
            //
            // cmbBrowsers
            //
            this.cmbBrowsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrowsers.FormattingEnabled = true;
            this.cmbBrowsers.Location = new System.Drawing.Point(129, 17);
            this.cmbBrowsers.Name = "cmbBrowsers";
            this.cmbBrowsers.Size = new System.Drawing.Size(250, 26);
            this.cmbBrowsers.TabIndex = 1;
            this.cmbBrowsers.DoubleClick += new System.EventHandler(this.cmbBrowsers_DoubleClick);
            //
            // btnOpen
            //
            this.btnOpen.Location = new System.Drawing.Point(225, 60);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(80, 35);
            this.btnOpen.TabIndex = 2;
            this.btnOpen.Text = "打开";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(309, 60);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 35);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // BrowserSelectionForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 111);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.cmbBrowsers);
            this.Controls.Add(this.lblSelectBrowser);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BrowserSelectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "选择浏览器";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSelectBrowser;
        private System.Windows.Forms.ComboBox cmbBrowsers;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnCancel;
    }
}