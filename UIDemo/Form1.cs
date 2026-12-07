using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            this.FormBorderStyle = FormBorderStyle.None;

            //this.StyleCustomMode = true;
            this.Style = UIStyle.Black;
            this.BackColor = UIColor.Black;
            this.ForeColor = Color.Black;
            this.RectColor = Color.FromArgb(0, 0, 0);


            // 开启拖动
            _dragHelper = new FormDragHelper(this);
            //_dragHelper?.Dispose();

            //SetSymbolButtonStyle(this.uiSymbolButton1, 62161);

            //将标题栏三个按钮放在pannel，后设置位置，避免原窗体标题栏占位
            this.panel1.Location = new Point(0, 0);
            //this.panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.panel1.Dock = DockStyle.Fill;
            //设定标题栏三个按钮跟随窗口最大化进行变化
            this.uiSymbolButton1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.uiSymbolButton2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.uiSymbolButton3.Anchor = AnchorStyles.Top | AnchorStyles.Right;



            //int offset = 38;
            //foreach (Control c in this.Controls)
            //{
            //    c.Location = new Point(c.Location.X, c.Location.Y - offset);
            //}
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dragHelper?.Dispose();
        }

        /// <summary>统一设置按钮样式 + 绑定悬停</summary>
        public static void SetSymbolButtonStyle(UISymbolButton btn, int symbol, bool isCloseBtn = false)
        {
            if (btn == null) return;

            btn.Style = UIStyle.Custom;
            btn.StyleCustomMode = true;
            btn.Size = new Size(36, 30);
            btn.Radius = 0;
            btn.Symbol = symbol;
            btn.SymbolSize = 12;

            Color normalFill = Color.FromArgb(0, 0, 0);
            Color normalFore = Color.FromArgb(210, 210, 210);
            Color hoverFore = Color.FromArgb(255, 255, 255);
            Color hoverFill = isCloseBtn ? Color.FromArgb(160, 35, 35) : Color.FromArgb(45, 45, 45);

            btn.FillColor = normalFill;
            btn.RectColor = Color.FromArgb(0, 0, 0);
            btn.ForeColor = normalFore;

            btn.MouseEnter += (s, e) =>
            {
                btn.FillColor = hoverFill;
                btn.ForeColor = hoverFore;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.FillColor = normalFill;
                btn.ForeColor = normalFore;
            };
        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            _dragHelper.Minimize();
        }

        private void uiSymbolButton2_Click(object sender, EventArgs e)
        {
            _dragHelper.ToggleMaximize();
        }

        private void uiSymbolButton3_Click(object sender, EventArgs e)
        {
            _dragHelper.WinClose(); 
        }
    }
}
