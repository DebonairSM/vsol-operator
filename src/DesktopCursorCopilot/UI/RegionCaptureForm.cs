using System;
using System.Drawing;
using System.Windows.Forms;

namespace DesktopCursorCopilot.UI;

public class RegionCaptureForm : Form
{
    private Point _startPoint;
    private Point _endPoint;
    private bool _isSelecting = false;
    private Rectangle _selectedRegion;
    public Rectangle SelectedRegion { get; private set; }

    public RegionCaptureForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        BackColor = Color.Black;
        Opacity = 0.3;
        Cursor = Cursors.Cross;
        DoubleBuffered = true;
        KeyPreview = true;

        KeyDown += RegionCaptureForm_KeyDown;
        MouseDown += RegionCaptureForm_MouseDown;
        MouseMove += RegionCaptureForm_MouseMove;
        MouseUp += RegionCaptureForm_MouseUp;
        Paint += RegionCaptureForm_Paint;
    }

    private void RegionCaptureForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private void RegionCaptureForm_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isSelecting = true;
            _startPoint = e.Location;
            _endPoint = e.Location;
        }
    }

    private void RegionCaptureForm_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_isSelecting)
        {
            _endPoint = e.Location;
            _selectedRegion = GetSelectedRectangle();
            Invalidate();
        }
    }

    private void RegionCaptureForm_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && _isSelecting)
        {
            _isSelecting = false;
            _selectedRegion = GetSelectedRectangle();

            if (_selectedRegion.Width > 10 && _selectedRegion.Height > 10)
            {
                SelectedRegion = _selectedRegion;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                Invalidate();
            }
        }
    }

    private Rectangle GetSelectedRectangle()
    {
        int x = Math.Min(_startPoint.X, _endPoint.X);
        int y = Math.Min(_startPoint.Y, _endPoint.Y);
        int width = Math.Abs(_endPoint.X - _startPoint.X);
        int height = Math.Abs(_endPoint.Y - _startPoint.Y);

        return new Rectangle(x, y, width, height);
    }

    private void RegionCaptureForm_Paint(object? sender, PaintEventArgs e)
    {
        if (_isSelecting && _selectedRegion.Width > 0 && _selectedRegion.Height > 0)
        {
            // Draw selection rectangle with border
            using (var pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen, _selectedRegion);
            }

            // Draw semi-transparent fill
            using (var brush = new SolidBrush(Color.FromArgb(50, Color.White)))
            {
                e.Graphics.FillRectangle(brush, _selectedRegion);
            }

            // Draw coordinates and size
            var infoText = $"{_selectedRegion.Width} x {_selectedRegion.Height}";
            var textSize = e.Graphics.MeasureString(infoText, Font);
            var textX = _selectedRegion.X + (_selectedRegion.Width - textSize.Width) / 2;
            var textY = _selectedRegion.Y - textSize.Height - 5;

            if (textY < 0)
            {
                textY = _selectedRegion.Bottom + 5;
            }

            using (var brush = new SolidBrush(Color.White))
            using (var bgBrush = new SolidBrush(Color.FromArgb(200, Color.Black)))
            {
                var bgRect = new RectangleF(textX - 2, textY - 2, textSize.Width + 4, textSize.Height + 4);
                e.Graphics.FillRectangle(bgBrush, bgRect);
                e.Graphics.DrawString(infoText, Font, brush, textX, textY);
            }
        }
    }
}

