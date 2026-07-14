using System.Text.Json.Serialization;

namespace Cartora.Abstraction.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped, 
    Delivered,
    Cancelled
}
