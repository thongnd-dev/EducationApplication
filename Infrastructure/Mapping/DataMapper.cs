using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Infrastructure.Mapping
{
    //public static class DataMapper
    //{
    ////    // Cache các hàm Mapping đã được biên dịch để dùng lại

    //    private static readonly ConcurrentDictionary<Type, object> _cache = new ConcurrentDictionary<Type, object>();

    //    public static List<T> MapToList<T>(DataTable dt) where T : new()
    //    {
    //        if (dt == null || dt.Rows.Count == 0) return new List<T>();

    //        // Lấy hoặc tạo hàm Mapper cho kiểu T
    //        var mapper = (Func<DataRow, T>)_cache.GetOrAdd(typeof(T), _ => CreateMapper<T>(dt));

    //        var list = new List<T>(dt.Rows.Count);
    //        foreach (DataRow row in dt.Rows)
    //        {
    //            list.Add(mapper(row));
    //        }
    //        return list;
    //    }
    //    public static T MapTo<T>(DataRow row) where T : new()
    //    {
    //        var mapper = (Func<DataRow, T>)_cache.GetOrAdd(typeof(T), t => CreateMapper<T>(row.Table));
    //        return mapper(row);
    //    }
    //    private static Func<DataRow, T> CreateMapper<T>(DataTable dt) where T : new()
    //    {
    //        var rowParam = Expression.Parameter(typeof(DataRow), "row");
    //        var objVar = Expression.Variable(typeof(T), "obj");
    //        var assignments = new List<Expression>();

    //        assignments.Add(Expression.Assign(objVar, Expression.New(typeof(T))));

    //        foreach (var prop in typeof(T).GetProperties())
    //        {
    //            if (!dt.Columns.Contains(prop.Name)) continue;

    //            // row["PropertyName"]
    //            var indexer = typeof(DataRow).GetProperty("Item", new[] { typeof(string) });
    //            var rowValue = Expression.Property(rowParam, indexer, Expression.Constant(prop.Name));

    //            // Kiểm tra DBNull: row["Prop"] != DBNull.Value
    //            var isDbNull = Expression.Equal(rowValue, Expression.Constant(DBNull.Value));

    //            // Xử lý chuyển đổi kiểu dữ liệu
    //            var targetType = prop.PropertyType;
    //            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

    //            // Convert.ChangeType(rowValue, underlyingType)
    //            var changeType = Expression.Call(typeof(Convert), "ChangeType", null, rowValue, Expression.Constant(underlyingType));
    //            var convertedValue = Expression.Convert(changeType, targetType);

    //            // Gán giá trị: if (row["Prop"] != DBNull.Value) obj.Prop = convertedValue;
    //            var assign = Expression.IfThen(
    //                Expression.Not(isDbNull),
    //                Expression.Assign(Expression.Property(objVar, prop), convertedValue)
    //            );

    //            assignments.Add(assign);
    //        }

    //        assignments.Add(objVar); // Trả về đối tượng

    //        var body = Expression.Block(new[] { objVar }, assignments);
    //        return Expression.Lambda<Func<DataRow, T>>(body, rowParam).Compile();
    //    }
    //}

    public static class DataMapper
    {
        public static T MapTo<T>(DataRow row) where T : new()
        {
            T obj = new T();
            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                if (!row.Table.Columns.Contains(prop.Name) || row[prop.Name] is DBNull)
                    continue;

                try
                {
                    prop.SetValue(obj, Convert.ChangeType(row[prop.Name], prop.PropertyType));
                }
                catch
                {
                    // Trường hợp DateTime?, int?, decimal?
                    if (Nullable.GetUnderlyingType(prop.PropertyType) != null)
                    {
                        prop.SetValue(obj, Convert.ChangeType(row[prop.Name],
                            Nullable.GetUnderlyingType(prop.PropertyType)));
                    }
                }
            }
            return obj;
        }

        public static List<T> MapToList<T>(DataTable dt) where T : new()
        {
            return dt.AsEnumerable().Select(row => MapTo<T>(row)).ToList();
        }
    }

}
