namespace com.alipay.ams.api.entities;

public class MeterAlertTriggeredPayload
{
    /// <summary>Identifier of the customer whose usage triggered the alert.</summary>
    public string CustomerId { get; set; }

    /// <summary>Identifier of the meter tracking usage.</summary>
    public string MeterId { get; set; }

    /// <summary>Metered usage reported with the alert.</summary>
    public string Value { get; set; }
}
