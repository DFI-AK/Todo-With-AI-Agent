using System.Text.Json.Serialization;

namespace Todo.Libraries.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter<Priority>))]
    public enum Priority
    {
        Low, Medium, High
    }
}
