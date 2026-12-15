# MOD-Facilities device adapter

Device-leg face of `LockSys.Modules.Facilities`. Only this assembly may reference MQTTnet and broker, controller, or reader adapter types. The kernel face lives in `LockSys.Modules.Facilities`.

Rules: canonical MQTT tree only; no custody, rental, or billing state here; command issue records complete zero physical steps.
