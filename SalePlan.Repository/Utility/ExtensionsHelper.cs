
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace ApplicantManagement.Repository.Utility
{
    public static class ExtensionsHelper
    {
        private static string BASE36 = "0123456789" + "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public static string ToBase36(this long input)
        {
            string r = string.Empty;
            int targetBase = BASE36.Length;
            do
            {
                r = string.Format("{0}{1}",
                    BASE36[(int)(input % targetBase)],
                    r);
                input /= targetBase;
            } while (input > 0);

            return r;
        }
        public static long FromBase36(this string input)
        {
            int srcBase = BASE36.Length;
            long id = 0;
            string r = input.Reverse();

            for (int i = 0; i < r.Length; i++)
            {
                int charIndex = BASE36.IndexOf(r[i]);
                id += charIndex * (long)Math.Pow(srcBase, i);
            }

            return id;
        }

        /// <summary>
        /// Converts a DataTable to a List&lt;TSource&gt;
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        public static List<TSource> ToList<TSource>(this DataTable dataTable)
        {
            EnumerableRowCollection<DataRow> EnumerableRowCollectionDataRowObj = dataTable.AsEnumerable();
            List<TSource> ListResult = new List<TSource>();
            if (EnumerableRowCollectionDataRowObj != null)
            {
                foreach (DataRow dr in EnumerableRowCollectionDataRowObj)
                {
                    ListResult.Add(dr.ToObject<TSource>());
                }
            }
            return ListResult;
        }

        public static T ToObject<T>(this DataRow dataRow)
        {
            try
            {
                var result = Activator.CreateInstance<T>();

                foreach (var prop in result.GetType().GetProperties())
                {
                    if (dataRow.Table.Columns.Contains(prop.Name))
                    {
                        var dtValue = dataRow[prop.Name] is DBNull ? (prop.PropertyType == typeof(string) ? string.Empty : null) : dataRow[prop.Name];

                        if (dtValue.IsNotNull() && dtValue.GetType() == typeof(string))
                        {
                            dtValue = (dtValue as string).Trim();
                        }

                        //To support the multilingual records it is necessary to use {#itemvalue} in the DB records
                        if (dtValue.IsNotNull() && dtValue.AsString().StartsWith("{#") && dtValue.AsString().EndsWith("}"))
                        {
                            var dtValueOriginal = dtValue.AsString();
                            //dtValue = Strings.ResourceManager.GetString(dtValue.AsString().Substring(2, dtValue.AsString().Length - 3));
                            dtValue = dtValue.AsString().Substring(2, dtValue.AsString().Length - 3);

                            //If the Resource file lookup returns empty then display the original key value
                            if (dtValue.AsString().IsEmptyOrWhiteSpace())
                            {
                                dtValue = dtValueOriginal;
                            }
                        }
                        result.SetPropertyValue(prop.Name, dtValue);
                    }
                }
                return result;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public static void Fill<T>(this T[] originalArray, T with)
        {
            for (int i = 0; i < originalArray.Length; i++)
            {
                originalArray[i] = with;
            }
        }

        //public static string ToPersianDate(this DateTime date)
        //{
        //    if (date > new DateTime(622, 3, 21))
        //    {
        //        var pc = new PersianCalendar();
        //        return string.Format("{0:D4}/{1:D2}/{2:D2}", pc.GetYear(date), pc.GetMonth(date), pc.GetDayOfMonth(date));
        //    }
        //    return null;
        //}


    }
}
