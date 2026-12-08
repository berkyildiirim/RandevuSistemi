(function () {
  "use strict";

  // Bu dosyanın yüklendiği <script> etiketini bul, klinik numarasını oradan oku.
  var buScript = document.currentScript;
  if (!buScript) {
    var tumScriptler = document.getElementsByTagName("script");
    buScript = tumScriptler[tumScriptler.length - 1];
  }

  var klinikId = buScript.getAttribute("data-klinik-id");
  if (!klinikId) {
    console.error("Randevu widget: data-klinik-id attribute eksik.");
    return;
  }

  // Script'in kendi adresinden ana siteyi bul (https://.../widget.js -> https://...)
  var tabanUrl = buScript.src.replace(/\/widget\.js.*$/, "");
  var randevuUrl = tabanUrl + "/Randevu/Al/" + encodeURIComponent(klinikId) + "?gomulu=true";

  var stil = document.createElement("style");
  stil.textContent = [
    ".rs-widget-buton {",
    "  position: fixed; bottom: 20px; right: 20px; z-index: 999999;",
    "  background: #1e2240; color: #fff; border: none; border-radius: 999px;",
    "  padding: 14px 22px; font-size: 15px; font-family: system-ui, -apple-system, Segoe UI, sans-serif;",
    "  box-shadow: 0 4px 16px rgba(0,0,0,.25); cursor: pointer;",
    "}",
    ".rs-widget-buton:hover { background: #2b315c; }",
    ".rs-widget-overlay {",
    "  position: fixed; inset: 0; background: rgba(10,10,20,.5); z-index: 999998;",
    "  display: none; align-items: center; justify-content: center; padding: 20px;",
    "}",
    ".rs-widget-overlay.rs-acik { display: flex; }",
    ".rs-widget-panel {",
    "  background: #fff; width: 100%; max-width: 480px; max-height: 90vh;",
    "  border-radius: 12px; overflow: hidden; position: relative; box-shadow: 0 10px 40px rgba(0,0,0,.3);",
    "}",
    ".rs-widget-kapat {",
    "  position: absolute; top: 8px; right: 10px; z-index: 2; border: none; background: none;",
    "  font-size: 22px; cursor: pointer; color: #333; line-height: 1;",
    "}",
    ".rs-widget-iframe { width: 100%; height: 80vh; border: none; display: block; }",
    "@media (max-width: 560px) {",
    "  .rs-widget-buton { bottom: 14px; right: 14px; padding: 12px 18px; font-size: 14px; }",
    "  .rs-widget-overlay { padding: 0; }",
    "  .rs-widget-panel { max-width: none; width: 100%; height: 100%; max-height: 100%; border-radius: 0; }",
    "  .rs-widget-iframe { height: 100%; }",
    "}",
  ].join("\n");
  document.head.appendChild(stil);

  var buton = document.createElement("button");
  buton.className = "rs-widget-buton";
  buton.type = "button";
  buton.textContent = "Randevu Al";

  var overlay = document.createElement("div");
  overlay.className = "rs-widget-overlay";

  var panel = document.createElement("div");
  panel.className = "rs-widget-panel";

  var kapatBtn = document.createElement("button");
  kapatBtn.className = "rs-widget-kapat";
  kapatBtn.type = "button";
  kapatBtn.setAttribute("aria-label", "Kapat");
  kapatBtn.textContent = "×";

  var iframe = document.createElement("iframe");
  iframe.className = "rs-widget-iframe";
  iframe.title = "Randevu Al";

  panel.appendChild(kapatBtn);
  panel.appendChild(iframe);
  overlay.appendChild(panel);

  function ac() {
    if (!iframe.src) {
      iframe.src = randevuUrl;
    }
    overlay.classList.add("rs-acik");
  }
  function kapat() {
    overlay.classList.remove("rs-acik");
  }

  buton.addEventListener("click", ac);
  kapatBtn.addEventListener("click", kapat);
  overlay.addEventListener("click", function (e) {
    if (e.target === overlay) kapat();
  });

  document.body.appendChild(buton);
  document.body.appendChild(overlay);
})();
