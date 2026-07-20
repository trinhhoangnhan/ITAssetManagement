using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace ITAssetManagement.UI.Infrastructure
{
    /// <summary>
    /// Applies the shared Windows 11-inspired visual language to DevExpress controls.
    /// </summary>
    internal static class ModernUiService
    {
        private const int DefaultControlHeight = 32;
        private static readonly Font _defaultFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static readonly Font _emphasisFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        /// <summary>
        /// Applies modern styling recursively to a control tree.
        /// </summary>
        /// <param name="root">The root control to style.</param>
        public static void Apply(Control root)
        {
            if (root == null)
            {
                throw new ArgumentNullException(nameof(root));
            }

            ApplyControl(root);
            foreach (Control child in root.Controls)
            {
                Apply(child);
            }
        }

        /// <summary>
        /// Applies the standard grid behavior used by all list screens.
        /// </summary>
        /// <param name="gridView">The grid view to configure.</param>
        public static void ConfigureGrid(GridView gridView)
        {
            if (gridView == null)
            {
                throw new ArgumentNullException(nameof(gridView));
            }

            gridView.BeginUpdate();
            try
            {
                gridView.OptionsBehavior.AutoPopulateColumns = false;
                gridView.OptionsFind.AlwaysVisible = true;
                gridView.OptionsFind.ShowClearButton = true;
                gridView.OptionsFind.ShowFindButton = false;
                gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
                gridView.OptionsView.ColumnAutoWidth = false;
                gridView.OptionsView.EnableAppearanceEvenRow = true;
                gridView.OptionsView.ShowAutoFilterRow = true;
                gridView.OptionsView.ShowGroupPanel = false;
                gridView.FocusRectStyle = DrawFocusRectStyle.RowFocus;
                gridView.RowHeight = 30;
                gridView.ColumnPanelRowHeight = 34;
                gridView.Appearance.Row.Font = _defaultFont;
                gridView.Appearance.HeaderPanel.Font = _emphasisFont;
                gridView.Appearance.FilterPanel.Font = _defaultFont;
                gridView.Appearance.Empty.Font = _defaultFont;
            }
            finally
            {
                gridView.EndUpdate();
            }
        }

        private static void ApplyControl(Control control)
        {
            control.Font = _defaultFont;

            if (control is BaseEdit baseEdit)
            {
                baseEdit.Properties.Appearance.Font = _defaultFont;
                baseEdit.Properties.Appearance.Options.UseFont = true;
                baseEdit.MinimumSize = new Size(0, DefaultControlHeight);
                return;
            }

            if (control is SimpleButton button)
            {
                button.Appearance.Font = _emphasisFont;
                button.Appearance.Options.UseFont = true;
                button.MinimumSize = new Size(104, 38);
                return;
            }

            if (control is LabelControl label)
            {
                label.Appearance.Font = _defaultFont;
                label.Appearance.Options.UseFont = true;
                return;
            }

            if (control is GroupControl group)
            {
                group.AppearanceCaption.Font = _emphasisFont;
                group.AppearanceCaption.Options.UseFont = true;
                return;
            }

            if (control is GridControl gridControl)
            {
                foreach (BaseView view in gridControl.ViewCollection)
                {
                    if (view is GridView gridView)
                    {
                        ConfigureGrid(gridView);
                    }
                }
            }
        }
    }
}
