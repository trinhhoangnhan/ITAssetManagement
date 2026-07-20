using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace ITAssetManagement.UI.Helpers
{
    public static class SvgIconProvider
    {
        private static readonly Dictionary<string, SvgImage> Cache = new Dictionary<string, SvgImage>(StringComparer.OrdinalIgnoreCase);
        public static SvgImage Get(string key)
        {
            SvgImage image;
            if (Cache.TryGetValue(key, out image)) return image;
            string body = Body(key);
            string svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><g fill='none' stroke='#2F6B9A' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>" + body + "</g></svg>";
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(svg))) image = SvgImage.FromStream(stream);
            Cache[key] = image;
            return image;
        }
        private static string Body(string key)
        {
            switch ((key ?? "").ToLowerInvariant())
            {
                case "database": return "<ellipse cx='16' cy='7' rx='10' ry='4'/><path d='M6 7v9c0 2 4 4 10 4s10-2 10-4V7'/><path d='M6 16v9c0 2 4 4 10 4s10-2 10-4v-9'/><path d='M6 12c0 2 4 4 10 4s10-2 10-4'/>";
                case "printer": return "<path d='M9 12V4h14v8'/><rect x='5' y='12' width='22' height='11' rx='2'/><path d='M9 20h14v8H9z'/><circle cx='23' cy='16' r='1'/>";
                case "ftp": return "<rect x='5' y='5' width='22' height='8' rx='2'/><rect x='5' y='19' width='22' height='8' rx='2'/><path d='M9 9h2m-2 14h2M16 13v6m-4-3h8'/><circle cx='23' cy='9' r='1'/><circle cx='23' cy='23' r='1'/>";
                case "exit": return "<path d='M13 5H6v22h7'/><path d='M18 9l7 7-7 7'/><path d='M9 16h16'/>";
                case "building": return "<path d='M6 28V8l10-4v24'/><path d='M16 10h10v18'/><path d='M10 11h2m-2 5h2m-2 5h2m10-7h2m-2 5h2m-2 5h2'/><path d='M3 28h26'/>";
                case "department": return "<rect x='4' y='6' width='24' height='20' rx='2'/><path d='M4 13h24M12 13v13M20 13v13'/><circle cx='8' cy='9.5' r='1'/><circle cx='16' cy='9.5' r='1'/><circle cx='24' cy='9.5' r='1'/>";
                case "room": return "<path d='M6 28V5h18v23'/><path d='M12 28V10h8v18'/><circle cx='18' cy='19' r='1'/><path d='M3 28h26'/>";
                case "user": return "<circle cx='16' cy='10' r='5'/><path d='M6 28c1-7 5-11 10-11s9 4 10 11'/>";
                case "link": return "<path d='M13 20l-2 2a6 6 0 01-8-8l5-5a6 6 0 018 0'/><path d='M19 12l2-2a6 6 0 018 8l-5 5a6 6 0 01-8 0'/><path d='M11 16h10'/>";
                case "category": return "<rect x='4' y='4' width='10' height='10' rx='2'/><rect x='18' y='4' width='10' height='10' rx='2'/><rect x='4' y='18' width='10' height='10' rx='2'/><rect x='18' y='18' width='10' height='10' rx='2'/>";
                case "vendor": return "<path d='M4 12l3-7h18l3 7'/><path d='M5 12v16h22V12'/><path d='M10 28V18h12v10'/><path d='M4 12h24'/><path d='M8 12c0 3 4 3 4 0 0 3 4 3 4 0 0 3 4 3 4 0 0 3 4 3 4 0'/>";
                case "model": return "<path d='M16 3l12 7-12 7L4 10z'/><path d='M4 10v12l12 7 12-7V10'/><path d='M16 17v12'/>";
                case "status": return "<circle cx='16' cy='16' r='12'/><path d='M10 16l4 4 8-9'/>";
                case "checklist": return "<rect x='7' y='4' width='20' height='24' rx='2'/><path d='M12 10l2 2 4-4m-6 10l2 2 4-4m3-5h3m-3 8h3'/><path d='M7 9H4v18h17'/>";
                case "asset": return "<rect x='4' y='6' width='24' height='18' rx='2'/><path d='M10 28h12M16 24v4'/><path d='M8 10h16v10H8z'/>";
                case "allocate": return "<rect x='3' y='7' width='14' height='12' rx='2'/><path d='M10 19v4m-4 0h8'/><path d='M19 12h10m-4-4l4 4-4 4'/><circle cx='23' cy='23' r='4'/>";
                case "return": return "<rect x='15' y='7' width='14' height='12' rx='2'/><path d='M22 19v4m-4 0h8'/><path d='M13 12H3m4-4l-4 4 4 4'/><circle cx='9' cy='23' r='4'/>";
                case "label": return "<path d='M4 8v16h16l8-8-8-8z'/><circle cx='10' cy='16' r='2'/><path d='M15 12h7m-7 4h5m-5 4h3'/>";
                case "maintenance": return "<path d='M19 5a7 7 0 00-8 9L4 21l7 7 7-7a7 7 0 009-8l-5 5-4-1-1-4z'/><path d='M7 22l3 3'/>";
                case "warning": return "<path d='M16 4L29 27H3z'/><path d='M16 11v8'/><circle cx='16' cy='23' r='1'/>";
                case "report": return "<path d='M7 3h14l5 5v21H7z'/><path d='M21 3v6h6'/><path d='M11 23v-6m5 6V12m5 11v-9'/><path d='M10 26h13'/>";
                case "dashboard": return "<rect x='3' y='3' width='12' height='10' rx='2'/><rect x='17' y='3' width='12' height='16' rx='2'/><rect x='3' y='15' width='12' height='14' rx='2'/><rect x='17' y='21' width='12' height='8' rx='2'/>";
                default: return "<circle cx='16' cy='16' r='12'/><path d='M10 16h12M16 10v12'/>";
            }
        }
    }
}
