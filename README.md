# Mela Empire · First Fair

Grow one balloon stall into a four-attraction Indian fair in landscape mode.

## Play the standalone demo

Download **Preview/Mela.html** using GitHub’s Download raw file button and open the saved file in a landscape browser. No server or external assets are needed. Browser storage must be available to resume later. This is a separate 2D economy demo. Its saves do not transfer to Unity.

Start with ₹3,000 after buying the balloon stall. Tap Collect to move sales into cash. Upgrade increases sales per second. Hire manager automates collection and earns for up to two hours away. Use the stall name at bottom left to cycle plots or tap a plot label. Build Ring Toss for ₹5,000, Chaat Corner for ₹14,000 and the Giant Wheel for ₹40,000. All four support ten levels.

## Camera and visitors

Drag the fairground to pan, pinch or scroll to zoom, and use **Centre** to reset. Arrow keys pan the map. The **+** and **−** buttons work without gestures. Cycle businesses with the name at bottom left to move to their counters. The amount above each register is that business’s cumulative sales. Tap the amount to select it. The wheel is visible from the beginning and remains idle until you buy it.

Each visitor walks to the back of a four-place queue, waits, advances one place after the preceding sale, pays and exits or boards. Follow their hat, hairstyle and clothes. The next wheel customers hold their positions while the previous batch rides. The simulation assumes steady demand and uses fixed routes, with visitor positions reconstructed from the saved ticket number and time. Boarding and unloading are stylised transitions.

## Ticket counters and Giant Wheel

Choose **Try wheel** in the demo to see the full fair immediately. **Back to fair** returns to your normal local save. Practice mode never writes to it.

Each business serves a continuously replenished queue. A bill takes one second. The label at the counter shows cumulative sales, while Collect transfers only the uncollected balance. A manager transfers payments automatically. Upgrades increase price per bill.

The wheel sells exactly ten tickets over ten seconds. After the last guest boards, five four-second rotations run, followed by five seconds for animated unloading. The queue waits until everyone exits. The 36-second cycle repeats. At level one this earns ₹5,000 per load. Managed offline earnings use the same cycle with the existing two-hour cap. Unmanaged counters pause while away. Old saves retain cash and unpaid balances, but previous collected revenue cannot be reconstructed.

## Unity project

1. Add the repository root to Unity Hub. Use Unity 6000.0.40f1 with Android Build Support, SDK, NDK and OpenJDK. The project uses the built-in renderer and legacy Input Manager. Keep Active Input Handling set to Input Manager or Both.
2. Open an empty scene and press Play in a landscape Game view. MelaGame launches after scene load and generates the world. Drag the ground to pan and pinch or scroll to zoom. Centre resets the view.
3. Run **Mela → Run economy checks** and check the Console for a pass.
4. Switch Build Profiles to Android. Choose **Mela → Build Android APK**. The menu creates a blank bootstrap scene and writes Builds/Mela.apk. The package identifier is provisional.

## Modules

- Fair.cs owns income, unlock order, costs, hiring and offline limits.
- VisitorRoute.cs determines the current state, place in line and seat for each visitor.
- Ground.cs creates the 3D models, paths, visitors and wheel animation.
- MelaGame.cs connects the HUD, camera, clock and local PlayerPrefs snapshots.
- Editor contains checks and Android build tooling.
- Preview contains the portable demo and its isolated Node smoke test. Run `node Preview/check.cjs` from the root. Browser APIs are simulated. With @napi-rs/canvas installed, an optional PNG output path renders the fairground layer.

## Milestone status

The preview simulation, FIFO ordering, camera gestures and register anchoring were tested in Node using simulated inputs. Unity compilation, Android packaging and physical-device controls still need validation. Test collecting before hiring, closing and reopening twice, resuming after pause, zooming near screen edges and reaching all four plots. The queues assume continuous demand. Boarding and exits use stylised movements between the platform and seats. Device time is trusted. The next increment should validate Android first, then add variable visitor demand.
