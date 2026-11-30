using Aco228.BlazorShared.Components.Buttons;

namespace Aco228.BlazorShared.Models;

public class ConfirmRequest
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public string OkText { get; set; } = "Confirm";
    public AButtonKind OkKind { get; set; } = AButtonKind.Primary;
    public Action? ConfirmAction { get; set; }
}