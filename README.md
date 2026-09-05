# Wink

A wink emote for R.E.P.O. One eye says plenty.

> **A note from Vippy**
>
> After way too long of a break, I'm finally back and working on these again :D Every one of my mods just got a full pass: bugs fixed, reports read, a few things I'd always meant to do. New builds and fixes land in [Vippy's Discord](https://discord.gg/kKqhck2NrP) before they hit Thunderstore, so come hang out. Thanks for sticking around.

Wink adds a seventh expression, a one-eyed wink, on its own key. It doesn't touch the six the game ships with: bind it and you've got a new facial expression to throw across the shop after a clean grab. Normal or seductive, your pick in settings.

It layers over whatever expression you're already making, and the preview Semibot at the bottom plays the wink along with you.

**Client-side, no host requirement. Friends with the mod see the wink, everyone else sees a quick blink.**

## The two styles

- **Normal**: a quick close-and-reopen. One eye, no frills. For "nice grab" and "we both saw that".

![Normal wink](https://raw.githubusercontent.com/VirtualPixel/Wink/main/media/wink-normal.gif)

- **Seductive**: slower and deliberate. The other eye goes half-lidded and the head tilts. For the shop, mostly.

![Seductive wink](https://raw.githubusercontent.com/VirtualPixel/Wink/main/media/wink-seductive.gif)

Both combine with your current expression. Wink mid-happy, mid-angry, mid-anything; the winking eye travels shut and back while the rest of the face stays yours.

## What other players see

- **Friends with the mod** see the real one-eyed wink, whichever flavor you threw.
- **Everyone else** sees a quick blink. Their game has no one-eye face to render, so both eyes for a split second is the closest it can do, and a deliberate blink at someone reads pretty well anyway. Toggleable if you'd rather they see nothing.

## Settings

All of it lives in the in-game mod menu (REPOConfig), so you can retune the wink between runs without restarting. The key is a rebindable dropdown and so is the style.

| Setting | Default | Description |
|---|---|---|
| Wink key | `Alpha4` | The key that plays the wink. That is the 4 on the number row, not the numpad |
| Wink style | `Normal` | Which of the two styles above the key plays |
| Blink for unmodded players | `true` | Flash the vanilla closed-eyes face so players without the mod see a blink instead of nothing |
| Wink the left eye | `false` | Close the left eye instead of the right |
| Normal wink duration | `0.35` | Seconds for the normal close-and-reopen |
| Seductive wink duration | `0.7` | Seconds for the seductive one. Higher is slower and more deliberate |
| Eyelid speed | `18` | Spring smoothing on the lids. Vanilla is 20, lower is softer |
| Sultry lid | `0.4` | Seductive only: how far the other eye half-closes. 0 is wide open |
| Head tilt | `10` | Seductive only: head tilt in degrees, sign flips the direction |
| Preview lead-in | `0.5` | Seconds the bottom preview holds your face open before it winks |
| Preview hold | `0.9` | Seconds the bottom preview lingers after the wink before it settles back |

The last two are preview only. The wink other players see in-world stays instant either way.

## Compatibility

- R.E.P.O., client-side. No host requirement, nobody else has to install anything.
- The closed-eye pose is learned from the game's own expressions at runtime, so eyelid angles survive game updates without hardcoded numbers.
- Touches nothing but the expression blend. No items, no upgrades, no stats.

## Come hang out

I'm Vippy. I make R.E.P.O. mods and I read every bug report.

| | |
|---|---|
| **[Vippy's Discord](https://discord.gg/kKqhck2NrP)** | Test builds land here before Thunderstore, you get a say in what comes next, and it's the fastest way to get a bug fixed. Come say hi. |
| **[GitHub Issues](https://github.com/VirtualPixel/Wink/issues)** | Bug reports and ideas that deserve a paper trail. |
| **[R.E.P.O. Modding Server](https://discord.gg/9fDzZ9sk95)** | The whole modding scene, not just me. |
| **[More of my mods](https://thunderstore.io/c/repo/p/Vippy/)** | Everything else I've made for R.E.P.O. |

## Keep the mods coming

Everything I make is free and stays free. Two ways to help if you feel like it, neither one expected:

- **[Ko-fi](https://ko-fi.com/vippydev)**: buy me a coffee and your name goes on the supporters list in my Discord. Every coffee buys another evening on the next update.
- **[BisectHosting](https://bisecthosting.com/vippy)**: hosting a server for Minecraft or anything else your crew plays? Code `vippy` takes 25% off, and I get a cut at no cost to you. It's where my own servers live.

[![25% off BisectHosting servers with code vippy](https://www.bisecthosting.com/partners/custom-banners/71eecea6-f5bb-437d-ac56-f6fee4266193.png)](https://bisecthosting.com/vippy)
