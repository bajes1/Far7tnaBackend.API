namespace Far7tnaBackend.Domain.Entities;

public sealed class InvoiceLine
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid InvoiceId { get; private set; }
    public string Description { get; private set; } = default!;
    public decimal Amount { get; private set; }

    private InvoiceLine() { }
    public InvoiceLine(Guid invoiceId, string description, decimal amount)
    {
        InvoiceId = invoiceId;
        Description = description;
        Amount = amount;
    }
}
