using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Fundament.Design;

/// <summary>Dragging and drawing on the answers. A tap is always enough, so the components handle taps themselves.</summary>
public sealed class Gestures(IJSRuntime js)
{
    private IJSObjectReference? module;

    /// <summary>Must be awaited before the first answer is shown.</summary>
    public async Task StartAsync() =>
        module ??= await js.InvokeAsync<IJSObjectReference>("import", "./_content/Fundament.Design/js/gestures.js");

    /// <summary>Tiles in the element can be dragged to its slots. Calls OnDropped(tile, slot).</summary>
    public ValueTask EnableDragAsync<T>(ElementReference root, DotNetObjectReference<T> listener) where T : class =>
        Module.InvokeVoidAsync("enableDrag", root, listener);

    /// <summary>A shape can be drawn over the cells in one movement. Calls OnDrawn(row, column).</summary>
    public ValueTask EnableDrawAsync<T>(ElementReference root, DotNetObjectReference<T> listener) where T : class =>
        Module.InvokeVoidAsync("enableDraw", root, listener);

    private IJSObjectReference Module => module ?? throw new InvalidOperationException("The gestures are not started");
}
