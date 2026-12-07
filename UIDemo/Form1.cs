using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;

namespace UIDemo
{
    public partial class Form1 :Sunny.UI.UIForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private FormDragHelper _dragHelper;

        private void Form1_Load(object sender, EventArgs e)
        {

            // 关闭自带标题栏
            this.ShowTitle = false;
            //this.StyleCustomMode = true;
            this.Style = UIStyle.Black;
            this.BackColor = UIColor.Black;
            this.ForeColor = Color.Black;
            this.RectColor = Color.FromArgb(0, 0, 0);

            // 开启拖动
            _dragHelper = new FormDragHelper(this);
            //_dragHelper?.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dragHelper?.Dispose();
        }
    }
}
