namespace ServiceTopUps.WebApi.Models
{
    public class ValidationError
    {
        public string Message { set; get; }
        public IDictionary<string, IEnumerable<string>> Errors { get; set; }
    }
}
