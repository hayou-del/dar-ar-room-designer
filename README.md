# Dar AR: Moroccan Room Designer

An iPhone-first university project for designing and previewing a Moroccan room.
The target demo uses one ARKit-capable iPhone, one room and a Cardboard viewer.

## Status

Repository scaffold and architecture. Unity project creation and iPhone device validation come next. No installable build is available yet.

## Development

Unity 6.3 LTS, C#, URP, AR Foundation and Apple ARKit XR Plugin 6.3.5, and Google Cardboard XR Plugin v1.36.0. The combined iOS build and mode switching must pass a device smoke test before furniture features are merged.

Install Git LFS, then run `git lfs install` and `git lfs pull` after cloning. Open the repository root in Unity Hub once the Unity project files have been added. Install iOS Build Support through Unity Hub. Export Xcode from Unity on Windows, compile on a macOS GitHub Actions runner, then sign the test IPA using the same AltStore workflow as Failles AR.

Keep main demonstrable. Use feature branches and pull requests. Track acceptance checks in GitHub Issues. Commit Unity .meta files, Packages and ProjectSettings. Store installable builds as release assets when distribution permits.

## Project scope

- Design a room at real-world scale and edit furniture without overlaps.
- Save designs locally, track example prices in MAD and export screenshots.
- Preview the saved room using Cardboard with gaze actions and day/evening lighting.
- Browse Moroccan furniture and décor with English, French and Arabic labels.

Screenshots, demo video and iOS build will be added after device testing. Record asset credits and redistribution permissions in [docs/ASSET-CREDITS.md](docs/ASSET-CREDITS.md) before adding third-party assets.

## Visual direction

Use the supplied moodboard as reference. Deep blue #163A6B and cream #F1E6CF are the interface base, with terracotta #B5532F for primary actions and restrained gold #C9A24A. Fassi uses indigo, green and gold; Marrakchi uses terracotta, warm dark accents and tadelakt; Chefchaouen uses blue-on-cream geometric tiles. The moodboard guides the assets and is not embedded as a texture.

## Validation gates

1. Validate ARKit floor tracking and metre-scale placement on the demo iPhone.
2. Validate Cardboard stereo and gaze in a separate test scene on the same phone.
3. Validate AR → VR → AR on device before committing to single-app delivery. If the combined build fails, keep a standalone on-screen walkthrough for the main app and validate Cardboard separately.
