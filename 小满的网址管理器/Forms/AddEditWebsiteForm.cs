using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using 小满的网址管理器.Database;
using 小满的网址管理器.Models;
using 小满的网址管理器.Services;

namespace 小满的网址管理器.Forms
{
    /// <summary>
    /// 添加/编辑网站窗体
    /// </summary>
    public partial class AddEditWebsiteForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly LogoFetcherService _logoFetcher;
        private readonly Website _website;
        private readonly bool _isEditMode;
        private List<Browser> _browsers;
        private List<Category> _categories;
        private byte[] _currentLogoData;
        private Image _defaultLogo;

        /// <summary>
        /// 构造函数 - 添加模式
        /// </summary>
        public AddEditWebsiteForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _logoFetcher = new LogoFetcherService();
            _website = new Website();
            _isEditMode = false;
            InitializeDefaultLogo();
            LoadBrowsers();
            LoadCategories();
            this.Text = "添加网站";
        }

        /// <summary>
        /// 构造函数 - 编辑模式
        /// </summary>
        public AddEditWebsiteForm(Website website)
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _logoFetcher = new LogoFetcherService();
            _website = website;
            _isEditMode = true;
            InitializeDefaultLogo();
            LoadBrowsers();
            LoadCategories();
            this.Text = "编辑网站";
            FillFormData();
        }

        private void InitializeDefaultLogo()
        {
            _defaultLogo = CreateDefaultLogo(48);
            picLogo.Image = _defaultLogo;
        }

        private Bitmap CreateDefaultLogo(int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.LightGray);

                using (var brush = new SolidBrush(Color.Gray))
                {
                    g.FillEllipse(brush, 4, 4, size - 8, size - 8);
                }
            }
            return bmp;
        }

        /// <summary>
        /// 加载浏览器列表
        /// </summary>
        private void LoadBrowsers()
        {
            try
            {
                _browsers = _dbHelper.GetBrowsers();
                cmbDefaultBrowser.Items.Clear();
                cmbDefaultBrowser.Items.Add("默认浏览器");

                foreach (var browser in _browsers)
                {
                    cmbDefaultBrowser.Items.Add(browser);
                }

                // 确保ComboBox正确显示浏览器名称
                cmbDefaultBrowser.DisplayMember = "Name";
                cmbDefaultBrowser.ValueMember = "Id";

                cmbDefaultBrowser.SelectedIndex = 0;

                // 下拉框绘制事件
                cmbDefaultBrowser.DrawItem += (s, e) =>
                {
                    e.DrawBackground();
                    using (var brush = new SolidBrush(e.ForeColor))
                    {
                        var rect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 4, e.Bounds.Height);
                        TextRenderer.DrawText(e.Graphics, cmbDefaultBrowser.Items[e.Index].ToString(),
                            e.Font, rect, e.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("加载浏览器列表失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 加载分类列表
        /// </summary>
        private void LoadCategories()
        {
            try
            {
                _categories = _dbHelper.GetCategories();
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("默认分类");

                foreach (var category in _categories)
                {
                    cmbCategory.Items.Add(category);
                }

                cmbCategory.SelectedIndex = 0;

                // 下拉框绘制事件
                cmbCategory.DrawItem += (s, e) =>
                {
                    e.DrawBackground();
                    using (var brush = new SolidBrush(e.ForeColor))
                    {
                        var rect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 4, e.Bounds.Height);
                        TextRenderer.DrawText(e.Graphics, cmbCategory.Items[e.Index].ToString(),
                            e.Font, rect, e.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("加载分类列表失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 填充窗体数据（编辑模式）
        /// </summary>
        private void FillFormData()
        {
            txtWebsiteName.Text = _website.Name;
            txtUrl.Text = _website.Url;

            // 加载现有Logo
            if (_website.LogoData != null && _website.LogoData.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(_website.LogoData))
                    {
                        picLogo.Image = new Bitmap(ms);
                        _currentLogoData = _website.LogoData;
                    }
                }
                catch
                {
                    picLogo.Image = _defaultLogo;
                }
            }

            if (_website.DefaultBrowserId > 0)
            {
                for (int i = 0; i < cmbDefaultBrowser.Items.Count; i++)
                {
                    var browser = cmbDefaultBrowser.Items[i] as Browser;
                    if (browser != null && browser.Id == _website.DefaultBrowserId)
                    {
                        cmbDefaultBrowser.SelectedIndex = i;
                        break;
                    }
                }
            }

            if (_website.CategoryId > 0)
            {
                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    var category = cmbCategory.Items[i] as Category;
                    if (category != null && category.Id == _website.CategoryId)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 保存网站信息
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                _website.Name = txtWebsiteName.Text.Trim();
                _website.Url = txtUrl.Text.Trim();
                _website.LogoData = _currentLogoData;
                _website.LogoContentType = _currentLogoData != null ? "image/png" : null;

                if (cmbDefaultBrowser.SelectedIndex > 0)
                {
                    var selectedBrowser = cmbDefaultBrowser.SelectedItem as Browser;
                    if (selectedBrowser != null)
                    {
                        _website.DefaultBrowserId = selectedBrowser.Id;
                    }
                }
                else
                {
                    _website.DefaultBrowserId = 0;
                }

                if (cmbCategory.SelectedIndex > 0)
                {
                    var selectedCategory = cmbCategory.SelectedItem as Category;
                    if (selectedCategory != null)
                    {
                        _website.CategoryId = selectedCategory.Id;
                    }
                }
                else
                {
                    _website.CategoryId = 0;
                }

                if (_isEditMode)
                {
                    _dbHelper.UpdateWebsite(_website);
                    MessageBox.Show("网站更新成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _dbHelper.AddWebsite(_website);
                    MessageBox.Show("网站添加成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("保存失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 验证输入
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtWebsiteName.Text))
            {
                MessageBox.Show("请输入网站名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWebsiteName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUrl.Text))
            {
                MessageBox.Show("请输入网址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrl.Focus();
                return false;
            }

            // 验证网址格式
            string url = txtUrl.Text.Trim();
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
                txtUrl.Text = url;
            }

            return true;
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
        /// URL文本框获得焦点时自动选择文本
        /// </summary>
        private void txtUrl_Enter(object sender, EventArgs e)
        {
            txtUrl.SelectAll();
        }

        /// <summary>
        /// 网站名称文本框获得焦点时自动选择文本
        /// </summary>
        private void txtWebsiteName_Enter(object sender, EventArgs e)
        {
            txtWebsiteName.SelectAll();
        }

        /// <summary>
        /// URL文本框失去焦点时自动获取Logo
        /// </summary>
        private async void txtUrl_Leave(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            if (!string.IsNullOrEmpty(url) && Uri.TryCreate(url, UriKind.Absolute, out _))
            {
                await FetchLogoAsync(url);
            }
            else if (!string.IsNullOrEmpty(url) && !url.StartsWith("http"))
            {
                url = "https://" + url;
                if (Uri.TryCreate(url, UriKind.Absolute, out _))
                {
                    await FetchLogoAsync(url);
                }
            }
        }

        /// <summary>
        /// 手动获取Logo按钮点击
        /// </summary>
        private async void btnFetchLogo_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("请先输入网址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
            }

            await FetchLogoAsync(url);
        }

        /// <summary>
        /// 异步获取Logo
        /// </summary>
        private async Task FetchLogoAsync(string url)
        {
            try
            {
                btnFetchLogo.Enabled = false;
                btnFetchLogo.Text = "获取中...";

                var result = await _logoFetcher.FetchLogoAsync(url, 48);

                if (result.Success && result.ImageData != null)
                {
                    _currentLogoData = result.ImageData;
                    using (var ms = new MemoryStream(result.ImageData))
                    {
                        picLogo.Image = new Bitmap(ms);
                    }

                    // 显示成功反馈
                    btnFetchLogo.BackColor = Color.FromArgb(76, 175, 80); // 绿色背景
                    btnFetchLogo.Text = "✓ 已获取";
                    btnFetchLogo.ForeColor = Color.White;

                    // 3秒后恢复按钮状态
                    var timer = new Timer { Interval = 3000 };
                    timer.Tick += (s, e) =>
                    {
                        btnFetchLogo.BackColor = SystemColors.Control;
                        btnFetchLogo.Text = "获取Logo";
                        btnFetchLogo.ForeColor = SystemColors.ControlText;
                        timer.Stop();
                        timer.Dispose();
                    };
                    timer.Start();
                }
                else
                {
                    picLogo.Image = _defaultLogo;
                    _currentLogoData = null;

                    // 显示失败反馈
                    btnFetchLogo.BackColor = Color.FromArgb(244, 67, 54); // 红色背景
                    btnFetchLogo.Text = "✗ 获取失败";
                    btnFetchLogo.ForeColor = Color.White;

                    // 2秒后恢复按钮状态
                    var timer = new Timer { Interval = 2000 };
                    timer.Tick += (s, e) =>
                    {
                        btnFetchLogo.BackColor = SystemColors.Control;
                        btnFetchLogo.Text = "获取Logo";
                        btnFetchLogo.ForeColor = SystemColors.ControlText;
                        timer.Stop();
                        timer.Dispose();
                    };
                    timer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"获取Logo失败: {ex.Message}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                picLogo.Image = _defaultLogo;
                _currentLogoData = null;
            }
            finally
            {
                btnFetchLogo.Enabled = true;
            }
        }
    }
}