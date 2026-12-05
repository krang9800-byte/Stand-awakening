STAND AWAKENING — WebXR Browser Build

This is a browser-based WebXR prototype intended for Meta Quest Browser on Quest 3S.
It is not playable in the ChatGPT preview because the preview cannot access your headset's
WebXR session or motion controllers.

HOW TO PLAY ON QUEST 3S
1. Host index.html on an HTTPS static website (WebXR requires a secure context).
   Examples of static hosting: GitHub Pages, Netlify, or Cloudflare Pages.
2. Open the HTTPS page in Meta Quest Browser on your Quest 3S.
3. Press ENTER VR and accept the browser's VR prompt.
4. Hold either controller grip to summon the Stand.
5. Press a controller trigger while aiming toward the opponent to strike.
6. In desktop preview: WASD moves, click-drag looks, click/Space punches, E summons.

Notes:
- Requires a WebXR-compatible browser. WebXR immersive VR is generally available in Meta Quest Browser.
- This prototype uses Three.js from a CDN, so an internet connection is needed.
- It is a small prototype, not a complete commercial game. The opponent is a stationary practice dummy.
- For controller support, open the hosted page in the Quest browser, not inside an in-app webview.
