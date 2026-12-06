"use strict";
window.evaluateHostReady = (async () => {
  const host = {};
  globalThis.evaluatePostMessage = json => host.onmessage(JSON.parse(json));
  globalThis.evaluateDiagnostic = message => {
    document.querySelector("#status").textContent = "Unable to continue";
    document.querySelector("#normalised").textContent = message;
  };
  const { dotnet } = await import("./_framework/dotnet.js");
  const runtime = await dotnet.create(), config = runtime.getConfig();
  const exports = await runtime.getAssemblyExports(config.mainAssemblyName);
  const app = exports.Evaluate.App.Web.Program;
  host.send = message => app.Receive(JSON.stringify(message));
  await runtime.runMain(config.mainAssemblyName, []);
  addEventListener("pagehide", event => { if (!event.persisted) app.Shutdown().catch(console.error); });
  return host;
})();
