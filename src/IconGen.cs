using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

internal static class IconGen
{
    private static GraphicsPath RoundedRect(RectangleF bounds, float radius)
    {
        float d = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static Bitmap RenderBlackScreenIcon(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);

            float s = size;
            float pad = s * 0.04f;
            var bgRect = new RectangleF(pad, pad, s - pad * 2f, s - pad * 2f);
            float radius = s * 0.22f;

            // Clean pitch-dark obsidian squircle for maximum contrast on macro decks & taskbars
            using (var bgPath = RoundedRect(bgRect, radius))
            using (var bgBrush = new LinearGradientBrush(bgRect, Color.FromArgb(255, 22, 27, 38), Color.FromArgb(255, 9, 12, 18), 90f))
            {
                g.FillPath(bgBrush, bgPath);
            }

            // Subtle outer edge so the icon stays legible on pure-black taskbars
            using (var borderPath = RoundedRect(new RectangleF(pad + s * 0.01f, pad + s * 0.01f, s - (pad + s * 0.01f) * 2f, s - (pad + s * 0.01f) * 2f), radius))
            using (var borderPen = new Pen(Color.FromArgb(70, 148, 163, 184), Math.Max(1f, s * 0.02f)))
            {
                g.DrawPath(borderPen, borderPath);
            }

            // Large, bold, ultra-legible crescent moon filling ~66% of the icon
            float moonR = s * 0.33f;
            float moonCx = s * 0.50f;
            float moonCy = s * 0.50f;

            // Subtle soft ambient glow behind the crescent
            using (var bgClip = RoundedRect(bgRect, radius))
            {
                g.SetClip(bgClip);

                using (var glowPath = new GraphicsPath())
                {
                    float gr = moonR * 1.45f;
                    glowPath.AddEllipse(moonCx - gr, moonCy - gr, gr * 2f, gr * 2f);
                    using (var pgb = new PathGradientBrush(glowPath))
                    {
                        pgb.CenterColor = Color.FromArgb(65, 56, 189, 248);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 56, 189, 248) };
                        g.FillPath(pgb, glowPath);
                    }
                }

                // Crisp high-contrast crescent on isolated transparent layer
                using (var moonBmp = new Bitmap(size, size, PixelFormat.Format32bppArgb))
                using (var mg = Graphics.FromImage(moonBmp))
                {
                    mg.SmoothingMode = SmoothingMode.AntiAlias;
                    mg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    mg.Clear(Color.Transparent);

                    using (var moonBrush = new LinearGradientBrush(
                        new RectangleF(moonCx - moonR, moonCy - moonR, moonR * 2f, moonR * 2f),
                        Color.FromArgb(255, 224, 242, 254),
                        Color.FromArgb(255, 56, 189, 248),
                        45f))
                    {
                        mg.FillEllipse(moonBrush, moonCx - moonR, moonCy - moonR, moonR * 2f, moonR * 2f);
                    }

                    mg.CompositingMode = CompositingMode.SourceCopy;
                    float cutOffsetX = moonR * 0.52f;
                    float cutOffsetY = -moonR * 0.24f;
                    float cutR = moonR * 0.88f;
                    using (var clearBrush = new SolidBrush(Color.Transparent))
                    {
                        mg.FillEllipse(clearBrush, moonCx + cutOffsetX - cutR, moonCy + cutOffsetY - cutR, cutR * 2f, cutR * 2f);
                    }

                    // Shift slightly right so the visual center of mass of the crescent is centered
                    g.DrawImage(moonBmp, s * 0.03f, 0f);
                }

                g.ResetClip();
            }
        }
        return bmp;
    }

    private static Bitmap RenderModeSwitchIcon(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);

            float s = size;
            float pad = s * 0.05f;
            var bgRect = new RectangleF(pad, pad, s - pad * 2f, s - pad * 2f);
            float radius = s * 0.22f;

            using (var bgPath = RoundedRect(bgRect, radius))
            using (var bgBrush = new LinearGradientBrush(bgRect, Color.FromArgb(255, 30, 36, 50), Color.FromArgb(255, 15, 18, 28), 90f))
            {
                g.FillPath(bgBrush, bgPath);
            }

            using (var borderPath = RoundedRect(new RectangleF(pad + s * 0.01f, pad + s * 0.01f, s - (pad + s * 0.01f) * 2f, s - (pad + s * 0.01f) * 2f), radius))
            using (var borderPen = new Pen(Color.FromArgb(90, 148, 163, 184), Math.Max(1f, s * 0.022f)))
            {
                g.DrawPath(borderPen, borderPath);
            }

            // Two sleek horizontal toggle pills (top = cyan active, bottom = amber/slate)
            float pillW = s * 0.56f;
            float pillH = s * 0.22f;
            float pillX = (s - pillW) / 2f;

            // Top pill (ON - cyan)
            var topRect = new RectangleF(pillX, s * 0.24f, pillW, pillH);
            using (var p = RoundedRect(topRect, pillH / 2f))
            using (var b = new SolidBrush(Color.FromArgb(255, 56, 189, 248)))
            {
                g.FillPath(b, p);
            }
            float knobR = pillH * 0.36f;
            g.FillEllipse(Brushes.White, topRect.Right - pillH * 0.5f - knobR, topRect.Y + pillH * 0.5f - knobR, knobR * 2f, knobR * 2f);

            // Bottom pill (OFF / alternate mode - slate + soft violet knob)
            var botRect = new RectangleF(pillX, s * 0.54f, pillW, pillH);
            using (var p = RoundedRect(botRect, pillH / 2f))
            using (var b = new SolidBrush(Color.FromArgb(255, 51, 65, 85)))
            {
                g.FillPath(b, p);
            }
            using (var knobBrush = new SolidBrush(Color.FromArgb(255, 226, 232, 240)))
            {
                g.FillEllipse(knobBrush, botRect.X + pillH * 0.5f - knobR, botRect.Y + pillH * 0.5f - knobR, knobR * 2f, knobR * 2f);
            }
        }
        return bmp;
    }

    private static void SaveMultiResIco(string icoPath, string previewPngPath, Func<int, Bitmap> renderer)
    {
        int[] sizes = { 16, 32, 48, 64, 128, 256 };
        var pngBlobs = new List<byte[]>();

        foreach (int sz in sizes)
        {
            using (var bmp = renderer(sz))
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                pngBlobs.Add(ms.ToArray());
                if (sz == 256 && !string.IsNullOrEmpty(previewPngPath))
                {
                    bmp.Save(previewPngPath, ImageFormat.Png);
                }
            }
        }

        using (var fs = new FileStream(icoPath, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            // ICONDIR header
            bw.Write((ushort)0); // reserved
            bw.Write((ushort)1); // type = 1 (icon)
            bw.Write((ushort)sizes.Length);

            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                byte dim = sizes[i] >= 256 ? (byte)0 : (byte)sizes[i];
                bw.Write(dim); // width
                bw.Write(dim); // height
                bw.Write((byte)0); // color count
                bw.Write((byte)0); // reserved
                bw.Write((ushort)1); // planes
                bw.Write((ushort)32); // bpp
                bw.Write((uint)pngBlobs[i].Length); // bytes in res
                bw.Write((uint)offset); // image offset
                offset += pngBlobs[i].Length;
            }

            foreach (var blob in pngBlobs)
            {
                bw.Write(blob);
            }
        }
    }

    public static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        SaveMultiResIco(
            Path.Combine(outDir, "BlackScreen.ico"),
            Path.Combine(outDir, "BlackScreen_preview.png"),
            RenderBlackScreenIcon);
        SaveMultiResIco(
            Path.Combine(outDir, "ModeSwitch.ico"),
            Path.Combine(outDir, "ModeSwitch_preview.png"),
            RenderModeSwitchIcon);
    }
}
