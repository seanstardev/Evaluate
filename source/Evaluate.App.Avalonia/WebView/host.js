"use strict";
const host = { send: message => window.invokeCSharpAction(JSON.stringify(message)) };
window.evaluateReceive = message => host.onmessage(message);
window.evaluateHostReady = Promise.resolve(host);
