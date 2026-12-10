
# [![](https://raw.githubusercontent.com/FFXIV-CombatReborn/RebornAssets/main/IconAssets/NSR_Icon.png)](https://github.com/FFXIV-CombatReborn/NoSillyReborn)

**No Silly Reborn**

![Github Latest Releases](https://img.shields.io/github/downloads/FFXIV-CombatReborn/NoSillyReborn/latest/total.svg?style=for-the-badge)
![Github License](https://img.shields.io/github/license/FFXIV-CombatReborn/NoSillyReborn.svg?label=License&style=for-the-badge)
[![](https://dcbadge.limes.pink/api/server/p54TZMPnC9)](https://discord.gg/p54TZMPnC9)

No Silly Reborn is a Dalamud plugin for Final Fantasy XIV. It checks each action you press against a set of rules for your current job. It either swaps the press for the action your buffs or combo have made available, or blocks a press that would be wasted. The rules are built in, and you can turn each one on or off. It never uses actions on its own. It is on as soon as it is installed.

## Features

- Reroutes a press to the right action, such as Refulgent Arrow while Hawk's Eye is up on Bard, but only when the game says the replacement can be used right now. Otherwise the press goes through unchanged.
- Blocks presses that would waste a resource, such as a second Lightspeed on Astrologian while the buff from the first is still up. A blocked press queues nothing and spends nothing.
- Press and hold casting: holding a hotbar keybind or controller button keeps queuing that slot until you let go, so you don't have to mash it. Off by default; turn it on in the main window (`/nsr`) or with `/nsr hold`.
- Does nothing in PvP.

## Commands

`/nosilly` and `/nsr` are the same command and take the same options.

- `/nsr` opens or closes the main window (see Settings below).
- `/nsr on`, `/nsr off` and `/nsr toggle` turn No Silly Reborn on or off without opening the window, which makes them easy to put in a macro. A chat line confirms the change, and the setting is kept after a restart.
- `/nsr hold` turns press and hold casting on or off. `/nsr hold on` and `/nsr hold off` set it directly. This setting is also kept after a restart.
- `/nsr rules` opens the main window on the rules for your current job.
- `/nsr activity` opens the activity log.

## Settings

The main window holds these settings, along with appearance options such as accent color and scale.

- Guard my inputs: the master switch, the same as `/nsr on` and `/nsr off`. On by default.
- Rules are grouped into pages by role: Tanks, Healers, Melee, Physical Ranged and Magical Ranged. On each page every job has its own switch, and each rule under it has one too. Turning a job off turns off all of its rules.
- The activity log lists every press No Silly Reborn blocked or rerouted this session.
- Only in combat: when on, inputs are only checked in combat. Off by default.
- Check macros too: when on, actions used from macros are checked as well. On by default.
- Press and hold casting, the same as `/nsr hold`, plus how long a button must be held before it repeats (0.2 seconds by default) and whether off-GCD abilities repeat too (off by default).
- Feedback: blocks and reroutes each have their own choice of an on-screen notice, a chat line or nothing. By default a block shows an on-screen notice and a reroute shows nothing.

## Installing
- Enter `/xlsettings` in the chat window and go to the Experimental tab in the window that opens.
- **Scroll past the DevPlugins section to the Custom Plugin Repositories section.**
- Copy and paste this link into the first free text input field.
```
https://raw.githubusercontent.com/FFXIV-CombatReborn/CombatRebornRepo/main/pluginmaster.json
```
- Click on the + button and make sure the checkbox beside the new field is ticked afterwards.
- **Click on the Save-icon in the bottom right.**

Following these steps, you should be able to see all plugins from that repository in the Available Plugins tab of the Dalamud Plugin Installer (`/xlplugins`).
No plugins will be installed, you have just made them available. Search for No Silly Reborn there and click Install.

## Want to contribute?

- Create a fork
- Make your changes
- Test the changes
- Create a PR and point it to main
