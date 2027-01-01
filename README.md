# Shoutcast Directory 0.9.5.999 for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/music/shoutcast-directory
- Original author(s): technick, vertiger, splatterpop
- Licence: Freeware (per the original extension listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Clean-room 1.39 rebuild of Shoutcast Directory (author Technick, version 0.9.5). The retired yp.shoutcast.com directory is replaced by the public Radio Browser API.

| Item | Value |
|---|---|
| Version | 0.9.5.999 |
| Package | `ShoutcastDirectory-0.9.5.999.mpe1` |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | x64 loads DLL, opens window 2345 on Titan and displays 80 live Radio Browser stations with selection highlight and status count |
| MPE1 probe | Preflight PASS; install/uninstall probe OK |
| Extension GUID | `7486cf9c-d4c0-4312-93a3-23a1d0dd6d9a` |

## Behaviour
- Loads up to 80 working stations ordered by click count; optional tag filter in MediaPortal.xml section `shoutcast`, key `tag`.
- Selecting a station plays its stream URL through MediaPortal's player.
