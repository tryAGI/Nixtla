#nullable enable

namespace Nixtla.JsonConverters
{
    /// <inheritdoc />
    public sealed class AsyncJobSummaryTaskNameNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Nixtla.AsyncJobSummaryTaskName?>
    {
        /// <inheritdoc />
        public override global::Nixtla.AsyncJobSummaryTaskName? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Nixtla.AsyncJobSummaryTaskNameExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Nixtla.AsyncJobSummaryTaskName)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Nixtla.AsyncJobSummaryTaskName?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Nixtla.AsyncJobSummaryTaskName? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Nixtla.AsyncJobSummaryTaskNameExtensions.ToValueString(value.Value));
            }
        }
    }
}
