using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using 小满的网址管理器.Database;
using 小满的网址管理器.Models;

namespace 小满的网址管理器.Forms
{
    /// <summary>
    /// 浏览器选择窗体
    /// </summary>
    public partial class BrowserSelectionForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly string _url;
        private List<Browser> _browsers;

        /// <summary>
        /// 构造函数
        /// </summary>
        public BrowserSelectionForm(string url, int defaultBrowserId = 0)
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _url = url;
            LoadBrowsers(defaultBrowserId);
        }

        /// <summary>
        /// 加载浏览器列表
        /// </summary>
        private void LoadBrowsers(int defaultBrowserId)
        {
            try
            {
                _browsers = _dbHelper.GetBrowsers();
                cmbBrowsers.Items.Clear();

                foreach (var browser in _browsers)
                {
                    cmbBrowsers.Items.Add(browser);

                    if (browser.Id == defaultBrowserId)
                    {
                        cmbBrowsers.SelectedItem = browser;
                    }
                }

                // 如果没有设置默认浏览器，选择第一个
                if (cmbBrowsers.SelectedItem == null && cmbBrowsers.Items.Count > 0)
                {
                    cmbBrowsers.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("加载浏览器列表失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 打开网址
        /// </summary>
        private void btnOpen_Click(object sender, EventArgs e)
        {
            var selectedBrowser = cmbBrowsers.SelectedItem as Browser;
            if (selectedBrowser != null)
            {
                try
                {
                    OpenUrlWithBrowser(selectedBrowser, _url);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("打开网址失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("请选择一个浏览器", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 使用指定浏览器打开网址
        /// </summary>
        private void OpenUrlWithBrowser(Browser browser, string url)
        {
            if (!File.Exists(browser.ExecutablePath))
            {
                throw new Exception(string.Format("浏览器可执行文件不存在: {0}", browser.ExecutablePath));
            }

            var processStartInfo = new ProcessStartInfo
            {
                FileName = browser.ExecutablePath,
                Arguments = string.Format("\"{0}\"", url),
                UseShellExecute = false
            };

            Process.Start(processStartInfo);
        }

        /// <summary>
        /// 取消操作
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// 双击浏览器列表直接打开
        /// </summary>
        private void cmbBrowsers_DoubleClick(object sender, EventArgs e)
        {
            btnOpen_Click(sender, e);
        }
    }
}