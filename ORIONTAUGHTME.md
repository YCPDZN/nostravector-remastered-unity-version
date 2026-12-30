# ORIONTAUGHTME: the carapace rifle with Orion's way of fighting

**Built on 29 December 2026.** His twelve lines were recorded on 30 December and are in. What is left is whatever the user wants changed after playing it.

## What the user has decided

- All five moves that were proposed: the burst, the butt and the grenade, the leap with the stamp, and the shoulder charge.
- Orion teaches them, in a short scene.
- Whoever killed Croxian has no Orion and does not get them: that is the price.
- The lines were written for them, and they record them.
- On 30 December they asked for the crossed arms as well. Orion keeps the red lights, the pull and the guns from orbit for himself.

## The moves

| Press | Move | Worth in plain shots |
|---|---|---|
| three quick clicks | two shots, then a burst of four | 1, 1 and 4 x 0.62 |
| click with somebody within 1.9 m | the butt | 1.25 |
| hold and let go | a leap onto whoever is within 9 m, and a ring of force 4.6 m wide; farther off it is the strong shot of before | 2.1 to 2.6 |
| sprint and click | the shoulder, for about 7 m, through whoever is in the way | 0.75 each time |
| R, or guard and click | a grenade, 3.6 m wide, every 6 seconds | 2 |

| Z, or guard and use | arms crossed: after a second whoever is within 10.5 m and in sight cannot move for 2.6 s (bosses and the Commander 1.9), and six rounds go into them; no blow puts them off, but it hurts. Every 14 seconds, or 4 when nobody was caught | 6 x 0.62 |

They work in space, aboard, in the mountain and the bases, in every bout, and on Earth. All of them break a Catharsis shell.
Without the lesson the rifle is what it was. The numbers are in `Characters/Drill.cs` (`Force`, `Length_`, `Beats_`) and at the top of `Combat/Shell.cs`.

- `Characters/Drill.cs`: the moves of the body. `Combat/Shell.cs`: the grenade and the ring of the leap. `Combat/Stasis.cs`: the ring of the crossed arms, and what is round whoever is held (`Binds` in `Bout`, `Brood`, `MarsBeasts`, and `Stills_him` for bosses). `Bout.Blast`: a grenade in a bout.
- `Space/SpaceRifle.cs` and `Frontier/RifleWay.cs`: which press means what, in space and on Earth.
- `Space/SpaceLesson.cs`: the scene (`StationProgress.orionTaught`). It comes 7 seconds after they go aboard, or 11 after they wake from Zark's nightmare, if Orion is aboard.
- To look at it: Tools > Nostravector > MC Irie's plan > Orion and the rifle. Tests: `sim3.dll rifle`.

## His lines

Recorded, as `Assets/Nostravector/Resources/Mascar/Lesson_1.mp3` to `Lesson_12.mp3`. Each move begins so many seconds into its line (`Hint_.at`), so that it falls on the right words.

1. You look like you've seen the devil. Come here. This always helped me.
2. That's a fine rifle. And you've been using it like a broom. Give it here.
3. Two shots to make them flinch. Then four more, while they're still flinching.
4. Nobody tells Nico about that wall.
5. Someone gets too close? The other end works just as well.
6. In a hurry? Don't go around them. Go through them. Shoulder first.
7. And when they think they've got room, you take it away from them.
8. Ha! Fifty-eight years old. My knees are going to hate me for that.
9. It throws grenades, too. Not in here, obviously.
10. I taught Croxian all of this, you know. He still drops his shoulder too early.
11. Here. It's yours again. Bring it back in one piece. And yourself.
12. This one's my favourite. Cross your arms, let it hum, and nobody goes anywhere. (said between 8 and 9)

## Still open

Whether Darius Ancin should gain less health for each companion past three (`Sits_` in `Space/SpaceCommons.cs`, 8% each now).
The user came with seven companions and found that he "took ages to die".
