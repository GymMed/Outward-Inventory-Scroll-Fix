## Changelog

### 1.0.0

- Initial release.
- Fix `ItemDetailsDisplay` scroll when cached viewport size is 0 (hidden/split-screen initialization).
- Guard scroll math against invalid/zero scroll range to prevent stuck detail panels (inventory/skill/trainer menus).
- No SideLoader or OutwardModsCommunicator dependency.
