# Universal Sensitivity

One mouse sensitivity, everywhere. Tarkov quietly turns your sensitivity down while you sprint, jump,
crouch, go prone, or sit in the transitions between poses, and drains it further with your stamina
mid-sprint. This removes all of it: turning at a dead sprint feels exactly like turning while standing.

Jumping gets two extra fixes on top. Mid-air the game doesn't just cut your sensitivity: it turns the
body by easing it toward wherever you're looking instead of taking the turn outright, and it caps how
far any single frame is allowed to rotate — slow drags feel normal while fast swipes come out clipped.
The mod closes the easing gap the same frame and lifts the cap to what grounded states use, so an
airborne flick lands like a grounded one. The jump itself is left alone: height, takeoff timing and
the overweight penalty all still apply.

Free look is brought in line too. Vanilla alt-look ignores your sensitivity setting entirely and runs
at a speed the engine hardwires; here it rides your sensitivity, stepped up 3x — on the raw multiplier
alone the head crawls.

What it deliberately leaves alone: gear. Heavy armor and helmets that slow your turns still do, scopes
keep their aim sensitivity, and the weight system is untouched. The game runs those through a separate
path from the action penalties, so the cut is clean — this only removes what the movement states do.

No config; the numbers are the point.

## Install

Extract `UniversalSensitivity.zip` into your SPT folder. Client-side only — fine in a Fika group
without everyone running it.

Don't run it alongside Sprint Sensitivity Fixer; this covers everything that mod does and they'd both
compensate the same sprint.

## Build

`dotnet build -c Release` with the .NET SDK 10. `SptRoot` in the csproj points at an `SPT 5` folder two
levels up; pass `-p:SptRoot="<your SPT folder>"` if yours is elsewhere. Start the game once first so BepInEx
generates the interop assemblies the build references. Every build packs `UniversalSensitivity.zip` next to
the csproj and copies the plugin into that install; add `-p:SkipDeploy=true` to only pack the zip.

Built against SPT 5.0 (EFT 1.3.5.48982). SPT 5.0 runs the game on IL2CPP, so this version will not load on 4.x;
1.1.0 is the last build for SPT 4.1.
