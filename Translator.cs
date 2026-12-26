using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

[assembly: AssemblyTitle("UltraTranslator BETA")]
[assembly: AssemblyDescription("Translator & Speech Utility — BETA v0.9")]
[assembly: AssemblyCompany("fdsgjrk")]
[assembly: AssemblyProduct("UltraTranslator BETA")]
[assembly: AssemblyCopyright("Copyright © 2026-2027 fdsgjrk")]
[assembly: AssemblyVersion("0.9.0.0")]
[assembly: AssemblyFileVersion("0.9.0.0")]

namespace UltraTranslator
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show(e.Exception.ToString(), "UltraTranslator BETA — Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                MessageBox.Show(ex != null ? ex.ToString() : "Unknown error", "UltraTranslator BETA — Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                using (BetaDialog dlg = new BetaDialog())
                {
                    if (dlg.ShowDialog() != DialogResult.OK)
                        return;
                }

                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "UltraTranslator BETA — Startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public static class Gfx
    {
        public static GraphicsPath Rounded(Rectangle r, int rad)
        {
            if (rad < 1) rad = 1;
            int d = rad * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class SmoothPanel : Panel
    {
        public int Radius = 0;
        public Color BorderColor = Color.Transparent;
        public SmoothPanel() { DoubleBuffered = true; ResizeRedraw = true; }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Radius > 0 && Width > 0 && Height > 0)
            {
                using (GraphicsPath path = Gfx.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
                {
                    if (Region != null) Region.Dispose();
                    Region = new Region(path);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (Radius > 0 && Width > 0 && Height > 0)
            {
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath path = Gfx.Rounded(r, Radius))
                {
                    using (SolidBrush br = new SolidBrush(BackColor)) e.Graphics.FillPath(br, path);
                    if (BorderColor != Color.Transparent)
                        using (Pen p = new Pen(BorderColor, 1)) e.Graphics.DrawPath(p, path);
                }
            }
            else base.OnPaint(e);
        }
    }

    public class GradientPanel : Panel
    {
        public Color GradientStart = Color.Black;
        public Color GradientEnd = Color.Black;
        public LinearGradientMode Mode = LinearGradientMode.Horizontal;
        public Color BottomLine = Color.Transparent;
        public GradientPanel() { DoubleBuffered = true; ResizeRedraw = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (Width > 0 && Height > 0)
            {
                using (LinearGradientBrush br = new LinearGradientBrush(
                    new Rectangle(0, 0, Width, Height), GradientStart, GradientEnd, Mode))
                {
                    e.Graphics.FillRectangle(br, ClientRectangle);
                }
            }
            if (BottomLine != Color.Transparent)
            {
                using (Pen p = new Pen(BottomLine, 1))
                    e.Graphics.DrawLine(p, 0, Height - 1, Width, Height - 1);
            }
        }
    }

    public class ModernButton : Button
    {
        public int Radius = 8;
        public Color GradientEnd = Color.Transparent;
        float hoverT = 0f, hoverTarget = 0f;
        Timer timer;
        bool pressed = false;

        public ModernButton()
        {
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            MouseEnter += (s, e) => { hoverTarget = 1f; EnsureTimer(); };
            MouseLeave += (s, e) => { hoverTarget = 0f; pressed = false; EnsureTimer(); };
            MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) pressed = true; };
            MouseUp += (s, e) => { pressed = false; };
            EnabledChanged += (s, e) => Invalidate();
        }

        void EnsureTimer()
        {
            if (timer == null)
            {
                timer = new Timer { Interval = 16 };
                timer.Tick += (s, e) =>
                {
                    hoverT += (hoverTarget - hoverT) * 0.28f;
                    if (Math.Abs(hoverTarget - hoverT) < 0.005f) { hoverT = hoverTarget; timer.Stop(); }
                    Invalidate();
                };
            }
            if (!timer.Enabled) timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Color baseCol = this.Enabled ? BackColor : Color.FromArgb(50, 56, 53);
            Color curBg = ControlPaint.Light(baseCol, 0.14f * hoverT);
            if (pressed && this.Enabled) curBg = ControlPaint.Dark(curBg, 0.08f);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Gfx.Rounded(r, Radius))
            {
                if (GradientEnd != Color.Transparent)
                {
                    Color endCol = ControlPaint.Light(GradientEnd, 0.14f * hoverT);
                    if (pressed && this.Enabled) endCol = ControlPaint.Dark(endCol, 0.08f);
                    if (!this.Enabled) endCol = Color.FromArgb(50, 56, 53);
                    using (LinearGradientBrush br = new LinearGradientBrush(
                        new Rectangle(0, 0, Width, Height), curBg, endCol, LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillPath(br, path);
                    }
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(curBg)) e.Graphics.FillPath(br, path);
                }
            }
            Color fc = this.Enabled ? ForeColor : Color.FromArgb(120, 130, 126);
            TextRenderer.DrawText(e.Graphics, Text, Font, r, fc,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class BetaBadge : SmoothPanel
    {
        public string LabelText = "BETA";
        public Color TextColor = Color.FromArgb(20, 20, 20);
        public BetaBadge()
        {
            Radius = 9;
            DoubleBuffered = true;
            Size = new Size(58, 20);
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(e.Graphics, LabelText, Font, r, TextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class LogoIcon : Control
    {
        public LogoIcon()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor,
                true);
            Size = new Size(28, 28);
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Прозрачный фон — рисуем в OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Gfx.Rounded(rect, 8))
            {
                using (LinearGradientBrush br = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(10, 13, 12),
                    Color.FromArgb(28, 50, 34),
                    LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillPath(br, path);
                }
                using (Pen p = new Pen(Color.FromArgb(163, 230, 53), 2f))
                {
                    p.LineJoin = LineJoin.Round;
                    e.Graphics.DrawPath(p, path);
                }
            }
            using (Font f = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(163, 230, 53)))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("T", f, sb, new RectangleF(0, -1, Width, Height), sf);
            }
        }
    }

    public class BetaDialog : Form
    {
        [DllImport("user32.dll")] static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();

        public BetaDialog()
        {
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 360);
            BackColor = Color.FromArgb(10, 13, 12);
            ForeColor = Color.FromArgb(238, 242, 240);
            ShowInTaskbar = false;
            TopMost = true;
            KeyPreview = true;

            GradientPanel top = new GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                GradientStart = Color.FromArgb(30, 22, 5),
                GradientEnd = Color.FromArgb(60, 42, 8),
                Mode = LinearGradientMode.Horizontal,
                BottomLine = Color.FromArgb(90, 70, 20)
            };
            Label title = new Label
            {
                Text = "⚠  BETA-ТЕСТ / ТЕСТИРОВАНИЕ",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 204, 21),
                Location = new Point(16, 11),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            BetaBadge badge = new BetaBadge
            {
                LabelText = "BETA v0.9",
                BackColor = Color.FromArgb(250, 204, 21),
                TextColor = Color.FromArgb(20, 20, 20),
                Location = new Point(378, 10),
                Size = new Size(108, 22)
            };
            top.Controls.Add(title);
            top.Controls.Add(badge);
            top.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } };

            Label lblMsg = new Label
            {
                Text = "Это бета-версия UltraTranslator v0.9.\n\n" +
                       "Что это значит:\n" +
                       "   •  Программа в стадии тестирования\n" +
                       "   •  Возможны ошибки и вылеты\n" +
                       "   •  Перевод зависит от интернета\n" +
                       "   •  Озвучка зависит от голосов Windows\n\n" +
                       "Используя программу, вы принимаете эти условия.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(238, 242, 240),
                Location = new Point(24, 58),
                Size = new Size(452, 210),
                BackColor = Color.Transparent
            };

            ModernButton btnAccept = new ModernButton
            {
                Text = "✓  Я ПОНИМАЮ И ПРИНИМАЮ",
                Location = new Point(24, 286),
                Size = new Size(280, 48),
                BackColor = Color.FromArgb(163, 230, 53),
                GradientEnd = Color.FromArgb(74, 222, 128),
                ForeColor = Color.FromArgb(12, 16, 14),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Radius = 10,
                Cursor = Cursors.Hand
            };
            btnAccept.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            ModernButton btnCancel = new ModernButton
            {
                Text = "✕  ВЫХОД",
                Location = new Point(314, 286),
                Size = new Size(162, 48),
                BackColor = Color.FromArgb(70, 30, 36),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Radius = 10,
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Label footer = new Label
            {
                Text = "Enter — принять    •    Esc — выход",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(139, 153, 149),
                Location = new Point(24, 338),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Controls.Add(footer);
            Controls.Add(btnAccept);
            Controls.Add(btnCancel);
            Controls.Add(lblMsg);
            Controls.Add(top);

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); }
                else if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
        }
    }

    public class MainForm : Form
    {
        Color bgMain = Color.FromArgb(10, 13, 12);
        Color bgCard = Color.FromArgb(20, 26, 24);
        Color bgInput = Color.FromArgb(15, 20, 18);
        Color borderCol = Color.FromArgb(35, 43, 39);
        Color accent = Color.FromArgb(163, 230, 53);
        Color accent2 = Color.FromArgb(74, 222, 128);
        Color textMain = Color.FromArgb(238, 242, 240);
        Color textDim = Color.FromArgb(139, 153, 149);

        GradientPanel topBar;
        SmoothPanel cardIn, cardOut;
        ComboBox cbFrom, cbTo;
        TextBox tbIn, tbOut;
        Button btnTranslate, btnSwap, btnCopy, btnClear, btnPaste, btnSpeak;
        Label statusLbl;

        [DllImport("user32.dll")] static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();

        public MainForm()
        {
            DoubleBuffered = true;
            Text = "UltraTranslator BETA v0.9";
            Size = new Size(820, 600);
            MinimumSize = new Size(820, 600);
            MaximumSize = new Size(820, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = bgMain;
            ForeColor = textMain;
            FormBorderStyle = FormBorderStyle.None;
            try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            topBar = new GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                GradientStart = Color.FromArgb(11, 13, 12),
                GradientEnd = Color.FromArgb(20, 26, 24),
                Mode = LinearGradientMode.Horizontal,
                BottomLine = borderCol
            };

            LogoIcon logo = new LogoIcon { Location = new Point(14, 8) };
            Label titleLbl = new Label
            {
                Text = "UltraTranslator",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(50, 11),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            BetaBadge betaBadge = new BetaBadge
            {
                LabelText = "BETA v0.9",
                BackColor = Color.FromArgb(250, 204, 21),
                TextColor = Color.FromArgb(20, 20, 20),
                Location = new Point(190, 12),
                Size = new Size(72, 20)
            };
            Button minBtn = new ModernButton { Text = "—", Size = new Size(36, 28), Location = new Point(740, 8), BackColor = bgCard, ForeColor = textMain, Font = new Font("Segoe UI", 9, FontStyle.Bold), Radius = 7, Cursor = Cursors.Hand };
            minBtn.Click += (s, e) => WindowState = FormWindowState.Minimized;
            Button clsBtn = new ModernButton { Text = "✕", Size = new Size(36, 28), Location = new Point(780, 8), BackColor = Color.FromArgb(190, 45, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Radius = 7, Cursor = Cursors.Hand };
            clsBtn.Click += (s, e) => Application.Exit();
            topBar.Controls.Add(logo);
            topBar.Controls.Add(titleLbl);
            topBar.Controls.Add(betaBadge);
            topBar.Controls.Add(minBtn);
            topBar.Controls.Add(clsBtn);
            topBar.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } };

            cbFrom = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(172, 58),
                Size = new Size(180, 30),
                BackColor = bgCard,
                ForeColor = textMain
            };
            cbTo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(400, 58),
                Size = new Size(180, 30),
                BackColor = bgCard,
                ForeColor = textMain
            };

            cbFrom.Items.Add(new LangItem("auto", "Авто"));
            cbFrom.Items.Add(new LangItem("ru", "Русский"));
            cbFrom.Items.Add(new LangItem("uk", "Українська"));
            cbFrom.Items.Add(new LangItem("en", "English"));
            cbFrom.Items.Add(new LangItem("de", "Deutsch"));
            cbFrom.Items.Add(new LangItem("fr", "Français"));
            cbFrom.Items.Add(new LangItem("es", "Español"));
            cbFrom.Items.Add(new LangItem("it", "Italiano"));
            cbFrom.Items.Add(new LangItem("pl", "Polski"));
            cbFrom.Items.Add(new LangItem("tr", "Türkçe"));
            cbFrom.Items.Add(new LangItem("ja", "日本語"));
            cbFrom.Items.Add(new LangItem("zh-CN", "中文"));
            cbFrom.Items.Add(new LangItem("ko", "한국어"));
            cbFrom.Items.Add(new LangItem("pt", "Português"));
            cbFrom.Items.Add(new LangItem("nl", "Nederlands"));
            cbFrom.Items.Add(new LangItem("cs", "Čeština"));
            cbFrom.SelectedIndex = 0;

            cbTo.Items.Add(new LangItem("ru", "Русский"));
            cbTo.Items.Add(new LangItem("uk", "Українська"));
            cbTo.Items.Add(new LangItem("en", "English"));
            cbTo.Items.Add(new LangItem("de", "Deutsch"));
            cbTo.Items.Add(new LangItem("fr", "Français"));
            cbTo.Items.Add(new LangItem("es", "Español"));
            cbTo.Items.Add(new LangItem("it", "Italiano"));
            cbTo.Items.Add(new LangItem("pl", "Polski"));
            cbTo.Items.Add(new LangItem("tr", "Türkçe"));
            cbTo.Items.Add(new LangItem("ja", "日本語"));
            cbTo.Items.Add(new LangItem("zh-CN", "中文"));
            cbTo.Items.Add(new LangItem("ko", "한국어"));
            cbTo.Items.Add(new LangItem("pt", "Português"));
            cbTo.Items.Add(new LangItem("nl", "Nederlands"));
            cbTo.Items.Add(new LangItem("cs", "Čeština"));
            cbTo.SelectedIndex = 2;

            btnSwap = new ModernButton { Text = "⇄", Size = new Size(40, 30), Location = new Point(358, 58), BackColor = bgCard, ForeColor = accent, Font = new Font("Segoe UI", 12f, FontStyle.Bold), Cursor = Cursors.Hand, Radius = 8 };
            btnSwap.Click += (s, e) => SwapLangs();

            cardIn = new SmoothPanel { Location = new Point(22, 106), Size = new Size(376, 300), BackColor = bgCard, Radius = 16, BorderColor = borderCol };
            cardOut = new SmoothPanel { Location = new Point(422, 106), Size = new Size(376, 300), BackColor = bgCard, Radius = 16, BorderColor = borderCol };

            cardIn.Controls.Add(new Label { Text = "Исходный текст", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = textDim, Location = new Point(16, 10), AutoSize = true, BackColor = Color.Transparent });
            cardOut.Controls.Add(new Label { Text = "Перевод", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = accent, Location = new Point(16, 10), AutoSize = true, BackColor = Color.Transparent });

            tbIn = new TextBox
            {
                Multiline = true,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f),
                BackColor = bgInput,
                ForeColor = textMain,
                Location = new Point(14, 34),
                Size = new Size(348, 214),
                ScrollBars = ScrollBars.Vertical
            };
            tbOut = new TextBox
            {
                Multiline = true,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f),
                BackColor = bgInput,
                ForeColor = textMain,
                Location = new Point(14, 34),
                Size = new Size(348, 214),
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };

            btnClear = new ModernButton { Text = "Очистить", Size = new Size(100, 32), Location = new Point(14, 256), BackColor = Color.FromArgb(30, 36, 33), ForeColor = textMain, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Radius = 8, Cursor = Cursors.Hand };
            btnClear.Click += (s, e) => { tbIn.Clear(); tbOut.Clear(); tbIn.Focus(); };
            btnPaste = new ModernButton { Text = "Вставить", Size = new Size(100, 32), Location = new Point(122, 256), BackColor = Color.FromArgb(30, 36, 33), ForeColor = textMain, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Radius = 8, Cursor = Cursors.Hand };
            btnPaste.Click += (s, e) => { try { if (Clipboard.ContainsText()) tbIn.Text = Clipboard.GetText(); } catch { } };

            btnCopy = new ModernButton { Text = "Копировать", Size = new Size(118, 32), Location = new Point(14, 256), BackColor = accent, GradientEnd = accent2, ForeColor = Color.FromArgb(12, 16, 14), Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Radius = 8, Cursor = Cursors.Hand };
            btnCopy.Click += (s, e) => { try { if (tbOut.Text.Length > 0) { Clipboard.SetText(tbOut.Text); SetStatus("Скопировано в буфер обмена."); } } catch { } };
            btnSpeak = new ModernButton { Text = "Озвучить", Size = new Size(100, 32), Location = new Point(140, 256), BackColor = Color.FromArgb(30, 36, 33), ForeColor = textMain, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Radius = 8, Cursor = Cursors.Hand };
            btnSpeak.Click += (s, e) => SpeakOut(tbOut.Text);

            cardIn.Controls.Add(tbIn);
            cardIn.Controls.Add(btnClear);
            cardIn.Controls.Add(btnPaste);
            cardOut.Controls.Add(tbOut);
            cardOut.Controls.Add(btnCopy);
            cardOut.Controls.Add(btnSpeak);

            btnTranslate = new ModernButton
            {
                Text = "ПЕРЕВЕСТИ",
                Location = new Point(22, 422),
                Size = new Size(776, 48),
                BackColor = accent,
                GradientEnd = accent2,
                ForeColor = Color.FromArgb(12, 16, 14),
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Radius = 12
            };
            btnTranslate.Click += (s, e) => TranslateText();

            Label hintLbl = new Label
            {
                Text = "Enter — перевести    •    Shift+Enter — новая строка",
                Font = new Font("Segoe UI", 8f),
                ForeColor = textDim,
                Location = new Point(22, 476),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            statusLbl = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(7, 9, 8),
                ForeColor = accent,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Text = "   [BETA v0.9] Готов к работе."
            };

            Controls.Add(statusLbl);
            Controls.Add(hintLbl);
            Controls.Add(btnTranslate);
            Controls.Add(cardIn);
            Controls.Add(cardOut);
            Controls.Add(btnSwap);
            Controls.Add(cbFrom);
            Controls.Add(cbTo);
            Controls.Add(topBar);

            tbIn.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (e.Shift) { }
                    else { e.SuppressKeyPress = true; TranslateText(); }
                }
            };

            this.Resize += (s, e) => this.Invalidate();
            this.Shown += (s, e) => tbIn.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            DrawCardShadow(e.Graphics, cardIn.Bounds, 16);
            DrawCardShadow(e.Graphics, cardOut.Bounds, 16);
        }

        void DrawCardShadow(Graphics g, Rectangle rect, int radius)
        {
            int layers = 8;
            for (int i = 0; i < layers; i++)
            {
                float alpha = (layers - i) / (float)layers * 0.10f;
                int a = (int)(255 * alpha);
                Rectangle shadowRect = new Rectangle(
                    rect.X - i / 2,
                    rect.Y + 3 - i / 2,
                    rect.Width + i,
                    rect.Height + i
                );
                using (GraphicsPath path = Gfx.Rounded(shadowRect, radius + i / 2))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(a, 0, 0, 0)))
                {
                    g.FillPath(sb, path);
                }
            }
        }

        class LangItem
        {
            public string Code;
            public string Label;
            public LangItem(string c, string l) { Code = c; Label = l; }
            public override string ToString() { return Label; }
        }

        void SetStatus(string s) { statusLbl.Text = "   [BETA v0.9] " + s; }

        void SwapLangs()
        {
            LangItem from = (LangItem)cbFrom.SelectedItem;
            LangItem to = (LangItem)cbTo.SelectedItem;
            if (from == null || to == null) return;
            if (from.Code == "auto") return;

            string tmpCode = from.Code;
            for (int i = 0; i < cbFrom.Items.Count; i++)
            {
                LangItem li = (LangItem)cbFrom.Items[i];
                if (li.Code == to.Code) { cbFrom.SelectedIndex = i; break; }
            }
            for (int i = 0; i < cbTo.Items.Count; i++)
            {
                LangItem li = (LangItem)cbTo.Items[i];
                if (li.Code == tmpCode) { cbTo.SelectedIndex = i; break; }
            }
            string text = tbIn.Text;
            tbIn.Text = tbOut.Text;
            tbOut.Text = text;
        }

        void TranslateText()
        {
            string text = tbIn.Text.Trim();
            if (text.Length == 0) { SetStatus("Введите текст для перевода."); return; }

            LangItem from = (LangItem)cbFrom.SelectedItem;
            LangItem to = (LangItem)cbTo.SelectedItem;
            if (from == null || to == null) return;
            if (from.Code == to.Code) { SetStatus("Исходный и целевой язык одинаковые."); return; }

            btnTranslate.Enabled = false;
            SetStatus("Перевод...");

            System.Threading.Thread t = new System.Threading.Thread(() =>
            {
                string translated = null;
                string detected = null;
                string error = null;

                try
                {
                    string url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=" + Uri.EscapeDataString(from.Code) + "&tl=" + Uri.EscapeDataString(to.Code) + "&dt=t&q=" + Uri.EscapeDataString(text);
                    string json = HttpGet(url, 10000);
                    if (!string.IsNullOrEmpty(json))
                    {
                        try
                        {
                            JavaScriptSerializer ser = new JavaScriptSerializer();
                            ser.MaxJsonLength = int.MaxValue;
                            object[] root = ser.Deserialize<object[]>(json);
                            if (root != null && root.Length > 0)
                            {
                                object[] fragments = root[0] as object[];
                                if (fragments != null)
                                {
                                    StringBuilder sb = new StringBuilder();
                                    foreach (object frag in fragments)
                                    {
                                        object[] arr = frag as object[];
                                        if (arr != null && arr.Length >= 2 && arr[0] != null)
                                            sb.Append(arr[0].ToString());
                                    }
                                    translated = sb.ToString();
                                }
                                if (root.Length > 2 && root[2] != null)
                                    detected = root[2].ToString();
                            }
                        }
                        catch (Exception ex) { error = "Parse error: " + ex.Message; }
                    }
                    else error = "Google gtx недоступен";

                    if (translated == null && from.Code != "auto")
                    {
                        try
                        {
                            string mmUrl = "https://api.mymemory.translated.net/get?q=" + Uri.EscapeDataString(text) + "&langpair=" + Uri.EscapeDataString(from.Code + "|" + to.Code);
                            string mmJson = HttpGet(mmUrl, 8000);
                            if (!string.IsNullOrEmpty(mmJson))
                            {
                                JavaScriptSerializer ser = new JavaScriptSerializer();
                                ser.MaxJsonLength = int.MaxValue;
                                Dictionary<string, object> root = ser.Deserialize<Dictionary<string, object>>(mmJson);
                                if (root != null && root.ContainsKey("responseData"))
                                {
                                    Dictionary<string, object> rd = root["responseData"] as Dictionary<string, object>;
                                    if (rd != null && rd.ContainsKey("translatedText"))
                                        translated = rd["translatedText"].ToString();
                                }
                            }
                        }
                        catch (Exception ex) { error = "MyMemory error: " + ex.Message; }
                    }
                }
                catch (Exception ex) { error = ex.Message; }

                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        btnTranslate.Enabled = true;
                        if (translated != null)
                        {
                            tbOut.Text = translated;
                            string msg = "Переведено";
                            if (!string.IsNullOrEmpty(detected)) msg += " (определён язык: " + detected + ")";
                            SetStatus(msg + ".");
                        }
                        else
                        {
                            SetStatus("Ошибка перевода: " + (error ?? "нет соединения"));
                        }
                    }));
                }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        string HttpGet(string url, int timeoutMs)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = timeoutMs;
                req.ReadWriteTimeout = timeoutMs;
                req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36";
                req.Method = "GET";
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream st = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return null;
            }
        }

        void SpeakOut(string text)
        {
            if (string.IsNullOrEmpty(text)) { SetStatus("Нечего озвучивать."); return; }
            try
            {
                System.Threading.Thread t = new System.Threading.Thread(() =>
                {
                    try
                    {
                        Type voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
                        if (voiceType == null)
                        {
                            BeginInvoke((Action)(() => SetStatus("SAPI.SpVoice не найден в системе.")));
                            return;
                        }
                        object voice = Activator.CreateInstance(voiceType);
                        voiceType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { text });
                    }
                    catch (Exception ex)
                    {
                        try { BeginInvoke((Action)(() => SetStatus("Озвучка недоступна: " + ex.Message))); } catch { }
                    }
                });
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                SetStatus("Ошибка озвучки: " + ex.Message);
            }
        }
    }
}