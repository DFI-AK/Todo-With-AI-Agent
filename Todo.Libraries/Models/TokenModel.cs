namespace Todo.Libraries.Models
{
    public record TokenModel
    {
        public string? SecretKey { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public int DurationInMinutes { get; set; }
        public string? Authority { get; set; }
    }
}
