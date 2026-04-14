using System;
using Microsoft.Data.SqlClient;

namespace Glyder.Common.Extensions
{
    public static class NullableSQLParameterExtensions
    {
        public static SqlParameterCollection AddNullableValue(this SqlParameterCollection parameters, string name, string value)
        {
            // If there is no name simply return
            if (string.IsNullOrEmpty(name)) return parameters;

            // Check the name and correct it if needed
            if (!name.StartsWith('@')) name = "@" + name;

            // Add the parameter
            if (!string.IsNullOrEmpty(value))
            {
                parameters.AddWithValue(name, value);
            }
            else
            {
                parameters.AddWithValue(name, DBNull.Value);
            }

            return parameters;
        }
    }
}
