namespace com.alipay.ams.api.entities;

public class MeterAlertTriggered
{
    /// <summary>Identifier of this alert occurrence.</summary>
    public string TriggerEventId { get; set; }

    /// <summary>Identifier of the meter alert.</summary>
    public string AlertId { get; set; }

    /// <summary>Title of the meter alert.</summary>
    public string Title { get; set; }

    /// <summary>Threshold configured for the meter alert.</summary>
    public long Threshold { get; set; }

    /// <summary>ISO 8601 time when the alert triggered.</summary>
    public string TriggerTime { get; set; }

    /// <summary>Customer and meter usage associated with this occurrence.</summary>
    public MeterAlertTriggeredPayload Payload { get; set; }
}
