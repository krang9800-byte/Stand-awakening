STAND AWAKENING — WebXR Browser Build

This is a browser-based WebXR prototype intended for Meta Quest Browser on Quest 3S.
It is not playable in the ChatGPT preview because the preview cannot access your headset's
WebXR session or motion controllers.

HOW TO PLAY ON QUEST 3S
1. Host index.html on an HTTPS static website (WebXR requires a secure context).
   Examples of static hosting: GitHub Pages, Netlify, or Cloudflare Pages.
2. Open the HTTPS page in Meta Quest Browser on your Quest 3S.
3. Press ENTER VR and accept the browser's VR prompt.
4. Pick your Stand and press AWAKEN STAND, then press ENTER VR.
5. Left stick moves, right stick turns. Walk up to the enemy.
6. PUNCH: swing your fists into the enemy. Fast first swing = heavy punch with knockback.
   Keep swinging for a barrage, then stop for a big finisher (8+ hits).
7. Trigger = Stand ability, left grip = dash, right grip = ultimate, X/A = summon or dismiss.
8. TIME STOP: press B or Y (costs 50 energy, 20 s cooldown). The enemy freezes for 3 seconds.
   Every hit you land is stored and all of it lands the moment time resumes.
9. In desktop preview: WASD moves, click-drag looks, click punches (click fast for a barrage),
   Q summons, E ability, R ultimate, T time stop, Shift dashes.

Notes:
- Requires a WebXR-compatible browser. WebXR immersive VR is generally available in Meta Quest Browser.
- This prototype uses Three.js from a CDN, so an internet connection is needed.
- It is a small prototype, not a complete commercial game. The opponent is a stationary practice dummy.
- For controller support, open the hosted page in the Quest browser, not inside an in-app webview.
