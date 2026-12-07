using System;
using System.Drawing;
using System.Windows.Forms;

public class FormDragHelper
{
    private readonly Form _form;
    private bool _isDragging;
    private Point _dragOffset;

    public FormDragHelper(Form form)
    {
        _form = form ?? throw new ArgumentNullException(nameof(form));

        // 绑定窗体事件
        _form.MouseDown += OnMouseDown;
        _form.MouseMove += OnMouseMove;
        _form.MouseUp += OnMouseUp;
        _form.DoubleClick += OnDoubleClick;
    }

    private void OnMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isDragging = true;
            _dragOffset = new Point(e.X, e.Y);
        }
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            _form.Location = new Point(
                _form.Left + e.X - _dragOffset.X,
                _form.Top + e.Y - _dragOffset.Y);
        }
    }

    private void OnMouseUp(object sender, MouseEventArgs e)
    {
        _isDragging = false;
    }

    private void OnDoubleClick(object sender, EventArgs e)
    {
        if (_form.WindowState == FormWindowState.Maximized)
            _form.WindowState = FormWindowState.Normal;
        else
            _form.WindowState = FormWindowState.Maximized;
    }

    /// <summary>切换最大化/还原</summary>
    public void ToggleMaximize()
    {
        if (_form.WindowState == FormWindowState.Maximized)
            _form.WindowState = FormWindowState.Normal;
        else
            _form.WindowState = FormWindowState.Maximized;
    }

    /// <summary>最小化</summary>
    public void Minimize()
    {
        _form.WindowState = FormWindowState.Minimized;
    }

    /// <summary>关闭窗口</summary>
    public void WinClose()
    {
        _form.Close();
    }

    /// <summary>释放事件绑定，窗体销毁时调用，防止内存泄漏</summary>
    public void Dispose()
    {
        _form.MouseDown -= OnMouseDown;
        _form.MouseMove -= OnMouseMove;
        _form.MouseUp -= OnMouseUp;
        _form.DoubleClick -= OnDoubleClick;
    }
}
