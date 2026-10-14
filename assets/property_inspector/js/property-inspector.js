// global websocket, used to communicate from/to Stream Deck software
// as well as some info about our plugin, as sent by Stream Deck software
var websocket = null,
  uuid = null,
  actionInfo = {},
  // flat settings: the plugin reads them as { port, accentColor }
  settings = {
	port: 26538,
	accentColor: "#E53935"
  };

function applySettings(received) {
  if (!received) return;
  if (received.port) settings.port = received.port;
  if (received.accentColor) settings.accentColor = received.accentColor;
  document.getElementById('txtPort').value = settings.port;
  document.getElementById('colAccent').value = settings.accentColor;
}

function connectElgatoStreamDeckSocket(inPort, inUUID, inRegisterEvent, inInfo, inActionInfo) {
  uuid = inUUID;
  actionInfo = JSON.parse(inActionInfo);
  websocket = new WebSocket('ws://localhost:' + inPort);

  applySettings(actionInfo.payload.settings);

  websocket.onopen = function () {
	// register property inspector to Stream Deck
	websocket.send(JSON.stringify({ event: inRegisterEvent, uuid: inUUID }));
  };

  websocket.onmessage = function (evt) {
	var jsonObj = JSON.parse(evt.data);
	if (jsonObj['event'] === "didReceiveSettings") {
	  applySettings(jsonObj.payload.settings);
	}
  };
}

const setSetting = (param, value) => {
  if (param === 'port') {
	var port = parseInt(value, 10);
	if (isNaN(port)) return;
	value = port;
  }
  settings[param] = value;
  if (websocket) {
	websocket.send(JSON.stringify({
	  "event": "setSettings",
	  "context": uuid,
	  "payload": settings
	}));
  }
};
