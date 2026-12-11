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
    typeof(CreateSegmentSnapshotResponseStatus.CreateSegmentSnapshotResponseStatusSerializer)
)]
[Serializable]
public readonly record struct CreateSegmentSnapshotResponseStatus : IStringEnum
{
    public static readonly CreateSegmentSnapshotResponseStatus Pending = new(Values.Pending);

    public static readonly CreateSegmentSnapshotResponseStatus Running = new(Values.Running);

    public static readonly CreateSegmentSnapshotResponseStatus Completed = new(Values.Completed);

    public static readonly CreateSegmentSnapshotResponseStatus Failed = new(Values.Failed);

    public static readonly CreateSegmentSnapshotResponseStatus Canceled = new(Values.Canceled);

    public CreateSegmentSnapshotResponseStatus(string value)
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
    public static CreateSegmentSnapshotResponseStatus FromCustom(string value)
    {
        return new CreateSegmentSnapshotResponseStatus(value);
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

    public static bool operator ==(CreateSegmentSnapshotResponseStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreateSegmentSnapshotResponseStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreateSegmentSnapshotResponseStatus value) =>
        value.Value;

    public static explicit operator CreateSegmentSnapshotResponseStatus(string value) => new(value);

    internal class CreateSegmentSnapshotResponseStatusSerializer
        : JsonConverter<CreateSegmentSnapshotResponseStatus>
    {
        public override CreateSegmentSnapshotResponseStatus Read(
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
            return new CreateSegmentSnapshotResponseStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateSegmentSnapshotResponseStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateSegmentSnapshotResponseStatus ReadAsPropertyName(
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
            return new CreateSegmentSnapshotResponseStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateSegmentSnapshotResponseStatus value,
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
        public const string Pending = "pending";

        public const string Running = "running";

        public const string Completed = "completed";

        public const string Failed = "failed";

        public const string Canceled = "canceled";
    }
}
