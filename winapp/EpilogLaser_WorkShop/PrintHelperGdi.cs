using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Runtime.InteropServices;

namespace EpilogLaser_WorkShop;

internal static class PrintHelperGdi
{
    // --- Win32 constants ---
    private const int LOGPIXELSX = 88;
    private const int LOGPIXELSY = 90;

    // --- Win32 structs ---
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int left, top, right, bottom;
    }

    // ENHMETAHEADER.rclFrame は .01mm（HIMETRIC）単位
    [StructLayout(LayoutKind.Sequential)]
    private struct ENHMETAHEADER
    {
        public uint iType;
        public uint nSize;
        public RECT rclBounds;
        public RECT rclFrame; // 0.01mm units
        public uint dSignature;
        public uint nVersion;
        public uint nBytes;
        public uint nRecords;
        public ushort nHandles;
        public ushort sReserved;
        public uint nDescription;
        public uint offDescription;
        public uint nPalEntries;
        public int szlDevice_cx;
        public int szlDevice_cy;
        public int szlMillimeters_cx;
        public int szlMillimeters_cy;
        // 以降は不要なので省略
    }

    // --- Win32 imports ---
    [DllImport("gdi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr GetEnhMetaFile(string lpName);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern bool DeleteEnhMetaFile(IntPtr hemf);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern bool PlayEnhMetaFile(IntPtr hdc, IntPtr hemf, ref RECT lpRect);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern uint GetEnhMetaFileHeader(IntPtr hemf, uint cbBuffer, out ENHMETAHEADER lpemh);

    [DllImport("gdi32.dll")]
    private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

    /// <summary>
    /// EMFをプリンタへ「GDIで」再生して送る（GDI+回避）。
    /// placeAtTopLeft=true なら余白無視で左上原点に配置。
    /// false ならMarginBoundsの左上に配置。
    /// </summary>
    public static void PrintEmfViaGdi(string printerName, string emfPath, bool placeAtTopLeft = false)
    {
        if (string.IsNullOrWhiteSpace(printerName))
            throw new ArgumentException("printerName is empty.");

        if (!System.IO.File.Exists(emfPath))
            throw new ArgumentException($"EMF not found: {emfPath}");

        using var doc = new PrintDocument();
        doc.PrinterSettings.PrinterName = printerName;

        doc.PrintPage += (_, e) =>
        {
            IntPtr hemf = IntPtr.Zero;
            IntPtr hdc = IntPtr.Zero;

            try
            {
                hemf = GetEnhMetaFile(emfPath);
                if (hemf == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "GetEnhMetaFile failed.");

                // EMFのフレーム（0.01mm）を取得
                if (GetEnhMetaFileHeader(hemf, (uint)Marshal.SizeOf<ENHMETAHEADER>(), out var hdr) == 0)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "GetEnhMetaFileHeader failed.");

                int frameW_hm = hdr.rclFrame.right - hdr.rclFrame.left; // 0.01mm
                int frameH_hm = hdr.rclFrame.bottom - hdr.rclFrame.top; // 0.01mm

                // GDIで印刷するためにHDCを取得
                hdc = e.Graphics.GetHdc();

                // プリンタDPI
                int dpiX = GetDeviceCaps(hdc, LOGPIXELSX);
                int dpiY = GetDeviceCaps(hdc, LOGPIXELSY);

                // HIMETRIC(0.01mm) -> px 変換: px = hm * dpi / 2540
                // 1 inch = 25.4mm = 2540 * 0.01mm
                int wPx = (int)Math.Round(frameW_hm * (dpiX / 2540.0));
                int hPx = (int)Math.Round(frameH_hm * (dpiY / 2540.0));

                // 配置先（px）
                int x = placeAtTopLeft ? 0 : e.MarginBounds.Left;
                int y = placeAtTopLeft ? 0 : e.MarginBounds.Top;

                var rc = new RECT
                {
                    left = x,
                    top = y,
                    right = x + wPx,
                    bottom = y + hPx
                };

                // ここがキモ：GDIでEMFを再生（GDI+ DrawImage を使わない）
                if (!PlayEnhMetaFile(hdc, hemf, ref rc))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "PlayEnhMetaFile failed.");
                e.HasMorePages = false;
            }
            finally
            {
                if (hdc != IntPtr.Zero)
                    e.Graphics.ReleaseHdc(hdc);

                if (hemf != IntPtr.Zero)
                    DeleteEnhMetaFile(hemf);
            }
        };

        doc.Print();
    }
}