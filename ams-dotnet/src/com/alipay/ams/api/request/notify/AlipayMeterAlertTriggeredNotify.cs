using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.request.notify;

public class AlipayMeterAlertTriggeredNotify : AlipayNotify
{
    /// <summary>Details of the meter alert that triggered this notification.</summary>
    public MeterAlertTriggered AlertTriggered { get; set; }
}
