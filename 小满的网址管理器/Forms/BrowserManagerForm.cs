using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using 小满的网址管理器.Database;
using 小满的网址管理器.Models;
using 小满的网址管理器.Utils;

namespace 小满的网址管理器.Forms
{
    /// <summary>
    /// 浏览器管理窗体
    /// </summary>
    public partial class BrowserManagerForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private List<Browser> _browsers;

        /// <summary>
        /// 构造函数
        /// </summary>
        public BrowserManagerForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            LoadBrowsers();
        }

        /// <summary>
        /// 加载浏览器列表
        /// </summary>
        private void LoadBrowsers()
        {
            try
            {
                _browsers = _dbHelper.GetBrowsers();
                RefreshBrowserList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("加载浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 刷新浏览器列表显示
        /// </summary>
        private void RefreshBrowserList()
        {
            lstBrowsers.Items.Clear();
            foreach (var browser in _browsers)
            {
                var item = new ListViewItem(browser.Name);
                item.SubItems.Add(browser.ExecutablePath);
                item.SubItems.Add(browser.IsSystemDetected ? "系统检测" : "用户添加");
                item.Tag = browser;
                lstBrowsers.Items.Add(item);
            }
        }

        /// <summary>
        /// 检测并添加系统浏览器
        /// </summary>
        private void btnDetectBrowsers_Click(object sender, EventArgs e)
        {
            try
            {
                var detectedBrowsers = BrowserDetector.DetectInstalledBrowsers();
                int addedCount = 0;

                foreach (var detectedBrowser in detectedBrowsers)
                {
                    // 检查是否已存在
                    bool exists = _browsers.Exists(b =>
                        b.Name == detectedBrowser.Name &&
                        b.ExecutablePath == detectedBrowser.ExecutablePath);

                    if (!exists)
                        {
                        int browserId = _dbHelper.AddBrowser(detectedBrowser);
                        detectedBrowser.Id = browserId;
                        _browsers.Add(detectedBrowser);
                        addedCount++;
                    }
                }

                RefreshBrowserList();
                MessageBox.Show(string.Format("成功添加 {0} 个浏览器", addedCount), "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("检测浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 添加自定义浏览器
        /// </summary>
        private void btnAddBrowser_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "可执行文件|*.exe|所有文件|*.*";
                dialog.Title = "选择浏览器可执行文件";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string executablePath = dialog.FileName;
                    string browserName = Path.GetFileNameWithoutExtension(executablePath);

                    // 创建输入对话框
                    using (var inputForm = new Form())
                    {
                        inputForm.Text = "添加浏览器";
                        inputForm.Width = 400;
                        inputForm.Height = 150;
                        inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                        inputForm.StartPosition = FormStartPosition.CenterParent;

                        var label = new Label() { Text = "请输入浏览器名称:", Left = 20, Top = 20 };
                        var textBox = new TextBox() { Text = browserName, Left = 20, Top = 50, Width = 340 };
                        var button = new Button() { Text = "确定", Left = 300, Top = 80, DialogResult = DialogResult.OK };

                        inputForm.Controls.AddRange(new Control[] { label, textBox, button });
                        inputForm.AcceptButton = button;

                        if (inputForm.ShowDialog() == DialogResult.OK)
                        {
                            string customName = textBox.Text.Trim();
                            if (!string.IsNullOrEmpty(customName))
                            {
                                try
                                {
                                    var browser = new Browser
                                    {
                                        Name = customName,
                                        ExecutablePath = executablePath,
                                        IsSystemDetected = false
                                    };

                                    int browserId = _dbHelper.AddBrowser(browser);
                                    browser.Id = browserId;
                                    _browsers.Add(browser);
                                    RefreshBrowserList();

                                    MessageBox.Show("浏览器添加成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(string.Format("添加浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 编辑选中的浏览器
        /// </summary>
        private void btnEditBrowser_Click(object sender, EventArgs e)
        {
            if (lstBrowsers.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择一个浏览器", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBrowser = (Browser)lstBrowsers.SelectedItems[0].Tag;

            if (selectedBrowser.IsSystemDetected)
            {
                MessageBox.Show("系统检测的浏览器不能编辑", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 弹出编辑对话框 - 使用自定义输入对话框
            string newName = ShowInputDialog("请输入新的浏览器名称:", "编辑浏览器", selectedBrowser.Name);

            if (!string.IsNullOrEmpty(newName) && newName != selectedBrowser.Name)
            {
                try
                {
                    selectedBrowser.Name = newName;
                    _dbHelper.UpdateBrowser(selectedBrowser);
                    RefreshBrowserList();
                    MessageBox.Show("浏览器更新成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("更新浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 显示输入对话框
        /// </summary>
        private string ShowInputDialog(string prompt, string title, string defaultValue = "")
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.Width = 400;
                form.Height = 150;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;

                var label = new Label() { Text = prompt, Left = 20, Top = 20, Width = 340 };
                var textBox = new TextBox() { Text = defaultValue, Left = 20, Top = 50, Width = 340 };
                var okButton = new Button() { Text = "确定", Left = 300, Top = 80, DialogResult = DialogResult.OK };
                var cancelButton = new Button() { Text = "取消", Left = 220, Top = 80, DialogResult = DialogResult.Cancel };

                form.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
                form.AcceptButton = okButton;
                form.CancelButton = cancelButton;

                return form.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : "";
            }
        }

        /// <summary>
        /// 删除选中的浏览器
        /// </summary>
        private void btnDeleteBrowser_Click(object sender, EventArgs e)
        {
            if (lstBrowsers.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择一个浏览器", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBrowser = (Browser)lstBrowsers.SelectedItems[0].Tag;

            if (selectedBrowser.IsSystemDetected)
            {
                MessageBox.Show("系统检测的浏览器不能删除", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("确定要删除这个浏览器吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dbHelper.DeleteBrowser(selectedBrowser.Id);
                    _browsers.Remove(selectedBrowser);
                    RefreshBrowserList();
                    MessageBox.Show("浏览器删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("删除浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 测试选中的浏览器
        /// </summary>
        private void btnTestBrowser_Click(object sender, EventArgs e)
        {
            if (lstBrowsers.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择一个浏览器", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBrowser = (Browser)lstBrowsers.SelectedItems[0].Tag;

            try
            {
                if (File.Exists(selectedBrowser.ExecutablePath))
                {
                    Process.Start(selectedBrowser.ExecutablePath, "https://www.baidu.com");
                }
                else
                {
                    MessageBox.Show("浏览器可执行文件不存在，请检查路径", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("启动浏览器失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 窗体关闭时触发
        /// </summary>
        private void BrowserManagerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // CCSwitchMainForm 会在 ShowDialog 返回后自动调用 LoadData() 刷新数据
            // 这里不需要额外的处理
        }
    }
}