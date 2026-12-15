# Demo Guide

## Monster Atelier

Select an installed pack and one of its ten character portraits. The gallery shows Idle, Happy, Cry, Walk, Attack, Jump, Hit and Death, with frame counts and playback rates. Pause freezes previews; Replay restarts Death. Open Playground to test the character in the woodland side-view scene.

Playground controls: A/D or left/right move; Space/W/up jumps; J attacks; H celebrates; C cries; F plays Hit; K plays Death; R respawns. Buttons provide the same actions. The Animation button cycles forced states. Death holds the last pose and locks ordinary controls until respawn. Playground movement, jump impulse and gravity preserve the website presentation scale.

## Mini Survivor setup and controls

Choose a hero and four enemy slots from all installed packs. Slots start at 25% each. Sliders always total 100%; changing one redistributes the remainder proportionally. A 0% slot never spawns. Random Character chooses uniformly from all installed characters at every spawn and uses its matching standard projectile. Fixed characters retain independent projectile selection and portrait previews. Changing a fixed character resets its projectile to its default. Set All copies character/projectile/attack settings from slot 1 while retaining each slot's spawn share.

Contact Damage and Projectile Attack are independent and initially enabled. Projectile Attack cycles Off / On / Random; Random rolls once per enemy with 50% probability.

Use WASD/arrows to move. The setup and pause menus select Auto Aim or Mouse Aim. Both fire automatically: Auto Aim fires at the nearest in-range enemy and waits when none is available; Mouse Aim keeps firing toward the cursor and shows a dashed aim indicator. Esc pauses. Music and sound effects have separate saved volume controls. Quit returns to the demo menu. Rerun retains setup and starts fresh progression.

## Arenas and camera

A player-following orthographic camera displays approximately 42.67 x 24 world units (orthographic size 12) inside a circular arena with a 40-unit diameter. Choose Woodland Clearing, Crystal Cave or Ancient Ruins. Each uses ten independent border motifs (six original plus four additions) across background, middle and foreground layers. The decorative outer ring and floor extend beyond the camera at every edge and corner. Border props have no colliders; the center remains open. Friendly units and border-kill drops are clamped radially inside the circular walkable arena. Characters physically collide, with no friendly fire.

Enemies spawn outside the current camera viewport from all directions and pursue the nearest living hero/minion. Without Contact Damage they stop near 5.5 units and resume pursuit beyond 6 units, without retreating. Enemies with neither attack wait passively at that distance. Border kills place XP and pickups inside the walkable arena. Projectiles retire when their hits/range are exhausted or they leave the moving camera view.

## Combat and scaling

Initial hero: 100 HP, 10 damage, 2 salvos/s, movement speed 4, armor 0 and regeneration 0. Initial projectile: one shot, speed 10, range 6 and Pierce 0. Parallel projectiles are spaced 0.3 world units apart.

Initial enemy: 30 HP, 5 contact damage, movement speed 1.5, ranged interval 2 seconds and ranged range 6. Enemy projectiles deal half scaled contact damage before armor. Every minute adds 25% of base enemy HP and 10% of base enemy damage. Enemy movement speed adds 10% of base every three active minutes, capped at +100% after thirty minutes; existing and new enemies share this scaling.

Base spawn frequency starts at 1/s, adding 10% of base per minute through minute ten and 2% per minute thereafter. Multiply by `1 - 0.4 * weightedRangedShare`, where On contributes 100%, Random 50% and Off 0% of the configured slot share. Select the pending enemy once, then wait `1 / rate` seconds for melee or `1.6 / rate` for ranged. Factor 1.6 means 25% higher ranged spawn frequency than the previous factor 2. Spawn Rate cards multiply this adjusted frequency by `1 + 0.1 * stacks`; there is no cumulative per-enemy growth loop.

Damage after armor is `rawDamage * 100 / (100 + 10 * armor)`. Heroes/minions have 0.5 seconds of hit immunity; enemies have 0.1 seconds. Injured actors show a bar above their sprite until fully healed. Pierce adds distinct enemy hits; the same projectile cannot hit the same enemy twice. Attack animation overrides Walk while movement continues; Hit and Death take priority. Dead enemies/minions emit a pooled sparkle burst when their held death animation finishes and they despawn.

## XP and cards

Every defeated enemy leaves a 10-XP stone, initially collected within 1.5 units. First level costs 30 XP, then +15 per level. Overflow is retained and multiple gained levels queue sequentially. Each gained level grants one banked reroll. Level Up pauses combat and offers distinct eligible cards; select exactly one. Reroll costs one saved charge and may offer previous cards again.

| Rarity | Card | Per selection | Limit |
| --- | --- | --- | --- |
| Common (89% rarity weight) | Life Increase | +20 max/current HP | None |
| Common | Damage | +20% base damage | None |
| Common | Regeneration | +1 HP/s | None |
| Common | Armor | +1 | None |
| Common | Pick Up Range | +25% base pickup radius | +4 |
| Rare (9% rarity weight) | Projectile Count | +1 per salvo | +5 (six total) |
| Rare | Pierce | +1 enemy | +5 |
| Rare | XP Increase | +10 percentage points | +10 |
| Rare | Range | +10% base targeting/flight range | +10 |
| Rare | Attack Speed | +20% base salvo rate | +4 (+80%, 3.6 salvos/s) |
| Rare | Greater Pick Up Range | +50% base pickup radius | +2 |
| Rare | Greater Damage | +40% base damage | +4 |
| Super Rare (2% rarity weight) | Double Target | +1 automatic target direction | +2 |
| Super Rare | Minion | +1 living ally | Three alive |
| Super Rare | Walk Speed | +10% base movement speed | +3 |
| Super Rare | More Options | +1 card offered; still choose one | +2 (five offers) |
| Super Rare | Increase Spawn Rate | +10% base spawn frequency | +5 |

Each draw rolls an available rarity then an eligible card within it. Already offered cards are excluded. Exhausted rarity categories are reweighted; capped cards never appear. Offers contain fewer cards only if too few distinct kinds remain eligible. All percentage stat upgrades add from their base values. Both pickup-range rarities combine for a maximum radius of 4.5 units. Common/Rare Damage also add to the same base. Life increases current HP by the same amount as max HP, without fully healing.

Double Target fires a full parallel salvo at each extra distinct nearby enemy. Missing targets produce no extra salvo. Minions are random characters from all installed packs, with duplicates allowed and matching standard projectiles. They follow the hero, target independently and inherit permanent offensive upgrades, HP, armor and regeneration, including later upgrades. They start with full HP. Dead minions free a slot and re-enable the Minion card. Temporary pickup effects do not transfer to them.

## Pickups and effects

Each enemy kill independently rolls the configured pickup chance (default 10%, slider 0-100%). At most one pickup drops, uniformly among enabled types. All four types start enabled; disabling all prevents drops. XP stones are independent of the pickup chance.

- Health Potion heals 30% of the maximum HP at collection over 15 seconds, in addition to permanent regeneration, capped at maximum HP.
- Speed Boost multiplies current permanent speed by 1.25 for 15 seconds.
- Damage Boost multiplies current permanent damage by 1.25 for 15 seconds.
- Collect All attracts every existing XP stone and other pickup toward the hero, then collects them. Attracted items do not expire in flight.

Only the hero receives temporary effects. Repeated types refresh to 15 seconds without stacking magnitude or adding time. Different types coexist and HUD icons show remaining duration. Uncollected ordinary pickups expire after 60 active seconds. Collection uses the upgraded pickup radius. All world timers, attraction and particles pause with combat. Health, Damage and Speed pickups use their own sprite particles and distinct original synthetic sound cues. Collect All has its own sound and sparkle feedback.

## Score, saved history and run statistics

Score is full active survival seconds plus ten per defeated enemy, including minion kills. Projectiles Fired counts every actual friendly projectile, including extra salvos and minions. Projectile Hits counts each unique friendly-projectile/enemy contact, including Pierce and contacts blocked by enemy immunity; it can exceed projectiles fired. Rerolls Collected counts awards, Used counts successful rerolls, and the HUD displays the remaining bank. Pickups Collected counts the four power-up types; XP stones are represented through XP progression.

Each started run is saved exactly once on Death, Quit, active Rerun, application quit or scene teardown. The menu retains the latest five runs, newest first, plus a separate all-time personal best which survives eviction from the latest five. Best is ranked by score, then level and survival time. Details buttons show full statistics, pickup breakdown, arena, aiming mode and end reason. Records store stable character IDs and names; a removed pack uses a placeholder avatar.

Persistence uses local PlayerPrefs per installation/browser origin, with no server or cross-site synchronization. Existing legacy records retain score/level/time; unavailable detailed counters display a dash. The best available legacy result seeds the personal best. Automated tests preserve the user's original saved history.

## Links, Exit and verification boundary

Shared SocialLinks settings configure Website, Instagram, X and YouTube buttons in the main menu, Atelier, pause and results. WebGL source opens links in a separate tab; actual browser behavior awaits a later build test. Exit stops Editor Play Mode or quits a native application; WebGL hides Exit.

This iteration creates no player builds, packages, exports or publications. Use `survivor`, `survivor-check`, `smoke` and `layout` with `Tools/editor_job.py` while the project is open in Unity. The authoring action imports shared demo additions/settings only. Separate generate/export/windows/webgl commands are outside this iteration.
