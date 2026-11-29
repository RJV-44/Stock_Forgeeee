using System;
using System.Data;
using System.Data.SqlClient;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Shared helper extensions for safe, typed reading from IDataRecord
    /// and parameterized command configuration.
    /// </summary>
    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this IDataRecord record, string columnName)
        {
            if (record == null || string.IsNullOrWhiteSpace(columnName))
                return false;

            for (int i = 0; i < record.FieldCount; i++)
            {
                if (string.Equals(record.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public static int GetInt32Value(this IDataRecord record, string columnName, int defaultValue = 0)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? defaultValue : Convert.ToInt32(record.GetValue(ordinal));
        }

        public static int? GetNullableInt32(this IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? (int?)null : Convert.ToInt32(record.GetValue(ordinal));
        }

        public static decimal GetDecimalValue(this IDataRecord record, string columnName, decimal defaultValue = 0m)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? defaultValue : Convert.ToDecimal(record.GetValue(ordinal));
        }

        public static decimal? GetNullableDecimal(this IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? (decimal?)null : Convert.ToDecimal(record.GetValue(ordinal));
        }

        public static string GetStringValue(this IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? null : record.GetString(ordinal);
        }

        public static bool GetBooleanValue(this IDataRecord record, string columnName, bool defaultValue = false)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? defaultValue : Convert.ToBoolean(record.GetValue(ordinal));
        }

        public static DateTime GetDateTimeValue(this IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? DateTime.MinValue : Convert.ToDateTime(record.GetValue(ordinal));
        }

        public static DateTime? GetNullableDateTime(this IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? (DateTime?)null : Convert.ToDateTime(record.GetValue(ordinal));
        }

        public static string GetOptionalString(this IDataRecord record, string columnName)
        {
            return record.HasColumn(columnName) ? record.GetStringValue(columnName) : null;
        }

        public static int? GetOptionalNullableInt32(this IDataRecord record, string columnName)
        {
            return record.HasColumn(columnName) ? record.GetNullableInt32(columnName) : null;
        }

        public static SqlParameter AddDecimalParameter(
            this SqlCommand command,
            string parameterName,
            decimal value,
            byte precision = 18,
            byte scale = 2)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
            return parameter;
        }

        public static SqlParameter AddNullableDecimalParameter(
            this SqlCommand command,
            string parameterName,
            decimal? value,
            byte precision = 18,
            byte scale = 2)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value.HasValue ? (object)value.Value : DBNull.Value;
            return parameter;
        }

        public static SqlParameter AddNullableStringParameter(
            this SqlCommand command,
            string parameterName,
            int size,
            string value)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.NVarChar, size);
            parameter.Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
            return parameter;
        }

        public static SqlParameter AddNullableIntParameter(
            this SqlCommand command,
            string parameterName,
            int? value)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.Int);
            parameter.Value = value.HasValue ? (object)value.Value : DBNull.Value;
            return parameter;
        }
    }
}
