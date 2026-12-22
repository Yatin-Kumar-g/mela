# Mela Empire · First Fair

Grow one balloon stall into a four-attraction Indian fair in landscape mode.

## Play the standalone demo

Download **Preview/Mela.html** using GitHub’s Download raw file button and open the saved file in a landscape browser. No server or external assets are needed. Browser storage must be available to resume later. This is a separate 2D economy demo. Its saves do not transfer to Unity.

Start with ₹3,000 after buying the balloon stall. Tap Collect to move sales into cash. Upgrade increases sales per second. Hire manager automates collection and earns for up to two hours away. Use the stall name at bottom left to cycle plots or tap a plot label. Build Ring Toss for ₹5,000, Chaat Corner for ₹14,000 and the Giant Wheel for ₹40,000. All four support ten levels.

## Unity project

1. Add the repository root to Unity Hub. Use Unity 6000.0.40f1 with Android Build Support, SDK, NDK and OpenJDK. The project uses the built-in renderer and legacy Input Manager. Keep Active Input Handling set to Input Manager or Both.
2. Open an empty scene and press Play in a landscape Game view. MelaGame launches after scene load and generates the world. Drag the ground to pan and pinch or scroll to zoom. Centre resets the view.
3. Run **Mela → Run economy checks** and check the Console for a pass.
4. Switch Build Profiles to Android. Choose **Mela → Build Android APK**. The menu creates a blank bootstrap scene and writes Builds/Mela.apk. The package identifier is provisional.

## Modules

- Fair.cs owns income, unlock order, costs, hiring and offline limits.
- Ground.cs creates the 3D models, paths, visitors and wheel animation.
- MelaGame.cs connects the HUD, camera, clock and local PlayerPrefs snapshots.
- Editor contains checks and Android build tooling.
- Preview contains the portable demo and its isolated Node smoke test. Run `node Preview/check.cjs` from the root. Browser APIs are simulated. With @napi-rs/canvas installed, an optional PNG output path renders the fairground layer.

## Milestone status

The preview logic was tested in Node. Unity compilation, Android packaging and physical-device controls still need validation. Test collecting before hiring, closing and reopening twice, resuming after pause, zooming near screen edges and reaching all four plots. Visitors are decorative. Sales run on a timer. Device time is trusted. The next increment should validate Android first, then connect queues and service speed to actual shop throughput.
