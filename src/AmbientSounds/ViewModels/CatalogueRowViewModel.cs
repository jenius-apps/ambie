using AmbientSounds.Constants;
using AmbientSounds.Factories;
using AmbientSounds.Models;
using AmbientSounds.Services;
using CommunityToolkit.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AmbientSounds.ViewModels;

public partial class CatalogueRowViewModel : ObservableObject
{
    private readonly IAssetLocalizer _assetLocalizer;
    private readonly ICatalogueService _dataProvider;
    private readonly ISoundVmFactory _soundVmFactory;
    private readonly AssetRow _row;

    public CatalogueRowViewModel(
        AssetRow row,
        IAssetLocalizer assetLocalizer,
        ICatalogueService dataProvider,
        ISoundVmFactory soundVmFactory)
    {
        Guard.IsNotNull(row);
        Guard.IsNotNull(assetLocalizer);
        Guard.IsNotNull(dataProvider);
        Guard.IsNotNull(soundVmFactory);

        _row = row;
        _dataProvider = dataProvider;
        _soundVmFactory = soundVmFactory;
        _assetLocalizer = assetLocalizer;
    }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _rowVisible;

    [ObservableProperty]
    private bool _newAnimationVisible;

    public ObservableCollection<OnlineSoundViewModel> Sounds { get; } = [];

    public async Task LoadAsync(string? launchArgs, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        RowVisible = false;

        Title = _assetLocalizer.GetLocalInfo(_row)?.Name ?? _row.Id;
        IReadOnlyList<Sound>? sounds = null;

        try
        {
            sounds = await _dataProvider.GetSoundsAsync(_row.Assets);
        }
        catch { }

        ct.ThrowIfCancellationRequested();

        List<OnlineSoundViewModel> vmList = [];
        if (sounds is not null)
        {
            Sounds.Clear();
            List<Task> tasks = new(sounds.Count);
            foreach (Sound sound in sounds)
            {
                ct.ThrowIfCancellationRequested();
                OnlineSoundViewModel? vm = _soundVmFactory.GetOnlineSoundVm(sound);
                if (vm is not null)
                {
                    tasks.Add(vm.LoadCommand.ExecuteAsync(null));
                    vmList.Add(vm);
                }
            }

            // We only want to sort if the row is NOT the "new" group.
            IEnumerable<OnlineSoundViewModel> sortedVmList = _row.Id.Equals("new", StringComparison.OrdinalIgnoreCase)
                ? vmList
                : vmList.OrderBy(x => x.Name);

            foreach (OnlineSoundViewModel vm in sortedVmList)
            {
                Sounds.Add(vm);
                RowVisible = true;
            }

            await Task.WhenAll(tasks);
        }

        HandleLaunchArgs(launchArgs);
    }

    private void HandleLaunchArgs(string? launchArgs)
    {
        if (launchArgs == LaunchConstants.NewSoundArgument && _row.Id.ToLower() == "new")
        {
            NewAnimationVisible = true;
        }
    }

    public void Uninitialize()
    {
        RowVisible = false;

        foreach (OnlineSoundViewModel s in Sounds)
        {
            s.Dispose();
        }

        Sounds.Clear();
    }
}
