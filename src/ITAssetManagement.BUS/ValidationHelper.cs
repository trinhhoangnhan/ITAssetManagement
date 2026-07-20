using System;
using System.Text.RegularExpressions;

namespace ITAssetManagement.BUS
{
    internal static class ValidationHelper
    {
        public static string Required(string value, string field)
        {
            value = (value ?? string.Empty).Trim();
            if (value.Length == 0)
            {
                throw new ArgumentException(field + " không được để trống.");
            }

            return value;
        }

        public static string Code(string value, string field)
        {
            value = Required(value, field).ToUpperInvariant();
            if (!Regex.IsMatch(value, "^[A-Z0-9_.-]+$"))
            {
                throw new ArgumentException(field + " chỉ được gồm chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch ngang.");
            }

            return value;
        }

        public static string NullIfWhiteSpace(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
