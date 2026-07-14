using Cartora.Contracts.Reviews;

namespace Cartora.Services;

public interface IReviewService
{
    Task<Result> AddReviewAsync(int productId, string userId, AddReviewRequest request, CancellationToken ct = default);
}
