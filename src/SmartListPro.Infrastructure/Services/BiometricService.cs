using SmartListPro.Application.Interfaces;

namespace SmartListPro.Infrastructure.Services;

public class BiometricService : IBiometricService
{
    public Task<bool> IsAvailableAsync()
    {
#if ANDROID
        var context = Android.App.Application.Context;
        var biometricManager = AndroidX.Biometric.BiometricManager.From(context);
        var canAuthenticate = biometricManager.CanAuthenticate();
        return Task.FromResult(canAuthenticate == AndroidX.Biometric.BiometricManager.BiometricSuccess);
#else
        return Task.FromResult(false);
#endif
    }

    public async Task<bool> AuthenticateAsync(string reason)
    {
#if ANDROID
        var activity = Platform.CurrentActivity ?? throw new InvalidOperationException("No current activity");
        var tcs = new TaskCompletionSource<bool>();

        var callback = new BiometricAuthCallback(tcs);

        var promptInfo = new AndroidX.Biometric.BiometricPrompt.PromptInfo.Builder()
            .SetTitle("Biometric Authentication")
            .SetSubtitle(reason)
            .SetNegativeButtonText("Cancel")
            .Build();

        var executor = Java.Util.Concurrent.Executors.NewSingleThreadExecutor();
        var biometricPrompt = new AndroidX.Biometric.BiometricPrompt(activity, executor, callback);

        biometricPrompt.Authenticate(promptInfo);

        return await tcs.Task;
#else
        await Task.CompletedTask;
        return false;
#endif
    }
}

#if ANDROID
public class BiometricAuthCallback : AndroidX.Biometric.BiometricPrompt.AuthenticationCallback
{
    private readonly TaskCompletionSource<bool> _tcs;

    public BiometricAuthCallback(TaskCompletionSource<bool> tcs)
    {
        _tcs = tcs;
    }

    public override void OnAuthenticationSucceeded(AndroidX.Biometric.BiometricPrompt.AuthenticationResult result)
    {
        _tcs.TrySetResult(true);
    }

    public override void OnAuthenticationError(int errMsgId, Java.Lang.ICharSequence errString)
    {
        _tcs.TrySetResult(false);
    }

    public override void OnAuthenticationFailed()
    {
        // Don't set result here - prompt may retry
    }
}
#endif
