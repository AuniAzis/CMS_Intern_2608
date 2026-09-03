using Microsoft.JSInterop;

namespace CMSWeb_Server.Helper
{
    public static class IJSRuntimeExtension
    {
        public static async ValueTask ToastrSuccess(this IJSRuntime jsRuntime, string message)
        {
            await jsRuntime.InvokeVoidAsync("ShowToastr", "success", message);
        }

        public static async ValueTask ToastrError(this IJSRuntime jsRuntime, string message)
        {
            await jsRuntime.InvokeVoidAsync("ShowToastr", "error", message);
        }

        public static async ValueTask ScrollElementIntoView(this IJSRuntime jsRuntime, string elementId)
        {
            await jsRuntime.InvokeVoidAsync("scrollElementIntoView", elementId);
        }
    }
}
