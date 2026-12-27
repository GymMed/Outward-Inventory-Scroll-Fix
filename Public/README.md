<h1 align="center">
    Outward Inventory Scroll Fix
</h1>
<br/>
<div align="center">
  <img src="https://raw.githubusercontent.com/GymMed/Outward-Inventory-Scroll-Fix/refs/heads/main/preview/images/Logo.png" alt="Outward Inventory Scroll Fix logo."/>
</div>

<div align="center">
	<a href="https://thunderstore.io/c/outward/p/GymMed/Inventory_Scroll_Fix/">
		<img src="https://img.shields.io/thunderstore/dt/GymMed/Inventory_Scroll_Fix" alt="Thunderstore Downloads">
	</a>
	<a href="https://github.com/GymMed/Outward-Inventory-Scroll-Fix/releases/latest">
		<img src="https://img.shields.io/thunderstore/v/GymMed/Inventory_Scroll_Fix" alt="Thunderstore Version">
	</a>
</div>

Makes long item/skill description panels scroll one page at a time (smoothly) instead of jumping all the way to the top or bottom. It also fixes cases where scrolling gets stuck.

## What it fixes

- Scrolls long description panels one page at a time (smooth, not a full jump to top/bottom).
- Fixes stuck/unscrollable detail panels in some menus (including split-screen/trainer cases).

<details>
<summary>Technical details</summary>

Outward caches `ItemDetailsDisplay.m_viewPortSize` during `StartInit()`. When a panel is initialized while hidden/inactive (common for some menus, including split-screen cases), `viewport.rect.height` can be `0`. Vanilla `OnScrollUpPressed` / `OnScrollDownPressed` then uses that stale value and can compute an invalid scroll target (including division by zero when the scroll range is `0`), which leaves the detail panel stuck.

This mod replaces the scroll button handling with a safe paginator implementation that:

- resolves the viewport height from the live viewport rect (falls back to the cached value only when needed);
- skips scrolling when there is no valid scroll range;
- moves by about one viewport (page) per scroll activation;
- updates the same fields vanilla uses (`m_targetScrollPos`, `m_movingScrollview`, button interactable state) so the normal animated scroll behavior is preserved.

</details>

## Affected UI

The patch targets `ItemDetailsDisplay` globally, so it applies anywhere that component is used, including:

- inventory/item detail panels;
- skill menu details;
- trainer menu skill details (`TrainerPanel` / SideLoader custom trainer menus that use the vanilla trainer UI).

### Trainer menu note

SideLoader `SL_CharacterTrainer` opens the vanilla trainer UI (`TrainerPanel`), which shows skill details through an `ItemDetailsDisplay`. Long trainer skill descriptions can overflow; when the detail panel was initialized with a zero viewport height, the vanilla scroll math breaks and the panel appears unscrollable. This mod fixes that root cause (it does not depend on SideLoader).

## Dependencies

- BepInEx (`BepInEx-BepInExPack_Outward-5.4.19`)
- No SideLoader dependency
- No OutwardModsCommunicator dependency

## Install

1. Install BepInEx for Outward.
2. Create the directory `BepInEx/plugins/OutwardInventoryScrollFix/` (if needed) and put `OutwardInventoryScrollFix.dll` inside it (`BepInEx/plugins/OutwardInventoryScrollFix/OutwardInventoryScrollFix.dll`).
3. Launch the game.

### If you liked the mod leave a star on [GitHub](https://github.com/GymMed/Outward-Inventory-Scroll-Fix) it's free
