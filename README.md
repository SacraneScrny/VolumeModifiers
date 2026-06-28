# VolumeModifiers

`VolumeEffectsController` is a `MonoBehaviour` for a GameObject with a `Volume` component.
Every built-in URP post-processing override is wrapped in a `*Var` struct (`WhiteBalanceVar`,
`BloomVar`, `VignetteVar`, ...) that knows how to add/multiply with itself, the same shape as
the `Modifiable*` wrappers from `ModifiableVariable`. Each channel exposes two levels of API:

1. **Persistent modifiers** — through `Modifiable<TVar, General>`:
   ```csharp
   var handler = controller.WhiteBalance.AddOffset(() => new WhiteBalanceVar { temperature = 15f });
   var mult = controller.WhiteBalance.AddMultiplier(() => new WhiteBalanceVar { temperature = 1.2f, tint = 1f });
   // ...
   handler.Dispose(); // remove later
   ```

2. **Temporary effects (Push)** — one line, callable from anywhere, e.g. on every gunshot:
   ```csharp
   controller.PushWhiteBalance(
       new WhiteBalanceVar { temperature = 25f, tint = 5f },
       duration: 0.05f,
       fadeOutType: FadeType.EaseOut);
   ```
   Concurrent pushes (two shots in a row) stack additively rather than overwriting each other.

## Installation

1. Copy the `VolumeModifiers` folder into your project, next to (not inside) `ModifiableVariable`.
2. Make sure `ModifiableVariable` (with its `ModifiableVariables.asmdef`) is already in the
   project — `VolumeModifiers.asmdef` references it by name.
3. Add the `VolumeEffectsController` component to the same `GameObject` that has the `Volume`.
4. Add the overrides you need (White Balance, Bloom, Vignette, ...) to the Volume Profile as
   usual — the controller connects to overrides already in the profile, it doesn't add them for you.

## Supported effects

Every built-in URP override: `WhiteBalance`, `ColorAdjustments`, `Bloom`, `Vignette`,
`ChromaticAberration`, `DepthOfField`, `LensDistortion`, `MotionBlur`, `PaniniProjection`,
`FilmGrain`, `ShadowsMidtonesHighlights`, `SplitToning`, `ChannelMixer`, `LiftGammaGain`, `Tonemapping`.

If an override isn't present in the profile, the corresponding channel (`controller.Bloom`,
etc.) is `null`, and the matching `PushXxx(...)` method is a safe no-op.

## Modifiable stages

Each channel's `Value` is a `Modifiable<TVar, General>` — additive (`General.Flat`) then
multiplicative (`General.Multiply`):
- `channel.AddOffset(...)` adds to the Flat stage.
- `channel.AddMultiplier(...)` adds to the Multiply stage.
- `channel.Push(...)` always adds to the Flat stage (temporary additive kicks).

## FadeType

```csharp
public enum FadeType { None, Linear, EaseIn, EaseOut, EaseInOut }
```

`fadeInType`/`fadeOutType` control the shape of the push's fade in/out. `FadeType.None`
(the default for `fadeInType`) applies/removes instantly. Fade durations are extra parameters
on `Push(...)` (0.15s/0.25s by default) — for a typical gunshot kick,
`PushWhiteBalance(offset, duration, fadeOutType: FadeType.EaseOut)` is usually enough: the
effect appears instantly and fades out smoothly.

## Adding your own effect

For a custom `VolumeComponent` outside the standard URP set, write a `*Var` struct the same way:

```csharp
public struct MyEffectVar : IVolumeVariable<MyEffectVar, MyEffectComponent>
{
    public float power;

    public MyEffectVar(MyEffectComponent c) => power = c.power.value;
    public MyEffectVar Add(MyEffectVar v) => new() { power = power + v.power };
    public MyEffectVar Multiply(MyEffectVar v) => new() { power = power * v.power };
    public MyEffectVar Scale(float t) => new() { power = power * t };
    public void Apply(MyEffectComponent c) => c.power.value = power;
}
```

Register its arithmetic (see `VolumeArithmeticBootstrap`) and create a channel via
`new VolumeEffectChannel<MyEffectVar, MyEffectComponent>(component, new MyEffectVar(component))`,
or extend `VolumeEffectsController` with an extra property the same way as the built-in ones.

## Dependencies

Requires `ModifiableVariable` (see its own README) and the `com.unity.render-pipelines.universal`
package (URP).
