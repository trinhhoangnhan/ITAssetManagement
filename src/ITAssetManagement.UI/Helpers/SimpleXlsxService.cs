using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace ITAssetManagement.UI.Helpers
{
    public static class SimpleXlsxService
    {
        private static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        public static void WriteTemplate(string path, CatalogTemplateDefinition definition)
        {
            DataTable data = new DataTable("Data"); foreach (var f in definition.Fields)
            {
                data.Columns.Add(f.Name, typeof(string));
            }

            WriteWorkbook(path, new[] { new SheetData("Data", data, true), new SheetData("HuongDan", InstructionTable(definition), false) }, definition.Title + " - File mẫu import");
        }
        public static void WriteData(string path, string title, DataTable data) => WriteWorkbook(path, new[] { new SheetData("Data", data, false) }, title);
        public static DataTable ReadData(string path)
        {
            using (var zip = ZipFile.OpenRead(path))
            {
                List<string> shared = ReadShared(zip); string sheetPath = FirstSheetPath(zip); var e = zip.GetEntry(sheetPath); if (e == null)
                {
                    throw new InvalidDataException("Không tìm thấy worksheet đầu tiên.");
                }

                XDocument doc; using (var s = e.Open())
                {
                    doc = XDocument.Load(s);
                }

                var rows = doc.Descendants(Ns + "row").ToList(); if (rows.Count == 0)
                {
                    return new DataTable();
                }

                var headers = ReadRow(rows[0], shared); DataTable table = new DataTable("Data"); foreach (string h0 in headers) { string h = string.IsNullOrWhiteSpace(h0) ? "Column" + (table.Columns.Count + 1) : h0.Trim(); if (table.Columns.Contains(h)) { h += "_" + (table.Columns.Count + 1); } table.Columns.Add(h, typeof(string)); }
                foreach (var row in rows.Skip(1)) { var vals = ReadRow(row, shared); if (vals.All(string.IsNullOrWhiteSpace)) { continue; } var dr = table.NewRow(); for (int i = 0; i < table.Columns.Count && i < vals.Count; i++) { dr[i] = vals[i] ?? ""; } table.Rows.Add(dr); }
                return table;
            }
        }
        private static DataTable InstructionTable(CatalogTemplateDefinition d) { DataTable t = new DataTable(); t.Columns.Add("TenCot"); t.Columns.Add("TenHienThi"); t.Columns.Add("BatBuoc"); t.Columns.Add("KieuDuLieu"); t.Columns.Add("HuongDan"); t.Columns.Add("ViDu"); foreach (var f in d.Fields) { t.Rows.Add(f.Name, f.Caption, f.Required ? "Có" : "Không", f.DataType, f.Instruction, f.Example); } return t; }
        private sealed class SheetData { public SheetData(string n, DataTable t, bool empty) { Name = n; Table = t; EmptyData = empty; } public string Name; public DataTable Table; public bool EmptyData; }
        private static void WriteWorkbook(string path, IEnumerable<SheetData> sheets, string title)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
            {
                var list = sheets.ToList(); Add(zip, "[Content_Types].xml", ContentTypes(list.Count)); Add(zip, "_rels/.rels", RootRels()); Add(zip, "docProps/core.xml", Core(title)); Add(zip, "docProps/app.xml", App()); Add(zip, "xl/workbook.xml", WorkbookXml(list)); Add(zip, "xl/_rels/workbook.xml.rels", WorkbookRels(list.Count)); Add(zip, "xl/styles.xml", Styles());
                for (int i = 0; i < list.Count; i++)
                {
                    Add(zip, "xl/worksheets/sheet" + (i + 1) + ".xml", SheetXml(list[i]));
                }
            }
        }
        private static string SheetXml(SheetData sheet)
        {
            StringBuilder b = new StringBuilder(); b.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"").Append(Ns).Append("\"><sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><cols>");
            for (int c = 0; c < sheet.Table.Columns.Count; c++) { double w = Math.Min(40, Math.Max(12, sheet.Table.Columns[c].ColumnName.Length + 4)); b.Append("<col min=\"").Append(c + 1).Append("\" max=\"").Append(c + 1).Append("\" width=\"").Append(w.ToString(CultureInfo.InvariantCulture)).Append("\" customWidth=\"1\"/>"); }
            b.Append("</cols><sheetData>");
            b.Append(RowXml(1, sheet.Table.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray(), 1));
            if (!sheet.EmptyData)
            {
                int r = 2; foreach (DataRow row in sheet.Table.Rows)
                {
                    b.Append(RowXml(r++, row.ItemArray.Select(FormatValue).ToArray(), 0));
                }
            }
            b.Append("</sheetData><autoFilter ref=\"A1:").Append(ColumnName(Math.Max(1, sheet.Table.Columns.Count))).Append("1\"/></worksheet>"); return b.ToString();
        }
        private static string RowXml(int row, string[] values, int style) { StringBuilder b = new StringBuilder("<row r=\"").Append(row).Append("\">"); for (int i = 0; i < values.Length; i++) { string cell = ColumnName(i + 1) + row; b.Append("<c r=\"").Append(cell).Append("\" t=\"inlineStr\" s=\"").Append(style).Append("\"><is><t xml:space=\"preserve\">").Append(Escape(values[i] ?? "")).Append("</t></is></c>"); } return b.Append("</row>").ToString(); }
        private static string FormatValue(object v) { if (v == null || v == DBNull.Value) { return ""; } if (v is DateTime) { return ((DateTime)v).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); } if (v is bool) { return (bool)v ? "1" : "0"; } return Convert.ToString(v, CultureInfo.CurrentCulture); }
        private static List<string> ReadRow(XElement row, List<string> shared) { var result = new List<string>(); int current = 0; foreach (var c in row.Elements(Ns + "c")) { string reference = (string)c.Attribute("r") ?? ""; int index = ColumnIndex(reference); while (current < index) { result.Add(""); current++; } string type = (string)c.Attribute("t"); string value = ""; if (type == "inlineStr") { value = string.Concat(c.Descendants(Ns + "t").Select(x => (string)x)); } else { value = (string)c.Element(Ns + "v") ?? ""; if (type == "s" && int.TryParse(value, out int si) && si >= 0 && si < shared.Count) { value = shared[si]; } } result.Add(value); current++; } return result; }
        private static List<string> ReadShared(ZipArchive zip) { var e = zip.GetEntry("xl/sharedStrings.xml"); if (e == null) { return new List<string>(); } using (var s = e.Open()) { var d = XDocument.Load(s); return d.Descendants(Ns + "si").Select(x => string.Concat(x.Descendants(Ns + "t").Select(t => (string)t))).ToList(); } }
        private static string FirstSheetPath(ZipArchive zip) { var wb = zip.GetEntry("xl/workbook.xml"); var rel = zip.GetEntry("xl/_rels/workbook.xml.rels"); if (wb == null || rel == null) { return "xl/worksheets/sheet1.xml"; } XDocument wd, rd; using (var s = wb.Open()) { wd = XDocument.Load(s); } using (var s = rel.Open()) { rd = XDocument.Load(s); } string id = (string)wd.Descendants(Ns + "sheet").First().Attribute(Rel + "id"); XNamespace pr = "http://schemas.openxmlformats.org/package/2006/relationships"; string target = (string)rd.Descendants(pr + "Relationship").First(x => (string)x.Attribute("Id") == id).Attribute("Target"); return target.StartsWith("/") ? target.TrimStart('/') : ("xl/" + target.Replace("../", "")); }
        private static int ColumnIndex(string r) { int x = 0; foreach (char ch in r) { if (!char.IsLetter(ch)) { break; } x = x * 26 + (char.ToUpperInvariant(ch) - 'A' + 1); } return Math.Max(0, x - 1); }
        private static string ColumnName(int n) { StringBuilder s = new StringBuilder(); while (n > 0) { n--; s.Insert(0, (char)('A' + n % 26)); n /= 26; } return s.ToString(); }
        private static void Add(ZipArchive z, string p, string text)
        {
            var e = z.CreateEntry(p, CompressionLevel.Optimal); using (var w = new StreamWriter(e.Open(), new UTF8Encoding(false)))
            {
                w.Write(text);
            }
        }
        private static string Escape(string s) => System.Security.SecurityElement.Escape(s) ?? "";
        private static string ContentTypes(int count) { StringBuilder b = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"); for (int i = 1; i <= count; i++) { b.Append("<Override PartName=\"/xl/worksheets/sheet").Append(i).Append(".xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"); } return b.Append("<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\"/><Override PartName=\"/docProps/app.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.extended-properties+xml\"/></Types>").ToString(); }
        private static string RootRels() => "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties\" Target=\"docProps/core.xml\"/><Relationship Id=\"rId3\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties\" Target=\"docProps/app.xml\"/></Relationships>";
        private static string WorkbookXml(List<SheetData> s) { StringBuilder b = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><workbook xmlns=\"").Append(Ns).Append("\" xmlns:r=\"").Append(Rel).Append("\"><sheets>"); for (int i = 0; i < s.Count; i++) { b.Append("<sheet name=\"").Append(Escape(s[i].Name)).Append("\" sheetId=\"").Append(i + 1).Append("\" r:id=\"rId").Append(i + 1).Append("\"/>"); } return b.Append("</sheets></workbook>").ToString(); }
        private static string WorkbookRels(int count) { StringBuilder b = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"); for (int i = 1; i <= count; i++) { b.Append("<Relationship Id=\"rId").Append(i).Append("\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet").Append(i).Append(".xml\"/>"); } return b.Append("<Relationship Id=\"rId").Append(count + 1).Append("\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>").ToString(); }
        private static string Styles() => "<?xml version=\"1.0\" encoding=\"UTF-8\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><color rgb=\"FFFFFFFF\"/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts><fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1F4E78\"/><bgColor indexed=\"64\"/></patternFill></fill></fills><borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders><cellStyleXfs count=\"1\"><xf/></cellStyleXfs><cellXfs count=\"2\"><xf xfId=\"0\"/><xf xfId=\"0\" fontId=\"1\" fillId=\"2\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\"/></xf></cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>";
        private static string Core(string t) => "<?xml version=\"1.0\" encoding=\"UTF-8\"?><cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\"><dc:title>" + Escape(t) + "</dc:title><dc:creator>IT Asset Management</dc:creator></cp:coreProperties>"; private static string App() => "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Properties xmlns=\"http://schemas.openxmlformats.org/officeDocument/2006/extended-properties\"><Application>IT Asset Management</Application></Properties>";
    }
}
