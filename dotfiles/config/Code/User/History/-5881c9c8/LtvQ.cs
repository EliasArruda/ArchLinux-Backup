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
    private CancellationTokenSource? _cancellationTokenSource;

    private string AlertTitle => Title ?? Type switch
    {
        AlertType.Success => "Sucesso!",
        AlertType.Error => "Erro!",
        AlertType.Warning => "Atenção!",
        AlertType.Info => "Informação",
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
        if (!firstRender || !AutoClose || Duration <= 0)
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
        if (!_visible)
            return;

        _visible = false;

        _cancellationTokenSource?.Cancel();

        await OnClose.InvokeAsync();

        StateHasChanged();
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
