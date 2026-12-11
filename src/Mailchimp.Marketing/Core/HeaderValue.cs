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

namespace Mailchimp.Marketing.Core;

internal sealed class HeaderValue
{
    private readonly Func<global::System.Threading.Tasks.ValueTask<string>> _resolver;

    public HeaderValue(string value)
    {
        _resolver = () => new global::System.Threading.Tasks.ValueTask<string>(value);
    }

    public HeaderValue(Func<string> value)
    {
        _resolver = () => new global::System.Threading.Tasks.ValueTask<string>(value());
    }

    public HeaderValue(Func<global::System.Threading.Tasks.ValueTask<string>> value)
    {
        _resolver = value;
    }

    public HeaderValue(Func<global::System.Threading.Tasks.Task<string>> value)
    {
        _resolver = () => new global::System.Threading.Tasks.ValueTask<string>(value());
    }

    public static implicit operator HeaderValue(string value) => new(value);

    public static implicit operator HeaderValue(Func<string> value) => new(value);

    public static implicit operator HeaderValue(
        Func<global::System.Threading.Tasks.ValueTask<string>> value
    ) => new(value);

    public static implicit operator HeaderValue(
        Func<global::System.Threading.Tasks.Task<string>> value
    ) => new(value);

    public static HeaderValue FromString(string value) => new(value);

    public static HeaderValue FromFunc(Func<string> value) => new(value);

    public static HeaderValue FromValueTaskFunc(
        Func<global::System.Threading.Tasks.ValueTask<string>> value
    ) => new(value);

    public static HeaderValue FromTaskFunc(
        Func<global::System.Threading.Tasks.Task<string>> value
    ) => new(value);

    internal global::System.Threading.Tasks.ValueTask<string> ResolveAsync() => _resolver();
}
