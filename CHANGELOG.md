# Changelog

## 0.1.9

Yassify is no longer updated. **Tailor** is its successor: it does everything Yassify does (YAS jiggle, the three fits,
Neolithe refits, backups) and a lot more.

- Install Tailor from the Husk & Bone link: `https://raw.githubusercontent.com/huskandbone/plugins/main/repo.json`
  (already have that link? Tailor is in the installer already). Then switch Yassify off.
- A small window says this once each time you play, until you press "Don't show this again". `/yassify tailor` brings
  it back.
- Yassify keeps working as it is if you'd rather keep it for now. Nothing else changes.

## 0.1.8

Yassify has a new install link.

- It's one link for every Husk & Bone plugin: `https://raw.githubusercontent.com/huskandbone/plugins/main/repo.json`
- Already have Yassify? You don't need to do anything. The link you installed it from keeps working and keeps getting every update.
- The first time you're in game after this update, a small window shows the link once, with a Copy button.
- To find it again: the how-to (`/yassify help`) has it at the bottom, or type `/yassify link`.

Nothing else changes: jiggle, fits and refits are exactly as in 0.1.7.

## 0.1.7

Back to 0.1.5's jiggle weights.

What happened

After 0.1.6, some tops came apart round the breasts, with gaps between parts that sit together. Changing breast size, or a loose or "Flowy" top, gave a boxy shape under the breasts.

What we found

0.1.6 evened out the breasts' share over each top's own triangles. On the body, every point at the edge of the breast has weight on both breast bones; 0.1.6 added the new weight to the main breast bone only. On a top saved with 0.1.6, 41% of the points at the edge of the breast were on that one bone, against none on the body. Those points can bend differently from the skin, and from the parts next to them, when the breasts change size.

What 0.1.7 changes

- The jiggle weights are made exactly as in 0.1.5. The soft edge from 0.1.6 is gone for now; it will come back once it's been checked in game.

For a top you saved with 0.1.6: open Backups and press Restore on the copy from before that save. Saving it again in 0.1.7 is not enough, because the weights 0.1.6 added stay in the file.

## 0.1.6

Fix: a hard, chunky outline round the breasts on some tops.

What happened

On some tops the breasts were shaded with a hard edge round the bottom and sides, standing still or moving. Other tops looked fine.

What we found

Under the breast the skin folds in, and the body's breast weight changes fast there: about half on the breast bone on one side, none on the ribs on the other. Yassify copied that onto the cloth point by point.

- Tops with many small triangles get a smooth fade.
- Coarser tops have points about 2 cm apart there, so one point landed on the breast and the next one under the fold: the whole change happened across a single triangle. The Darkin Crush shirt went from about half to nothing in one step.
- Cloth that bridges the fold instead of following it in took the weight of whichever side was nearest, so neighbouring points flipped between "breast" and "ribs".

What 0.1.6 changes

- The breasts' share now fades over a few of the top's own triangles, so even a coarse top gets a soft edge. On the Crush shirt the biggest step between neighbouring points is 24% instead of 41%. The middle of the breast keeps almost all its bounce (69% instead of 72%).
- Cloth sitting off the skin takes the breasts' share from the skin around it (3 cm), not just the one closest spot. On a halter top: 253 hard steps down to 19.
- Only the breasts' share changes. Every other bone's weight stays as it was. Cloth lying on the skin stays within about 7% of the skin's own share (8% at most on the Crush shirt), so it still moves with it.
- Works for every fit ("As made", "Hugs the skin", "Flowy"). "Flowy" didn't even out the breasts before.

For a top you yassified before: open it, tick "Add YAS jiggle" on the Jiggle tab and save. The edge is smoothed on the saved piece, so you don't need the original back.

## 0.1.5

Fix: bones Yassify added could lose their names when the piece went through a Penumbra item swap. Save a yassified piece once in 0.1.5 before you swap it.

What happened

A pair of pants was yassified, then item-swapped in Penumbra onto another item. After the swap, the thigh and the front of the foot moved with the wrong bone (it looked like they followed the head). Yassifying the swapped pants again didn't help.

What we found

The game finds each bone by its name. Yassify added the names of the YAS bones with a little padding after each one. The game doesn't mind that, so the piece looked fine. But Penumbra reads the list of names a different way, and the padding made it stop before the last names. When Penumbra rewrote the piece (an item swap, or saving in Advanced Editing), those bones were saved with no name at all.

What 0.1.5 changes

- Bone names are now stored back to back, the way the game's own files have them, so Penumbra reads every one.
- Opening a piece saved by an older Yassify says so. Saving it - even with no other change - tidies its names, so you can swap it safely afterwards. The Backups list shows it as "name fix".
- If a piece already lost bone names (it was swapped after an older Yassify), a note at the top says how many. The old names can't be read back from the file, so yassifying it again won't fix it. Put back the piece from before the swap, save it once in 0.1.5, then swap it again.

Checked on the pants that showed it: the yassified pants from before the swap read back with every bone named after a 0.1.5 save, and the already-swapped pants are flagged with their 11 unnamed bones. Pieces Yassify hadn't touched save exactly as before.

## 0.1.4

New: a heads-up when two YAS skeletons are switched on at once.

Why

Your character can only use one skeleton. With two mods switched on that each bring a YAS skeleton, Penumbra picks one of them, and whatever was made for the other runs on a skeleton it wasn't made for. That can look fine for a while, then show up as jiggle or poses going wrong - with nothing to say why.

What Yassify does now

- It looks through your Penumbra mods for ones that bring a YAS skeleton, and checks which of them are switched on in your character's collection, with the option that brings the skeleton picked.
- If two or more are on for the same race, a note at the top names them. Neolithe YAS has the most up-to-date YAS skeleton, so the advice is to keep that one and switch the other mod off - or, if you use a different one on purpose, to switch off the one in Neolithe YAS.
- Yassify never switches a mod off for you. "Got it" hides the note until you start the game again, and it goes away by itself once only one YAS skeleton is on.
- IVCS skeletons, and skeletons for minions, mounts and weapons, don't count.

No note means nothing was found - there is nothing to do.

This was checked on test mods covering each case, and against a real mods folder for what counts as a YAS skeleton. Reading your collection from Penumbra can't be tried outside the game, so that part is new in the wild: if the note shows when it shouldn't, or stays away when it should show, please tell us.

## 0.1.3

"Let a point hold 8 bones" now works on many more pieces, and one kind of odd model can no longer trip Yassify up. Nothing to redo - just update.

What happened

On some pieces "Let a point hold 8 bones" (Jiggle > Extras, on by default) quietly did nothing: the piece kept 4 bones a point. YAS jiggle still got added, only with less room for it: each point kept just its 4 strongest bones.

What we found

Some tools that make model files round the file up with empty space at the end. Yassify treated anything after the model's last part as data it didn't understand and left such a file alone, to be safe. Empty space is harmless, though, and it is common: every Bibo+ body has it.

Separately, one necklace turned up that says it has one level of detail and then carries parts for two more. Reading those parts could make Yassify stumble.

What 0.1.3 changes

- Empty space at the end of a model no longer blocks the 8 bones. Anything there that isn't empty still does, as before.
- Parts a model's own header doesn't count are read safely, or skipped when their data isn't really in the file.
- Nothing else is different. Pieces that already got 8 bones come out the same as before.

In numbers, on 101 real models (bodies, tops, bottoms, hair, hats, accessories): of the 60 that keep 4 bones a point, 0.1.2 gave the 8 bones to 36 and 0.1.3 gives them to 59. The one left is that necklace, which really does carry extra data. All 101 can have YAS jiggle added and read back correctly.

What to do

1. Update Yassify (Dalamud does it for you, or /xlplugins > Installed > update).
2. Optional: a piece you saved before keeps working as it is. If you'd like it to have the extra room, open it and press "Save into my mod" again.

This was checked on the model files themselves. It hasn't had a full run in game yet.

## 0.1.2

Fixes the chest switch ("Let it bounce" / "Keep my chest still in this top") doing nothing on a current Penumbra. Please update, then press "Put them right" if Yassify shows it.

What happened

You flipped the chest switch on a top, Yassify said it was saved, and in game nothing changed.

What we found

Penumbra used to keep a mod's options in several files: a default_mod.json and one group file per option group. A current Penumbra keeps them all in the mod's meta.json, and leaves the old files behind renamed .bak. Yassify only knew the older layout. On a mod in the new one it found no options, started a default_mod.json of its own and put the switch there - a file Penumbra no longer opens. So the switch was saved, and never read.

Jiggle, fits, sliders and refits were not affected: those change the model file itself.

What 0.1.2 changes

- The chest switch is saved into meta.json, in the option that brings the top (or the mod's default option). Everything else in meta.json stays as it was.
- Switches an older Yassify left in a default_mod.json are found when you open the window. One button, "Put them right", moves them into each mod's own options, with a backup. Nothing is deleted - the old file stays where it is, Penumbra ignores it.
- Refit reads your body's shapes from meta.json only on such mods, never from a leftover old file.
- Mods still in the older layout work as before.

What to do

1. Update Yassify (Dalamud does it for you, or /xlplugins > Installed > update).
2. If a line about chest switches shows under the banner, press "Put them right".
3. No line means nothing was waiting.

This was checked on the option files themselves: a test mod in the new layout, and 23 real mods read and written back unchanged. It hasn't had a full run in game yet - if a switch still doesn't take, please tell us which top.

## 0.1.1

Fixes creased skin after "Add YAS jiggle". Please update, then re-save the pieces you made with 0.1.0 (see "What to do").

What happened

After adding YAS jiggle to a top, the skin over the chest came out creased in game. The same top without YAS was fine. The culprit turned out to be the option "Let a point hold 8 bones" (Jiggle > Extras), which is on by default.

What we found

Every point of a model keeps two lists: the bones it follows, and how strongly it follows each one (its weights). Many pieces keep 4 of each per point. "Let a point hold 8 bones" changes both lists to 8, so YAS bones have room next to the ones already there.

Models store those 4 weights in one of two formats. Yassify 0.1.0 only recognised one of them. On a piece that uses the other, it changed the bone list to 8 and left the weights at 4. A model whose two lists don't match isn't something the game is built to read, and in game it showed up as creased skin - on the chest first, because that's where physics moves the bones even when you stand still.

Two more things made it hard to spot: Yassify still said "Points can now hold 8 bones", and the piece didn't even get the extra room - only the 4 strongest bones were kept, the same as with the option off.

It isn't rare. Of the 52 models we tested against (tops in many body sizes, bottoms, hair), 30 came out half-changed with 0.1.0. With 0.1.1: none.

What 0.1.1 changes

- Both lists now go to 8 together, whichever format the weights are in. The piece's shape and the weights it already had stay exactly as they were.
- Pieces that 0.1.0 saved half-changed get repaired. Open one and Yassify tells you; "Save into my mod" puts it right, with or without other changes. The file as it was goes to Backups first, like every save.
- Nothing else is different. With the option off, and on pieces 0.1.0 already handled correctly, you get the same file as before.

What to do

1. Update Yassify (Dalamud does it for you, or /xlplugins > Installed > update).
2. Open each piece you saved with 0.1.0. If the status line says "This piece was saved by an older Yassify that left its 8-bone change half done", press "Save into my mod".
3. No message means that piece was fine all along.

Prefer a clean start? Backups > Restore puts the piece back to how it was before Yassify, and you can add the jiggle again.

This was checked on the model files themselves (before and after on all 52, and by reading the results back with a separate tool). If a piece still creases after you re-save it, please tell us which one.

## 0.1.0

First release: YAS jiggle for the outfit you're wearing, three fits, sliders per area and per part, Neolithe shape refits, live preview, saving into the mod with backups.
