using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// An asset or one of its network-specific entries.
/// </summary>
public sealed class HotcoinCurrency
{
    /// <summary>
    /// [<c>currency</c>] Currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>chain</c>] Chain.
    /// </summary>
    [JsonPropertyName("chain")]
    public string? Chain { get; set; }

    /// <summary>
    /// [<c>withdrawEnable</c>] Withdraw enabled.
    /// </summary>
    [JsonPropertyName("withdrawEnable")]
    public bool WithdrawEnabled { get; set; }

    /// <summary>
    /// [<c>depositEnable</c>] Deposit enabled.
    /// </summary>
    [JsonPropertyName("depositEnable")]
    public bool DepositEnabled { get; set; }

    /// <summary>
    /// [<c>depositMin</c>] Minimum deposit.
    /// </summary>
    [JsonPropertyName("depositMin")]
    public decimal? MinimumDeposit { get; set; }

    /// <summary>
    /// [<c>needTag</c>] Requires tag.
    /// </summary>
    [JsonPropertyName("needTag")]
    public bool RequiresTag { get; set; }

    /// <summary>
    /// [<c>nameEn</c>] English name.
    /// </summary>
    [JsonPropertyName("nameEn")]
    public string? EnglishName { get; set; }

    /// <summary>
    /// [<c>nameZh</c>] Chinese name.
    /// </summary>
    [JsonPropertyName("nameZh")]
    public string? ChineseName { get; set; }

    /// <summary>
    /// [<c>logo</c>] Logo.
    /// </summary>
    [JsonPropertyName("logo")]
    public string? Logo { get; set; }

    /// <summary>
    /// [<c>withdrawPrecision</c>] Withdraw precision.
    /// </summary>
    [JsonPropertyName("withdrawPrecision")]
    public int WithdrawPrecision { get; set; }

    /// <summary>
    /// [<c>network</c>] Network.
    /// </summary>
    [JsonPropertyName("network")]
    public string? Network { get; set; }

    /// <summary>
    /// [<c>withdrawMin</c>] Minimum withdrawal.
    /// </summary>
    [JsonPropertyName("withdrawMin")]
    public decimal? MinimumWithdrawal { get; set; }

    /// <summary>
    /// [<c>feePercentage</c>] Is percentage fee.
    /// </summary>
    [JsonPropertyName("feePercentage")]
    public bool? IsPercentageFee { get; set; }

    /// <summary>
    /// [<c>withdrawFee</c>] Withdrawal fee.
    /// </summary>
    [JsonPropertyName("withdrawFee")]
    public decimal? WithdrawalFee { get; set; }

    /// <summary>
    /// [<c>confirmations</c>] Confirmations.
    /// </summary>
    [JsonPropertyName("confirmations")]
    public int Confirmations { get; set; }

    /// <summary>
    /// [<c>arrivalTime</c>] Arrival minutes.
    /// </summary>
    [JsonPropertyName("arrivalTime")]
    public int ArrivalMinutes { get; set; }

    /// <summary>
    /// [<c>networkList</c>] Networks.
    /// </summary>
    [JsonPropertyName("networkList")]
    public HotcoinCurrency[]? Networks { get; set; }
}
