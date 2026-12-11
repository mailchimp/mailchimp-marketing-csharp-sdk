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

namespace Mailchimp.Marketing;

/// <summary>
/// File parameter for uploading files.
/// </summary>
public record FileParameter : IDisposable
#if NET6_0_OR_GREATER
        , IAsyncDisposable
#endif
{
    private bool _disposed;

    /// <summary>
    /// The name of the file to be uploaded.
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// The content type of the file to be uploaded.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// The content of the file to be uploaded.
    /// </summary>
    public required Stream Stream { get; set; }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc cref="Dispose()" />
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;
        if (disposing)
        {
            Stream.Dispose();
        }

        _disposed = true;
    }

#if NET6_0_OR_GREATER
    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            await Stream.DisposeAsync().ConfigureAwait(false);
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }
#endif

    public static implicit operator FileParameter(Stream stream) => new() { Stream = stream };
}
