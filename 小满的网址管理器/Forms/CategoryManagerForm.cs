using System;
using System.Collections.Generic;
using System.Windows.Forms;
using 小满的网址管理器.Database;
using 小满的网址管理器.Models;

namespace 小满的网址管理器.Forms
{
    /// <summary>
    /// 分类管理窗体
    /// </summary>
    public partial class CategoryManagerForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private List<Category> _categories;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CategoryManagerForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            LoadCategories();
        }

        /// <summary>
        /// 加载分类列表
        /// </summary>
        private void LoadCategories()
        {
            try
            {
                _categories = _dbHelper.GetCategories();
                lstCategories.Items.Clear();

                foreach (var category in _categories)
                {
                    lstCategories.Items.Add(category);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("加载分类失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();
            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("请输入分类名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 检查分类名称是否已存在
            if (_categories.Exists(c => c.Name == categoryName))
            {
                MessageBox.Show("分类名称已存在", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var category = new Category
                {
                    Name = categoryName,
                    Description = txtDescription.Text.Trim()
                };

                int categoryId = _dbHelper.AddCategory(category);
                category.Id = categoryId;
                _categories.Add(category);

                lstCategories.Items.Add(category);
                txtCategoryName.Clear();
                txtDescription.Clear();

                MessageBox.Show("分类添加成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("添加分类失败: {0}", ex.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void CategoryManagerForm_Load(object sender, EventArgs e)
        {
            // 初始化控件
            this.Text = "分类管理";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }
    }
}