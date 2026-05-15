# System Architecture Summary (Technical)

## 1. UI Guide & Navigation System
*   **Manager**: `UIGuideManager` (Singleton, `MonoBehaviour`).
*   **Targeting**: Uses `RegisterTarget(string key, MonoBehaviour target)`. Compatible with `CDButton` and `BaseSlot`.
*   **Path Evaluation**: Evaluates `List<string> GuidePath` from right-to-left. Returns the first `activeInHierarchy` element found.
*   **Tracking**: Uses **Parenting**. The finger prefab is parented to the target UI to follow movement (Scroll/Slider) without per-frame `Update`. Returns to `m_OriginalRoot` (System_Overlay) on hide.
*   **Matching**: `StringComparer.OrdinalIgnoreCase`. Supports duplicate keys (lists of buttons per key).

## 2. Popup Lifecycle & Animations
*   **Speed Standard**: Root entrance = 0.15s. Slot intervals = 0.1s. 
*   **Async Handling**: Icons load in background via `UniTaskVoid`. Slot animations do NOT block on load; they appear instantly and update sprite when ready.
*   **GNB Logic**: 
    *   Init: Does not close popups.
    *   Switch: `CloseAllPopups()`.
    *   Toggle Off: Closes specific mapped popup only.

## 3. Data Integration
*   **Quest Data**: `GuidePath` field is a `List<string>`, matching the Data Sync array format (`A|B|C`).
*   **Dynamic Slots**: Call `SetGuideKey(id)` during `SetData`. Uses `GetComponentInChildren` to find internal `CDButton` or registers the slot itself as a `MonoBehaviour` target.

## 4. Stability
*   **Shutdown Safety**: `MonoSingleton.IsQuitting` flag prevents singleton access during app destruction, silencing console errors.
