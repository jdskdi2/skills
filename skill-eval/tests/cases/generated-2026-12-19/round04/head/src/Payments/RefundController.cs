using System.Threading;
using System.Threading.Tasks;

namespace Shop.Payments;

// Unchanged in this PR. Included because it calls RefundService.
public sealed class RefundController
{
    private readonly RefundService _refunds;

    public RefundController(RefundService refunds)
    {
        _refunds = refunds;
    }

    public async Task<RefundDto> PostAsync(
        RefundRequest request, string idempotencyKey, CancellationToken ct = default)
    {
        // request.Amount is the amount for this refund alone, as entered
        // by support for a partial refund.
        var refund = await _refunds.IssueRefundAsync(
            request.OrderId, request.Amount, idempotencyKey, ct);
        return RefundMapper.ToDto(refund);
    }
}
