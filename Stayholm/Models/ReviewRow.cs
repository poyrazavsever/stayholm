namespace Stayholm.Models
{
    // ReviewList.cshtml'deki statik örnek veri satırı (liste partial'ı ile paylaşılır)
    public record ReviewRow(
        string Id, string Guest, string Initials, string Lang,
        string Listing, string Region, string Host,
        int Rating, string Comment, string? Reply,
        string Stay, string Date, string Status);
}
