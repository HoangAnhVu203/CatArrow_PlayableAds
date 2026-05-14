const fs = require("fs");
const path = require("path");

const projectRoot = path.resolve(__dirname, "..");
const buildRoot = path.join(projectRoot, "LunaTemp", "stage4", "develop");
const inputHtml = path.join(buildRoot, "iframe.html");
const outputDir = path.join(projectRoot, "Build");
const outputHtml = path.join(outputDir, "playable-single.html");

function posixPath(filePath) {
  return filePath.split(path.sep).join("/");
}

function mimeFor(filePath) {
  const ext = path.extname(filePath).toLowerCase();
  if (ext === ".js") return "text/javascript";
  if (ext === ".json") return "application/json";
  if (ext === ".png") return "image/png";
  if (ext === ".jpg" || ext === ".jpeg") return "image/jpeg";
  if (ext === ".svg") return "image/svg+xml";
  if (ext === ".ico") return "image/x-icon";
  if (ext === ".blob") return "application/octet-stream";
  if (ext === ".ttf") return "font/ttf";
  if (ext === ".css") return "text/css";
  return "application/octet-stream";
}

function listFiles(dir) {
  const entries = fs.readdirSync(dir, { withFileTypes: true });
  const files = [];

  for (const entry of entries) {
    if (entry.name === ".DS_Store") continue;

    const fullPath = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      files.push(...listFiles(fullPath));
    } else {
      files.push(fullPath);
    }
  }

  return files;
}

function buildAssetMap() {
  const folders = ["assets", "js", "engine"];
  const map = {};

  for (const folder of folders) {
    const folderPath = path.join(buildRoot, folder);
    if (!fs.existsSync(folderPath)) continue;

    for (const filePath of listFiles(folderPath)) {
      const relPath = posixPath(path.relative(buildRoot, filePath));
      map[relPath] = {
        mime: mimeFor(filePath),
        base64: fs.readFileSync(filePath).toString("base64"),
      };
    }
  }

  return map;
}

function inlineScripts(html) {
  function escapeScriptContent(code) {
    return code
      .replace(/<\/script/gi, "<\\/script")
      .replace(/<!--/g, "\\x3C!--");
  }

  return html.replace(
    /<script([^>]*)\bsrc="([^"]+)"([^>]*)><\/script>/g,
    (match, before, src, after) => {
      const normalizedSrc = src.replace(/^\.\//, "");
      const scriptPath = path.join(buildRoot, normalizedSrc);
      if (!fs.existsSync(scriptPath)) return match;

      const code = escapeScriptContent(fs.readFileSync(scriptPath, "utf8"));
      const attrs = `${before}${after}`
        .replace(/\s*defer(="defer")?/g, "")
        .replace(/\s*type="text\/javascript"/g, "")
        .trim();

      return `<script${attrs ? ` ${attrs}` : ""}>\n${code}\n</script>`;
    }
  );
}

function assetRuntime(assetMap) {
  const json = JSON.stringify(assetMap);

  return `<script>
window.__PLAYABLE_ASSETS__=${json};
(function(){
  function normalizeUrl(url){
    var value = String(url || "");
    if (value.indexOf("data:") === 0 || value.indexOf("blob:") === 0) return null;
    try {
      if (/^https?:\\/\\//i.test(value)) {
        var parsed = new URL(value);
        value = parsed.pathname.replace(/^\\//, "");
      }
    } catch (e) {}
    value = value.replace(/^\\.\\//, "").replace(/^\\//, "");
    return value.split("?")[0].split("#")[0];
  }
  function decodeBase64(base64){
    var binary = atob(base64);
    var bytes = new Uint8Array(binary.length);
    for (var i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
    return bytes;
  }
  function assetBlob(path){
    var asset = window.__PLAYABLE_ASSETS__[path];
    if (!asset) return null;
    return new Blob([decodeBase64(asset.base64)], { type: asset.mime });
  }
  var nativeFetch = window.fetch && window.fetch.bind(window);
  if (nativeFetch) {
    window.fetch = function(input, init){
      var url = typeof input === "string" ? input : input && input.url;
      var key = normalizeUrl(url);
      var blob = key && assetBlob(key);
      if (blob) return Promise.resolve(new Response(blob, { status: 200, statusText: "OK" }));
      return nativeFetch(input, init);
    };
  }
  var NativeXHR = window.XMLHttpRequest;
  if (NativeXHR) {
    window.XMLHttpRequest = function(){
      var xhr = new NativeXHR();
      var method = "GET";
      var url = "";
      var async = true;
      var responseType = "";
      var open = xhr.open;
      var send = xhr.send;
      xhr.open = function(m, u, a){
        method = m || "GET";
        url = u || "";
        async = a !== false;
        return open.apply(xhr, arguments);
      };
      try {
        Object.defineProperty(xhr, "responseType", {
          get: function(){ return responseType; },
          set: function(value){ responseType = value || ""; }
        });
      } catch (e) {}
      xhr.send = function(body){
        var key = normalizeUrl(url);
        var asset = key && window.__PLAYABLE_ASSETS__[key];
        if (!asset || method.toUpperCase() !== "GET") return send.apply(xhr, arguments);

        var bytes = decodeBase64(asset.base64);
        var text = "";
        if (responseType !== "arraybuffer" && responseType !== "blob") {
          text = new TextDecoder("utf-8").decode(bytes);
        }
        setTimeout(function(){
          try {
            Object.defineProperty(xhr, "readyState", { value: 4 });
            Object.defineProperty(xhr, "status", { value: 200 });
            Object.defineProperty(xhr, "statusText", { value: "OK" });
            Object.defineProperty(xhr, "responseURL", { value: url });
            Object.defineProperty(xhr, "responseText", { value: text });
            Object.defineProperty(xhr, "response", {
              value: responseType === "arraybuffer"
                ? bytes.buffer
                : responseType === "blob"
                  ? new Blob([bytes], { type: asset.mime })
                  : text
            });
          } catch (e) {}
          if (typeof xhr.onreadystatechange === "function") xhr.onreadystatechange();
          if (typeof xhr.onload === "function") xhr.onload();
          xhr.dispatchEvent && xhr.dispatchEvent(new Event("readystatechange"));
          xhr.dispatchEvent && xhr.dispatchEvent(new Event("load"));
        }, async ? 0 : 0);
      };
      return xhr;
    };
  }
})();
</script>`;
}

if (!fs.existsSync(inputHtml)) {
  throw new Error(`Missing Playworks HTML: ${inputHtml}`);
}

fs.mkdirSync(outputDir, { recursive: true });

const assetMap = buildAssetMap();
let html = fs.readFileSync(inputHtml, "utf8");
html = html.replace("<body>", `<body>${assetRuntime(assetMap)}`);
html = inlineScripts(html);
html = html.replace(/<\/html><\/head><\/html>\s*$/i, "</html>");

fs.writeFileSync(outputHtml, html);

const sizeMb = fs.statSync(outputHtml).size / 1024 / 1024;
console.log(`Wrote ${outputHtml}`);
console.log(`Size: ${sizeMb.toFixed(2)} MB`);
