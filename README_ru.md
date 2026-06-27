# VolumeModifiers

Компонент `VolumeEffectsController` для объекта с `Volume` (URP). Каждый стандартный
built-in post-processing эффект оборачивается структурой `*Var` (`WhiteBalanceVar`,
`BloomVar`, `VignetteVar`, ...), которая знает, как складываться/умножаться сама с собой
(как `Modifiable*` обёртки из `ModifiableVariable`), и предоставляет два уровня API:

1. **Постоянные модификаторы** — обычный API `ModifiableVariable` через `Offset`:
   ```csharp
   var handler = controller.WhiteBalance.Offset.Add(() => new WhiteBalanceVar { temperature = 15f });
   // ...
   handler.Dispose(); // снять модификатор
   ```

2. **Временные эффекты (Push)** — одна строка, чтобы дёрнуть эффект из любого места кода,
   например на каждый выстрел:
   ```csharp
   controller.PushWhiteBalance(
       new WhiteBalanceVar { temperature = 25f, tint = 5f },
       duration: 0.05f,
       fadeOutType: FadeType.EaseOut);
   ```
   Несколько одновременных пушей (два выстрела подряд) складываются в общий стек — урон
   White Balance от каждого выстрела суммируется, а не перезаписывается.

## Установка

1. Скопируй папку `VolumeModifiers` в проект (рядом, а не внутрь `ModifiableVariable`).
2. Убедись, что `ModifiableVariable` (со своим `ModifiableVariables.asmdef`) уже лежит в проекте —
   `VolumeModifiers.asmdef` ссылается на него по имени.
3. Добавь компонент `VolumeEffectsController` на тот же `GameObject`, где висит `Volume`.
4. В Volume Profile добавь нужные overrides (White Balance, Bloom, Vignette, ...) как обычно —
   контроллер сам их не создаёт, только подключается к уже существующим в профиле.

## Поддерживаемые эффекты

Все стандартные built-in overrides URP: `WhiteBalance`, `ColorAdjustments`, `Bloom`,
`Vignette`, `ChromaticAberration`, `DepthOfField`, `LensDistortion`, `MotionBlur`,
`PaniniProjection`, `FilmGrain`, `ShadowsMidtonesHighlights`, `SplitToning`, `ChannelMixer`,
`LiftGammaGain`, `Tonemapping`.

Если override отсутствует в профиле — соответствующий канал (`controller.Bloom` и т.п.)
будет `null`, а методы `PushXxx(...)` молча ничего не делают (безопасно звать всегда, даже
не проверяя заранее).

## FadeType

```csharp
public enum FadeType { None, Linear, EaseIn, EaseOut, EaseInOut }
```

`fadeInType`/`fadeOutType` управляют формой кривой нарастания/затухания пуша.
`FadeType.None` (дефолт для `fadeInType`) — мгновенное применение/снятие без интерполяции.
Длительности fade задаются доп. параметрами `Push(...)` (по умолчанию 0.15с/0.25с) —
для большинства случаев "выстрел" достаточно вызвать как
`PushWhiteBalance(offset, duration, fadeOutType: FadeType.EaseOut)`, чтобы эффект мгновенно
появился и плавно угас.

## Добавление своего эффекта (кастомный VolumeComponent)

Если у тебя есть собственный `VolumeComponent` (не входящий в стандартный набор URP),
заведи для него `*Var` структуру по тому же шаблону:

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

Зарегистрируй арифметику (как в `VolumeArithmeticBootstrap`) и заведи свой канал через
`new VolumeEffectChannel<MyEffectVar, MyEffectComponent>(component, new MyEffectVar(component))`
— либо просто расширь `VolumeEffectsController` дополнительным свойством по аналогии с
остальными.

## Зависимости

Требует уже установленный `ModifiableVariable` (см. его README) и пакет
`com.unity.render-pipelines.universal` (URP).
