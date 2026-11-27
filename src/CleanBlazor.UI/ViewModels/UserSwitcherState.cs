using CleanBlazor.Shared.DTOs;

namespace CleanBlazor.UI.ViewModels;

/// <summary>Persistable snapshot of <see cref="UserSwitcherViewModel"/> data. One member per API.</summary>
public sealed record UserSwitcherState(List<UserDTO>? Users);
