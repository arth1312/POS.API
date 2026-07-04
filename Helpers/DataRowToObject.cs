using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace POS.Helpers
{
    public class DataRowToObject
    {
        public static void SetItemFromRow<T>(T item, DataRow row)
            where T : new()
        {
            if (item == null) return;
            foreach (DataColumn column in row.Table.Columns)
            {
                string colName = column.ColumnName;
                PropertyInfo? property = item.GetType().GetProperty(colName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                
                // Try removing underscores if not found
                if (property == null && colName.Contains("_"))
                {
                    string cleanName = colName.Replace("_", "");
                    property = item.GetType().GetProperty(cleanName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                }

                if (property != null && row[column] != DBNull.Value)
                {
                    try {
                        property.SetValue(item, row[column]);
                    } catch { /* Ignore type mismatches for now */ }
                }
            }
        }

        public static T CreateItemFromRow<T>(DataRow row)
            where T : new()
        {
            T item = new T();
            SetItemFromRow(item, row);
            return item;
        }

        public static List<T> CreateListFromTable<T>(DataTable table)
            where T : new()
        {
            List<T> list = new List<T>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(CreateItemFromRow<T>(row));
            }
            return list;
        }
    }
}
