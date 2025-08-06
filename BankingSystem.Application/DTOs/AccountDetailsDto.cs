using BankingSystem.Application.DTOs;
using System.Text.Json.Serialization;

public class AccountDetailsDto : AccountSummaryDto
{

    [JsonPropertyOrder(99)]
    public List<TransactionDto>? Transactions { get; set; }
}
