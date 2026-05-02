namespace ServiceTopUps.Core.Application.Extensions
{
    public static class ObjectExtensions
    {
        public static bool IsNotNull(this object value)
        {
            return value != null;
        }
    }
}
