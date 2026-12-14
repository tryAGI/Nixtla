
#nullable enable

namespace Nixtla
{
    /// <summary>
    ///
    /// </summary>
    public enum AsyncJobSummaryTaskName
    {
        /// <summary>
        ///
        /// </summary>
        AnomalyDetection,
        /// <summary>
        ///
        /// </summary>
        CrossValidation,
        /// <summary>
        ///
        /// </summary>
        Explain,
        /// <summary>
        ///
        /// </summary>
        Finetune,
        /// <summary>
        ///
        /// </summary>
        Forecast,
        /// <summary>
        ///
        /// </summary>
        Simulate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AsyncJobSummaryTaskNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AsyncJobSummaryTaskName value)
        {
            return value switch
            {
                AsyncJobSummaryTaskName.AnomalyDetection => "anomaly_detection",
                AsyncJobSummaryTaskName.CrossValidation => "cross_validation",
                AsyncJobSummaryTaskName.Explain => "explain",
                AsyncJobSummaryTaskName.Finetune => "finetune",
                AsyncJobSummaryTaskName.Forecast => "forecast",
                AsyncJobSummaryTaskName.Simulate => "simulate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AsyncJobSummaryTaskName? ToEnum(string value)
        {
            return value switch
            {
                "anomaly_detection" => AsyncJobSummaryTaskName.AnomalyDetection,
                "cross_validation" => AsyncJobSummaryTaskName.CrossValidation,
                "explain" => AsyncJobSummaryTaskName.Explain,
                "finetune" => AsyncJobSummaryTaskName.Finetune,
                "forecast" => AsyncJobSummaryTaskName.Forecast,
                "simulate" => AsyncJobSummaryTaskName.Simulate,
                _ => null,
            };
        }
    }
}