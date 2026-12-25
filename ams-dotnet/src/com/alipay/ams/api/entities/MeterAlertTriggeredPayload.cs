namespace com.alipay.ams.api.entities;

public class MeterAlertTriggeredPayload
{
    /// <summary>Identifier of the customer associated with the alert.</summary>
    public string CustomerId { get; set; }

    /// <summary>Identifier of the meter associated with the alert.</summary>
    public string MeterId { get; set; }

    /// <summary>Meter value reported for the trigger event.</summary>
    public string Value { get; set; }
}
