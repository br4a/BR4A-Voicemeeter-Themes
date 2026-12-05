// Scripted demo for the README GIF. Open index.html?demo=<frame> to render one frame of the story.
"use strict";
(function () {
  const frame = +new URLSearchParams(location.search).get("demo");
  const ease = t => t < .5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2;
  const center = sel => { const r = document.querySelector(sel).getBoundingClientRect(); return [r.left + r.width / 2, r.top + r.height / 2]; };
  const hueHex = h => { const c = document.createElement("canvas").getContext("2d"); c.fillStyle = `hsl(${h},95%,56%)`; return c.fillStyle; };

  // story: [startFrame, endFrame, action]
  const S = [];
  let t = 0; const add = (n, fn) => { S.push([t, t + n, fn]); t += n; };
  add(6, () => ({ cur: [700, 420] }));                                                 // idle
  add(8, p => ({ cur: "#c_primary", from: [700, 420], p }));                           // move to main accent
  add(16, p => ({ cur: "#c_primary", hue: 352 - 170 * ease(p), popup: p }));           // drag hue red -> cyan
  add(4, () => ({ cur: "#c_primary", hue: 182, popup: 1 }));
  add(7, p => ({ cur: "#random", from: "#c_primary", p, hue: 182 }));
  add(5, () => ({ cur: "#random", rnd: 1, click: true }));
  add(5, () => ({ cur: "#random", rnd: 2, click: true }));
  add(7, p => ({ cur: "#sheetBtn", from: "#random", p, rnd: 2 }));
  add(4, () => ({ cur: "#sheetBtn", rnd: 2, sheet: true, click: true }));
  add(7, p => ({ cur: 'input[value="round"]', from: "#sheetBtn", p, rnd: 2, sheet: true }));
  add(4, () => ({ cur: 'input[value="round"]', rnd: 2, sheet: true, knob: "round", click: true }));
  add(5, p => ({ cur: 'input[value="square"]', from: 'input[value="round"]', p, rnd: 2, sheet: true, knob: "round" }));
  add(3, () => ({ cur: 'input[value="square"]', rnd: 2, sheet: true, knob: "square", radius: 0, click: true }));
  add(10, p => ({ cur: "#radius", rad: p, rnd: 2, sheet: true, knob: "square", radius: Math.round(16 * ease(p)) }));
  add(6, p => ({ cur: "#name", from: "#radius", p, rnd: 2, sheet: true, knob: "square", radius: 16 }));
  add(9, p => ({ cur: "#name", rnd: 2, sheet: true, knob: "square", radius: 16, type: "my_theme".slice(0, Math.round(8 * p)) }));
  add(6, p => ({ cur: "#export", from: "#name", p, rnd: 2, sheet: true, knob: "square", radius: 16, type: "my_theme" }));
  add(3, () => ({ cur: "#export", rnd: 2, sheet: true, knob: "square", radius: 16, type: "my_theme", click: true, building: true }));
  add(12, () => ({ cur: "#export", rnd: 2, sheet: true, knob: "square", radius: 16, type: "my_theme", done: true }));
  window.DEMO_FRAMES = t;

  const step = S.find(([a, b]) => frame >= a && frame < b) || S[S.length - 1];
  const p = Math.min(1, (frame - step[0] + 1) / (step[1] - step[0]));
  const st = step[2](p);

  window.runDemo = async () => {
    document.body.classList.add("demo"); window.studio.state.raw = false;
    // cursor targets are measured BEFORE the state changes (some buttons hide after being clicked)
    const at0 = x => typeof x === "string" ? center(x) : x;
    const curPos = at0(st.cur), fromPos = st.from ? at0(st.from) : null;
    if (st.rnd) { let seed = 7 + st.rnd * 13; Math.random = () => ((seed = (seed * 16807) % 2147483647) / 2147483647); for (let i = 0; i < st.rnd; i++) window.studio.randomTheme(); }
    if (st.hue != null) { window.studio.state.primary = hueHex(st.hue); window.studio.state.green = hueHex(st.hue); }
    if (st.knob) window.studio.state.knob = st.knob;
    if (st.radius != null) window.studio.state.radius = st.radius;
    if (st.sheet) window.studio.showSheet();
    if (st.type != null) document.getElementById("name").value = st.type;
    window.studio.syncInputs(); window.studio.refresh();
    const btn = document.getElementById("export");
    if (st.building) btn.textContent = "Building...";
    if (st.done) { btn.textContent = "Downloaded ✓"; btn.style.background = "#1f9d55"; const toast = document.createElement("div"); toast.className = "toast"; toast.textContent = "my_theme.zip downloaded"; document.body.appendChild(toast); }
    // cursor
    let [x, y] = curPos;
    if (fromPos) { const [fx, fy] = fromPos, e = ease(st.p); x = fx + (x - fx) * e; y = fy + (y - fy) * e; }
    if (st.rad != null) { const r = document.getElementById("radius").getBoundingClientRect(); x = r.left + 8 + (r.width - 16) * ease(st.rad) * 16 / 18; }
    if (st.popup) {
      const pop = document.createElement("div"); pop.className = "huepop";
      const r = document.getElementById("c_primary").getBoundingClientRect();
      pop.style.left = r.right + 14 + "px"; pop.style.top = r.top - 6 + "px";
      pop.innerHTML = `<div class="huebar"></div><div class="huek" style="left:${8 + 222 * ((st.hue % 360) / 360)}px"></div>`;
      document.body.appendChild(pop);
      const kr = pop.querySelector(".huek").getBoundingClientRect(); x = kr.left + kr.width / 2; y = kr.top + kr.height / 2;
    }
    const c = document.createElement("div"); c.className = "dcursor" + (st.click ? " click" : ""); c.style.left = x + "px"; c.style.top = y + "px";
    c.innerHTML = '<svg width="26" height="34" viewBox="0 0 13 17"><path d="M0 0v15l3.6-3.4 2.6 5.6 2.2-1-2.6-5.5H11z" fill="#fff" stroke="#000" stroke-width="1"/></svg>';
    document.body.appendChild(c);
    document.title = "READY";
  };
})();
