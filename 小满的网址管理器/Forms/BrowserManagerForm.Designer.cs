namespace 小满的网址管理器.Forms
{
    partial class BrowserManagerForm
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
            this.lstBrowsers = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnDetectBrowsers = new System.Windows.Forms.Button();
            this.btnAddBrowser = new System.Windows.Forms.Button();
            this.btnEditBrowser = new System.Windows.Forms.Button();
            this.btnDeleteBrowser = new System.Windows.Forms.Button();
            this.btnTestBrowser = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lstBrowsers
            //
            this.lstBrowsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.lstBrowsers.FullRowSelect = true;
            this.lstBrowsers.GridLines = true;
            this.lstBrowsers.HideSelection = false;
            this.lstBrowsers.Location = new System.Drawing.Point(12, 12);
            this.lstBrowsers.MultiSelect = false;
            this.lstBrowsers.Name = "lstBrowsers";
            this.lstBrowsers.Size = new System.Drawing.Size(600, 300);
            this.lstBrowsers.TabIndex = 0;
            this.lstBrowsers.UseCompatibleStateImageBehavior = false;
            this.lstBrowsers.View = System.Windows.Forms.View.Details;
            //
            // columnHeader1
            //
            this.columnHeader1.Text = "浏览器名称";
            this.columnHeader1.Width = 150;
            //
            // columnHeader2
            //
            this.columnHeader2.Text = "可执行文件路径";
            this.columnHeader2.Width = 350;
            //
            // columnHeader3
            //
            this.columnHeader3.Text = "类型";
            this.columnHeader3.Width = 100;
            //
            // btnDetectBrowsers
            //
            this.btnDetectBrowsers.Location = new System.Drawing.Point(12, 330);
            this.btnDetectBrowsers.Name = "btnDetectBrowsers";
            this.btnDetectBrowsers.Size = new System.Drawing.Size(120, 35);
            this.btnDetectBrowsers.TabIndex = 1;
            this.btnDetectBrowsers.Text = "检测浏览器";
            this.btnDetectBrowsers.UseVisualStyleBackColor = true;
            this.btnDetectBrowsers.Click += new System.EventHandler(this.btnDetectBrowsers_Click);
            //
            // btnAddBrowser
            //
            this.btnAddBrowser.Location = new System.Drawing.Point(138, 330);
            this.btnAddBrowser.Name = "btnAddBrowser";
            this.btnAddBrowser.Size = new System.Drawing.Size(120, 35);
            this.btnAddBrowser.TabIndex = 2;
            this.btnAddBrowser.Text = "添加浏览器";
            this.btnAddBrowser.UseVisualStyleBackColor = true;
            this.btnAddBrowser.Click += new System.EventHandler(this.btnAddBrowser_Click);
            //
            // btnEditBrowser
            //
            this.btnEditBrowser.Location = new System.Drawing.Point(264, 330);
            this.btnEditBrowser.Name = "btnEditBrowser";
            this.btnEditBrowser.Size = new System.Drawing.Size(120, 35);
            this.btnEditBrowser.TabIndex = 3;
            this.btnEditBrowser.Text = "编辑浏览器";
            this.btnEditBrowser.UseVisualStyleBackColor = true;
            this.btnEditBrowser.Click += new System.EventHandler(this.btnEditBrowser_Click);
            //
            // btnDeleteBrowser
            //
            this.btnDeleteBrowser.Location = new System.Drawing.Point(390, 330);
            this.btnDeleteBrowser.Name = "btnDeleteBrowser";
            this.btnDeleteBrowser.Size = new System.Drawing.Size(120, 35);
            this.btnDeleteBrowser.TabIndex = 4;
            this.btnDeleteBrowser.Text = "删除浏览器";
            this.btnDeleteBrowser.UseVisualStyleBackColor = true;
            this.btnDeleteBrowser.Click += new System.EventHandler(this.btnDeleteBrowser_Click);
            //
            // btnTestBrowser
            //
            this.btnTestBrowser.Location = new System.Drawing.Point(516, 330);
            this.btnTestBrowser.Name = "btnTestBrowser";
            this.btnTestBrowser.Size = new System.Drawing.Size(96, 35);
            this.btnTestBrowser.TabIndex = 5;
            this.btnTestBrowser.Text = "测试";
            this.btnTestBrowser.UseVisualStyleBackColor = true;
            this.btnTestBrowser.Click += new System.EventHandler(this.btnTestBrowser_Click);
            //
            // btnClose
            //
            this.btnClose.Location = new System.Drawing.Point(532, 371);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // BrowserManagerForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 418);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnTestBrowser);
            this.Controls.Add(this.btnDeleteBrowser);
            this.Controls.Add(this.btnEditBrowser);
            this.Controls.Add(this.btnAddBrowser);
            this.Controls.Add(this.btnDetectBrowsers);
            this.Controls.Add(this.lstBrowsers);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BrowserManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "浏览器管理";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BrowserManagerForm_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lstBrowsers;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button btnDetectBrowsers;
        private System.Windows.Forms.Button btnAddBrowser;
        private System.Windows.Forms.Button btnEditBrowser;
        private System.Windows.Forms.Button btnDeleteBrowser;
        private System.Windows.Forms.Button btnTestBrowser;
        private System.Windows.Forms.Button btnClose;

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}