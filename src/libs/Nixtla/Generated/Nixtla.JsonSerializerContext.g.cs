
#nullable enable

namespace Nixtla
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Nixtla.JsonConverters.CrossValidationInputFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationInputFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationInputFeatureContributionsTypeJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationInputFeatureContributionsTypeNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ExplainInputMethodJsonConverter),

            typeof(global::Nixtla.JsonConverters.ExplainInputMethodNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetuneInputFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetuneInputFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetunedModelLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetunedModelLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastInputFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastInputFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastInputFeatureContributionsTypeJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastInputFeatureContributionsTypeNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.OnlineAnomalyInputThresholdMethodJsonConverter),

            typeof(global::Nixtla.JsonConverters.OnlineAnomalyInputThresholdMethodNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.OnlineAnomalyInputFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.OnlineAnomalyInputFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.AnomalyDetectionAsyncRequestThresholdMethodJsonConverter),

            typeof(global::Nixtla.JsonConverters.AnomalyDetectionAsyncRequestThresholdMethodNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.AnomalyDetectionAsyncRequestFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.AnomalyDetectionAsyncRequestFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.AsyncJobStatusJsonConverter),

            typeof(global::Nixtla.JsonConverters.AsyncJobStatusNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.AsyncJobSummaryTaskNameJsonConverter),

            typeof(global::Nixtla.JsonConverters.AsyncJobSummaryTaskNameNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationAsyncRequestFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationAsyncRequestFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationAsyncRequestFeatureContributionsTypeJsonConverter),

            typeof(global::Nixtla.JsonConverters.CrossValidationAsyncRequestFeatureContributionsTypeNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ExplainAsyncRequestMethodJsonConverter),

            typeof(global::Nixtla.JsonConverters.ExplainAsyncRequestMethodNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetuneAsyncRequestFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.FinetuneAsyncRequestFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastAsyncRequestFinetuneLossJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastAsyncRequestFinetuneLossNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastAsyncRequestFeatureContributionsTypeJsonConverter),

            typeof(global::Nixtla.JsonConverters.ForecastAsyncRequestFeatureContributionsTypeNullableJsonConverter),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<double?, string>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<double?, string>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<double?, string>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.AnyOfJsonConverter<int?, double?>),

            typeof(global::Nixtla.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnomalyDetectionInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.SeriesWithFutureExogenous))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnyOf<int?, double?>), TypeInfoPropertyName = "AnyOfInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnomalyDetectionOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<bool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.AnyOf<int?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationInputFinetuneLoss), TypeInfoPropertyName = "CrossValidationInputFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationInputFeatureContributionsType), TypeInfoPropertyName = "CrossValidationInputFeatureContributionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ExplainInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.SeriesWithExogenous))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ExplainInputMethod), TypeInfoPropertyName = "ExplainInputMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ExplainOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetuneInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetuneInputFinetuneLoss), TypeInfoPropertyName = "FinetuneInputFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetuneOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetunedModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetunedModelLoss), TypeInfoPropertyName = "FinetunedModelLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetunedModelsOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.FinetunedModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastInputFinetuneLoss), TypeInfoPropertyName = "ForecastInputFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastInputFeatureContributionsType), TypeInfoPropertyName = "ForecastInputFeatureContributionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.HTTPValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ModelInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.ModelInfo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.OnlineAnomalyInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.OnlineAnomalyInputThresholdMethod), TypeInfoPropertyName = "OnlineAnomalyInputThresholdMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.OnlineAnomalyInputFinetuneLoss), TypeInfoPropertyName = "OnlineAnomalyInputFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.OnlineAnomalyOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Nixtla.AnyOf<double?, string>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.AnyOf<double?, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnyOf<double?, string>), TypeInfoPropertyName = "AnyOfDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnyOf<string, int?>), TypeInfoPropertyName = "AnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnomalyDetectionAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnomalyDetectionAsyncRequestThresholdMethod), TypeInfoPropertyName = "AnomalyDetectionAsyncRequestThresholdMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AnomalyDetectionAsyncRequestFinetuneLoss), TypeInfoPropertyName = "AnomalyDetectionAsyncRequestFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobStatus), TypeInfoPropertyName = "AsyncJobStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobStatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobSubmitResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobSummaryTaskName), TypeInfoPropertyName = "AsyncJobSummaryTaskName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.AsyncJobsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.AsyncJobSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationAsyncRequestFinetuneLoss), TypeInfoPropertyName = "CrossValidationAsyncRequestFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.CrossValidationAsyncRequestFeatureContributionsType), TypeInfoPropertyName = "CrossValidationAsyncRequestFeatureContributionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ExplainAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ExplainAsyncRequestMethod), TypeInfoPropertyName = "ExplainAsyncRequestMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetuneAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.FinetuneAsyncRequestFinetuneLoss), TypeInfoPropertyName = "FinetuneAsyncRequestFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastAsyncRequestFinetuneLoss), TypeInfoPropertyName = "ForecastAsyncRequestFinetuneLoss2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.ForecastAsyncRequestFeatureContributionsType), TypeInfoPropertyName = "ForecastAsyncRequestFeatureContributionsType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Nixtla.SimulateAsyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Nixtla.AsyncJobStatus>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<bool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.AnyOf<int?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.FinetunedModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.ModelInfo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Nixtla.AnyOf<double?, string>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.AnyOf<double?, string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.AsyncJobSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Nixtla.AsyncJobStatus>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}