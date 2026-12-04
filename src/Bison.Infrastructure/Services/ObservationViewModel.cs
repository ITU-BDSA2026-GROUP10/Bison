namespace Bison.Infrastructure.ViewModel;

public record ObservationViewModel (
    string Author, 
    string Message, 
    string Timestamp, 
    int? PostId, 
    Type? type, 
    string? License, 
    string? taxon
);