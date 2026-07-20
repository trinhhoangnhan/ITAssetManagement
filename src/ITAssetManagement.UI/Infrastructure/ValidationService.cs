using System;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;

namespace ITAssetManagement.UI.Infrastructure
{
    /// <summary>
    /// Registers reusable DevExpress validation rules for input controls.
    /// </summary>
    internal static class ValidationService
    {
        /// <summary>
        /// Adds a required-value rule to an editor.
        /// </summary>
        /// <param name="provider">The validation provider.</param>
        /// <param name="editor">The editor to validate.</param>
        /// <param name="fieldCaption">The user-facing field caption.</param>
        public static void Require(
            DXValidationProvider provider,
            BaseEdit editor,
            string fieldCaption)
        {
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider));
            }

            if (editor == null)
            {
                throw new ArgumentNullException(nameof(editor));
            }

            ConditionValidationRule validationRule = new ConditionValidationRule
            {
                ConditionOperator = ConditionOperator.IsNotBlank,
                ErrorText = $"Vui lòng nhập {fieldCaption}.",
                ErrorType = ErrorType.Critical
            };

            provider.SetValidationRule(editor, validationRule);
        }
    }
}
