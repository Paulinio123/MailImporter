using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Glyder.Common.Extensions
{
    public static class DataTableExtensions
    {
        /// <summary>
        /// Converts a List<T> into a DataTable
        /// See https://stackoverflow.com/questions/11981282/convert-json-to-datatable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new();
            for (int i = 0; i < properties.Count; i++)
            {
                PropertyDescriptor property = properties[i];
                table.Columns.Add(property.Name, property.PropertyType);
            }
            object[] values = new object[properties.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = properties[i].GetValue(item);
                }
                table.Rows.Add(values);
            }
            return table;
        }

        /// <summary>
        /// Changes a column name in a datatable. If this failes then the datatable is returned without changes.
        /// </summary>
        /// <param name="table"></param>
        /// <param name="OldName"></param>
        /// <param name="NewName"></param>
        /// <param name="CaseSensitive"></param>
        /// <returns></returns>
        public static DataTable RenameColumn(this DataTable table, string OldName, string NewName, bool CaseSensitive = false)
        {
            try
            {
                StringComparison stringComparison = (CaseSensitive) ? StringComparison.CurrentCulture : StringComparison.InvariantCultureIgnoreCase;

                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (table.Columns[i].ColumnName.Equals(OldName, stringComparison))
                    {
                        table.Columns[i].ColumnName = NewName;
                    }
                }
            }
#pragma warning disable CS0168
            catch (Exception ex)
            {
                // Do nothing... the table will be returned unchanged
            }
#pragma warning restore CS0168
            return table;
        }

        public static DataTable Sort(this DataTable dataTable, string sortInfo)
        {
            // Sort and bind
            DataView dataView = new DataView();
            dataView = dataTable.DefaultView;
            dataView.Sort = " " + sortInfo.Trim();
            return dataView.ToTable();
        }

#if WINDOWS
        public static void ToClipboard(this DataTable Table, bool AddHeader)
        {
            string clipText = String.Empty;
            string clipRow = String.Empty;

            // Header row
            if (AddHeader)
            {
                foreach (DataColumn col in Table.Columns)
                {
                    if (!string.IsNullOrEmpty(clipRow))
                    {
                        clipRow += "\t";
                    }

                    clipRow += col.ColumnName;
                }

                clipText += clipRow + Environment.NewLine;
            }

            // Data rows
            foreach (DataRow row in Table.Rows)
            {
                clipRow = String.Empty;

                foreach (DataColumn col in Table.Columns)
                {
                    if (!string.IsNullOrEmpty(clipRow))
                    {
                        clipRow += "\t";
                    }

                    clipRow += row[col.ColumnName];
                }

                clipText += clipRow + Environment.NewLine;
            }

            System.Windows.Forms.Clipboard.SetText(clipText);
        }
#endif
    }
}
