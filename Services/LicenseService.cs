using System;
using System.Threading.Tasks;
using BassPlayerIpc.Shared;

namespace WinUIMusicPlayer.Services;

/// <summary>许可状态；Melody 为完整开源版，状态恒为 <see cref="AppLicenseState.FullLicense"/>。</summary>
public enum AppLicenseState
{
    /// <summary>保留枚举值以兼容既有调用方，本分支不再产生该状态。</summary>
    StoreUnavailable,
    /// <summary>全部功能可用。</summary>
    FullLicense,
    /// <summary>保留枚举值以兼容既有调用方，本分支不再产生该状态。</summary>
    TrialActive,
    /// <summary>保留枚举值以兼容既有调用方，本分支不再产生该状态。</summary>
    LicenseInactive
}

/// <summary>功能门控状态源。本分支移除 Microsoft Store 查询、试用期与购买流程，
/// 始终按完整版放行，接口与既有调用方保持一致，避免层层改签名。</summary>
public sealed class LicenseService : IDisposable
{
    public AppLicenseState State { get; } = AppLicenseState.FullLicense;

    /// <summary>本分支无试用概念。</summary>
    public DateTimeOffset? TrialExpiration => null;

    /// <summary>本分支不限制任何功能。</summary>
    public bool IsRestricted => false;

    /// <summary>门控清单为空，<see cref="LicensePolicy"/> 的裁剪逻辑自动退化为直通。</summary>
    public LicenseFeature RestrictedFeatures => LicenseFeature.None;

    public bool IsFeatureRestricted(LicenseFeature feature) => false;

    /// <summary>输出快照不做任何裁剪。</summary>
    public void ApplyOutputRestrictions(ref IpcSetting settings) { }

    /// <summary>无购买入口。</summary>
    public bool CanPurchase => false;

    /// <summary>无试用剩余天数。</summary>
    public int? TrialRemainingDays => null;

    /// <summary>状态永不变化；保留事件以满足订阅方的编译与解绑契约。</summary>
    public event Action? StateChanged;

    /// <summary>启动期无需等待许可判定，保持同步完成。</summary>
    public Task InitializeAsync() => Task.CompletedTask;

    public Task RefreshAsync() => Task.CompletedTask;

    /// <summary>保留购买入口签名；不再访问 Store，不打开任何商店页面。</summary>
    public Task PurchaseAsync() => Task.CompletedTask;

    public void Dispose() => StateChanged = null;
}
