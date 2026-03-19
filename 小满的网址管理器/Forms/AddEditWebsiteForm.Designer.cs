namespace 小满的网址管理器.Forms
{
    partial class AddEditWebsiteForm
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
            this.lblWebsiteName = new System.Windows.Forms.Label();
            this.txtWebsiteName = new System.Windows.Forms.TextBox();
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.lblDefaultBrowser = new System.Windows.Forms.Label();
            this.cmbDefaultBrowser = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnFetchLogo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWebsiteName
            // 
            this.lblWebsiteName.AutoSize = true;
            this.lblWebsiteName.Location = new System.Drawing.Point(12, 20);
            this.lblWebsiteName.Name = "lblWebsiteName";
            this.lblWebsiteName.Size = new System.Drawing.Size(92, 25);
            this.lblWebsiteName.TabIndex = 0;
            this.lblWebsiteName.Text = "网站名称:";
            // 
            // txtWebsiteName
            // 
            this.txtWebsiteName.Location = new System.Drawing.Point(120, 14);
            this.txtWebsiteName.Name = "txtWebsiteName";
            this.txtWebsiteName.Size = new System.Drawing.Size(300, 31);
            this.txtWebsiteName.TabIndex = 1;
            this.txtWebsiteName.Enter += new System.EventHandler(this.txtWebsiteName_Enter);
            // 
            // lblUrl
            // 
            this.lblUrl.AutoSize = true;
            this.lblUrl.Location = new System.Drawing.Point(12, 60);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Size = new System.Drawing.Size(54, 25);
            this.lblUrl.TabIndex = 2;
            this.lblUrl.Text = "网址:";
            // 
            // txtUrl
            // 
            this.txtUrl.Location = new System.Drawing.Point(120, 57);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(300, 31);
            this.txtUrl.TabIndex = 3;
            this.txtUrl.Enter += new System.EventHandler(this.txtUrl_Enter);
            this.txtUrl.Leave += new System.EventHandler(this.txtUrl_Leave);
            // 
            // lblDefaultBrowser
            // 
            this.lblDefaultBrowser.AutoSize = true;
            this.lblDefaultBrowser.Location = new System.Drawing.Point(12, 155);
            this.lblDefaultBrowser.Name = "lblDefaultBrowser";
            this.lblDefaultBrowser.Size = new System.Drawing.Size(111, 25);
            this.lblDefaultBrowser.TabIndex = 4;
            this.lblDefaultBrowser.Text = "默认浏览器:";
            // 
            // cmbDefaultBrowser
            // 
            this.cmbDefaultBrowser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbDefaultBrowser.DropDownHeight = 200;
            this.cmbDefaultBrowser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefaultBrowser.FormattingEnabled = true;
            this.cmbDefaultBrowser.IntegralHeight = false;
            this.cmbDefaultBrowser.Location = new System.Drawing.Point(120, 152);
            this.cmbDefaultBrowser.Name = "cmbDefaultBrowser";
            this.cmbDefaultBrowser.Size = new System.Drawing.Size(282, 32);
            this.cmbDefaultBrowser.TabIndex = 5;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 195);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(92, 25);
            this.lblCategory.TabIndex = 6;
            this.lblCategory.Text = "网站分类:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbCategory.DropDownHeight = 200;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.IntegralHeight = false;
            this.cmbCategory.Location = new System.Drawing.Point(120, 192);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(282, 32);
            this.cmbCategory.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(222, 235);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(318, 235);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(84, 35);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(120, 94);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(48, 48);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 9;
            this.picLogo.TabStop = false;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(12, 100);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(57, 25);
            this.lblLogo.TabIndex = 8;
            this.lblLogo.Text = "Logo:";
            // 
            // btnFetchLogo
            // 
            this.btnFetchLogo.Location = new System.Drawing.Point(192, 109);
            this.btnFetchLogo.Name = "btnFetchLogo";
            this.btnFetchLogo.Size = new System.Drawing.Size(94, 33);
            this.btnFetchLogo.TabIndex = 10;
            this.btnFetchLogo.Text = "获取Logo";
            this.btnFetchLogo.UseVisualStyleBackColor = true;
            this.btnFetchLogo.Click += new System.EventHandler(this.btnFetchLogo_Click);
            // 
            // AddEditWebsiteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 290);
            this.Controls.Add(this.btnFetchLogo);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbDefaultBrowser);
            this.Controls.Add(this.lblDefaultBrowser);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.txtWebsiteName);
            this.Controls.Add(this.lblWebsiteName);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditWebsiteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "添加网站";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWebsiteName;
        private System.Windows.Forms.TextBox txtWebsiteName;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblDefaultBrowser;
        private System.Windows.Forms.ComboBox cmbDefaultBrowser;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnFetchLogo;
    }
}