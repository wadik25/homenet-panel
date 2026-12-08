// HomeNet Panel – design mockup. All data below is synthetic (made up for the mockup).
"use strict";

const fmt = new Intl.NumberFormat("de-DE", { maximumFractionDigits: 1, minimumFractionDigits: 1 });
const fmt2 = new Intl.NumberFormat("de-DE", { maximumFractionDigits: 2 });
const NB = "\u00a0"; // keeps number and unit on one line
const gb = (v) => (v >= 1 ? `${fmt.format(v)}${NB}GB` : v > 0 ? `${Math.round(v * 1000)}${NB}MB` : "–");
const icon = (id, cls = "i") => `<svg class="${cls}" aria-hidden="true"><use href="#i-${id}"/></svg>`;

// ---------- Synthetic data ----------

const devices = [
  { id: "pc", name: "Maxims PC", type: "Desktop-PC", vendor: "ASRock", icon: "monitor", person: "Maxim", ip: "192.168.1.20", mac: "a8:a1:59:3e:10:72", conn: "LAN", signal: null, down: 6.8, up: 1.2, now: 38, status: "online", seen: "jetzt", since: "seit 8:02" },
  { id: "tv", name: "LG Fernseher", type: "Smart-TV", vendor: "LG Electronics", icon: "tv", person: "Familie", ip: "192.168.1.32", mac: "10:4f:a8:6b:22:0e", conn: "LAN", signal: null, down: 4.1, up: 0.05, now: 22, status: "online", seen: "jetzt", since: "seit 19:41" },
  { id: "ps5", name: "PlayStation 5", type: "Spielkonsole", vendor: "Sony", icon: "gamepad-2", person: "Maxim", ip: "192.168.1.41", mac: "78:c8:81:0a:5d:93", conn: "LAN", signal: null, down: 0, up: 0, now: 0, status: "offline", seen: "gestern, 23:10", since: "" },
  { id: "cast", name: "Chromecast", type: "Streaming-Stick", vendor: "Google", icon: "cast", person: "Familie", ip: "192.168.1.35", mac: "f4:f5:d8:47:9b:01", conn: "5 GHz", signal: -58, down: 2.3, up: 0.03, now: 9, status: "online", seen: "jetzt", since: "seit 19:40" },
  { id: "iphone", name: "iPhone 14 Pro", type: "Smartphone", vendor: "Apple", icon: "smartphone", person: "Maxim", ip: "192.168.1.23", mac: "d2:81:7a:c4:3b:5e", conn: "5 GHz", signal: -52, down: 1.9, up: 0.4, now: 3, status: "online", seen: "jetzt", since: "seit 17:20", privateMac: true },
  { id: "pixel", name: "Pixel 8", type: "Smartphone", vendor: "Google", icon: "smartphone", person: "Lena", ip: "192.168.1.27", mac: "8e:12:4d:f0:a6:39", conn: "5 GHz", signal: -63, down: 1.2, up: 0.2, now: 1, status: "online", seen: "jetzt", since: "seit 21:12", privateMac: true },
  { id: "thinkpad", name: "ThinkPad", type: "Laptop", vendor: "Lenovo", icon: "laptop", person: "Lena", ip: "192.168.1.29", mac: "c8:5a:cf:91:07:e4", conn: "5 GHz", signal: -67, down: 0.9, up: 0.15, now: 4, status: "online", seen: "jetzt", since: "seit 20:03" },
  { id: "unknown", name: "Unbekanntes Gerät", type: "Typ unbekannt", vendor: "nicht erkennbar (private MAC)", icon: "circle-help", person: "—", ip: "192.168.1.47", mac: "6a:3f:91:2c:d4:c1", conn: "5 GHz", signal: -61, down: 0.31, up: 0.04, now: 6, status: "unbekannt", seen: "jetzt", since: "seit 21:47", privateMac: true },
  { id: "tablet", name: "Yoga Tablet", type: "Tablet", vendor: "Lenovo", icon: "tablet-smartphone", person: "Maxim", ip: "192.168.1.52", mac: "60:d9:a0:13:8c:4f", conn: "2,4 GHz", signal: -70, down: 0.05, up: 0.01, now: 0.2, status: "online", seen: "jetzt", since: "seit 6:15" },
  { id: "echo", name: "Echo Dot", type: "Lautsprecher", vendor: "Amazon", icon: "speaker", person: "Familie", ip: "192.168.1.55", mac: "44:65:0d:b2:e9:17", conn: "2,4 GHz", signal: -66, down: 0.02, up: 0.01, now: 0.1, status: "online", seen: "jetzt", since: "seit 3 Tagen" },
  { id: "printer", name: "HP Drucker", type: "Drucker", vendor: "HP", icon: "printer", person: "Familie", ip: "192.168.1.60", mac: "9c:7b:ef:54:30:aa", conn: "2,4 GHz", signal: null, down: 0, up: 0, now: 0, status: "offline", seen: "vor 3 Tagen", since: "" },
];

// Download per hour today in GB (hour 22 is still running).
const hourly = [0.35, 0.2, 0.12, 0.1, 0.1, 0.12, 0.25, 0.55, 0.4, 0.3, 0.35, 0.4, 0.6, 0.55, 0.5, 0.7, 0.9, 1.18, 1.6, 2.3, 2.6, 2.6, 0.83, null];
const NOW_HOUR = 22;

const events = [
  { t: "21:47", icon: "circle-help", signal: true, text: "Unbekanntes Gerät verbunden", who: "5 GHz · 192.168.1.47" },
  { t: "21:12", icon: "smartphone", text: "Pixel 8 wieder online", who: "Lena" },
  { t: "20:03", icon: "laptop", text: "ThinkPad verbunden", who: "Lena" },
  { t: "19:41", icon: "tv", text: "LG Fernseher eingeschaltet", who: "Familie" },
  { t: "gestern", icon: "gamepad-2", text: "PlayStation 5 offline", who: "Maxim" },
];

// ---------- Helpers ----------

const $ = (sel, root = document) => root.querySelector(sel);
const $$ = (sel, root = document) => [...root.querySelectorAll(sel)];
const byId = (id) => devices.find((d) => d.id === id);

function signalBars(dbm) {
  if (dbm == null) return `<span class="faint">–</span>`;
  const level = dbm > -55 ? 4 : dbm > -62 ? 3 : dbm > -68 ? 2 : 1;
  const bars = [5, 7, 9, 12].map((h, i) => `<i class="${i < level ? "on" : ""}" style="height:${h}px"></i>`).join("");
  return `<span class="signal-bars" aria-hidden="true">${bars}</span><span class="num">${dbm} dBm</span>`;
}

function statusTag(d) {
  if (d.status === "unbekannt") return `<span class="tag signal"><span class="dot signal"></span>Unbekannt</span>`;
  if (d.status === "offline") return `<span class="tag off"><span class="dot off"></span>Offline</span>`;
  return `<span class="tag ok"><span class="dot"></span>Online</span>`;
}

function ringGlyph(conn) {
  const idx = { "LAN": 0, "5 GHz": 1, "2,4 GHz": 2 }[conn];
  return `<svg class="ring-glyph" viewBox="0 0 16 16" aria-hidden="true">${[2.5, 5, 7.25].map((r, i) => `<circle cx="8" cy="8" r="${r}" class="${i === idx ? "on" : ""}"/>`).join("")}</svg>`;
}
function stateDot(d) {
  return `<span class="dot state ${d.status === "offline" ? "off" : d.status === "unbekannt" ? "signal" : ""}" aria-hidden="true"></span>`;
}

// ---------- Overview ----------

function renderOverview() {
  const online = devices.filter((d) => d.status !== "offline");
  const offline = devices.filter((d) => d.status === "offline");
  const down = devices.reduce((s, d) => s + d.down, 0);
  const up = devices.reduce((s, d) => s + d.up, 0);

  $("[data-facts]").innerHTML = `
    <div class="fact">
      <span class="fact-label"><span class="dot"></span>Geräte online</span>
      <span class="fact-value num">${online.length} <small>von ${devices.length}</small></span>
      <span class="fact-note">Offline: ${offline.map((d) => d.name).join(", ")}</span>
    </div>
    <div class="fact">
      <span class="fact-label"><span class="dot signal"></span>Unbekannt</span>
      <span class="fact-value num">1</span>
      <span class="fact-note">seit 21:47 im WLAN</span>
    </div>
    <div class="fact">
      <span class="fact-label">${icon("arrow-down")}Verbrauch heute</span>
      <span class="fact-value num">${fmt.format(down)} <small>GB</small></span>
      <span class="fact-note">Download · Upload ca.${NB}${fmt.format(up)}${NB}GB</span>
    </div>
    <div class="fact">
      <span class="fact-label">${icon("router")}Internet</span>
      <span class="fact-value num">38 <small>ms</small></span>
      <span class="fact-note">Starlink-Latenz · stabil seit 6 h</span>
    </div>`;

  const u = byId("unknown");
  $("[data-alert]").innerHTML = `
    <svg class="mini-orbit" viewBox="0 0 76 76" aria-hidden="true">
      <circle class="ring" cx="38" cy="38" r="15"/><circle class="ring" cx="38" cy="38" r="25"/><circle class="ring" cx="38" cy="38" r="35"/>
      <circle class="peer" cx="27.4" cy="27.4" r="2.5"/><circle class="peer" cx="17" cy="56" r="2.5"/><circle class="peer" cx="41" cy="3.2" r="2.5"/>
      <circle class="hub" cx="38" cy="38" r="6"/>
      <circle class="new" cx="63" cy="38" r="5"/>
    </svg>
    <div>
      <h2>Unbekanntes Gerät im${NB}WLAN</h2>
      <p>Seit 21:47 verbunden und keiner Person zugeordnet. Die MAC-Adresse ist privat, der Hersteller lässt sich nicht ablesen.</p>
      <div class="alert-facts num">
        <span>IP <b>${u.ip}</b></span>
        <span>MAC <b>${u.mac}</b></span>
        <span>Verbindung <b>${u.conn}, ${u.signal} dBm</b></span>
        <span>Heute <b>${gb(u.down)}</b></span>
      </div>
    </div>
    <div class="alert-actions">
      <button class="btn" type="button">${icon("shield-off")}Blockieren</button>
      <a class="btn primary" href="#netzwerk" data-select="unknown">Gerät zuordnen</a>
    </div>`;

  renderChart(false);

  const top = [...devices].sort((a, b) => b.down - a.down).slice(0, 6);
  const max = top[0].down;
  $("[data-rank]").innerHTML = top.map((d) => `
    <li>
      <span class="ico">${icon(d.icon)}</span>
      <span class="name">${d.name} <span class="faint">· ${d.person === "—" ? "ohne Person" : d.person}</span></span>
      <span class="val num">${gb(d.down)}</span>
      <span class="track"><span class="fill" style="width:${Math.max(2, (d.down / max) * 100)}%"></span></span>
    </li>`).join("");

  $("[data-events]").innerHTML = events.map((e) => `
    <li>
      <time class="num">${e.t}</time>
      <span class="${e.signal ? "new-ico" : "faint"}">${icon(e.icon)}</span>
      <span>${e.text}</span>
      <span class="who">${e.who}</span>
    </li>`).join("");
}

function renderChart(asTable) {
  const host = $("[data-chart]");
  if (asTable) {
    host.innerHTML = `<table><thead><tr><th><button type="button" disabled>Stunde</button></th><th class="r"><button type="button" disabled>Download</button></th></tr></thead><tbody>${
      hourly.map((v, h) => v == null ? "" : `<tr><td class="num">${h}–${h + 1} Uhr${h === NOW_HOUR ? " (läuft)" : ""}</td><td class="r num">${gb(v)}</td></tr>`).join("")
    }</tbody></table>`;
    return;
  }
  const maxTick = 3;
  const ticks = [0, 1, 2, 3];
  host.innerHTML = `
    <div class="chart" role="img" aria-label="Download je Stunde heute, Höchstwert 2,6 GB zwischen 20 und 22 Uhr">
      <div class="chart-grid">${ticks.map((t) => `<div style="bottom:${(t / maxTick) * 100}%"><span class="num">${t === 0 ? "0" : t + " GB"}</span></div>`).join("")}</div>
      <div class="bars">${hourly.map((v, h) => `
        <button type="button" class="bar-slot" data-h="${h}" ${v == null ? 'tabindex="-1" aria-hidden="true"' : `aria-label="${h} bis ${h + 1} Uhr: ${gb(v)}"`}>
          ${v == null ? "" : `<span class="bar ${h === NOW_HOUR ? "now" : ""}" style="height:${(v / maxTick) * 100}%"></span>`}
        </button>`).join("")}
      </div>
    </div>
    <div class="chart-x num" aria-hidden="true">${hourly.map((_, h) => `<span>${h % 3 === 0 ? h : ""}</span>`).join("")}</div>`;

  const tip = $("[data-tooltip]");
  $$(".bar-slot[data-h]", host).forEach((slot) => {
    const h = +slot.dataset.h;
    if (hourly[h] == null) return;
    const show = () => {
      tip.innerHTML = `<b class="num">${gb(hourly[h])}</b>${h}–${h + 1} Uhr${h === NOW_HOUR ? ", läuft noch" : ""}`;
      const r = slot.getBoundingClientRect();
      tip.classList.add("show");
      const tw = tip.offsetWidth;
      tip.style.left = `${Math.min(window.innerWidth - tw - 8, Math.max(8, r.left + r.width / 2 - tw / 2))}px`;
      tip.style.top = `${r.top + window.scrollY + r.height * (1 - hourly[h] / maxTick) - tip.offsetHeight - 10}px`;
    };
    const hide = () => tip.classList.remove("show");
    slot.addEventListener("pointerenter", show);
    slot.addEventListener("focus", show);
    slot.addEventListener("pointerleave", hide);
    slot.addEventListener("blur", hide);
  });
}

// ---------- Network graph ----------

// Rings by connection. k = share of the outer ring; angles in degrees (0 = right, 90 = down),
// chosen so no node sits under the ring labels at the top and neighbours keep their distance.
const rings = [
  { conn: "LAN", label: "LAN", k: 0.43 },
  { conn: "5 GHz", label: "WLAN 5 GHz", k: 0.71 },
  { conn: "2,4 GHz", label: "WLAN 2,4 GHz", k: 1 },
];
const angles = { pc: -32, ps5: 32, tv: 180, unknown: 0, cast: -72, iphone: 76, pixel: 120, thinkpad: -120, printer: -25, tablet: -150, echo: 150 };

let selected = "unknown";
let personFilter = "alle";
let motion = !window.matchMedia("(prefers-reduced-motion: reduce)").matches;
let geometry = null;

function layoutGraph() {
  const host = $("[data-graph]");
  const w = host.clientWidth, h = host.clientHeight;
  const cx = w / 2, cy = h / 2 + 4;
  const ry = Math.min(290, h / 2 - 58);
  const rx = Math.min(ry * 1.75, w / 2 - 74);
  const nodes = [];
  rings.forEach((ring, ri) => {
    devices.filter((d) => d.conn === ring.conn).forEach((d, i) => {
      const a = (angles[d.id] * Math.PI) / 180;
      nodes.push({ d, ring: ri, a, rx: rx * ring.k, ry: ry * ring.k, phase: (i + 1) * 1.7 + ri });
    });
  });
  geometry = { w, h, cx, cy, rx, ry, nodes };

  const svg = $("[data-lines]");
  svg.setAttribute("viewBox", `0 0 ${w} ${h}`);
  svg.innerHTML =
    rings.map((r) => `<ellipse class="ring" cx="${cx}" cy="${cy}" rx="${rx * r.k}" ry="${ry * r.k}"/>`).join("") +
    rings.map((r) => `<text class="ring-label" text-anchor="end" x="${cx - 10}" y="${cy - ry * r.k - 8}">${r.label}</text>`).join("") +
    nodes.map((n) => `<line class="link ${n.d.status === "unbekannt" ? "unknown" : ""}" data-link="${n.d.id}"/>`).join("");

  host.querySelectorAll(".node").forEach((el) => el.remove());
  const hub = document.createElement("button");
  hub.type = "button";
  hub.className = "node hub";
  hub.innerHTML = `<span class="disc">${icon("router")}</span><span class="label">Starlink-Router<small class="num">192.168.1.1</small></span>`;
  hub.style.transform = `translate(${cx}px, ${cy}px)`;
  host.append(hub);

  nodes.forEach((n) => {
    const d = n.d;
    const el = document.createElement("button");
    el.type = "button";
    el.className = `node ${d.status === "offline" ? "off" : ""} ${d.status === "unbekannt" ? "unknown pulse" : ""}`;
    el.dataset.node = d.id;
    el.setAttribute("aria-label", `${d.name}, ${d.conn}, ${d.status}`);
    el.innerHTML = `<span class="disc">${icon(d.icon)}</span><span class="label">${d.name}<small class="num">${d.status === "offline" ? d.seen : gb(d.down) + " heute"}</small></span>`;
    el.addEventListener("click", () => select(d.id));
    host.append(el);
    n.el = el;
    n.link = svg.querySelector(`[data-link="${d.id}"]`);
  });
  applyFilter();
  markSelected();
  frame(performance.now());
}

function frame(t) {
  if (!geometry) return;
  const { cx, cy, nodes } = geometry;
  nodes.forEach((n) => {
    const drift = motion ? Math.sin(t / 2600 + n.phase) * 0.035 : 0;
    const bob = motion ? Math.cos(t / 1900 + n.phase) * 3 : 0;
    const a = n.a + drift;
    const x = cx + Math.cos(a) * n.rx;
    const y = cy + Math.sin(a) * n.ry + bob;
    n.el.style.transform = `translate(${x}px, ${y}px)`;
    const d = n.d;
    const off = d.status === "offline";
    n.link.setAttribute("x1", cx); n.link.setAttribute("y1", cy);
    n.link.setAttribute("x2", x); n.link.setAttribute("y2", y);
    n.link.setAttribute("stroke-width", off ? 1 : (1 + Math.min(3, d.now / 12)).toFixed(2));
    n.link.setAttribute("stroke-opacity", off ? 0.12 : d.status === "unbekannt" ? 0.9 : 0.22 + Math.min(0.45, d.now / 60));
    n.link.setAttribute("stroke-dasharray", off ? "3 5" : "");
  });
}

let rafId = 0;
function loop(t) {
  frame(t);
  rafId = motion ? requestAnimationFrame(loop) : 0;
}

function applyFilter() {
  if (!geometry) return;
  geometry.nodes.forEach((n) => {
    const match = personFilter === "alle" || n.d.person === personFilter;
    n.el.style.opacity = match ? "" : "0.25";
    n.link.style.opacity = match ? "" : "0.2";
  });
}

function markSelected() {
  $$(".node[data-node]").forEach((el) => el.classList.toggle("selected", el.dataset.node === selected));
}

function select(id) {
  selected = id;
  markSelected();
  renderDetail();
}

function renderDetail() {
  const d = byId(selected);
  const unknown = d.status === "unbekannt";
  const people = ["Maxim", "Lena", "Familie"];
  $("[data-detail]").innerHTML = `
    <div class="detail-head">
      <span class="disc ${unknown ? "unknown" : ""}">${icon(d.icon)}</span>
      <div>
        <h2>${d.name}</h2>
        <p>${d.type} · ${d.vendor}</p>
      </div>
    </div>
    <div>${statusTag(d)}</div>
    <dl class="kv num">
      <dt>IP</dt><dd>${d.ip}</dd>
      <dt>MAC</dt><dd>${d.mac}${d.privateMac ? ` <span class="faint">privat</span>` : ""}</dd>
      <dt>Verbindung</dt><dd>${d.conn}</dd>
      <dt>Signal</dt><dd>${signalBars(d.signal)}</dd>
      <dt>${d.status === "offline" ? "Zuletzt gesehen" : "Verbunden"}</dt><dd>${d.status === "offline" ? d.seen : d.since}</dd>
      <dt>Heute</dt><dd>${gb(d.down)} ↓ · ca.${NB}${gb(d.up)} ↑</dd>
      <dt>Jetzt</dt><dd>${d.now ? fmt2.format(d.now) + " Mbit/s" : "–"}</dd>
    </dl>
    <div class="split"></div>
    ${unknown ? `<label class="field">Name
      <input class="input" placeholder="z. B. Handy von Besuch">
    </label>` : ""}
    <label class="field">Person
      <select class="select">
        ${unknown ? `<option selected disabled>Person auswählen</option>` : ""}
        ${people.map((p) => `<option ${p === d.person ? "selected" : ""}>${p}</option>`).join("")}
        <option>Gast</option>
      </select>
    </label>
    ${unknown ? `<p class="hint">Private MAC-Adressen können wechseln. Das Panel merkt sich zusätzlich den Gerätenamen aus dem Router.</p>` : ""}
    <div class="detail-actions">
      <button class="btn" type="button">${unknown ? "Blockieren" : "Verlauf ansehen"}</button>
      <button class="btn primary" type="button">${unknown ? "Gerät zuordnen" : "Speichern"}</button>
    </div>`;
}

// ---------- Devices table ----------

let sortKey = "down", sortDir = -1, statusFilter = "alle", query = "";
const statusRank = { unbekannt: 0, online: 1, offline: 2 };

function renderTable() {
  let rows = devices.filter((d) =>
    (statusFilter === "alle" || d.status === statusFilter) &&
    (!query || `${d.name} ${d.ip} ${d.mac} ${d.person} ${d.vendor}`.toLowerCase().includes(query)));
  const val = (d) => sortKey === "status" ? statusRank[d.status] : sortKey === "signal" ? (d.signal ?? -999) : sortKey === "seen" ? (d.status === "offline" ? 1 : 0) : d[sortKey];
  rows.sort((a, b) => {
    const x = val(a), y = val(b);
    return (typeof x === "number" ? x - y : String(x).localeCompare(String(y), "de", { numeric: true })) * sortDir;
  });
  $("[data-table] tbody").innerHTML = rows.map((d) => `
    <tr class="${d.status === "unbekannt" ? "unknown" : ""}">
      <td><span class="dev"><span class="ico ${d.status === "unbekannt" ? "unknown" : ""}">${icon(d.icon)}</span><span><b>${d.name}${stateDot(d)}</b><small>${d.vendor}</small></span></span></td>
      <td>${d.person === "—" ? `<span class="faint">ohne Person</span>` : d.person}</td>
      <td class="mono">${d.ip}</td>
      <td class="mono">${d.mac}</td>
      <td>${ringGlyph(d.conn)}${d.conn}</td>
      <td>${signalBars(d.signal)}</td>
      <td class="r num">${gb(d.down)}</td>
      <td>${d.seen}</td>
      <td>${statusTag(d)}</td>
    </tr>`).join("") || `<tr><td colspan="9" class="faint">Kein Gerät passt zu „${query}“.</td></tr>`;
  $("[data-table-count]").textContent = `${rows.length} von ${devices.length} Geräten`;
  $$("[data-table] th").forEach((th) => {
    const key = th.querySelector("button").dataset.sort;
    if (key === sortKey) th.setAttribute("aria-sort", sortDir < 0 ? "descending" : "ascending");
    else th.removeAttribute("aria-sort");
    const btn = th.querySelector("button");
    btn.querySelector("svg")?.remove();
    if (key === sortKey) btn.insertAdjacentHTML("beforeend", icon(sortDir < 0 ? "arrow-down" : "arrow-up"));
  });
}

// ---------- People ----------

function renderPeople() {
  const groups = [
    { name: "—", label: "Ohne Person", initials: "?", signal: true, note: "muss zugeordnet werden" },
    { name: "Maxim", initials: "M" },
    { name: "Lena", initials: "L" },
    { name: "Familie", initials: "F", ghost: true, note: "geteilte Geräte" },
  ];
  $("[data-people]").innerHTML = groups.map((g) => {
    const list = devices.filter((d) => d.person === g.name);
    const down = list.reduce((s, d) => s + d.down, 0);
    return `
      <section class="panel">
        <div class="person-head">
          <span class="avatar ${g.ghost ? "ghost" : ""} ${g.signal ? "signal" : ""}">${g.initials}</span>
          <div><h2>${g.label || g.name}</h2><p>${list.length} ${list.length === 1 ? "Gerät" : "Geräte"}${g.note ? " · " + g.note : ""}</p></div>
          <div class="end"><span class="num">${gb(down)}</span><br><span class="faint">heute</span></div>
        </div>
        <div class="chips">${list.map((d) => `<span class="chip">${icon(d.icon)}${d.name}<span class="dot ${d.status === "offline" ? "off" : d.status === "unbekannt" ? "signal" : ""}"></span></span>`).join("")}</div>
        ${g.signal ? `<div class="form-actions"><a class="btn primary" href="#netzwerk" data-select="unknown">Gerät zuordnen</a></div>` : ""}
      </section>`;
  }).join("");
}

// ---------- Alerts ----------

function renderAlerts() {
  const items = [
    { icon: "circle-help", signal: true, title: "Unbekanntes Gerät verbunden", text: "5 GHz · 192.168.1.47 · private MAC 6a:3f:91:2c:d4:c1", time: "heute, 21:47", action: `<a class="btn primary" href="#netzwerk" data-select="unknown">Gerät zuordnen</a>` },
    { icon: "printer", title: "HP Drucker seit 3 Tagen offline", text: "Regel: länger als 48 Stunden nicht gesehen", time: "heute, 9:12", action: `<button class="btn" type="button">Ausblenden</button>` },
    { icon: "laptop", title: "Neues Gerät: ThinkPad", text: "Lena zugeordnet", time: "2. Dez.", action: `<span class="tag off">erledigt</span>` },
    { icon: "cast", title: "Neues Gerät: Chromecast", text: "Familie zugeordnet", time: "28. Nov.", action: `<span class="tag off">erledigt</span>` },
  ];
  $("[data-alerts]").innerHTML = items.map((a) => `
    <li>
      <span class="ico ${a.signal ? "signal" : ""}">${icon(a.icon)}</span>
      <div><b>${a.title}</b><p class="num">${a.text}</p></div>
      <time>${a.time}</time>
      ${a.action}
    </li>`).join("");

  const rules = [
    ["Neues Gerät im Netz", "sofort, auch bei privater MAC-Adresse", true],
    ["Gerät lange offline", "nach 48 Stunden ohne Lebenszeichen", true],
    ["Router nicht erreichbar", "wenn die gRPC-Abfrage dreimal scheitert", true],
    ["Hoher Verbrauch", "mehr als 5 GB in einer Stunde", false],
  ];
  $("[data-rules]").innerHTML = rules.map(([t, s, on]) => `
    <div class="rule">
      <div><b>${t}</b><span>${s}</span></div>
      <button class="switch" type="button" role="switch" aria-checked="${on}" aria-label="${t}"></button>
    </div>`).join("");
}

// ---------- Routing and wiring ----------

const titles = {
  uebersicht: ["Übersicht", "Heimnetz 192.168.1.0/24 · Dienstag, 8. Dezember, 22:14"],
  netzwerk: ["Netzwerk", "11 Geräte um den Starlink-Router, nach Verbindung geordnet"],
  geraete: ["Geräte", "Alle Geräte, die das Panel je gesehen hat"],
  personen: ["Personen", "Wem welches Gerät gehört"],
  warnungen: ["Warnungen", "1 offen · Regeln für neue und auffällige Geräte"],
  einstellungen: ["Einstellungen", "Router, Scan und Aufbewahrung"],
};

function route() {
  const page = (location.hash.slice(1) || "uebersicht").split("?")[0];
  const key = titles[page] ? page : "uebersicht";
  $$(".page").forEach((p) => p.classList.toggle("active", p.id === `page-${key}`));
  $$(".nav a").forEach((a) => a.dataset.page === key ? a.setAttribute("aria-current", "page") : a.removeAttribute("aria-current"));
  $("[data-title]").textContent = titles[key][0];
  $("[data-sub]").textContent = titles[key][1];
  if (key === "netzwerk") {
    layoutGraph();
    // On narrow screens the graph scrolls sideways: start with the hub and the unknown device in view.
    const gp = $(".graph-scroll");
    // Ring labels end 10px left of the centre, so keep about 88px left of the hub in view.
    if (gp.scrollWidth > gp.clientWidth && geometry) {
      gp.scrollLeft = Math.min(gp.scrollWidth - gp.clientWidth, Math.max(0, geometry.cx - 88));
    }
    renderDetail();
    cancelAnimationFrame(rafId);
    if (motion) rafId = requestAnimationFrame(loop);
  } else {
    cancelAnimationFrame(rafId);
  }
}

document.addEventListener("click", (e) => {
  const sel = e.target.closest("[data-select]");
  if (sel) selected = sel.dataset.select;

  const person = e.target.closest("[data-person]");
  if (person) {
    personFilter = person.dataset.person;
    $$("[data-person]").forEach((b) => b.setAttribute("aria-pressed", b === person));
    applyFilter();
  }

  const status = e.target.closest("[data-status]");
  if (status) {
    statusFilter = status.dataset.status;
    $$("[data-status]").forEach((b) => b.setAttribute("aria-pressed", b === status));
    renderTable();
  }

  const sort = e.target.closest("[data-sort]");
  if (sort) {
    const key = sort.dataset.sort;
    sortDir = key === sortKey ? -sortDir : key === "down" || key === "signal" ? -1 : 1;
    sortKey = key;
    renderTable();
  }

  const sw = e.target.closest(".switch");
  if (sw) sw.setAttribute("aria-checked", sw.getAttribute("aria-checked") !== "true");

  const m = e.target.closest("[data-motion]");
  if (m) {
    motion = !motion;
    m.textContent = motion ? "Bewegung anhalten" : "Bewegung starten";
    m.setAttribute("aria-pressed", motion);
    cancelAnimationFrame(rafId);
    if (motion) rafId = requestAnimationFrame(loop); else frame(performance.now());
  }

  const ct = e.target.closest("[data-chart-toggle]");
  if (ct) {
    const on = ct.getAttribute("aria-pressed") !== "true";
    ct.setAttribute("aria-pressed", on);
    ct.textContent = on ? "Als Diagramm" : "Als Tabelle";
    renderChart(on);
  }
});

$("[data-search]").addEventListener("input", (e) => {
  query = e.target.value.trim().toLowerCase();
  if (location.hash !== "#geraete") location.hash = "#geraete";
  renderTable();
});

document.addEventListener("keydown", (e) => {
  if (e.key === "/" && !/input|select|textarea/i.test(document.activeElement.tagName)) {
    e.preventDefault();
    $("[data-search]").focus();
  }
});

$("[data-motion]").textContent = motion ? "Bewegung anhalten" : "Bewegung starten";
$("[data-motion]").setAttribute("aria-pressed", motion);

let resizeTimer;
window.addEventListener("resize", () => {
  clearTimeout(resizeTimer);
  resizeTimer = setTimeout(() => { if (location.hash === "#netzwerk") layoutGraph(); }, 120);
});

let scanAge = 12;
setInterval(() => {
  scanAge = scanAge >= 59 ? 0 : scanAge + 1;
  $("[data-scan-age]").textContent = scanAge;
}, 1000);

renderOverview();
renderTable();
renderPeople();
renderAlerts();
window.addEventListener("hashchange", route);
route();
