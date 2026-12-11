# Android build and installation

This fork is a Unity 2022.3.30f1 project. The Android workflow is in
`.github/workflows/build-android.yml`.

## Build with GitHub Actions

The workflow requires a Unity license. Do not put Unity credentials in source files
or send them in chat.

1. In Unity Hub on a computer, sign in and activate a Unity Personal license:
   Preferences/Settings -> Licenses -> Add -> Get a free Personal license.
2. In your GitHub repository, open Settings -> Secrets and variables -> Actions.
   Add these **repository secrets**:
   - `UNITY_LICENSE`: the full text of the activated Unity `.ulf` license file.
   - `UNITY_EMAIL`: the email address of the Unity account.
   - `UNITY_PASSWORD`: the Unity account password.
3. Open Actions -> Build Android APK. Select the `feature/stealth-disarm` branch
   when available and run the workflow. If the first automatic run was skipped
   because secrets were not present yet, open that run and choose Re-run jobs.
4. When it finishes successfully, open the run's Artifacts section and download
   `Grandma-Horror-Stealth-Android-APK`. Extract the ZIP; it contains the APK.

The workflow uses Unity 2022.3.30f1 and produces an APK with ARMv7 and ARM64
architectures. The project is configured as a separate app package:
`com.mozrgat680.grandmahorror.stealth`.

## Install on Android

1. Transfer the APK to the phone.
2. Open it from Files/Downloads.
3. When Android asks, allow the Files/Browser app to install unknown apps.
4. Return to the APK and tap Install.
5. Launch **Grandma Horror Stealth** from the app list.

The first version is a test build. A debug-signed APK is suitable for direct
installation; a private release keystore should be configured before publishing
or distributing updates widely.

## In-game feature

- Collect the Hammer or Cutters using the existing interact/pickup control.
- The collected tool is automatically equipped and appears in front of the camera.
- When carrying one, approach Grandma from behind, outside her detection cone,
  at roughly 0.9-1.6 world units.
- A separate action button appears only while the rear-approach conditions remain true.
- If Grandma sees the player, starts chasing, or the player is hiding, the button
  disappears and cannot be activated.
- Use the tool-switch button after collecting both tools.
- Stun durations default to the crossbow timing profile: Easy 120s, Normal 60s,
  Hard 30s, Extreme 15s. The optional shotgun profile is Easy 150s, Normal 90s,
  Hard 60s, Extreme 30s. The profile is adjustable in the Inspector.

## Important implementation notes

The original repository has no weapon system, no crossbow/shotgun implementation,
and no exposed difficulty controller. The new tools and action are installed at
runtime in the Game scene. The difficulty selector is added to the main menu.
The prototype's Grandma model is a simple mesh, so the takedown uses a procedural
fall/recovery pose and the tools use simple generated models. It is not a custom
motion-captured Granny animation.

No Unity Editor or Android build toolchain is available in this editing session,
so an APK has not been compiled or run on a physical phone here. GitHub Actions
will compile it after the repository's Unity license secrets are configured.
