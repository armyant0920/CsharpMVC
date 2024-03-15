using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Csharp_MVC_WebSite.Models
{
    public class BaseModel
    {

        public virtual void SetValueFromDataRow<T>(T obj,DataRow dr) where T : BaseModel
        {
            foreach (DataColumn col in dr.Table.Columns)
            {
                try
                {
                    object o = dr[col];

                    if (o.GetType() == typeof(DBNull))
                    {
                        continue;
                    }

                    PropertyInfo info = obj.GetType().GetProperty(col.ColumnName.ToLower());
                    if (info != null)
                    {
                        info.SetValue(obj, o, null);
                    }
                    
                }
                catch (Exception e)
                {

                    Console.WriteLine("exception:\n{0}\n{1}", e.Message, e.StackTrace);
                }
            }


            /*
             注意,只有public 欄位可以使用proerty,否則會撈不到
             */
            //var properties = obj.GetType().GetProperties();
            //var fields = obj.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            //foreach (var field in fields)
            //{
            //    var fieldName=field.Name;
            //    var property = typeof(T).GetProperty(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);


            //    if (property!=null &&  dr.Table.Columns.Contains(field.Name))
            //    {
            //        var value = dr[field.Name];
            //        if (value != DBNull.Value)
            //        {
            //            field.SetValue(this, value);
            //        }
            //    }
            //}

        }
    }
}