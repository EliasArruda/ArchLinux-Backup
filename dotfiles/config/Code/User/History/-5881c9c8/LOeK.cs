using Blazicons;
using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Alert;

public partial class Alert : IAsyncDisposable
{
    [Parameter]
    public string? Text
    {
        get; set;
    }

    [Parameter]
    public string? Title
    {
        get; set;
    }

    [Parameter]
    public SvgIcon? Icon
    {
        get; set;
    }

    [Parameter]
    public AlertType Type { get; set; } = AlertType.Info;

    [Parameter]
    public int Duration { get; set; } = 5000;

    [Parameter]
    public bool AutoClose { get; set; } = true;

    [Parameter]
    public EventCallback OnClose
    {
        get; set;
    }

    private bool _visible = true;
    private bool _entered;
    private bool _closing;

    private CancellationTokenSource? _cancellationTokenSource;

    private string ContainerClass => $"""
        min-w-80 max-w-sm
        min-h-20
        fixed bottom-5 right-5
        overflow-hidden
        border border-border
        bg-background
        rounded-xl
        shadow-lg
        z-50
        transition-all
        duration-300
        ease-out
        {AnimationClass}
        """;

    private string AnimationClass
    {
        get
        {
            if (_closing)
                return "opacity-0 translate-x-8 scale-95";

            if (_entered)
                return "opacity-100 translate-x-0 scale-100";

            return "opacity-0 translate-x-8 scale-95";
        }
    }

    private string AlertTitle => Title ?? Type switch
    {
        AlertType.Success => "Success!",
        AlertType.Error => "Error!",
        AlertType.Warning => "Warning!",
        AlertType.Info => "Information!",
        _ => string.Empty
    };

    private SvgIcon AlertIcon => Icon ?? Type switch
    {
        AlertType.Success => Lucide.CircleCheck,
        AlertType.Error => Lucide.CircleX,
        AlertType.Warning => Lucide.TriangleAlert,
        AlertType.Info => Lucide.Info,
        _ => Lucide.Info
    };

    private string IconBackgroundClass => Type switch
    {
        AlertType.Success => "bg-emerald-500/10",
        AlertType.Error => "bg-red-500/10",
        AlertType.Warning => "bg-amber-500/10",
        AlertType.Info => "bg-blue-500/10",
        _ => "bg-muted"
    };

    private string IconColorClass => Type switch
    {
        AlertType.Success => "text-emerald-500",
        AlertType.Error => "text-red-500",
        AlertType.Warning => "text-amber-500",
        AlertType.Info => "text-blue-500",
        _ => "text-muted-foreground"
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
            return;

        await Task.Delay(50);

        _entered = true;

        await InvokeAsync(StateHasChanged);

        if (!AutoClose || Duration <= 0)
            return;

        _cancellationTokenSource = new CancellationTokenSource();

        try
        {
            await Task.Delay(
                Duration,
                _cancellationTokenSource.Token
            );

            await CloseAsync();
        }
        catch (TaskCanceledException)
        {
        }
    }

    private async Task CloseAsync()
    {
        if (_closing || !_visible)
            return;

        _closing = true;

        _cancellationTokenSource?.Cancel();

        await InvokeAsync(StateHasChanged);

        await Task.Delay(300);

        _visible = false;

        await OnClose.InvokeAsync();

        await InvokeAsync(StateHasChanged);
    }

    public ValueTask DisposeAsync()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();

        return ValueTask.CompletedTask;
    }

    public enum AlertType
    {
        Success,
        Error,
        Warning,
        Info
    }
}
