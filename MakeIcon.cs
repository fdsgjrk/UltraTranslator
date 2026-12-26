using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace UltraTranslatorIcon
{
    class Program
    {
        static void Main(string[] args)
        {
            string outputPath = args.Length > 0 ? args[0] : "app.ico";
            try
            {
                int[] sizes = new int[] { 256, 64, 48, 32, 16 };
                byte[][] pngs = new byte[sizes.Length][];

                for (int i = 0; i < sizes.Length; i++)
                {
                    using (Bitmap bmp = DrawIcon(sizes[i]))
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bmp.Save(ms, ImageFormat.Png);
                        pngs[i] = ms.ToArray();
                    }
                }

                using (FileStream fs = new FileStream(outputPath, FileMode.Create))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write((short)0);
                    bw.Write((short)1);
                    bw.Write((short)sizes.Length);

                    int offset = 6 + 16 * sizes.Length;
                    for (int i = 0; i < sizes.Length; i++)
                    {
                        int sz = sizes[i];
                        bw.Write((byte)(sz >= 256 ? 0 : sz));
                        bw.Write((byte)(sz >= 256 ? 0 : sz));
                        bw.Write((byte)0);
                        bw.Write((byte)0);
                        bw.Write((short)1);
                        bw.Write((short)32);
                        bw.Write((int)pngs[i].Length);
                        bw.Write((int)offset);
                        offset += pngs[i].Length;
                    }
                    for (int i = 0; i < sizes.Length; i++)
                    {
                        bw.Write(pngs[i]);
                    }
                }
                Console.WriteLine("[OK] Icon created: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
            }
        }

        static Bitmap DrawIcon(int size)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                float scale = size / 256f;
                int radius = (int)(60 * scale);
                if (radius < 2) radius = 2;

                Rectangle rect = new Rectangle(2, 2, size - 4, size - 4);
                using (GraphicsPath path = GetRounded(rect, radius))
                {
                    using (LinearGradientBrush br = new LinearGradientBrush(
                        rect,
                        Color.FromArgb(10, 13, 12),
                        Color.FromArgb(28, 50, 34),
                        LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(br, path);
                    }
                    float bw = Math.Max(1.5f, 10f * scale);
                    using (Pen p = new Pen(Color.FromArgb(163, 230, 53), bw))
                    {
                        p.LineJoin = LineJoin.Round;
                        g.DrawPath(p, path);
                    }
                }

                float fontSize = size * 0.55f;
                if (fontSize < 7f) fontSize = 7f;
                using (Font font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush greenBrush = new SolidBrush(Color.FromArgb(163, 230, 53)))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    RectangleF textRect = new RectangleF(0, -size * 0.04f, size, size);
                    g.DrawString("T", font, greenBrush, textRect, sf);
                }
            }
            return bmp;
        }

        static GraphicsPath GetRounded(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}