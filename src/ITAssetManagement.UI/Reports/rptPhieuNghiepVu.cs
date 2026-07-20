using System;
using System.Data;
using DevExpress.XtraReports.UI;
namespace ITAssetManagement.UI.Reports { public partial class rptPhieuNghiepVu : XtraReport { public rptPhieuNghiepVu() { InitializeComponent(); } public void BindData(DataSet ds, string title) { lblTitle.Text = title; if (ds == null || ds.Tables.Count == 0) { return; } DataRow r = ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null; if (r != null) { lblInfo.Text = string.Join("\r\n", Array.ConvertAll(r.ItemArray, x => Convert.ToString(x))); } if (ds.Tables.Count > 1) { DataSource = ds.Tables[1]; } } } }
