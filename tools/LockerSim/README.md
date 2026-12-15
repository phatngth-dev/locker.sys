# LockerSim

Wire-level MQTT 5 device and controller simulator. Speaks the canonical topic tree through the real broker and gateway. Never references `LockSys.Modules.*` and never calls domain handlers directly.

Status: Proposed scaffold. State machine and topic constants exist; MQTTnet client loop, enrollment, fault injectors, and scenario runner land in the next simulator task.
