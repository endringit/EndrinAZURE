namespace BesoksApi.Models
{
    public record Visitor(int Id, string Name, string Email, string Company);
    public record Visit(int Id, int VisitorId, string HostEmail, string Purpose, DateTime CheckInUtc, DateTime? CheckOutUtc);
}
