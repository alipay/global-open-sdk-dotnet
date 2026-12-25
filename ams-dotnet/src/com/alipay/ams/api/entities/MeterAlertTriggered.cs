namespace com.alipay.ams.api.entities;

public class MeterAlertTriggered
{
    /// <summary>Identifier of the trigger event.</summary>
    public string TriggerEventId { get; set; }

    /// <summary>Identifier of the meter alert.</summary>
    public string AlertId { get; set; }

    /// <summary>Title of the meter alert.</summary>
    public string Title { get; set; }

    /// <summary>Threshold configured for the meter alert.</summary>
    public long Threshold { get; set; }

    /// <summary>ISO 8601 timestamp of the trigger event.</summary>
    public string TriggerTime { get; set; }

    /// <summary>Meter data for the trigger event.</summary>
    public MeterAlertTriggeredPayload Payload { get; set; }
}
