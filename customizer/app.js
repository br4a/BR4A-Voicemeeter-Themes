// VoiceMeeter Customizer - by br4a
// Recolours Voicemeeter's own look (its original sheet) for VoiceMeeter Chroma in the browser and exports a ready theme.
"use strict";

// Areas of bg.bmp, as [x, y, w, h, live]. live = 1 when the same spot can also be edited on a screenshot of a running Voicemeeter.
// pics: picture slots (p1..p3 are the pan panel modes). lines: divider lines the Clean style removes.
// logo: the VB-Audio logo (Clean removes it). titles: section titles you can fade, brighten or recolour.
const STRIPS_P = [[0, 157], [160, 317], [320, 476], [479, 636], [639, 795]];
const EDITIONS = {
  potato: { files: ["bg", "bg_cassette", "bg_settings"], fromDefault: true,
    meters: [[13, 505, 14, 234], [173, 505, 14, 234], [333, 505, 14, 234], [885, 277, 6, 60], [1143, 607, 6, 138]],   // the level meter pictures (lit, dim, off)
    // the fader pictures: full green bar, full red bar, empty track (big faders, then the small master ones), and a row to read them on
    bars: [{ green: [51, 496], red: [530, 496], empty: [211, 496], w: 48, row: 200 }, { green: [1222, 582], red: [1284, 582], empty: [1160, 582], w: 40, row: 130 }],
    knobs: [[875, 708, 920, 753], [995, 708, 1040, 753]], w: 1645,
    caps: [[936, 716, 979, 744], [1056, 716, 1099, 744], [917, 386, 952, 408], [974, 386, 1010, 408]],
    pics: { p1: [7, 130, 144, 127], p2: [167, 130, 144, 127], p3: [327, 130, 144, 127],
            top: [600, 3, 420, 40], corner: [1458, 42, 180, 60], pv: [806, 273, 73, 66],
            fxoff: [1461, 107, 85, 42], fxon: [1551, 107, 85, 42], logo: [127, 4, 100, 28] },
    name: [127, 4, 100, 28], pvEvery: [0, 110, 220],   // the Front / Rear box repeats on every virtual input
    strips: [7, 167, 327, 486, 646], stripSrc: [7, 327, 167, 327, 327],   // where each channel's pan panel goes; the mode each shows on the sample
    lines: [[157, 49, 4, 699, 1], [317, 49, 4, 699, 1], [476, 49, 4, 699, 1], [636, 49, 4, 699, 1], [795, 49, 4, 699, 1], [1132, 49, 4, 699, 1],
      ...[1201, 1263, 1325, 1387, 1452, 1514, 1576].map(x => [x, 308, 1, 441, 1]), [1452, 105, 1, 191, 1],
      [1144, 300, 185, 4, 1], [1448, 300, 188, 4, 1], [1461, 82, 40, 4, 1], [1592, 82, 40, 4, 1], [1142, 761, 126, 1, 1], [1320, 761, 129, 1, 1], [1456, 761, 68, 1, 1], [1569, 761, 60, 1, 1]],
    logo: [[727, 6, 114, 26, 0]],
    titles: [[905, 50, 115, 14, 0], [1244, 4, 102, 23, 0], [1506, 73, 82, 14, 1], [1459, 163, 155, 14, 1], [1459, 181, 52, 13, 1],
      [1459, 221, 52, 13, 1], [1332, 290, 114, 14, 1], [1269, 753, 50, 11, 1], [1524, 753, 42, 11, 1], [1145, 382, 495, 11, 1],
      ...STRIPS_P.flatMap(([a, b]) => [[a + 3, 337, b - a - 5, 51, 0], [a + 3, 409, b - a - 5, 51, 0]])] },
  banana: { files: ["bg", "bg_cassette", "bg_settings"], fromDefault: true,
    meters: [[13, 356, 14, 234], [173, 356, 14, 234], [333, 356, 14, 234], [566, 277, 6, 60], [711, 459, 6, 138]],
    bars: [{ green: [51, 347], red: [371, 347], empty: [211, 347], w: 48, row: 200 }, { green: [790, 434], red: [852, 434], empty: [728, 434], w: 40, row: 130 }],
    knobs: [[24, 286, 69, 331], [184, 286, 229, 331]], w: 1024,
    caps: [[95, 294, 138, 322], [420, 294, 463, 322], [598, 386, 633, 408], [653, 386, 688, 408]],
    pics: { p1: [7, 130, 144, 127], p2: [167, 130, 144, 127], p3: [327, 130, 144, 127], top: [250, 3, 440, 42], corner: [925, 40, 92, 74],
            pv: [487, 273, 73, 66], logo: [127, 4, 70, 28] },
    name: [127, 4, 70, 28], pvEvery: [0, 110],
    strips: [7, 167, 327], stripSrc: [167, 167, 167],
    lines: [[157, 45, 4, 552, 1], [317, 45, 4, 552, 1], [476, 45, 4, 552, 1], [700, 50, 4, 547, 1],
      ...[769, 831, 893, 955].map(x => [x, 301, 1, 296, 1]), [712, 293, 91, 4, 1], [921, 293, 91, 4, 1], [710, 611, 297, 3, 1]],
    logo: [[457, 7, 114, 26, 0]],
    titles: [[531, 51, 114, 14, 0], [818, 50, 98, 14, 0], [805, 284, 114, 14, 1], [776, 604, 50, 11, 1], [934, 604, 42, 11, 1],
      [48, 263, 66, 12, 0], [208, 263, 66, 12, 0], [368, 263, 66, 12, 0]] },
  default: { files: ["bg", "bg_settings", "bg_cassette"], knobs: [], caps: [], w: 1024, fromDefault: true,
    pics: { p1: [13, 130, 142, 127], p2: [245, 130, 142, 127] }, lines: [], logo: [], titles: [] },
};
// The pan panel of a channel shows the picture of its mode (right-click the panel in Voicemeeter to switch mode):
// p2 = Voice / Color Panel (the default), p1 = Position / 3D Panel, p3 = Modulation / Fx panel.
const PIC_SLOTS = [["voice", "Voice"], ["position", "Position"], ["modulation", "Modulation"], ["top", "Top"], ["corner", "Corner"],
                   ["pv", "Virtual pan"], ["fxoff", "FX off"], ["fxon", "FX on"], ["logo", "Name logo"]];
// a picture for one channel only (needs the BR4A Themes version of VoiceMeeter Chroma): s1..s5 = pan panels, v1..v3 = virtual Front / Rear boxes
const CHANNEL_SLOTS = [["s1", "Channel 1"], ["s2", "Channel 2"], ["s3", "Channel 3"], ["s4", "Channel 4"], ["s5", "Channel 5"],
                       ["v1", "Virtual 1"], ["v2", "Virtual 2"], ["v3", "Virtual 3"]];
const isPanel = k => /^(p|s\d|v\d)/.test(k);
const MODE_SRC = [7, 167, 327];          // the three pan panel modes on bg.bmp (Position, Voice, Modulation)
function channelSpots(E) {               // [key, rect on the window, where the same panel sits on bg.bmp (dx)]
  const out = [];
  (E.strips || []).forEach((dx, i) => out.push(["s" + (i + 1), [dx, 130, 144, 127], dx - E.stripSrc[i]]));
  if (E.pics.pv) (E.pvEvery || []).forEach((off, i) => out.push(["v" + (i + 1), [E.pics.pv[0] + off, E.pics.pv[1], E.pics.pv[2], E.pics.pv[3]], off]));
  return out;
}
// the theme's slots folder: for every channel with its own picture, the panel of every mode with that picture on it
function slotFiles(ed, sheet, eng, dir) {
  const E = EDITIONS[ed], out = [], bg = rgb2hex(eng.at(0.12)), col = hex2rgb(state.text);
  const make = (sx, sy, w, h, img, px, py, pw, ph, mx, my) => {
    const c = document.createElement("canvas"); c.width = w; c.height = h; const x = c.getContext("2d", { willReadFrequently: true });
    x.drawImage(sheet, sx, sy, w, h, 0, 0, w, h);
    drawCover(x, img, px, py, pw, ph, 6, 0.45, bg, 0.3);
    panelMarks(x, base[ed].bg, [px, py, pw, ph], col, px - mx, py - my);
    return toBmp(x.getImageData(0, 0, w, h));
  };
  (E.strips || []).forEach((dx, i) => {
    const img = pics["s" + (i + 1)]; if (!img) return;
    for (const sx of MODE_SRC) out.push({ name: `${dir}/slots/${sx}_129_${dx}_129.bmp`, data: make(sx, 129, 143, 128, img, 0, 1, 143, 127, sx, 130) });
  });
  const pv = E.pics.pv;
  if (pv) (E.pvEvery || []).forEach((off, i) => {
    const img = pics["v" + (i + 1)]; if (!img) return;
    const R = [pv[0] - 6, pv[1] - 5, pv[2] + 12, pv[3] + 10];
    out.push({ name: `${dir}/slots/${R[0]}_${R[1]}_${R[0] + off}_${R[1]}.bmp`, data: make(R[0], R[1], R[2], R[3], img, 6, 5, pv[2], pv[3], pv[0], pv[1]) });
  });
  return out;
}
// names that can go where "Potato" / "Banana" is written
const NAME_FONTS = ["UnifrakturMaguntia", "Pirata One", "Metal Mania", "Creepster", "Permanent Marker", "Pacifico", "Orbitron", "Bebas Neue", "Press Start 2P"];
const SLOT_OF = { p1: "position", p2: "voice", p3: "modulation" };
const slotOf = k => SLOT_OF[k] || k;
const picFor = k => pics[slotOf(k)];

// colour slots the user edits
const SLOTS = [
  { key: "bg",        label: "Background",        group: "base" },
  { key: "panel",     label: "Panels & borders",  group: "base" },
  { key: "text",      label: "Text",              group: "base" },
  { key: "primary",   label: "Main accent",       group: "accent", hint: "Active buttons, faders, highlights" },
  { key: "secondary", label: "Second accent",     group: "accent", hint: "Mute, record, alerts" },
  { key: "peach",     label: "Warm accent",       group: "accent", hint: "Solo and warm details" },
  { key: "yellow",    label: "Bus buttons",       group: "accent", hint: "A1-A5 / B1-B3 routing buttons" },
  { key: "green",     label: "Meters",            group: "accent", hint: "Level meters and play" },
  { key: "teal",      label: "Extra accent",      group: "accent", hint: "Mono, K-buttons, small details" },
];

// presets = the 12 themes from github.com/br4a/BR4A-Voicemeeter-Themes
const PRESETS = {
  original:       ["Voicemeeter original", "#2c3d4d", "#5f7889", "#dfe6ec", "#70c399", "#f66051", "#e8b15f", "#e7ff11", "#1efe5b", "#68e6f8", "default", 0],
  inferno:        ["Inferno",        "#0a0a0a", "#262626", "#ececec", "#ff1a3c", "#ff4d6d", "#ff7a1a", "#f2f2f2", "#ff1a3c", "#b3001b", "square", 4],
  crimson_night:  ["Crimson Night",  "#0d0707", "#2b1818", "#e8dede", "#c1121f", "#e5383b", "#8d0f1c", "#d9d9d9", "#e5383b", "#660708", "square", 12],
  ronin:          ["Ronin",          "#0f0f0f", "#303030", "#f0f0f0", "#f5f5f5", "#ff2d2d", "#ff2d2d", "#ff2d2d", "#ff2d2d", "#9e9e9e", "square", 4],
  midnight_ocean: ["Midnight Ocean", "#08101f", "#1b2b4a", "#e3ecff", "#3ea6ff", "#7dd3fc", "#ff8f6b", "#ffd166", "#2dd4bf", "#60a5fa", "square", 12],
  toxic:          ["Toxic",          "#070a07", "#1c271c", "#e3ffe3", "#39ff14", "#b6ff3b", "#ffe600", "#e8ffd0", "#39ff14", "#00c853", "square", 4],
  synthwave:      ["Synthwave",      "#120a24", "#2c1f52", "#f3eaff", "#ff2bd6", "#00f0ff", "#ff9e3d", "#fcee0a", "#00f0ff", "#7b5cff", "square", 12],
  gold_rush:      ["Gold Rush",      "#0b0a08", "#29251b", "#fff6dc", "#e8b923", "#f5d76e", "#ff8c42", "#fff1b8", "#c9a227", "#8c6d1f", "square", 4],
  arctic:         ["Arctic",         "#0e1418", "#26333c", "#f2f8fb", "#9be7ff", "#ffffff", "#ffb4a2", "#e0f7ff", "#7ee8c8", "#5fb4d4", "square", 12],
  sakura:         ["Sakura",         "#140c12", "#33212e", "#fff0f6", "#ff9ec7", "#ffc2d9", "#ffb38a", "#fff1c9", "#b8f2c8", "#d8a7ff", "default", 0],
  amethyst:       ["Amethyst",       "#0d0b12", "#271f36", "#f1ebff", "#9d4edd", "#c77dff", "#ff7eb6", "#e0aaff", "#7b2cbf", "#5a189a", "square", 4],
  ember:          ["Ember",          "#0c0a09", "#2a2320", "#fff3ea", "#ff6b00", "#ff9e40", "#ff3d00", "#ffd180", "#ffab40", "#bf360c", "square", 12],
  mono:           ["Mono",           "#0c0c0c", "#262626", "#efefef", "#ffffff", "#cfcfcf", "#a8a8a8", "#e6e6e6", "#bdbdbd", "#7a7a7a", "square", 4],
  noir:           ["Noir (clean)",   "#000000", "#1e1e1e", "#f5f5f5", "#ffffff", "#d6d6d6", "#bdbdbd", "#ffffff", "#e6e6e6", "#8a8a8a", "square", 4, "clean"],
};

// ---------- colour helpers ----------
const hex2rgb = h => { h = h.replace("#", ""); return [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)]; };
const rgb2hex = c => "#" + c.map(v => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, "0")).join("");
const mix = (a, b, t) => [0, 1, 2].map(i => a[i] + (b[i] - a[i]) * t);
function rgb2hsv(r, g, b) {
  r /= 255; g /= 255; b /= 255;
  const mx = Math.max(r, g, b), mn = Math.min(r, g, b), d = mx - mn;
  let h = 0;
  if (d) { h = mx === r ? ((g - b) / d) % 6 : mx === g ? (b - r) / d + 2 : (r - g) / d + 4; h *= 60; if (h < 0) h += 360; }
  return [h, mx ? d / mx : 0, mx];
}

// ---------- the recolour engine (same logic as the Python builder used for the 12 themes) ----------
// Catppuccin Mocha names in colors.yaml -> where they go (the same table builds colors.yaml and colours the preview)
const GREY = { text: .86, subtext1: .74, subtext0: .62, overlay2: .5, overlay1: .42, overlay0: .34, surface2: .28, surface1: .22, surface0: .17, base: .12, mantle: .08, crust: .04 };
const ACC_OF = { mauve: "primary", lavender: "primary", blue: "primary", pink: "secondary", red: "secondary", maroon: "secondary", flamingo: "secondary",
                 rosewater: "secondary", peach: "peach", yellow: "yellow", green: "green", teal: "teal", sky: "teal", sapphire: "teal" };
// Voicemeeter's own colours, measured on its sheet: the greys and one colour per accent
const ORIG_HEX = { crust: "#122029", bg: "#2c3d4d", line: "#36495a", panel: "#5f7889", text: "#dfe6ec",
  primary: "#70c399", secondary: "#f66051", peach: "#e8b15f", yellow: "#e7ff11", green: "#1efe5b", teal: "#68e6f8" };
const ORIG_RGB = Object.fromEntries(Object.entries(ORIG_HEX).map(([k, v]) => [k, hex2rgb(v)]));
const MIN_K = { green: 0.6, yellow: 0.3, peach: 0.15, teal: 0.15 };   // the main accent lines up with the meter green, only a strong one is a meter
const lumOf = c => (0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]) / 255;
let PALETTE = new Map();   // exact Catppuccin colour -> its name (filled from colors.template.yaml)
class Engine {
  constructor(s) {
    const bg = hex2rgb(s.bg), panel = hex2rgb(s.panel), text = hex2rgb(s.text);
    this.ramp = [[0, [0, 0, 0]], [0.12, bg], [0.2, mix(bg, panel, 0.45)], [0.35, panel], [0.5, mix(panel, text, 0.12)],
                 [0.65, mix(panel, text, 0.45)], [0.86, text], [1, [255, 255, 255]]];
    this.acc = {}; for (const k of ["primary", "secondary", "peach", "yellow", "green", "teal"]) this.acc[k] = hex2rgb(s[k]);
    this.cache = new Map();
    // Voicemeeter's own greys, and where each one goes in this theme (with Voicemeeter's own colours chosen, nothing moves)
    const O = ORIG_RGB, ratio = (c, a, b) => c.map((v, i) => v + (b[i] - v) * ((a[i] - O.bg[i]) / (O.panel[i] - O.bg[i])));
    const crust = bg.map((v, i) => Math.min(255, v * (O.crust[i] / O.bg[i])));
    this.nO = [[0, 0, 0], O.crust, O.bg, O.line, O.panel, O.text, [255, 255, 255]];
    this.nU = [[0, 0, 0], crust, bg, ratio(bg, O.line, panel), panel, text, [255, 255, 255]];
    this.nL = this.nO.map(lumOf);
    this.slots = ["primary", "secondary", "peach", "yellow", "green", "teal"].map(k => {
      const a = O[k], la = lumOf(a), dirO = a.map((v, i) => v - this.neutral(this.nO, la)[i]);
      return { k, dirO, dd: dirO.reduce((t, v) => t + v * v, 0), dirU: this.acc[k].map((v, i) => v - this.neutral(this.nU, la)[i]) };
    });
  }
  neutral(list, l) {   // the grey of Voicemeeter's ramp (or this theme's) at a brightness
    const L = this.nL || list.map(lumOf);
    if (l <= L[0]) return list[0];
    for (let i = 0; i < L.length - 1; i++) if (l <= L[i + 1]) return mix(list[i], list[i + 1], L[i + 1] > L[i] ? (l - L[i]) / (L[i + 1] - L[i]) : 0);
    return list[list.length - 1];
  }
  // one of Voicemeeter's own colours -> this theme: its grey part follows Background / Panels / Text, its colour part the accent it belongs to
  orig(p) {
    const l = lumOf(p), nO = this.neutral(this.nO, l), nU = this.neutral(this.nU, l), res = p.map((v, i) => v - nO[i]);
    const rr = res.reduce((t, v) => t + v * v, 0);
    let best = null;
    if (rr > 120) for (const s of this.slots) {
      const k = Math.max(0, Math.min(1.25, res.reduce((t, v, i) => t + v * s.dirO[i], 0) / s.dd));
      const e = res.reduce((t, v, i) => t + (v - k * s.dirO[i]) ** 2, 0);
      // the meters, bus and warm colours are strong colours in Voicemeeter: only a strong mix of them belongs to them
      // (a faint green is the main accent showing through, not a meter)
      if (k > (MIN_K[s.k] || 0.04) && (!best || e < best.e)) best = { s, k, e };
    }
    if (best && best.e > rr * 0.6) best = null;   // not really any accent: just a tinted grey
    return p.map((v, i) => Math.max(0, Math.min(255, v + nU[i] - nO[i] + (best ? best.k * (best.s.dirU[i] - best.s.dirO[i]) : 0))));
  }
  at(l) {
    l = Math.max(0, Math.min(1, l));
    for (let i = 0; i < this.ramp.length - 1; i++) {
      const [l0, c0] = this.ramp[i], [l1, c1] = this.ramp[i + 1];
      if (l <= l1) return mix(c0, c1, l1 > l0 ? (l - l0) / (l1 - l0) : 0);
    }
    return this.ramp[this.ramp.length - 1][1];
  }
  accent(key, s, v) {
    const a = this.acc[key], k = Math.min(1, Math.max(0, (s - 0.12) / 0.35)) * Math.min(1, v / 0.85);
    return mix(this.at(0.12 + 0.5 * v * (1 - k)), a, k);
  }
  px(r, g, b) {
    const id = (r << 16) | (g << 8) | b; let o = this.cache.get(id);
    if (o) return o;
    const [h, s, v] = rgb2hsv(r, g, b), lum = (0.2126 * r + 0.7152 * g + 0.0722 * b) / 255;
    let c;
    if (this.fromDefault) {          // Voicemeeter's own look (its sheet, or a screenshot of it)
      o = this.orig([r, g, b]).map(Math.round); this.cache.set(id, o); return o;
    }
    const name = PALETTE.get(id);   // exactly a palette colour: give it the same value colors.yaml gets, so the preview matches Voicemeeter
    if (name && name in GREY) c = this.at(GREY[name]);
    else if (name && name in ACC_OF) c = this.acc[ACC_OF[name]];
    else if (s < 0.16 || (h >= 200 && h < 275 && s < 0.42 && v < 0.6) || (h >= 210 && h < 245 && s < 0.22)) c = this.at(lum);
    else if (h >= 215 && h < 290) c = this.accent("primary", s, v);
    else if (h >= 290 || h < 15) c = this.accent("secondary", s, v);
    else if (h < 35) c = this.accent("peach", s, v);
    else if (h < 70) c = this.accent("yellow", s, v);
    else if (h < 160) c = this.accent("green", s, v);
    else c = this.accent("teal", s, v);
    o = c.map(Math.round); this.cache.set(id, o); return o;
  }
  recolor(src) {   // src: ImageData -> new ImageData
    const out = new ImageData(src.width, src.height), a = src.data, b = out.data;
    for (let i = 0; i < a.length; i += 4) { const c = this.px(a[i], a[i + 1], a[i + 2]); b[i] = c[0]; b[i + 1] = c[1]; b[i + 2] = c[2]; b[i + 3] = 255; }
    return out;
  }
}

// draw square / rounded knobs over the round knob sprites
function drawKnobs(ctx, edition, s, eng) {
  if (s.knob === "round" || s.knob === "default") return;
  const cols = [eng.at(0.45), eng.acc.primary], r = s.knob === "square" ? Number(s.radius) : 0;
  EDITIONS[edition].knobs.forEach(([x0, y0, x1, y1], i) => {
    ctx.fillStyle = rgb2hex(eng.at(0.12)); ctx.fillRect(x0 - 1, y0 - 1, x1 - x0 + 3, y1 - y0 + 3);
    ctx.strokeStyle = rgb2hex(cols[i]); ctx.lineWidth = 3;
    ctx.beginPath(); ctx.roundRect(x0 + 2.5, y0 + 2.5, x1 - x0 - 4, y1 - y0 - 4, r); ctx.stroke();
  });
}

// the fader handles follow the knob shape: Round = a full circle (like Voicemeeter's own), Square = the corner roundness you pick
function capBox(get, ax0, ay0, ax1, ay1) {      // the handle's body, plus the little lines above and the tab below it
  const dist = (a, b) => Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1]) + Math.abs(a[2] - b[2]);
  const cy = (ay0 + ay1) >> 1, bg = get(ax0 - 8, cy), on = (x, y) => dist(get(x, y), bg) > 40;
  let L = ax0 - 8; while (L < ax1 + 8 && !on(L, cy)) L++;
  let R = ax1 + 8; while (R > L && !on(R, cy)) R--;
  const col = L + 5; let T = ay0 - 6; while (T < ay1 && !on(col, T)) T++;
  let B = ay1 + 6; while (B > T && !on(col, B)) B--;
  const rowOn = y => { for (let x = L; x <= R; x++) if (on(x, y)) return true; return false; };
  let top = T; while (top > T - 14 && rowOn(top - 1)) top--;
  let bot = B; while (bot < B + 14 && rowOn(bot + 1)) bot++;
  return { L, T, R, B, top, bot, bg };
}
// Square on Voicemeeter's own handle: the circle becomes a rectangle the same width, the bar and the fader line inside stay,
// above and below the rectangle the fader line / the coloured bar carry on, the old ring is gone
function squareCap(ctx, get, L, R, cy, bg, radius, getO, eng, prof) {
  const r = (R - L + 1) / 2, cx = (L + R + 1) / 2, hh = Math.round(r * 0.62), top = Math.round(cy - hh), bot = Math.round(cy + hh);
  const x0 = L - 2, y0 = Math.floor(cy - r - 3), w = R - L + 5, h = Math.ceil(2 * r + 7);
  const img = ctx.getImageData(x0, y0, w, h), D = img.data;
  const dist = (a, b) => Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1]) + Math.abs(a[2] - b[2]);
  const chroma = c => Math.max(...c) - Math.min(...c), lum = c => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];
  const inner = get(Math.round(cx - r * 0.6), Math.round(cy - r * 0.45));
  // the fader's own colour (the bar's, exactly): Voicemeeter's bar is #70c399, or #f8634d above 0 dB, in this theme's colours
  const oRing = getO(L + 1, Math.round(cy)), bar = oRing[0] > oRing[1] ? [0xf8, 0x63, 0x4d] : [0x70, 0xc3, 0x99];
  const ring = eng ? eng.px(bar[0], bar[1], bar[2]) : get(L + 1, Math.round(cy));
  const fill = eng ? eng.px(0x1a, 0x25, 0x2e) : bg;   // a shade darker than the background, so the white value reads well
  // where the fader line runs above the handle and where the bar runs below it: read on Voicemeeter's own sheet (its colours never mislead),
  // painted in the theme: the line in its own colour, the bar in the fader's colour (the ring's)
  // above the handle the empty track runs on, below it the bar: both copied from Voicemeeter's own fader pictures (edges and all)
  const up = {}, down = {}, isRed = oRing[0] > oRing[1];
  if (prof) for (let x = L - 2; x <= R + 2; x++) {
    const dx = Math.round(x + 0.5 - cx), e = prof.empty[dx], f = (isRed ? prof.red : prof.green)[dx];
    if (e) up[x] = e; if (f) down[x] = f;
  }
  const rr = Math.max(0, Math.min(radius, (bot - top + 1) / 2));
  const inShape = (x, y) => {   // inside the new (rounded) square
    if (x < L || x > R || y < top || y > bot) return false;
    const ex = Math.max(L + rr - x - 0.5, x + 0.5 - (R + 1 - rr), 0), ey = Math.max(top + rr - y - 0.5, y + 0.5 - (bot + 1 - rr), 0);
    return ex * ex + ey * ey <= rr * rr;
  };
  for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
    const x = x0 + i, y = y0 + j, q = (j * w + i) * 4, dx = x + 0.5 - cx, dy = y + 0.5 - cy;
    const inCircle = dx * dx + dy * dy <= (r + 2.5) ** 2, inside = inShape(x, y);
    let c = null;
    const track = (y < cy ? up[x] : down[x]) && y >= cy - r && y <= cy + r;   // the line / bar run straight to the edge of the handle's picture
    if (!inside && (inCircle || track || (x >= L && x <= R && y >= top && y <= bot))) c = (track ? (y < cy ? up[x] : down[x]) : null) || bg;   // outside the new square: line / bar / background
    else if (inside) c = fill;   // like the Catppuccin handle: a solid dark box (Voicemeeter writes the value on it)
    if (c) { D[q] = c[0]; D[q + 1] = c[1]; D[q + 2] = c[2]; }
  }
  ctx.putImageData(img, x0, y0);
  const lw = 1.5; ctx.beginPath(); ctx.roundRect(L + 1, top + 1, R - L - 1, bot - top - 1, Math.max(0, rr - 1));   // thin and soft, like the Catppuccin handle
  ctx.strokeStyle = rgb2hex(ring); ctx.lineWidth = lw; ctx.stroke();
}
// one row of a fader picture, as offsets from its middle -> colour (only what is not plain background)
function barProfiles(ctx, b) {
  const read = ([x, y]) => {
    const d = ctx.getImageData(x, y + b.row, b.w, 1).data, bgc = [d[0], d[1], d[2]], out = {};
    for (let i = 0; i < b.w; i++) { const c = [d[i * 4], d[i * 4 + 1], d[i * 4 + 2]]; if (Math.abs(c[0] - bgc[0]) + Math.abs(c[1] - bgc[1]) + Math.abs(c[2] - bgc[2]) > 6) out[Math.round(i + 0.5 - b.w / 2)] = c; }
    return out;
  };
  return { green: read(b.green), red: read(b.red), empty: read(b.empty) };
}
function drawCaps(ctx, edition, s, eng) {
  if (s.knob === "default" || s.caps === "original") return;   // Default: Voicemeeter's own handles (or a theme from before: its own)
  for (const [ax0, ay0, ax1, ay1] of EDITIONS[edition].caps || []) {
    const ox = ax0 - 10, oy = ay0 - 22, w = ax1 - ax0 + 21, h = ay1 - ay0 + 45, d = ctx.getImageData(ox, oy, w, h).data;
    const get = (x, y) => { const i = ((y - oy) * w + (x - ox)) * 4; return [d[i], d[i + 1], d[i + 2]]; };
    const c = capBox(get, ax0, ay0, ax1, ay1), { L, T, R, B, top, bot, bg } = c;
    if (R - L < 20 || B - T < 12) continue;
    if (EDITIONS[edition].fromDefault) {   // Voicemeeter's own handle is a see-through circle: make it a square, keep what is inside it
      const O = base[edition].bg, getO = (x, y) => { const i = (y * O.width + x) * 4; return [O.data[i], O.data[i + 1], O.data[i + 2]]; };
      const idx = (EDITIONS[edition].caps || []).findIndex(c => c[0] === ax0 && c[1] === ay0), B2 = (EDITIONS[edition].bars || [])[idx < 2 ? 0 : 1];
      squareCap(ctx, get, L, R, (ay0 + ay1) / 2, bg, Number(s.radius), getO, eng, B2 && barProfiles(ctx, B2)); continue;
    }
    const cy = (T + B) / 2, line = get(L + 1, Math.round(cy)), fill = get((L + R) >> 1, Math.round(cy)), lw = 2;
    ctx.fillStyle = rgb2hex(bg);
    if (s.knob === "round") {
      const r = Math.min((R - L + 1) / 2, cy - top + 0.5, bot - cy + 0.5) - 1;
      ctx.fillRect(L - 1, top, R - L + 3, bot - top + 1);
      ctx.beginPath(); ctx.arc((L + R + 1) / 2, cy + 0.5, r, 0, Math.PI * 2);
    } else {
      ctx.fillRect(L, T, R - L + 1, B - T + 1);
      ctx.beginPath(); ctx.roundRect(L + lw / 2, T + lw / 2, R - L + 1 - lw, B - T + 1 - lw, Math.max(0, Math.min(Number(s.radius), (B - T + 1) / 2) - lw / 2));
    }
    ctx.fillStyle = rgb2hex(fill); ctx.fill(); ctx.strokeStyle = rgb2hex(line); ctx.lineWidth = lw; ctx.stroke();
  }
}
// your own name where "Potato" / "Banana" is written (a Name logo picture wins over the text)
function drawName(ctx, E, eng, rect) {
  const txt = (state.edName || "").trim(); if (!txt || pics.logo || !E.name) return;
  const [x, y, w, h] = rect || E.name, font = state.edFont || NAME_FONTS[0];
  ctx.fillStyle = rgb2hex(eng.at(0.12)); ctx.fillRect(x, y, w, h);
  let size = h; ctx.font = `${size}px "${font}"`;
  while (size > 8 && ctx.measureText(txt).width > w - 4) { size--; ctx.font = `${size}px "${font}"`; }
  ctx.save(); ctx.beginPath(); ctx.rect(x, y, w, h); ctx.clip();
  ctx.fillStyle = rgb2hex(eng.acc.primary); ctx.textBaseline = "middle"; ctx.fillText(txt, x + 2, y + h / 2 + 1); ctx.restore();
}
function drawLogo(ctx, img, x, y, w, h, bg) {   // the whole logo, never cropped
  const k = Math.min(w / img.width, h / img.height), dw = img.width * k, dh = img.height * k;
  ctx.fillStyle = bg; ctx.fillRect(x, y, w, h); ctx.drawImage(img, x + (w - dw) / 2, y + (h - dh) / 2, dw, dh);
}

// ---------- Clean style + pictures ----------
// for wide slots: slide the crop window to the part of the picture with the most detail (eyes, faces, text)
function smartCrop(img, sw, sh) {
  const W = 96, H = Math.max(2, Math.round(img.height * W / img.width)), c = document.createElement("canvas"); c.width = W; c.height = H;
  const x = c.getContext("2d", { willReadFrequently: true }); x.drawImage(img, 0, 0, W, H); const d = x.getImageData(0, 0, W, H).data;
  const L = i => 0.2126 * d[i] + 0.7152 * d[i + 1] + 0.0722 * d[i + 2], k = W / img.width;
  const e = new Float32Array(W * H);
  for (let j = 1; j < H - 1; j++) for (let i = 1; i < W - 1; i++) { const o = (j * W + i) * 4; e[j * W + i] = Math.abs(L(o + 4) - L(o - 4)) + Math.abs(L(o + W * 4) - L(o - W * 4)); }
  const cw = Math.max(1, Math.round(sw * k)), ch = Math.max(1, Math.round(sh * k)); let best = -1, bx = 0, by = 0;
  for (let y0 = 0; y0 + ch <= H; y0++) for (let x0 = 0; x0 + cw <= W; x0 += 2) {
    let sum = 0; for (let j = y0; j < y0 + ch; j++) for (let i = x0; i < x0 + cw; i++) sum += e[j * W + i];
    sum *= 1 - 0.25 * Math.abs((x0 + cw / 2) / W - 0.5);                     // prefer the middle a little
    if (sum > best) { best = sum; bx = x0; by = y0; }
  }
  return [Math.min(img.width - sw, bx / k), Math.min(img.height - sh, by / k)];
}
// fill the box with the picture (cropped, never stretched). A very bright picture is faded into the background
// so whatever Voicemeeter draws on top (the pan cross and the dot you drag) stays easy to see; a dark one is left alone.
function drawCover(ctx, img, x, y, w, h, r, target, bg, anchor = 0.3) {
  const s = Math.max(w / img.width, h / img.height), sw = w / s, sh = h / s; const [sx, sy] = anchor === "smart" ? smartCrop(img, sw, sh) : [(img.width - sw) / 2, (img.height - sh) * anchor];
  const m = document.createElement("canvas"); m.width = 32; m.height = 32; const mx = m.getContext("2d", { willReadFrequently: true });
  mx.drawImage(img, sx, sy, sw, sh, 0, 0, 32, 32); const d = mx.getImageData(0, 0, 32, 32).data;
  const ls = []; for (let i = 0; i < d.length; i += 4) ls.push((0.2126 * d[i] + 0.7152 * d[i + 1] + 0.0722 * d[i + 2]) / 255);
  ls.sort((p, q) => p - q); const lum = ls[Math.floor(ls.length * 0.85)];   // how bright the bright parts are
  ctx.save(); ctx.beginPath(); ctx.roundRect(x, y, w, h, r); ctx.clip();
  ctx.fillStyle = bg; ctx.fillRect(x, y, w, h);
  ctx.globalAlpha = Math.max(0.35, Math.min(1, target / Math.max(lum, 0.01)));
  ctx.drawImage(img, sx, sy, sw, sh, x, y, w, h); ctx.restore();
}
function decorate(ctx, edition, eng) {          // on the theme sheet / exported bg.bmp
  const E = EDITIONS[edition], bg = rgb2hex(eng.at(0.12));
  if (state.style === "clean") { ctx.fillStyle = bg; for (const [x, y, w, h] of [...E.lines, ...E.logo]) ctx.fillRect(x, y, w, h); }
  if (titlesChanged()) for (const r of E.titles) restyleTitle(ctx, base[edition].bg, r, r, hex2rgb(bg));
  for (const [k, r] of Object.entries(E.pics)) {
    const img = picFor(k); if (!img) continue;
    if (k === "logo") { drawLogo(ctx, img, r[0], r[1], r[2], r[3], bg); continue; }
    drawCover(ctx, img, r[0], r[1], r[2], r[3], k.startsWith("p") ? 6 : 4, k.startsWith("p") ? 0.45 : 0.75, bg, k.startsWith("p") ? 0.3 : "smart");
    if (k.startsWith("p")) panelMarks(ctx, base[edition].bg, r, hex2rgb(state.text));
  }
  drawName(ctx, E, eng);
}
// section titles (SPECIAL FX, EXTERNAL FX, Send, MASTER SECTION...): redraw the letters in your colour and strength
const titlesChanged = () => state.titles !== 100 || !!state.titleColor;
function restyleTitle(ctx, src, [sx, sy, w, h], [x, y], bgc) {
  const L = (d, i) => 0.2126 * d[i] + 0.7152 * d[i + 1] + 0.0722 * d[i + 2], s = src.data, hist = new Map();
  for (let j = 0; j < h; j += 2) for (let i = 0; i < w; i += 2) { const v = Math.round(L(s, ((sy + j) * src.width + sx + i) * 4)); hist.set(v, (hist.get(v) || 0) + 1); }
  const fill = [...hist].sort((a, b) => b[1] - a[1])[0][0], col = hex2rgb(state.titleColor || state.text), k = state.titles / 100;
  const out = ctx.getImageData(x, y, w, h), o = out.data;
  for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
    const a = Math.min(1, Math.max(0, (L(s, ((sy + j) * src.width + sx + i) * 4) - fill - 25) / 70)) * k;
    const q = (j * w + i) * 4; for (let c = 0; c < 3; c++) o[q + c] = bgc[c] + (col[c] - bgc[c]) * a;
  }
  ctx.putImageData(out, x, y);
}
// put the panel's own drawing (POSITION / 3D Panel, the arc, the grid, L R, Lo Hi) back on top of the picture
function panelMarks(ctx, src, [x, y, w, h], col, sdx = 0, sdy = 0) {   // sdx / sdy: how far the panel on the sheet is from where it is drawn
  const L = (d, i) => 0.2126 * d[i] + 0.7152 * d[i + 1] + 0.0722 * d[i + 2], hist = new Map(), s = src.data;
  for (let j = 0; j < h; j += 3) for (let i = 0; i < w; i += 3) { const v = Math.round(L(s, ((y - sdy + j) * src.width + x - sdx + i) * 4)); hist.set(v, (hist.get(v) || 0) + 1); }
  const fill = [...hist].sort((a, b) => b[1] - a[1])[0][0];      // the panel's plain background
  const out = ctx.getImageData(x, y, w, h), o = out.data;
  for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
    const a = Math.min(0.9, Math.max(0, (L(s, ((y - sdy + j) * src.width + x - sdx + i) * 4) - fill - 4) / 40));
    if (!a) continue;
    const q = (j * w + i) * 4; for (let c = 0; c < 3; c++) o[q + c] = o[q + c] + (col[c] - o[q + c]) * a;
  }
  ctx.putImageData(out, x, y);
}
function shotMap(shot) {                          // which edition a screenshot shows, and how bg.bmp maps onto it
  const ed = (shot.width === EDITIONS[state.edition].w && state.edition) || Object.keys(EDITIONS).find(e => Math.abs(shot.width - EDITIONS[e].w) / EDITIONS[e].w < 0.03) ||
             Object.keys(EDITIONS).find(e => Math.abs(shot.width / EDITIONS[e].w - Math.round(shot.width / EDITIONS[e].w * 4) / 4) < 0.01);
  if (!ed) return null;
  const E = EDITIONS[ed];
  if (shot.width === E.w) return { E, ed, s: 1, m: r => [r[0], r[1], r[2], r[3]] };   // our own samples: pixel for pixel
  const s = shot.width / (E.w - 7);
  return { E, ed, s, m: ([x, y, w, h]) => [Math.round((x - 3) * s), Math.round((y - 3) * s), Math.round(w * s), Math.round(h * s)] };
}
// preview only: an "+ Add image" / "+ Add banner" box on every empty picture spot (click it to pick a picture)
let hotspots = [];
const MODE_NAME = { voice: "Voice", position: "Position", modulation: "Modulation", pv: "Virtual pan", fxoff: "FX off", fxon: "FX on" };
const CHANNEL_NAME = Object.fromEntries(CHANNEL_SLOTS);
// on the sheet: the squares after the three mode panels sit where channel 4 and 5 are in Voicemeeter
const sheetChannelSpots = E => (E.strips || []).slice(3).map((dx, i) => ["s" + (i + 4), [dx, 130, 144, 127]]);
function drawHints(ctx, E, s, m, live) {
  hotspots = [];
  // on our samples every channel and every virtual input gets its own spot (a picture just for that channel)
  const perChannel = live && s === 1 && custom && custom.sample && !!E.strips;   // Standard has no per-channel spots yet
  const entries = perChannel
    ? [...channelSpots(E).map(([k, r]) => [k, r]), ...Object.entries(E.pics).filter(([k]) => !/^(p\d|pv|logo)$/.test(k))]
    : [...Object.entries(E.pics).filter(([k]) => k !== "logo"), ...sheetChannelSpots(E)];
  for (const [k, r] of entries) {
    const slot = slotOf(k), [x, y, w, h] = m(r); hotspots.push({ slot, x, y, w, h });
    if (pics[slot]) continue;
    ctx.save(); ctx.beginPath(); ctx.roundRect(x + 1, y + 1, w - 2, h - 2, 6 * s);
    ctx.fillStyle = "rgba(0,0,0,.93)"; ctx.fill(); ctx.setLineDash([5 * s, 4 * s]); ctx.lineWidth = 1.5 * s; ctx.strokeStyle = "rgba(255,255,255,.8)"; ctx.stroke();
    ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#fff";
    const name = CHANNEL_NAME[slot] || MODE_NAME[slot];
    const label = name ? "+ Add image" : "+ Add banner", size = name ? `${name}  ·  ${r[2]}×${r[3]}` : `${r[2]}×${r[3]}`, two = h > 50 * s;
    ctx.font = `600 ${Math.round((two ? 14 : 12) * s)}px "Segoe UI", sans-serif`;
    ctx.fillText(two ? label : `${label}  ·  ${size}`, x + w / 2, y + h / 2 - (two ? 8 * s : 0));
    if (two) { ctx.font = `${Math.round(11 * s)}px "Segoe UI", sans-serif`; ctx.fillStyle = "rgba(255,255,255,.7)"; ctx.fillText(size, x + w / 2, y + h / 2 + 10 * s); }
    ctx.restore();
  }
}
function decorateShot(ctx, shot, eng) {         // on a screenshot of a running Voicemeeter
  const map = shotMap(shot); if (!map) return;
  const { E, s, m } = map;
  const sample = (x, y) => { const d = ctx.getImageData(Math.max(0, x), y, 1, 1).data; return [d[0], d[1], d[2]]; };
  if (state.style === "clean") for (const r of E.lines) if (r[4]) {
    const [x, y, w, h] = m(r), d = sample(x - 3, y + (h >> 1)); ctx.fillStyle = rgb2hex(d); ctx.fillRect(x, y, w, h);
  }
  if (titlesChanged()) for (const r of E.titles) if (r[4]) { const [x, y, w, h] = m(r); restyleTitle(ctx, shot, [x, y, w, h], [x, y], sample(x - 3, y + (h >> 1))); }
  const atlas = custom && custom.sample && s === 1 ? base[map.ed].bg : null;
  const spots = Object.entries(E.pics).flatMap(([k, r]) => k === "pv" && atlas ? (E.pvEvery || [0]).map(dx => [k, [r[0] + dx, r[1], r[2], r[3]], dx]) : [[k, r, 0]])
    .concat(atlas ? channelSpots(E) : []);
  for (const [k, r, sdx] of spots) {
    const img = picFor(k); if (!img) continue;
    const [x, y, w, h] = m(r), live = ctx.getImageData(x, y, w, h);
    if (k === "logo") { drawLogo(ctx, img, x, y, w, h, rgb2hex(eng.at(0.12))); continue; }
    drawCover(ctx, img, x, y, w, h, 6 * s, isPanel(k) ? 0.45 : 0.75, rgb2hex(eng.at(0.12)), isPanel(k) ? 0.3 : "smart");
    if (atlas) {   // whatever differs from the theme sheet was drawn by Voicemeeter (text, the dot, the cross): put it back on top
      const out = ctx.getImageData(x, y, w, h), sd = shot.data, ad = atlas.data;
      if (isPanel(k)) panelMarks(ctx, atlas, r, hex2rgb(state.text), sdx);
      const marked = ctx.getImageData(x, y, w, h);
      for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
        const o = ((y + j) * shot.width + x + i) * 4, oa = o - sdx * 4, q = (j * w + i) * 4;
        if (Math.abs(sd[o] - ad[oa]) + Math.abs(sd[o + 1] - ad[oa + 1]) + Math.abs(sd[o + 2] - ad[oa + 2]) > 30)
          for (let c = 0; c < 3; c++) marked.data[q + c] = live.data[q + c];
      }
      ctx.putImageData(marked, x, y); continue;
    }
    if (!k.startsWith("p")) continue;
    // Voicemeeter draws the pan panel (labels, cross, dot) on top of the picture: keep those bright pixels
    const orig = shot.data, out = ctx.getImageData(x, y, w, h);
    for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
      const o = ((y + j) * shot.width + x + i) * 4, l = 0.2126 * orig[o] + 0.7152 * orig[o + 1] + 0.0722 * orig[o + 2];
      if (l > 72) { const q = (j * w + i) * 4; out.data[q] = live.data[q]; out.data[q + 1] = live.data[q + 1]; out.data[q + 2] = live.data[q + 2]; }
    }
    ctx.putImageData(out, x, y);
  }
  if (E.name) drawName(ctx, E, eng, m(E.name));
}
function coloursFromPicture(img) {              // a matching palette: darkest, lightest and the strongest colours
  const c = document.createElement("canvas"); c.width = c.height = 64; const x = c.getContext("2d"); x.drawImage(img, 0, 0, 64, 64);
  const d = x.getImageData(0, 0, 64, 64).data, px = [], bins = Array.from({ length: 12 }, () => ({ w: 0, c: [0, 0, 0] }));
  for (let i = 0; i < d.length; i += 4) {
    const r = d[i], g = d[i + 1], b = d[i + 2], [h, s, v] = rgb2hsv(r, g, b); px.push([0.2126 * r + 0.7152 * g + 0.0722 * b, [r, g, b]]);
    if (s > 0.45 && v > 0.3) { const B = bins[Math.floor(h / 30) % 12], w = s * v; B.w += w; B.c = B.c.map((t, j) => t + [r, g, b][j] * w); }
  }
  px.sort((a, b) => a[0] - b[0]);
  const avg = arr => [0, 1, 2].map(j => arr.reduce((t, p) => t + p[1][j], 0) / arr.length);
  const dark = avg(px.slice(0, px.length / 20)), light = avg(px.slice(-px.length / 10));
  const ranked = bins.map((B, i) => ({ i, w: B.w, c: B.w ? B.c.map(t => t / B.w) : null })).filter(B => B.w > 4).sort((a, b) => b.w - a.w);
  const p1 = ranked[0]?.c || light, second = ranked.find(B => B.w > ranked[0].w * 0.5 && Math.min(Math.abs(B.i - ranked[0].i), 12 - Math.abs(B.i - ranked[0].i)) >= 2);
  const p2 = second?.c || light, bg = mix(dark, [0, 0, 0], 0.7);
  return { bg: rgb2hex(bg), panel: rgb2hex(mix(mix(bg, [255, 255, 255], 0.1), p1, 0.12)), text: rgb2hex(mix(light, [255, 255, 255], 0.3)),
    raw: false, primary: rgb2hex(p1), secondary: rgb2hex(p2), peach: rgb2hex(p2), yellow: rgb2hex(mix(light, [255, 255, 255], 0.3)), green: rgb2hex(p1), teal: rgb2hex(mix(p1, light, 0.4)) };
}

// ---------- colors.yaml ----------
function buildYaml(template, s, eng) {
  const grey = GREY, accOf = ACC_OF;
  let y = template.replace(/(\w+):(\s+&\w+\s+)"(#[0-9a-fA-F]{6})"/g, (m, n, sp, old) => {
    const v = n in grey ? rgb2hex(eng.at(grey[n])) : n in accOf ? s[accOf[n]] : old;
    return `${n}:${sp}"${v}"`;
  });
  if (eng.fromDefault) {   // Voicemeeter's own look: every colour it draws moves exactly like the same colour on the sheet
    // (the palette above stays: it is how "Open my theme" gets the colours back)
    y = y.replace(/^(\s+)"(#[0-9a-fA-F]{6})":\s*(\*\w+|"[^"]*")/gm, (m, sp, key) => {
      const c = hex2rgb(key); return `${sp}"${key}": "${rgb2hex(eng.px(c[0], c[1], c[2]))}"`;
    });
    const lab = eng.orig([0x6f, 0x8c, 0xa0]), t = eng.orig([0xdf, 0xe6, 0xec]), b = eng.orig([0x2c, 0x3d, 0x4d]), k = (s.labels - 52) / 48;
    y = y.replace(/"#6f8ca0": "#[0-9a-fA-F]{6}"/i, `"#6f8ca0": "${rgb2hex(lab.map((v, i) => Math.round(k >= 0 ? v + (t[i] - v) * k : v + (v - b[i]) * k)))}"`);
    return `# Made with VoiceMeeter Customizer - https://github.com/br4a/BR4A-Voicemeeter-Themes\n` + y;
  }
  y = y.replace('"#6f8ca0": *surface2', `"#6f8ca0": "${rgb2hex(eng.at(0.3 + 0.5 * s.labels / 100))}"`);
  return `# Made with VoiceMeeter Customizer - https://github.com/br4a/BR4A-Voicemeeter-Themes\n` + y;
}

// ---------- BMP (24-bit) + ZIP (stored) writers ----------
function toBmp(imgData) {
  const w = imgData.width, h = imgData.height, rowLen = Math.ceil(w * 3 / 4) * 4, size = 54 + rowLen * h;
  const buf = new Uint8Array(size), dv = new DataView(buf.buffer);
  buf[0] = 0x42; buf[1] = 0x4d; dv.setUint32(2, size, true); dv.setUint32(10, 54, true); dv.setUint32(14, 40, true);
  dv.setInt32(18, w, true); dv.setInt32(22, h, true); dv.setUint16(26, 1, true); dv.setUint16(28, 24, true); dv.setUint32(34, rowLen * h, true);
  const d = imgData.data;
  for (let y = 0; y < h; y++) {
    let o = 54 + (h - 1 - y) * rowLen;
    for (let x = 0; x < w; x++) { const i = (y * w + x) * 4; buf[o++] = d[i + 2]; buf[o++] = d[i + 1]; buf[o++] = d[i]; }
  }
  return buf;
}
const CRC = (() => { const t = new Uint32Array(256); for (let n = 0; n < 256; n++) { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; t[n] = c >>> 0; } return t; })();
const crc32 = b => { let c = 0xffffffff; for (let i = 0; i < b.length; i++) c = CRC[(c ^ b[i]) & 0xff] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; };
async function deflate(data) {      // raw DEFLATE via the browser; falls back to storing
  if (typeof CompressionStream === "undefined") return null;
  const cs = new CompressionStream("deflate-raw"), w = cs.writable.getWriter(); w.write(data); w.close();
  return new Uint8Array(await new Response(cs.readable).arrayBuffer());
}
async function makeZip(files) {   // files: [{name, data:Uint8Array}]
  const enc = new TextEncoder(), parts = [], central = []; let offset = 0;
  for (const f of files) {
    const name = enc.encode(f.name), crc = crc32(f.data), packed = await deflate(f.data);
    const useDeflate = packed && packed.length < f.data.length, body = useDeflate ? packed : f.data, method = useDeflate ? 8 : 0;
    const lh = new Uint8Array(30 + name.length), dv = new DataView(lh.buffer);
    dv.setUint32(0, 0x04034b50, true); dv.setUint16(4, 20, true); dv.setUint16(6, 0x0800, true); dv.setUint16(8, method, true); dv.setUint32(14, crc, true);
    dv.setUint32(18, body.length, true); dv.setUint32(22, f.data.length, true); dv.setUint16(26, name.length, true); lh.set(name, 30);
    const ch = new Uint8Array(46 + name.length), cv = new DataView(ch.buffer);
    cv.setUint32(0, 0x02014b50, true); cv.setUint16(4, 20, true); cv.setUint16(6, 20, true); cv.setUint16(8, 0x0800, true); cv.setUint16(10, method, true); cv.setUint32(16, crc, true);
    cv.setUint32(20, body.length, true); cv.setUint32(24, f.data.length, true); cv.setUint16(28, name.length, true); cv.setUint32(42, offset, true); ch.set(name, 46);
    parts.push(lh, body); central.push(ch); offset += lh.length + body.length;
  }
  const cdSize = central.reduce((a, c) => a + c.length, 0), end = new Uint8Array(22), ev = new DataView(end.buffer);
  ev.setUint32(0, 0x06054b50, true); ev.setUint16(8, files.length, true); ev.setUint16(10, files.length, true); ev.setUint32(12, cdSize, true); ev.setUint32(16, offset, true);
  return new Blob([...parts, ...central, end], { type: "application/zip" });
}

// ---------- app ----------
const state = { edition: "potato", knob: "square", radius: 4, labels: 52, style: "classic", titles: 100, titleColor: null };
const pics = {};          // pics[slot] = HTMLImageElement the user picked
const base = {};          // base[edition][file] = ImageData
let template = "";

function loadImage(url) { return new Promise((ok, err) => { const i = new Image(); i.onload = () => ok(i); i.onerror = err; i.src = url; }); }
async function loadBase() {
  template = await (await fetch("assets/base/colors.template.yaml")).text();
  for (const m of template.matchAll(/(\w+):\s+&\w+\s+"(#[0-9a-fA-F]{6})"/g)) { const [r, g, b] = hex2rgb(m[2]); if (!PALETTE.has((r << 16) | (g << 8) | b)) PALETTE.set((r << 16) | (g << 8) | b, m[1]); }
  for (const ed of Object.keys(EDITIONS)) {
    base[ed] = {};
    for (const f of EDITIONS[ed].files) {
      let img; try { img = await loadImage(`assets/base/${ed}/${f}.png`); } catch (e) { continue; }   // Standard: bg only
      const c = document.createElement("canvas");
      c.width = img.width; c.height = img.height; const x = c.getContext("2d"); x.drawImage(img, 0, 0);
      base[ed][f] = x.getImageData(0, 0, img.width, img.height);
    }
  }
}
// the level meters: Voicemeeter lights them green, light blue and red (and a dim copy of each). With your own Meters colour
// every lit part takes it (the dim ones a dark shade of it); with Voicemeeter's own green they stay exactly as Voicemeeter has them
const METER_LIT = ["#1efe5b", "#fa0000", "#85adb9", "#83aeb5", "#86b1b8", "#87adba", "#84aab7", "#85b0b7", "#86b1b7", "#86b1ba"].map(hex2rgb);
const METER_DIM = ["#384b34", "#583328", "#394547", "#394447", "#3a4548", "#384446"].map(hex2rgb);
function drawMeters(ctx, edition, src) {
  const E = EDITIONS[edition]; if (!E.meters || state.green.toLowerCase() === ORIG_HEX.green) return;
  const M = hex2rgb(state.green), near = (p, list) => list.some(c => Math.abs(p[0] - c[0]) + Math.abs(p[1] - c[1]) + Math.abs(p[2] - c[2]) < 24);
  for (const [x, y, w, h] of E.meters) {
    const img = ctx.getImageData(x, y, w, h), D = img.data;
    for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
      const o = ((y + j) * src.width + x + i) * 4, p = [src.data[o], src.data[o + 1], src.data[o + 2]], q = (j * w + i) * 4;
      const c = near(p, METER_LIT) ? M : near(p, METER_DIM) ? M.map(v => v * 0.28) : null;
      if (c) { D[q] = c[0]; D[q + 1] = c[1]; D[q + 2] = c[2]; }
    }
    ctx.putImageData(img, x, y);
  }
}
function render(edition, file, eng) {
  if (file !== "bg" && edition !== "default") { eng = new Engine(state); eng.fromDefault = false; }   // cassette / settings: still the old pictures (Voicemeeter needs them full size)
  else if (EDITIONS[edition].fromDefault && !eng.fromDefault) { eng = new Engine(state); eng.fromDefault = true; }
  const src = base[edition][file], c = document.createElement("canvas"); c.width = src.width; c.height = src.height;
  const x = c.getContext("2d"); x.putImageData(eng.recolor(src), 0, 0);
  if (file === "bg") { drawMeters(x, edition, src); drawKnobs(x, edition, state, eng); drawCaps(x, edition, state, eng); decorate(x, edition, eng); }
  return c;
}
// ---------- "use my Voicemeeter": recolour a screenshot the user pastes / drops ----------
let custom = null;   // { data: ImageData, fromDefault: bool }
function detectDefault(img) {     // Voicemeeter's default look is slate blue (~#2c3d4d), Catppuccin is violet-grey (~#1e1e2e)
  let slate = 0, cat = 0; const d = img.data;
  for (let i = 0; i < d.length; i += 4 * 37) {
    const [h, s, v] = rgb2hsv(d[i], d[i + 1], d[i + 2]);
    if (h >= 195 && h <= 225 && s > 0.25 && s < 0.6 && v > 0.15 && v < 0.45) slate++;
    if (h >= 225 && h <= 255 && s > 0.2 && s < 0.45 && v > 0.1 && v < 0.3) cat++;
  }
  return slate > cat;
}
async function useScreenshot(blob) {
  if (!blob || !blob.type.startsWith("image/")) return;
  const img = await loadImage(URL.createObjectURL(blob)), c = document.createElement("canvas");
  c.width = img.width; c.height = img.height; const x = c.getContext("2d"); x.drawImage(img, 0, 0);
  const data = x.getImageData(0, 0, img.width, img.height);
  custom = lastShot = { data, fromDefault: detectDefault(data) };
  showShotMode();
}
let lastShot = null;   // the last Voicemeeter image (the sample or your own), so you can always switch back to it
function showShotMode() {
  document.getElementById("mode").textContent = `Previewing your Voicemeeter (${custom.fromDefault ? "default look" : "Catppuccin look"} detected)`;
  const b = document.getElementById("sheetBtn"); b.hidden = false; b.textContent = "Show theme sheet"; refresh();
}
function initScreenshotInput() {
  document.addEventListener("paste", e => { const it = [...(e.clipboardData?.items || [])].find(i => i.type.startsWith("image/")); if (it) useScreenshot(it.getAsFile()); });
  const stage = document.getElementById("stage");
  stage.addEventListener("dragover", e => { e.preventDefault(); stage.classList.add("drop"); });
  stage.addEventListener("dragleave", () => stage.classList.remove("drop"));
  stage.addEventListener("drop", e => { e.preventDefault(); stage.classList.remove("drop"); useScreenshot(e.dataTransfer.files[0]); });
  document.getElementById("file").addEventListener("change", e => useScreenshot(e.target.files[0]));
  document.getElementById("sheetBtn").addEventListener("click", () => {   // toggles between the theme sheet and your Voicemeeter
    if (custom) {
      preferSheet = true; custom = null; document.getElementById("sheetBtn").textContent = lastShot && lastShot.sample ? "Show as Voicemeeter" : "Show my Voicemeeter";
      document.getElementById("mode").textContent = "Previewing the theme sheet - exactly what gets installed"; refresh();
    } else if (lastShot) { preferSheet = false; custom = lastShot; if (lastShot.sample) showEdition(); else showShotMode(); }
  });
}

let pending = 0, cleanPreview = null;   // the preview without the "+ Add" hints (used for the installer thumbnail)
function keepClean(c) { cleanPreview = document.createElement("canvas"); cleanPreview.width = c.width; cleanPreview.height = c.height; cleanPreview.getContext("2d").drawImage(c, 0, 0); }
function refresh() {
  cancelAnimationFrame(pending);
  pending = requestAnimationFrame(() => {
    const canvas = document.getElementById("preview");
    if (custom) {
      const eng = new Engine(state); eng.fromDefault = custom.fromDefault;
      canvas.width = custom.data.width; canvas.height = custom.data.height; const cx = canvas.getContext("2d", { willReadFrequently: true });
      const untouched = state.raw ? (custom.sample ? custom.orig : custom.fromDefault ? custom.data : null) : null;
      cx.putImageData(untouched || eng.recolor(custom.data), 0, 0); decorateShot(cx, custom.data, eng); if (custom.sample && !untouched) composeSprites(cx, state.edition, eng, custom.data);   // raw = Voicemeeter's own colours until you change one
      keepClean(canvas); const map = shotMap(custom.data); if (map) drawHints(cx, map.E, map.s, map.m, true); else hotspots = [];
      return;
    }
    const eng = new Engine(state), out = render(state.edition, "bg", eng);
    canvas.width = out.width; canvas.height = out.height; const sx = canvas.getContext("2d"); sx.drawImage(out, 0, 0);
    // the 4th and 5th panel squares of the sheet: show channel 4 and 5's own pictures there (on the preview only;
    // the theme keeps them as each channel's own picture)
    for (const [k, r] of sheetChannelSpots(EDITIONS[state.edition])) if (pics[k]) drawCover(sx, pics[k], r[0], r[1], r[2], r[3], 6, 0.45, rgb2hex(eng.at(0.12)), 0.3);
    keepClean(canvas); drawHints(sx, EDITIONS[state.edition], 1, r => r);
    document.querySelectorAll("[data-swatch]").forEach(el => el.style.background = state[el.dataset.swatch]);
  });
}
// every edition has a real screenshot (Voicemeeter itself, factory settings, nothing changed),
// coloured the same way as the theme files, so the preview shows what you really get
const samples = {};
// where the knobs and fader handles are on the two sample screenshots (found once with the atlas sprites)
const SAMPLE_SPOTS = {"potato":{"knobs":[[919,213,964,258],[962,171,1007,216],[919,129,964,174],[808,213,853,258],[1030,213,1075,258],[851,171,896,216],[808,129,853,174],[1073,171,1118,216],[1030,129,1075,174]],"caps":[[530,543,577,573],[51,543,98,573],[211,543,258,573],[371,543,418,573],[689,543,736,573],[805,543,852,573],[1473,615,1512,642],[1535,615,1574,642],[1597,615,1636,642],[1160,615,1199,642],[1222,615,1261,642],[1284,615,1323,642],[1346,615,1385,642],[1408,615,1447,642],[915,543,962,573],[1025,543,1072,573]]},"banana":{"knobs":[[489,129,534,174],[600,213,645,258],[532,171,577,216],[643,171,688,216],[600,129,645,174],[489,213,534,258]],"caps":[[487,394,534,424],[598,394,645,424],[51,394,98,424],[211,394,258,424],[371,376,418,407],[728,466,767,493],[790,466,829,493],[852,466,891,493],[914,466,953,493],[976,466,1015,493]]}};
// preview: put the knobs and handles exactly as the theme sheet will have them (round or square), the way Voicemeeter draws them:
// the sprite from the sheet, with what Voicemeeter writes on top (0dB, the knob's dot) kept and the fader rail kept behind
const spriteCache = {};
function spriteSpots(ed, shot) {
  if (spriteCache[ed]) return spriteCache[ed];
  const A = base[ed].bg, sp = SAMPLE_SPOTS[ed], out = [];
  const getA = (x, y) => { const i = (y * A.width + x) * 4; return [A.data[i], A.data[i + 1], A.data[i + 2]]; };
  const diff = (ax, ay, sx, sy, w, h) => { let d = 0; for (let j = 0; j < h; j += 2) for (let i = 0; i < w; i += 2) {
    const p = ((ay + j) * A.width + ax + i) * 4, q = ((sy + j) * shot.width + sx + i) * 4;
    d += Math.abs(A.data[p] - shot.data[q]) + Math.abs(A.data[p + 1] - shot.data[q + 1]) + Math.abs(A.data[p + 2] - shot.data[q + 2]); } return d; };
  const caps = (EDITIONS[ed].caps || []).map(r => capBox(getA, ...r));
  for (const [L, T, R, B] of sp.caps) {
    let best = null;
    for (const c of caps) if (c.R - c.L === R - L && c.B - c.T === B - T) { const d = diff(c.L, c.T, L, T, R - L + 1, B - T + 1); if (!best || d < best.d) best = { c, d }; }
    if (best) out.push({ kind: "cap", a: best.c, dx: L - best.c.L, dy: T - best.c.T });
  }
  for (const [x0, y0, x1, y1] of sp.knobs) {
    let best = null;
    for (const [a0, b0, a1, b1] of EDITIONS[ed].knobs) { const d = diff(a0, b0, x0, y0, a1 - a0, b1 - b0); if (!best || d < best.d) best = { r: [a0, b0, a1, b1], d }; }
    out.push({ kind: "knob", a: best.r, dx: x0 - best.r[0], dy: y0 - best.r[1] });
  }
  out.caps = caps;
  return spriteCache[ed] = out;
}
// a fader moved in the live model: its handle is somewhere else now (and red above 0 dB)
function liveSpot(ed, sp, all) {
  const L = live[ed]; if (!L || sp.kind !== "cap") return sp;
  const sx = sp.a.L + sp.dx, sy = sp.a.T + sp.dy, i = L.faders.findIndex(f => sx >= f.x && sx < f.x + f.w && sy >= f.y && sy < f.y + f.h);
  if (i < 0) return sp;
  const f = L.faders[i], k = L.kinds[f.kind], n = L.gains[i], s0 = f.start, shift = Math.round(k.hy[n] - k.hy[s0]);
  let a = sp.a, dx = sp.dx, dy = sp.dy;
  if ((L.values[n] > 0) !== (L.values[s0] > 0)) {   // green <-> red handle: the sheet keeps them in pairs (green, red), side by side
    const caps = EDITIONS[ed].caps, i0 = all.indexOf(sp.a), i1 = i0 ^ 1;
    if (i0 >= 0 && all[i1]) { a = all[i1]; dx -= caps[i1][0] - caps[i0][0]; dy -= caps[i1][1] - caps[i0][1]; }
  }
  return { ...sp, a, dx, dy: dy + shift };
}
function composeSprites(ctx, ed, eng, shot) {
  if (!SAMPLE_SPOTS[ed] || state.knob === "default") return;   // Default: the screenshot already shows Voicemeeter's own handles
  const A = base[ed].bg, N = render(ed, "bg", eng).getContext("2d").getImageData(0, 0, A.width, A.height);
  const px = (D, w, x, y) => { const i = (y * w + x) * 4; return [D[i], D[i + 1], D[i + 2]]; };
  const dist = (a, b) => Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1]) + Math.abs(a[2] - b[2]);
  const spots = spriteSpots(ed, shot);
  for (const sp of spots.map(s => liveSpot(ed, s, spots.caps))) {
    let x0, y0, x1, y1, inside, bgx, bgy;
    if (sp.kind === "cap") { const c = sp.a; x0 = c.L - 3; y0 = c.top - 1; x1 = c.R + 3; y1 = c.bot + 1; bgx = c.L - 8; bgy = (c.T + c.B) >> 1; inside = (x, y) => x > c.L + 1 && x < c.R - 1 && y > c.T + 1 && y < c.B - 1; }
    else { [x0, y0, x1, y1] = sp.a; x0 -= 2; y0 -= 2; x1 += 2; y1 += 2; bgx = x0 - 1; bgy = (y0 + y1) >> 1; const cx = (sp.a[0] + sp.a[2]) / 2, cy = (sp.a[1] + sp.a[3]) / 2, r = (sp.a[2] - sp.a[0]) / 2 - 5; inside = (x, y) => (x - cx) ** 2 + (y - cy) ** 2 < r * r; }
    const w = x1 - x0 + 1, h = y1 - y0 + 1, img = ctx.getImageData(x0 + sp.dx, y0 + sp.dy, w, h), D = img.data;
    const above = ctx.getImageData(x0 + sp.dx, y0 + sp.dy - 1, w, 1).data;
    const nb = px(N.data, A.width, bgx, bgy), ob = px(A.data, A.width, bgx, bgy);
    for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
      const ax = x0 + i, ay = y0 + j, o = px(A.data, A.width, ax, ay), n = px(N.data, A.width, ax, ay), s = px(shot.data, shot.width, ax + sp.dx, ay + sp.dy), q = (j * w + i) * 4;
      if (dist(s, o) > 24 && inside(ax, ay)) {                         // written by Voicemeeter: keep
        if (sp.kind === "cap" && state.knob === "square") { const g = Math.round(0.3 * D[q] + 0.59 * D[q + 1] + 0.11 * D[q + 2]); D[q] = D[q + 1] = D[q + 2] = g; }   // plain, no colour fringes
        continue;
      }
      if (dist(n, nb) > 12) { D[q] = n[0]; D[q + 1] = n[1]; D[q + 2] = n[2]; }   // the new handle / knob
      else if (dist(o, ob) > 12 && dist(s, o) <= 24) { D[q] = above[i * 4]; D[q + 1] = above[i * 4 + 1]; D[q + 2] = above[i * 4 + 2]; }   // where the old shape was
    }
    ctx.putImageData(img, x0 + sp.dx, y0 + sp.dy);
  }
}
// ---------- live model: drag the faders, press the buttons ----------
// Every picture is Voicemeeter's own: it was recorded drawing every fader value (-60 to +12 dB, every 0.5) and every button on and off.
const live = {};   // live[ed] = { values, kinds, faders, buttons, pack, gains[], btn[] }
async function loadLive(ed) {
  if (ed in live) return live[ed];
  live[ed] = null;
  try {
    const [j, img] = await Promise.all([fetch(`assets/live_${ed}.json`).then(r => r.json()), loadImage(`assets/live_${ed}.png`)]);
    const c = document.createElement("canvas"); c.width = img.width; c.height = img.height;
    const x = c.getContext("2d", { willReadFrequently: true }); x.drawImage(img, 0, 0);
    live[ed] = { ...j, pack: x.getImageData(0, 0, img.width, img.height), gains: j.faders.map(f => f.start), btn: j.buttons.map(b => b.on) };
  } catch (e) { live[ed] = null; }
  return live[ed];
}
function blit(dst, src, sx, sy, dx, dy, w, h) {
  for (let j = 0; j < h; j++) {
    const a = ((sy + j) * src.width + sx) * 4, b = ((dy + j) * dst.width + dx) * 4;
    dst.data.set(src.data.subarray(a, a + w * 4), b);
  }
}
function liveShot(ed) {   // the clean screenshot with every fader and button as you set them
  const L = live[ed], clean = samples[ed].clean, out = new ImageData(new Uint8ClampedArray(clean.data), clean.width, clean.height);
  L.faders.forEach((f, i) => { const k = L.kinds[f.kind], n = L.gains[i]; blit(out, L.pack, k.x + (n % k.cols) * k.w, k.y + Math.floor(n / k.cols) * k.h, f.x, f.y, f.w, f.h); });
  L.buttons.forEach((b, i) => { const [sx, sy] = L.btn[i] ? b.lit : b.dark; blit(out, L.pack, sx, sy, b.x, b.y, b.w, b.h); });
  return out;
}
function liveUpdate() {
  const ed = state.edition, s = samples[ed]; if (!s || !live[ed] || custom !== s) return;
  s.data = s.orig = liveShot(ed); refresh();
}
function liveHit(x, y) {   // what is under the mouse on the preview: a fader or a button
  const ed = state.edition, L = live[ed]; if (!L || !custom || custom !== samples[ed] || sheetShown()) return null;
  const f = L.faders.findIndex(f => x >= f.x + 6 && x < f.x + f.w - 6 && y >= f.y && y < f.y + f.h);
  if (f >= 0) return { fader: f };
  const b = L.buttons.findIndex(b => x >= b.x && x < b.x + b.w && y >= b.y && y < b.y + b.h);
  return b >= 0 ? { button: b } : null;
}
function liveSetFader(i, y) {   // the value whose handle sits nearest the mouse
  const L = live[state.edition], f = L.faders[i], k = L.kinds[f.kind], ry = y - f.y;
  let best = 0; k.hy.forEach((h, n) => { if (Math.abs(h - ry) < Math.abs(k.hy[best] - ry)) best = n; });
  if (L.gains[i] !== best) { L.gains[i] = best; liveUpdate(); }
}
const sheetShown = () => { const b = document.getElementById("sheetBtn"); return b && b.textContent !== "Show theme sheet"; };
async function showEdition() {
  const ed = state.edition;
  if (custom && !custom.sample) {                                   // your own screenshot: keep it while it is this edition
    const m = shotMap(custom.data); if (m && m.E === EDITIONS[ed]) return refresh();
  }
  try {
    if (!samples[ed]) {
      const img = await loadImage(`assets/sample_${ed}.png`), c = document.createElement("canvas"); c.width = img.width; c.height = img.height;
      const x = c.getContext("2d"); x.drawImage(img, 0, 0); samples[ed] = { data: x.getImageData(0, 0, img.width, img.height), fromDefault: !!EDITIONS[ed].fromDefault, sample: true };
      try {   // the untouched original look, shown until you change something
        const o = await loadImage(`assets/original_${ed}.png`); x.drawImage(o, 0, 0); samples[ed].orig = x.getImageData(0, 0, o.width, o.height);
      } catch (e) {}
      samples[ed].clean = samples[ed].data;
      if (await loadLive(ed)) samples[ed].data = samples[ed].orig = liveShot(ed);
    }
    custom = lastShot = samples[ed];
    document.getElementById("mode").textContent = "Previewing Voicemeeter " + ed[0].toUpperCase() + ed.slice(1) + (live[ed] ? " · live: drag the faders, click the buttons" : "");
    const b = document.getElementById("sheetBtn"); b.hidden = false; b.textContent = "Show theme sheet";
    if (preferSheet) {   // the theme sheet first: every button on and off, every handle, exactly as it is installed
      custom = null; b.textContent = "Show as Voicemeeter";
      document.getElementById("mode").textContent = "Previewing the theme sheet - exactly what gets installed";
    }
  } catch (e) { custom = null; }
  refresh();
}
let preferSheet = true;
// the theme drawn as Voicemeeter (for the little picture in the app), even while the sheet is shown
function modelPicture() {
  const ed = state.edition, smp = samples[ed]; if (!smp) return null;
  const eng = new Engine(state); eng.fromDefault = smp.fromDefault;
  const c = document.createElement("canvas"); c.width = smp.data.width; c.height = smp.data.height; const cx = c.getContext("2d", { willReadFrequently: true });
  cx.putImageData(eng.recolor(smp.data), 0, 0); decorateShot(cx, smp.data, eng); composeSprites(cx, ed, eng, smp.data);
  return c;
}
function applyPreset(key) {
  const p = PRESETS[key]; SLOTS.forEach((s, i) => state[s.key] = p[i + 1]); state.knob = p[10]; state.radius = p[11]; state.caps = "auto"; state.style = p[12] || "classic"; state.titleColor = null;
  state.raw = key === "original"; syncInputs(); refresh();
}
function syncInputs() {
  SLOTS.forEach(s => { const el = document.getElementById("c_" + s.key); if (el) el.value = state[s.key]; });
  document.querySelectorAll('input[name="knob"]').forEach(r => r.checked = r.value === state.knob);
  document.getElementById("radius").value = state.radius; document.getElementById("labels").value = state.labels;
  document.getElementById("radiusRow").style.opacity = state.knob === "square" ? 1 : .35;
  document.querySelectorAll('input[name="style"]').forEach(r => r.checked = r.value === state.style);
  document.querySelectorAll(".pic").forEach(el => {
    const k = el.dataset.pic; el.classList.toggle("set", !!pics[k]);
    el.querySelector("i").style.backgroundImage = pics[k] ? `url("${pics[k].src}")` : "";
    const E = EDITIONS[state.edition], ch = channelSpots(E).find(c => c[0] === k);
    const r = ch ? ch[1] : E.pics[{ voice: "p2", position: "p1", modulation: "p3" }[k] || k]; el.hidden = !r;
    if (r) el.querySelector("small").textContent = `${r[2]} × ${r[3]}`;
  });
  document.getElementById("matchPic").disabled = !Object.keys(pics).length;
  document.getElementById("titles").value = state.titles; document.getElementById("titleColor").value = state.titleColor || state.text;
}
function randomTheme() {
  const hue = Math.random() * 360, hsl = (h, s, l) => { const c = document.createElement("canvas").getContext("2d"); c.fillStyle = `hsl(${h},${s}%,${l}%)`; return c.fillStyle; };
  const dark = Math.random() < .5 ? 0 : 6;
  Object.assign(state, {
    bg: hsl(hue, 20, 3 + dark), panel: hsl(hue, 18, 15 + dark), text: hsl(hue, 25, 92),
    primary: hsl(hue, 95, 58), secondary: hsl((hue + 330) % 360, 90, 65), peach: hsl((hue + 30) % 360, 95, 60),
    yellow: hsl((hue + 180) % 360, 70, 75), green: hsl(hue, 90, 55), teal: hsl((hue + 200) % 360, 80, 45),
    caps: "auto", knob: ["square", "square", "default"][Math.floor(Math.random() * 3)], radius: [0, 4, 8, 12][Math.floor(Math.random() * 4)], raw: false,
  });
  syncInputs(); refresh();
}
const INSTALLER_FILES = ["VoiceMeeterThemes.exe", "Install.bat", "VoicemeeterThemes.ps1", "vendor/vmchroma/addimport32.exe", "vendor/vmchroma/addimport64.exe",
  "vendor/vmchroma/vmchroma32.dll", "vendor/vmchroma/vmchroma64.dll", "vendor/vmchroma/vmchroma.yaml", "vendor/vmchroma/LICENSE.txt", "vendor/vmchroma/SOURCE.txt"];
const themeName = () => document.getElementById("name").value.toLowerCase().replace(/[^a-z0-9_]+/g, "_").replace(/^_+|_+$/g, "");
// a theme needs a name before it is added or downloaded
function needName() {
  const el = document.getElementById("name"), msg = document.getElementById("nameMsg");
  if (themeName()) { el.classList.remove("need"); msg.hidden = true; return false; }
  el.classList.add("need"); msg.hidden = false; el.focus(); el.scrollIntoView({ block: "center", behavior: "smooth" });
  return true;
}
// the theme itself: colors.yaml, the images for Banana and Potato, and a small picture for the app
async function themeFiles(name) {
  const eng = new Engine(state), enc = new TextEncoder(), root = "", files = [];
  const yEng = new Engine(state); yEng.fromDefault = true;   // every edition is Voicemeeter's own look now
  files.push({ name: `${root}themes/${name}/colors.yaml`, data: enc.encode(buildYaml(template, state, yEng)) });
  for (const ed of Object.keys(EDITIONS)) for (const f of EDITIONS[ed].files) {
    if (!base[ed][f]) {
      const ph = document.createElement("canvas"); ph.width = ph.height = 2; const px = ph.getContext("2d"); px.fillStyle = rgb2hex(eng.at(0.12)); px.fillRect(0, 0, 2, 2);
      files.push({ name: `${root}themes/${name}/${ed}/${f}.bmp`, data: toBmp(px.getImageData(0, 0, 2, 2)) }); continue;
    }
    const c = render(ed, f, eng); files.push({ name: `${root}themes/${name}/${ed}/${f}.bmp`, data: toBmp(c.getContext("2d").getImageData(0, 0, c.width, c.height)) });
    if (f === "bg") files.push(...slotFiles(ed, c, eng, `${root}themes/${name}/${ed}`));
  }
  // thumbnail for the installer window
  const pc = (!custom && modelPicture()) || cleanPreview || document.getElementById("preview"), tc = document.createElement("canvas"); tc.width = 300; tc.height = Math.round(pc.height * 300 / pc.width);
  tc.getContext("2d").drawImage(pc, 0, 0, tc.width, tc.height);
  const thumb = await new Promise(r => tc.toBlob(r, "image/jpeg", 0.88));
  files.push({ name: `${root}installer/thumbs/${name}.jpg`, data: new Uint8Array(await thumb.arrayBuffer()) });
  return files;
}
async function exportTheme() {
  if (needName()) return;
  const btn = document.getElementById("export"), name = themeName(), enc = new TextEncoder(), root = "", files = [];
  btn.disabled = true; btn.textContent = "Building...";
  await new Promise(r => setTimeout(r, 30));
  // the BR4A Themes app + the bundled VoiceMeeter Chroma mod (same package as VoiceMeeter Themes)
  for (const f of INSTALLER_FILES) {
    // the app, its engine and the theme mod live in the package folder of this repository
    const dest = f === "VoicemeeterThemes.ps1" ? "installer/VoicemeeterThemes.ps1" : f;
    const data = new Uint8Array(await (await fetch(`../package/${dest}`)).arrayBuffer());
    files.push({ name: root + dest, data });
  }
  files.push(...await themeFiles(name));
  files.push({ name: `${root}HOW_TO_INSTALL.txt`, data: enc.encode(
`1. Extract this zip (right-click > Extract All).
2. Double-click VoiceMeeterThemes.exe (or Install.bat).
3. Your theme "${name}" is already selected in "My themes". Press Apply and click Yes. Done!

Everything is included (the VoiceMeeter Chroma mod too). Your original Voicemeeter files are never changed,
and "Uninstall" puts everything back. Your theme stays in "My themes" for next time.

Want to show it? Press "Share my theme" in the app and post it on the community page:
https://github.com/br4a/BR4A-Voicemeeter-Themes/discussions/categories/show-and-tell

Made with VoiceMeeter Customizer by br4a - https://github.com/br4a
`) });
  const a = document.createElement("a"); a.href = URL.createObjectURL(await makeZip(files)); a.download = `${name}.zip`; a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 4000);
  btn.disabled = false; btn.textContent = "Download zip instead";
}

// ---------- send the theme straight into the BR4A Themes app (it listens on this PC only) ----------
const APP_URL = "http://127.0.0.1:47321";
async function sendToApp() {
  if (needName()) return;
  const btn = document.getElementById("sendApp"), msg = document.getElementById("appMsg"), name = themeName();
  const say = (html, cls) => { msg.innerHTML = html; msg.className = "note " + (cls || ""); };
  btn.disabled = true; btn.textContent = "Building your theme..."; say("");
  await new Promise(r => setTimeout(r, 30));
  const blob = await makeZip(await themeFiles(name));
  const post = async () => { const r = await fetch(APP_URL + "/add", { method: "POST", body: blob, headers: { "Content-Type": "application/zip" } }); if (!r.ok) throw new Error(); return r.json(); };
  const done = () => {
    btn.textContent = "Added to BR4A Themes ✓"; btn.classList.add("ok");
    say(`<b>${name}</b> is in BR4A Themes &gt; <b>My themes</b>. Press <b>Apply</b> there.`, "good");
    setTimeout(() => { btn.disabled = false; btn.classList.remove("ok"); btn.textContent = "Add to BR4A Themes"; }, 3500);
  };
  try { await post(); return done(); } catch (e) {}
  // the app is closed: ask Windows to open it, then keep trying for a moment
  btn.textContent = "Opening BR4A Themes..."; say("If your browser asks to open <b>BR4A Themes</b>, click <b>Open</b>.");
  location.href = "br4athemes://open";
  for (let i = 0; i < 25; i++) {
    await new Promise(r => setTimeout(r, 800));
    try { await post(); return done(); } catch (e) {}
  }
  btn.disabled = false; btn.textContent = "Add to BR4A Themes";
  say(`Couldn't reach BR4A Themes. Don't have it yet? <a href="https://github.com/br4a/BR4A-Voicemeeter-Themes/releases/latest" target="_blank" rel="noopener">Get BR4A Themes</a> (free), then try again. Or use <b>Download zip instead</b>.`, "bad");
}


// ---------- open a theme you made before (its folder, or the zip): colours, knobs and pictures come back ----------
async function openTheme(fileList) {
  const files = [...fileList], find = re => files.find(f => re.test((f.webkitRelativePath || f.name).split(String.fromCharCode(92)).join("/")));
  const yamlFile = find(/(^|\/)colors\.yaml$/i);
  if (!yamlFile) return alert("This folder has no colors.yaml. Pick the folder of one of your themes (Documents > Voicemeeter > themes > your theme).");
  const pal = {};
  for (const m of (await yamlFile.text()).matchAll(/^\s+(\w+):\s+&\w+\s+"(#[0-9a-fA-F]{6})"/gm)) pal[m[1]] = m[2].toLowerCase();
  if (!pal.base || !pal.text) return alert("This colors.yaml was not made with VoiceMeeter Customizer, so it can't be opened here.");
  // colours (colors.yaml holds them, the in-between greys tell the panel colour)
  Object.assign(state, { raw: false, bg: pal.base, text: pal.text, primary: pal.mauve, secondary: pal.red, peach: pal.peach,
                         yellow: pal.yellow, green: pal.green, teal: pal.teal, style: "classic", titles: 100, titleColor: null });
  const target = hex2rgb(pal.overlay0 || pal.surface2), lo = new Engine({ ...state, panel: "#000000" }).at(0.34), hi = new Engine({ ...state, panel: "#ffffff" }).at(0.34);
  state.panel = rgb2hex([0, 1, 2].map(c => Math.max(0, Math.min(255, Math.round((target[c] - lo[c]) / Math.max(1, hi[c] - lo[c]) * 255)))));
  const lab = (await yamlFile.text()).match(/"#6f8ca0":\s*"(#[0-9a-fA-F]{6})"/i);
  if (lab) { const want = hex2rgb(lab[1]), eng = new Engine(state); let best = 52, bd = 1e9;
    for (let v = 0; v <= 100; v++) { const c = eng.at(0.3 + 0.5 * v / 100), d = Math.abs(c[0] - want[0]) + Math.abs(c[1] - want[1]) + Math.abs(c[2] - want[2]); if (d < bd) { bd = d; best = v; } }
    state.labels = best; }
  // the theme sheet: knob shape and the pictures on it
  const ed = find(/(^|\/)potato\/bg\.bmp$/i) ? "potato" : find(/(^|\/)banana\/bg\.bmp$/i) ? "banana" : null;
  for (const k of Object.keys(pics)) delete pics[k];
  if (ed) {
    const bmp = await createImageBitmap(find(new RegExp("(^|/)" + ed + "/bg[.]bmp$", "i")));
    const c = document.createElement("canvas"); c.width = bmp.width; c.height = bmp.height; const x = c.getContext("2d", { willReadFrequently: true }); x.drawImage(bmp, 0, 0);
    const mine = x.getImageData(0, 0, c.width, c.height), E = EDITIONS[ed];
    const diff = (A, B, [rx, ry, rw, rh]) => { let d = 0, n = 0; for (let j = 0; j < rh; j += 2) for (let i = 0; i < rw; i += 2) { const q = ((ry + j) * A.width + rx + i) * 4; d += Math.abs(A.data[q] - B.data[q]) + Math.abs(A.data[q + 1] - B.data[q + 1]) + Math.abs(A.data[q + 2] - B.data[q + 2]); n++; } return d / n; };
    // knobs: which drawing (round, or square with which corners) matches the theme's own
    // Clean style: the logo and the divider lines are gone
    const spread = ([rx, ry, rw, rh]) => { let mn = 765, mx = 0; for (let j = 0; j < rh; j++) for (let i = 0; i < rw; i++) { const q = ((ry + j) * mine.width + rx + i) * 4, v = mine.data[q] + mine.data[q + 1] + mine.data[q + 2]; mn = Math.min(mn, v); mx = Math.max(mx, v); } return mx - mn; };
    if (E.logo.every(r => spread(r) < 6) && E.lines.slice(0, 3).every(r => spread(r) < 6)) state.style = "clean";
    const eng0 = new Engine(state), sheetNow = () => render(ed, "bg", eng0).getContext("2d").getImageData(0, 0, c.width, c.height);
    let bestKnob = ["round", 0], bk = 1e9;
    for (const [knob, radius] of [["round", 0], ...Array.from({ length: 19 }, (_, r) => ["square", r])]) {
      state.knob = knob; state.radius = radius; state.caps = "original";
      const t = sheetNow(), d = E.knobs.reduce((a, [x0, y0, x1, y1]) => a + diff(t, mine, [x0, y0, x1 - x0, y1 - y0]), 0);
      if (d < bk) { bk = d; bestKnob = [knob, radius]; }
    }
    [state.knob, state.radius] = bestKnob;
    // fader handles: the theme's own (made before handles followed the knobs), or the shape of its knobs
    const capArea = t => E.caps.reduce((a, [x0, y0, x1, y1]) => a + diff(t, mine, [x0 - 4, y0 - 12, x1 - x0 + 8, y1 - y0 + 24]), 0);
    state.caps = "original"; const dOrig = capArea(sheetNow());
    state.caps = "auto"; const dAuto = capArea(sheetNow());
    state.caps = dOrig <= dAuto ? "original" : "auto";
    if (state.knob === "round") { state.knob = "default"; state.caps = "auto"; }   // round = Voicemeeter's own: Default
    // pictures: a spot that looks different from the same theme without pictures has one
    const plain = render(ed, "bg", new Engine(state)).getContext("2d").getImageData(0, 0, c.width, c.height);
    const busy = ([rx, ry, rw, rh]) => {   // a picture has detail; a plain spot is one or two flat colours
      const L = []; for (let j = 0; j < rh; j += 2) for (let i = 0; i < rw; i += 2) { const q = ((ry + j) * mine.width + rx + i) * 4; L.push(0.2126 * mine.data[q] + 0.7152 * mine.data[q + 1] + 0.0722 * mine.data[q + 2]); }
      const m = L.reduce((a, b) => a + b, 0) / L.length; return Math.sqrt(L.reduce((a, b) => a + (b - m) ** 2, 0) / L.length);
    };
    for (const [k, r] of Object.entries(E.pics)) {
      if (k === "logo" || diff(plain, mine, r) < 14 || busy(r) < 22) continue;
      const pc = document.createElement("canvas"); pc.width = r[2]; pc.height = r[3]; pc.getContext("2d").drawImage(c, r[0], r[1], r[2], r[3], 0, 0, r[2], r[3]);
      pics[slotOf(k)] = await loadImage(pc.toDataURL("image/png"));
    }
  }
  const folder = (yamlFile.webkitRelativePath || "").split("/")[0];
  if (folder) { document.getElementById("name").value = folder; document.getElementById("name").classList.remove("need"); }
  document.getElementById("preset").value = ""; syncInputs(); refresh();
}

// "Open my theme": ask the BR4A Themes app for your themes (no folder hunting); without the app, pick the folder yourself
async function openFromApp(folderInput) {
  const btn = document.getElementById("openBtn"), label = btn.textContent;
  const list = async () => { const r = await fetch(APP_URL + "/themes"); if (!r.ok) throw new Error(); return (await r.json()).themes; };
  let themes = null;
  btn.disabled = true; btn.textContent = "Looking for your themes...";
  try { themes = await list(); } catch (e) {
    location.href = "br4athemes://open";                     // the app is closed: open it, then ask again
    for (let i = 0; i < 12 && !themes; i++) { await new Promise(r => setTimeout(r, 800)); try { themes = await list(); } catch (e2) {} }
  }
  btn.disabled = false; btn.textContent = label;
  if (!themes) return folderInput.click();
  const box = document.createElement("div");
  box.style.cssText = "position:fixed;inset:0;background:#000b;z-index:50;display:grid;place-items:center";
  box.innerHTML = `<div style="background:#121217;border:1px solid #2a2a33;border-radius:14px;padding:18px;width:min(720px,92vw);max-height:84vh;overflow:auto">
    <div style="display:flex;align-items:center;margin-bottom:12px"><b style="font-size:16px;flex:1">Open one of your themes</b><button class="ghost" data-x>✕</button></div>
    <div data-list style="display:grid;grid-template-columns:repeat(auto-fill,minmax(200px,1fr));gap:10px"></div>
    <p class="note" style="margin-top:12px">${themes.length ? "" : "No themes of your own yet. "}Not here? <a href="#" data-folder>Pick the theme's folder instead</a>.</p></div>`;
  const grid = box.querySelector("[data-list]");
  for (const t of themes) {
    const b = document.createElement("button"); b.className = "ghost"; b.style.cssText = "display:grid;gap:6px;padding:8px;text-align:left";
    b.innerHTML = (t.preview ? `<img src="data:image/jpeg;base64,${t.preview}" style="width:100%;border-radius:8px;display:block">` : `<div style="height:90px;border-radius:8px;background:#1b1b22"></div>`) + `<span>${t.title}</span>`;
    b.addEventListener("click", async () => {
      b.disabled = true; b.querySelector("span").textContent = "Opening...";
      try {
        const r = await fetch(APP_URL + "/theme?name=" + encodeURIComponent(t.name)); if (!r.ok) throw new Error("the app could not read it");
        const data = await r.json(), files = Object.entries(data.files).map(([n, b64]) => new File([Uint8Array.from(atob(b64), ch => ch.charCodeAt(0))], t.name + "/" + n));
        box.remove(); await openTheme(files);
        document.getElementById("name").value = t.name; document.getElementById("name").classList.remove("need");
      } catch (e) { alert("Could not open " + t.title + ": " + e.message); b.disabled = false; b.querySelector("span").textContent = t.title; }
    });
    grid.appendChild(b);
  }
  box.querySelector("[data-x]").onclick = () => box.remove();
  box.querySelector("[data-folder]").onclick = e => { e.preventDefault(); box.remove(); folderInput.click(); };
  box.addEventListener("click", e => { if (e.target === box) box.remove(); });
  document.body.appendChild(box);
}
// ---------- Fit the picture: zoom, drag, turn it inside a frame the exact shape of the place ----------
function slotSize(k) {
  const E = EDITIONS[state.edition], ch = channelSpots(E).find(c => c[0] === k);
  const r = ch ? ch[1] : E.pics[{ voice: "p2", position: "p1", modulation: "p3" }[k] || k];
  return r ? [r[2], r[3]] : [16, 9];
}
function editPicture(k, img, prev) {
  return new Promise(done => {
    const [fw, fh] = slotSize(k), SW = Math.min(560, innerWidth - 60), SH = Math.round(SW * 0.62);
    const fk = Math.min((SW - 40) / fw, (SH - 40) / fh), FW = fw * fk, FH = fh * fk, FX = (SW - FW) / 2, FY = (SH - FH) / 2;
    const st = Object.assign({ z: 1, x: 0, y: 0, rot: 0 }, prev || {});   // x, y: the picture's centre, as parts of the frame
    const box = document.createElement("div");
    box.style.cssText = "position:fixed;inset:0;background:#000c;z-index:60;display:grid;place-items:center";
    const ico = d => `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">${d}</svg>`;
    const minus = ico('<circle cx="11" cy="11" r="7"/><path d="M8 11h6M21 21l-5-5"/>'), plus = ico('<circle cx="11" cy="11" r="7"/><path d="M8 11h6M11 8v6M21 21l-5-5"/>');
    const rot = ico('<path d="M21 12a9 9 0 1 1-3-6.7"/><path d="M21 4v5h-5"/>');
    box.innerHTML = `<div style="background:var(--side);border:1px solid var(--line);border-radius:12px;padding:16px;width:${SW + 32}px;max-width:96vw;font:14px 'Segoe UI',sans-serif">
      <div style="display:flex;align-items:baseline;gap:10px;margin-bottom:10px"><b style="font-size:15px;letter-spacing:.3px">Fit the picture</b>
        <span style="color:var(--muted);font-size:12px">${fw} × ${fh} px · drag it, zoom it</span>
        <button data-x title="Close" style="margin-left:auto;background:none;border:0;color:var(--muted);font-size:18px;cursor:pointer">✕</button></div>
      <canvas width="${SW}" height="${SH}" style="width:100%;border-radius:8px;background:#0b0b0e;border:1px solid var(--line);cursor:grab;touch-action:none;display:block"></canvas>
      <div style="display:flex;align-items:center;gap:8px;margin:12px 0">
        <button data-zo class="ghost" title="Zoom out" style="padding:6px 8px;display:grid">${minus}</button>
        <input data-z type="range" min="1" max="5" step="0.01" style="flex:1;accent-color:var(--acc)">
        <button data-zi class="ghost" title="Zoom in" style="padding:6px 8px;display:grid">${plus}</button>
        <button data-r class="ghost" title="Turn 90°" style="padding:6px 8px;display:grid">${rot}</button></div>
      <div style="display:flex;gap:8px"><button data-reset class="ghost">Reset</button><span style="flex:1"></span>
        <button data-c class="ghost">Cancel</button>
        <button data-a style="border:0;border-radius:8px;background:var(--acc);color:#fff;font:600 14px 'Segoe UI',sans-serif;padding:8px 18px;cursor:pointer">Use picture</button></div></div>`;
    document.body.appendChild(box);
    const cv = box.querySelector("canvas"), cx = cv.getContext("2d"), zEl = box.querySelector("[data-z]");
    const dims = () => st.rot % 2 ? [img.height, img.width] : [img.width, img.height];
    const scale = (W, H) => { const [iw, ih] = dims(); return Math.max(W / iw, H / ih) * st.z; };   // never smaller than the frame
    const clamp = () => {   // the picture always covers the whole frame
      const [iw, ih] = dims(), s = scale(FW, FH), mx = Math.max(0, (iw * s - FW) / 2 / FW), my = Math.max(0, (ih * s - FH) / 2 / FH);
      st.x = Math.max(-mx, Math.min(mx, st.x)); st.y = Math.max(-my, Math.min(my, st.y));
    };
    const paint = (ctx, X, Y, W, H) => {   // the picture as it falls in a frame at X,Y,W,H
      const s = scale(W, H); ctx.save(); ctx.translate(X + W / 2 + st.x * W, Y + H / 2 + st.y * H); ctx.rotate(st.rot * Math.PI / 2);
      ctx.imageSmoothingQuality = "high"; ctx.drawImage(img, -img.width * s / 2, -img.height * s / 2, img.width * s, img.height * s); ctx.restore();
    };
    const draw = () => {
      clamp(); cx.clearRect(0, 0, SW, SH); paint(cx, FX, FY, FW, FH);
      cx.fillStyle = "#000a"; cx.beginPath(); cx.rect(0, 0, SW, SH); cx.rect(FX, FY, FW, FH); cx.fill("evenodd");   // dim what is cut off
      cx.strokeStyle = "#fff"; cx.lineWidth = 2; cx.strokeRect(FX, FY, FW, FH); zEl.value = st.z;
    };
    let drag = null;
    cv.addEventListener("pointerdown", e => { drag = { x: e.clientX, y: e.clientY, sx: st.x, sy: st.y }; cv.setPointerCapture(e.pointerId); cv.style.cursor = "grabbing"; });
    cv.addEventListener("pointermove", e => {
      if (!drag) return; const k2 = SW / cv.getBoundingClientRect().width;
      st.x = drag.sx + (e.clientX - drag.x) * k2 / FW; st.y = drag.sy + (e.clientY - drag.y) * k2 / FH; draw();
    });
    cv.addEventListener("pointerup", () => { drag = null; cv.style.cursor = "grab"; });
    cv.addEventListener("wheel", e => { e.preventDefault(); st.z = Math.max(1, Math.min(5, st.z * (e.deltaY < 0 ? 1.08 : 1 / 1.08))); draw(); }, { passive: false });
    zEl.addEventListener("input", () => { st.z = +zEl.value; draw(); });
    box.querySelector("[data-zo]").addEventListener("click", () => { st.z = Math.max(1, st.z / 1.15); draw(); });
    box.querySelector("[data-zi]").addEventListener("click", () => { st.z = Math.min(5, st.z * 1.15); draw(); });
    box.querySelector("[data-r]").addEventListener("click", () => { st.rot = (st.rot + 1) % 4; draw(); });
    box.querySelector("[data-reset]").addEventListener("click", () => { Object.assign(st, { z: 1, x: 0, y: 0, rot: 0 }); draw(); });
    const close = v => { box.remove(); done(v); };
    box.querySelector("[data-x]").addEventListener("click", () => close(null));
    box.querySelector("[data-c]").addEventListener("click", () => close(null));
    box.querySelector("[data-a]").addEventListener("click", async () => {
      const q = Math.max(2, Math.ceil(600 / Math.max(fw, fh))), out = document.createElement("canvas"); out.width = fw * q; out.height = fh * q;   // sharp, exactly the place's shape
      paint(out.getContext("2d"), 0, 0, out.width, out.height);
      const baked = await loadImage(out.toDataURL("image/png")); baked.orig = img; baked.edit = { ...st };
      close(baked);
    });
    draw();
  });
}
function buildUI() {
  const base = document.getElementById("baseColors"), acc = document.getElementById("accentColors");
  for (const s of SLOTS) {
    const row = document.createElement("label"); row.className = "slot"; row.title = s.hint || "";
    row.innerHTML = `<input type="color" id="c_${s.key}"><span><b>${s.label}</b>${s.hint ? `<small>${s.hint}</small>` : ""}</span>`;
    row.querySelector("input").addEventListener("input", e => { state[s.key] = e.target.value; state.raw = false; refresh(); });
    (s.group === "base" ? base : acc).appendChild(row);
  }
  const sel = document.getElementById("preset");
  for (const [k, p] of Object.entries(PRESETS)) sel.add(new Option(p[0], k));
  sel.addEventListener("change", () => applyPreset(sel.value));
  document.querySelectorAll('input[name="knob"]').forEach(r => r.addEventListener("change", () => { state.knob = r.value; state.caps = "auto"; state.raw = false; syncInputs(); refresh(); }));
  document.getElementById("radius").addEventListener("input", e => { state.radius = +e.target.value; state.raw = false; refresh(); });
  const nameEl = document.getElementById("edName"), fontEl = document.getElementById("edFont");
  for (const f of NAME_FONTS) { const o = new Option(f, f); o.style.fontFamily = `"${f}"`; fontEl.add(o); }
  const nameChanged = async () => {
    state.edName = nameEl.value; state.edFont = fontEl.value; state.raw = false; fontEl.style.fontFamily = `"${state.edFont}"`;
    try { await document.fonts.load(`28px "${state.edFont}"`); } catch (e) {}
    refresh();
  };
  nameEl.addEventListener("input", nameChanged); fontEl.addEventListener("change", nameChanged);
  document.getElementById("labels").addEventListener("input", e => { state.labels = +e.target.value; refresh(); });
  document.querySelectorAll("[data-edition]").forEach(b => b.addEventListener("click", () => {
    state.edition = b.dataset.edition; document.querySelectorAll("[data-edition]").forEach(x => x.classList.toggle("on", x === b)); syncInputs();
    showEdition();
  }));
  document.getElementById("random").addEventListener("click", randomTheme);
  const openEl = document.getElementById("openTheme");
  document.getElementById("openBtn").addEventListener("click", () => openFromApp(openEl));
  openEl.addEventListener("change", async e => { const b = document.getElementById("openBtn"), t = b.textContent; b.textContent = "Opening..."; b.disabled = true;
    try { await openTheme(e.target.files); } catch (err) { alert("Could not open this theme: " + err.message); } b.textContent = t; b.disabled = false; e.target.value = ""; });
  document.querySelectorAll('input[name="style"]').forEach(r => r.addEventListener("change", () => { state.style = r.value; refresh(); }));
  document.getElementById("titles").addEventListener("input", e => { state.titles = +e.target.value; refresh(); });
  document.getElementById("titleColor").addEventListener("input", e => { state.titleColor = e.target.value; refresh(); });
  const grid = document.getElementById("pics"), grid2 = document.getElementById("pics2");
  for (const [k, label, g] of [...PIC_SLOTS.map(p => [...p, grid]), ...CHANNEL_SLOTS.map(p => [...p, grid2])]) {
    const el = document.createElement("label"); el.className = "pic"; el.dataset.pic = k; el.title = `Add a picture to ${label}`;
    el.innerHTML = `<i></i><span>${label}<small></small></span><button type="button" title="Remove">✕</button><button type="button" data-edit title="Edit (zoom, move, rotate)">✎</button><input type="file" accept="image/*" hidden>`;
    el.querySelector("input").addEventListener("change", async e => {
      const f = e.target.files[0]; if (!f) return; e.target.value = "";
      const edited = await editPicture(k, await loadImage(URL.createObjectURL(f))); if (!edited) return;
      const first = !Object.keys(pics).length; pics[k] = edited;
      if (first) Object.assign(state, coloursFromPicture(pics[k]));   // first picture: colours that match it
      syncInputs(); refresh();
    });
    el.querySelector("button").addEventListener("click", e => { e.preventDefault(); delete pics[k]; syncInputs(); refresh(); });
    el.querySelector("[data-edit]").addEventListener("click", async e => {
      e.preventDefault(); const p = pics[k]; if (!p) return;
      const edited = await editPicture(k, p.orig || p, p.edit); if (edited) { pics[k] = edited; syncInputs(); refresh(); }
    });
    g.appendChild(el);
  }
  const prev = document.getElementById("preview"), hit = e => {
    const r = prev.getBoundingClientRect(), x = (e.clientX - r.left) * prev.width / r.width, y = (e.clientY - r.top) * prev.height / r.height;
    return hotspots.find(h => x >= h.x && x < h.x + h.w && y >= h.y && y < h.y + h.h);
  };
  // the live model: drag a fader (double-click: back to 0 dB), click a button
  const at = e => { const r = prev.getBoundingClientRect(); return [(e.clientX - r.left) * prev.width / r.width, (e.clientY - r.top) * prev.height / r.height]; };
  let dragging = null;
  prev.addEventListener("pointerdown", e => {
    const [x, y] = at(e), h = liveHit(x, y); if (!h) return;
    e.preventDefault(); prev.setPointerCapture(e.pointerId);
    if (h.fader !== undefined) { dragging = h.fader; liveSetFader(dragging, y); }
    else { const L = live[state.edition]; L.btn[h.button] = !L.btn[h.button]; liveUpdate(); }
  });
  prev.addEventListener("pointermove", e => {
    const [x, y] = at(e);
    if (dragging !== null) return liveSetFader(dragging, y);
    const h = liveHit(x, y); prev.style.cursor = h ? (h.fader !== undefined ? "ns-resize" : "pointer") : hit(e) ? "pointer" : "";
  });
  prev.addEventListener("pointerup", () => { dragging = null; });
  prev.addEventListener("dblclick", e => {
    const [x, y] = at(e), h = liveHit(x, y), L = live[state.edition];
    if (h && h.fader !== undefined) { L.gains[h.fader] = L.values.indexOf(0); liveUpdate(); }
  });
  prev.addEventListener("click", e => { const [x, y] = at(e); if (liveHit(x, y)) return; const h = hit(e); if (h) document.querySelector(`.pic[data-pic="${h.slot}"] input`).click(); });
  document.getElementById("matchPic").addEventListener("click", () => {
    const k = PIC_SLOTS.map(p => p[0]).find(k => pics[k]); if (k) { Object.assign(state, coloursFromPicture(pics[k])); syncInputs(); refresh(); }
  });
  document.getElementById("export").addEventListener("click", exportTheme);
  document.getElementById("sendApp").addEventListener("click", sendToApp);
  document.getElementById("name").addEventListener("input", () => { if (themeName()) { document.getElementById("name").classList.remove("need"); document.getElementById("nameMsg").hidden = true; } });
}

(async () => {
  buildUI();
  try { await loadBase(); } catch (e) {
    document.getElementById("stage").innerHTML = `<p class="err">Could not load the base images. Open this page from a web server (GitHub Pages or <code>python -m http.server</code>), not as a local file.</p>`;
    return;
  }
  document.getElementById("loading").remove();
  initScreenshotInput();
  applyPreset("original");   // start from how Voicemeeter really looks
  // default preview: a real Voicemeeter screenshot (falls back to the theme sheet if missing)
  await showEdition();
  window.studio = { state, pics, loadImage, coloursFromPicture, randomTheme, syncInputs, refresh, showSheet: () => { if (custom) document.getElementById("sheetBtn").click(); } };
  if (new URLSearchParams(location.search).has("demo")) {
    await new Promise(ok => { const s = document.createElement("script"); s.src = "demo.js"; s.onload = ok; document.body.appendChild(s); });
    await window.runDemo();
  }
})();
