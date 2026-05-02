using System;
using System.Web;

namespace ServiceTopUps.Core.Extensions
{
    public static class HttpExtensions
    {
        public static Uri AddQuery(this Uri uri, string name, string value)
        {
            var httpValueCollection = HttpUtility.ParseQueryString(uri.Query);

            httpValueCollection.Remove(name);
            httpValueCollection.Add(name, value);

            var ub = new UriBuilder(uri);
            ub.Query = httpValueCollection.ToString();

            return ub.Uri;
        }

        public static Uri AddQuery<T>(this Uri uri, T entity) where T : class
        {
            foreach (var property in entity.GetType().GetProperties())
            {
                if (property.GetValue(entity) != null)
                    uri = uri.AddQuery(property.Name, property.GetValue(entity).ToString().Trim());
            }

            return uri;
        }
    }
}
