namespace Cartora.Contracts.Reviews;

public record AddReviewRequest(
    int Rating, 
    string? Comment
    );
