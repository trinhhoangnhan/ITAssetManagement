using System;
using System.Data;
using DevExpress.XtraEditors;

namespace ITAssetManagement.UI.Helpers
{
    internal static class UiHelper
    {
        public static void ShowError(Exception ex)
        {
            XtraMessageBox.Show(ex.GetBaseException().Message, "Lỗi", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
        }
        public static void ShowInfo(string text)
        {
            XtraMessageBox.Show(text, "Thông báo", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }
        public static bool Confirm(string text)
        {
            return XtraMessageBox.Show(text, "Xác nhận", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes;
        }
        public static int? NullableInt(object value) => value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)) ? (int?)null : Convert.ToInt32(value);
        public static long? NullableLong(object value) => value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)) ? (long?)null : Convert.ToInt64(value);
        public static short? NullableShort(object value) => value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)) ? (short?)null : Convert.ToInt16(value);
        public static decimal? NullableDecimal(object value) => value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)) ? (decimal?)null : Convert.ToDecimal(value);
        public static DateTime? NullableDate(object value) => value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)) ? (DateTime?)null : Convert.ToDateTime(value);
        public static bool Bool(DataRow row, string column, bool defaultValue = false) => !row.Table.Columns.Contains(column) || row[column] == DBNull.Value ? defaultValue : Convert.ToBoolean(row[column]);
        public static string Text(DataRow row, string column) => !row.Table.Columns.Contains(column) || row[column] == DBNull.Value ? string.Empty : Convert.ToString(row[column]);
        public static object DbValue(DataRow row, string column) => !row.Table.Columns.Contains(column) || row[column] == DBNull.Value ? null : row[column];
        public static DataRow CurrentRow(DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            return view.GetFocusedDataRow();
        }
        public static void BindLookup(LookUpEdit edit, DataTable table, string valueMember, string displayMember)
        {
            edit.Properties.DataSource = table;
            edit.Properties.ValueMember = valueMember;
            edit.Properties.DisplayMember = displayMember;
            edit.Properties.NullText = "-- Chọn --";
            edit.Properties.PopulateColumns();
            foreach (DevExpress.XtraEditors.Controls.LookUpColumnInfo col in edit.Properties.Columns)
            {
                col.Visible = col.FieldName == displayMember;
            }
        }

        public static void BindSearchLookup(SearchLookUpEdit edit, DataTable table, string valueMember, string displayMember, string nullText = "-- Chọn --")
        {
            edit.Properties.DataSource = table;
            edit.Properties.ValueMember = valueMember;
            edit.Properties.DisplayMember = displayMember;
            edit.Properties.NullText = nullText;
            if (edit.Properties.PopupView != null)
            {
                edit.Properties.PopupView.OptionsBehavior.Editable = false;
                //edit.Properties.PopupView.OptionsSelection.EnableAppearanceFocusedCell = false;
                //edit.Properties.PopupView.OptionsView.ShowAutoFilterRow = true;
                //edit.Properties.PopupView.OptionsView.ShowGroupPanel = false;
            }
        }
    }
}
