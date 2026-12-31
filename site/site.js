// Ekran duvarı: sayfanın ilk ekranı, uygulamanın yaptığını yapar. Fare hangi ekrandaysa yazılan oraya düşer, tıklanan ekran tek başına açılır.
(() => {
  const d = document.getElementById('duvar'), e = [...d.querySelectorAll('.e')], serit = () => [...document.querySelectorAll('.kac button')];
  // [sol, üst, en, boy] yüzde. Hiçbir ekranın üst kenarı başlığın satırlarına inmez; ekran adları yazının altında kalmasın.
  const Y = {
    1: [[0,0,100,100]],
    2: [[0,0,56,100],[56,0,44,100]],
    4: [[0,0,42,43],[42,0,58,30],[42,30,58,70],[0,43,42,57]],
    6: [[0,0,34,42],[34,0,39,30],[73,0,27,44],[34,30,39,70],[0,42,34,58],[73,44,27,56]],
    10: [[0,0,22,40],[22,0,19,26],[41,0,22,44],[41,44,22,56],[0,40,22,60],[63,0,17,30],[22,26,19,74],[80,0,20,42],[63,30,17,70],[80,42,20,58]],
  };
  const D = {
    1: Y[1],
    2: [[0,0,100,48],[0,48,100,52]],
    4: [[0,0,56,36],[56,0,44,52],[56,52,44,48],[0,36,56,64]],
    6: [[0,0,58,24],[58,0,42,20],[0,24,58,27],[58,20,42,32],[0,51,58,49],[58,52,42,48]],
    10: [[0,0,54,13],[54,0,46,12],[0,13,54,13],[54,12,46,13],[0,26,54,13],[54,25,46,13],[0,39,54,13],[54,38,46,14],[0,52,54,48],[54,52,46,48]],
  };
  const dar = () => d.clientWidth < d.clientHeight, az = matchMedia('(prefers-reduced-motion:reduce)').matches, dokun = matchMedia('(hover:none)').matches;
  let n = 6, tek = -1, ac = -1;
  const yaz = e.map(() => '');
  const koy = (x, r) => ['--x', '--y', '--w', '--h'].forEach((k, i) => x.style.setProperty(k, r[i]));
  function diz() {
    const t = (dar() ? D : Y), son = t[10];
    e.forEach((x, i) => {
      const r = t[n][i];
      koy(x, i === tek ? [0, 0, 100, 100] : r || [son[i][0] + son[i][2], son[i][1], 0, son[i][3]]);
      x.classList.toggle('tek', i === tek);
    });
    for (const b of serit()) b.setAttribute('aria-pressed', String(tek < 0 && +b.value === n));
  }
  function sec(i) { if (i === ac) return; ac = i; e.forEach((x, j) => x.classList.toggle('ac', j === i)); if (i >= 0) goster(i); }
  function goster(i) {
    const t = e[i].querySelector('.tus');
    t.classList.toggle('bos', !yaz[i]);
    t.firstChild.textContent = yaz[i] || t.dataset.bos;
  }
  let el = 0;
  const dur = () => { clearTimeout(el); d.style.removeProperty('--t'); };
  d.addEventListener('pointermove', o => { if (o.pointerType !== 'touch') { const x = o.target.closest('.e'); sec(x ? e.indexOf(x) : -1); } });
  d.addEventListener('pointerleave', o => { if (o.pointerType !== 'touch') sec(-1); });
  d.addEventListener('click', o => {
    const x = o.target.closest('.e'); if (!x) return;
    dur(); const i = e.indexOf(x);
    tek = tek < 0 && n > 1 ? i : -1; if (dokun) sec(tek < 0 ? -1 : i); diz();
  });
  addEventListener('keydown', o => {
    if (o.key === 'Escape' && tek >= 0) { tek = -1; diz(); return; }
    if (ac < 0 || o.ctrlKey || o.metaKey || o.altKey || o.isComposing || (document.activeElement && document.activeElement !== document.body)) return;
    if (o.key === 'Backspace') yaz[ac] = yaz[ac].slice(0, -1);
    else if (o.key.length === 1) { if (o.key === ' ' && !yaz[ac]) return; yaz[ac] = (yaz[ac] + o.key).slice(-140); }
    else return;
    o.preventDefault(); goster(ac);
  });
  document.addEventListener('click', o => { const b = o.target.closest && o.target.closest('.kac button'); if (b) { dur(); n = +b.value; tek = -1; diz(); } });
  let eski = dar(); addEventListener('resize', () => { if (dar() !== eski) { eski = dar(); diz(); } });
  // Açılış: tek ekran bölünerek altıya çıkar, bir kez.
  if (az) { diz(); return; }
  d.style.setProperty('--t', '0s'); n = 1; diz(); void d.offsetWidth; d.style.removeProperty('--t');
  let s = [[2, 500], [4, 750], [6, 800]], adim = () => { if (!s.length) return; const [k, b] = s.shift(); el = setTimeout(() => { n = k; diz(); adim(); }, b); };
  (document.fonts ? Promise.race([document.fonts.ready, new Promise(r => setTimeout(r, 1200))]) : Promise.resolve()).then(adim);
  document.addEventListener('DOMContentLoaded', diz);
})();
