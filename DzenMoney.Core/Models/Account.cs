namespace DzenMoney.Core.Models;

public record Account(
    string Id,
    string Title,
    decimal Balance,
    string Currency,
    string Type
);

