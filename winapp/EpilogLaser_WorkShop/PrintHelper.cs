using System;
using System.Drawing.Imaging;
using System.Drawing.Printing;

namespace EpilogLaser_WorkShop;

internal static class PrintHelper
{
    public static void PrintEmf(string printer, string path)
    {
        using var doc = new PrintDocument();
        doc.PrinterSettings.PrinterName = printer;

        using var meta = new Metafile(path);

        doc.PrintPage += (s, e) =>
        {
            // ƒAƒCƒeƒ€‚ð•`‰æ‚·‚é
            if (e.Graphics != null)
            {
                e.Graphics.DrawImage(meta, 0, 0);
                e.HasMorePages = false;
            }
        };

        doc.Print();
    }
}
