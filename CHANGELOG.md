# Changelog

## [Unreleased]
### Changed
- Widgets moved in from HHG.Common (namespace `HHG.UI.Runtime`).
- Removed the bundled icon packs except the three icons the templates use (save, pencil, trash can) and the icon source files.
- Template sample assets moved next to the templates; the samples folder was removed.
- Depends on `com.unity.inputsystem` and `com.unity.ugui` instead of TextMeshPro; minimum Unity is 6000.0.
- Removed `using System;`.
- Removed commented-out `UICredits` (replaced by `UICreditsMenu`), `IBindableProvider` and `ActionLoadSaveSlotAsync`.
