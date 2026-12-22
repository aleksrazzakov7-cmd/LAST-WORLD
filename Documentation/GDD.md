# LAST WORLD — Game Design Document

## 1. High concept

A realistic 3D survival RPG for Android. Explore a persistent post-catastrophe world, survive its threats, build a home, develop skills, uncover the truth and decide how to deal with other survivors.

## 2. Pillars

- **Survival with purpose:** hunger, thirst, temperature, injury and fatigue support exploration rather than becoming constant busywork.
- **Player freedom:** explore, craft, build, trade, fight, cooperate or avoid conflict.
- **Consequences:** death, faction choices and resource decisions matter.
- **A living world:** NPCs, creatures, weather and player-built structures make locations feel used and changed.
- **Mobile performance:** scalable visuals and streamed world areas.

## 3. Modes

### Single-player
- Story campaign, side quests and NPC relationships.
- Separate save slots.
- Death does not erase the entire story save; the exact single-player penalty is to be tuned.
- World events and faction state persist within the save.

### Online
- Shared persistent world.
- Open PvP in most world areas, with clearly marked protected exceptions only if needed for basic onboarding.
- Groups, clans, trade, cooperative building and PvE.
- Hardcore death: lose carried personal inventory and equipment and restart character progression. Group structures remain and can be transferred to eligible members. Personal structures need a fair decay/protection rule to prevent instant deletion.

## 4. Player

- Custom character creation with both body types/sex options, face, hair, clothing and accessories.
- First-person and third-person cameras.
- Movement: walk, run, crouch, jump and interact.
- Equipment slots: head, torso, legs, feet, backpack and hands.
- Skills: strength, endurance, medicine, engineering, shooting, stealth and survival.

## 5. Survival

Core values:
- Health
- Hunger
- Thirst
- Stamina
- Body temperature
- Fatigue

Additional conditions:
- Bleeding
- Infection
- Radiation

Environmental interactions include wet clothing in cold weather and increased stamina cost from heavy backpacks. UI should communicate urgent threats without filling the screen with meters.

## 6. World

First region: **Sector 7**.
- Abandoned town and residential streets.
- Forest and hunting cabins.
- Military checkpoint.
- Industrial area and warehouse.
- Underground research facility.
- Small survivor settlement.

Use world streaming/chunks and level-of-detail systems. The first prototype should be a compact slice, not the entire region.

## 7. Items and inventory

Items have a name, icon, category, stack size, weight, durability, rarity and description. Support player inventory, clothing slots, backpacks, containers, crates, vehicle storage and base storage.

Initial item examples: bandage, canned food, flashlight, battery, axe, wood, stone and water.

## 8. Crafting and building

Crafting categories: tools, survival supplies, medicine, equipment, building parts and mechanical components. Some recipes require workbenches.

Free modular building pieces:
- Foundations, floors, walls, windows, doors, roofs and stairs.
- Fences, storage, traps, generators and workshops.
- Placement checks, durability and access permissions.

## 9. Combat and AI

Real-time melee and ranged combat. Weapons need handling, reload, durability, stamina cost, hit reactions and readable feedback.

AI states: idle/patrol, investigate sound, search, chase, attack, retreat and return. Infected react to noise and light. Wildlife can forage, flee, defend itself or hunt. Human NPCs can trade, patrol, cooperate or become hostile based on circumstances.

## 10. Vehicles and electricity

Vehicles can be found and repaired using fuel, parts, batteries, wheels and tools. Vehicle systems include lights, trunk, locks and damage.

Electricity uses generators, fuel, batteries, cables, lights, doors, alarms and radios. Networks have power limits and can overload.

## 11. Online architecture

The server must be authoritative for important online state: player position validation, inventory, building permissions, combat outcomes and world persistence. The client must not be trusted to decide valuable outcomes.

Future services:
- Authentication and sessions.
- World and player state.
- Inventory and trading.
- Chat and groups.
- Database and backups.
- Abuse prevention and anti-cheat.

## 12. Mobile performance targets

Initial target: stable 30 FPS on supported devices, with scalable options for stronger phones. This is a target, not a guarantee.

Use LOD, occlusion culling, GPU instancing, baked lighting where practical, texture atlases, object pooling, limited active AI and adjustable draw distance. Profile on real devices early.

## 13. First playable scope

- One compact area of Sector 7.
- One controllable survivor.
- First- and third-person camera.
- Basic movement and interaction.
- Four survival values: health, hunger, thirst and stamina.
- A small set of collectible resources.
- Basic inventory and item pickup.
- One simple enemy type.
- Opening mission of Chapter 1.
- Local save/load.

Online multiplayer, full character creator, vehicles, large-scale building and the full story campaign come after the core loop is proven.
