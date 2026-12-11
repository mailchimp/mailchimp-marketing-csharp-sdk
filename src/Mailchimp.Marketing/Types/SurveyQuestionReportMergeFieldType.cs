// Copyright © 2026 Intuit Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SPDX-License-Identifier: Apache-2.0

using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Mailchimp.Marketing.Core;

namespace Mailchimp.Marketing;

[JsonConverter(
    typeof(SurveyQuestionReportMergeFieldType.SurveyQuestionReportMergeFieldTypeSerializer)
)]
[Serializable]
public readonly record struct SurveyQuestionReportMergeFieldType : IStringEnum
{
    public static readonly SurveyQuestionReportMergeFieldType Text = new(Values.Text);

    public static readonly SurveyQuestionReportMergeFieldType Number = new(Values.Number);

    public static readonly SurveyQuestionReportMergeFieldType Address = new(Values.Address);

    public static readonly SurveyQuestionReportMergeFieldType Phone = new(Values.Phone);

    public static readonly SurveyQuestionReportMergeFieldType Date = new(Values.Date);

    public static readonly SurveyQuestionReportMergeFieldType Url = new(Values.Url);

    public static readonly SurveyQuestionReportMergeFieldType Imageurl = new(Values.Imageurl);

    public static readonly SurveyQuestionReportMergeFieldType Radio = new(Values.Radio);

    public static readonly SurveyQuestionReportMergeFieldType Dropdown = new(Values.Dropdown);

    public static readonly SurveyQuestionReportMergeFieldType Birthday = new(Values.Birthday);

    public static readonly SurveyQuestionReportMergeFieldType Zip = new(Values.Zip);

    public SurveyQuestionReportMergeFieldType(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static SurveyQuestionReportMergeFieldType FromCustom(string value)
    {
        return new SurveyQuestionReportMergeFieldType(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(SurveyQuestionReportMergeFieldType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SurveyQuestionReportMergeFieldType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SurveyQuestionReportMergeFieldType value) => value.Value;

    public static explicit operator SurveyQuestionReportMergeFieldType(string value) => new(value);

    internal class SurveyQuestionReportMergeFieldTypeSerializer
        : JsonConverter<SurveyQuestionReportMergeFieldType>
    {
        public override SurveyQuestionReportMergeFieldType Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new SurveyQuestionReportMergeFieldType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SurveyQuestionReportMergeFieldType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SurveyQuestionReportMergeFieldType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new SurveyQuestionReportMergeFieldType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SurveyQuestionReportMergeFieldType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Text = "text";

        public const string Number = "number";

        public const string Address = "address";

        public const string Phone = "phone";

        public const string Date = "date";

        public const string Url = "url";

        public const string Imageurl = "imageurl";

        public const string Radio = "radio";

        public const string Dropdown = "dropdown";

        public const string Birthday = "birthday";

        public const string Zip = "zip";
    }
}
