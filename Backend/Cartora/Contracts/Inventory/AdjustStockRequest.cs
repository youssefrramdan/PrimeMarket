namespace Cartora.Contracts.Inventory
{
    public record AdjustStockRequest(
        int QuantityChange
    );
}
