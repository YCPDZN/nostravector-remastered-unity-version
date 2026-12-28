# ORIONTAUGHTME: the carapace rifle with Orion's way of fighting

Written on 28 December 2026. **Nothing of this has been built.** The user asked for the notes only ("don't code"), and wants to go on with it later.
It stands beside `IRIENEVERLIED.md` (the story of Chapter IV); the two do not depend on each other.

## What the user has said

- "does the carapace rifle make you fight like orion did in his boss fight, i loved orion's attack style"
- They mean phase 1, on foot. It is the boss fight they lost most often, and Darius Ancin is the other one they found hard.
- Everything under "Proposed" was suggested to them. They have not chosen yet.

## What the rifle does now

- One shot to a click, a stronger one when the button is held, about 15 m. It alone goes through what the Catharsis grow (`Arms.Pierces`).
- `Crafting/Arms.cs` (`Grip.Rifle`, `ShellBreaker`), `Characters/Wielding.cs`, `Fighting.cs` and `Locomotion.cs` (stance, kick, `Fires()`), `Characters/Round.cs` (the round),
  `Space/SpaceFence.cs` (`Lines_up()`, the aim), `Frontier/Camp.cs` (`ArmReach`).

## What Orion does in phase 1

Ten attacks in a shuffled order (`Combat/MascarFight.cs`, `Patterns[1]`):

| Name | What it is | For the player? |
|---|---|---|
| Fires | four shots, or six that cannot miss | proposed: a burst at the end of three quick clicks |
| Butts | the butt of the rifle | proposed: when somebody is too close |
| Lobs | a grenade, to where they stood | proposed: on a key of its own |
| Leaps | onto them | proposed: the heavy attack, with Stamps |
| Stamps | a ring of force across the ground; one can roll through it | proposed, with Leaps |
| Charges | shoulder first, down the line he has marked | open |
| Holds | arms folded, a red ring; whoever is inside at the end cannot move | leave it to him |
| Conjures | three red lights that follow them | leave it to him |
| Pulls | he reaches out, and they come to him | leave it to him |
| Rains | Terra Imperia's guns, from orbit | leave it to him |

## Proposed for the story

Orion teaches it to the player when he is in the crew ("Let me show you how a Mascar uses a rifle"; the line is only an example).

## Ask before building

1. Which of the moves they want, and on which keys. Is Charges among them?
2. Only for the carapace rifle, or for other rifles as well if there are any later?
3. Who teaches it to somebody whose Orion is an enemy or dead (Croxian was killed)? Perhaps it is taken from him when he is beaten.
4. Does the player have to earn it, or does the rifle simply do it?
5. Will there be lines to record?

Also open, from the same evening: whether Darius Ancin should gain less health for each companion past three (`Sits_` in `Space/SpaceCommons.cs`, 8% each now).
The user came with seven companions and found that he "took ages to die".
