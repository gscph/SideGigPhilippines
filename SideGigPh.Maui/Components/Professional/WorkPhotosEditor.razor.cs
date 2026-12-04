using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;

namespace SideGigPh.Maui.Components.Professional;

/// <summary>
/// Add work photos from the phone's gallery and remove any, on the Photos page: a 2 × 3 grid (<see cref="WorkPhotoGrid"/>)
/// whose empty slots add photos. Optional (0–6), never needed to publish.
/// </summary>
public partial class WorkPhotosEditor : ComponentBase
{
    [Inject] private ProWorkspace Workspace { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private IPhotoPicker Picker { get; set; } = default!;

    private PhotoAddResult? _result;
    private bool _busy;
    private bool _uploading;

    private bool IsFull => Workspace.WorkPhotos.Count >= ProWorkspace.MaxWorkPhotos;

    // The phone's photo picker shows over the page; a gray tile in the grid stands in for the upload.
    private async Task AddAsync()
    {
        if (_busy)
        {
            return; // a second tap before the button re-rendered as disabled
        }

        _busy = true;
        try
        {
            var pick = await Picker.PickAsync(Workspace.WorkPhotoRoom);
            _uploading = pick.Status == PhotoPickStatus.Picked;
            StateHasChanged();
            _result = await Workspace.AddWorkPhotosAsync(pick);
        }
        finally
        {
            _busy = _uploading = false;
        }
    }

    private async Task RemoveAsync(string photoId)
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        try
        {
            await Workspace.RemoveWorkPhotoAsync(photoId);
        }
        finally
        {
            _busy = false;
        }
    }
}
