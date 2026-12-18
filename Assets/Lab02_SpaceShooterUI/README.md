## Lab 02: Space Shooter UI

### Tính năng đã hoàn thành
- **3 màn hình hoàn chỉnh**: `Lab02_Start`, `Lab02_Loading` (dùng `LoadSceneAsync` với thanh tiến trình và icon xoay chuyển động), `Lab02_Game`.
- **Hệ thống Theme (2 bảng màu)**: Deep Space & Crimson Nebula, đổi màu tức thì và áp dụng đồng bộ cho cả 3 màn hình; lưu lựa chọn qua `PlayerPrefs`.
- **Âm thanh liên tục**: Bật/tắt nhạc nền trong `SettingPopup`, lưu trạng thái qua `PlayerPrefs`; nhạc nền dùng `DontDestroyOnLoad` nên không bị ngắt khi chuyển scene.
- **HUD theo sự kiện (Event-driven)**: Thanh máu, điểm (có hiệu ứng DOTween khi tăng) và đồng hồ thời gian chơi cập nhật theo event từ `Lab01.GameManager`; bấm nút UI không làm tàu bắn.
- **Pause & Game Over / New Record**: `PausePopup` (Resume, Replay, Home) và `ResultPopup` (điểm, điểm cao nhất, thông báo `New Record` khi phá kỷ lục, Replay, Home).
- **Hiệu ứng & Responsive**: Mọi Popup, nút bấm và điểm dùng DOTween; bố cục dùng `Scale With Screen Size` (TextMesh Pro) hiển thị chuẩn trên cả hai tỉ lệ 16:9 và 20:9.
- **Tương thích ngược**: Scene `Lab01_Game` vẫn chạy độc lập bình thường.

### Các file của Lab 01 đã sửa
- `Assets/Lab01_SpaceShooter/Scripts/Core/GameManager.cs`: Thêm cờ `_isUsingLegacyHud` (mặc định `true` cho Lab 01, tắt ở Lab 02), thêm cơ chế `Pause/Resume` (`IsPaused`, `SetPaused`, `onPauseChanged`) và tự reset `Time.timeScale = 1f`.
- `Assets/Lab01_SpaceShooter/Scripts/Player/PlayerShip.cs`: Dừng điều khiển khi game Pause và kiểm tra `EventSystem.current.IsPointerOverGameObject()` để bấm nút UI không kích hoạt bắn đạn.

### Mô tả từng Script mới (`Assets/Lab02_SpaceShooterUI/Scripts/`)
- `Data/SaveManager.cs`: Lưu và đọc High Score, Theme index, trạng thái nhạc bằng `PlayerPrefs`.
- `Data/ThemeColorRole.cs` & `Data/ThemePalette.cs`: Định nghĩa vai trò màu và bảng màu cho từng theme.
- `Managers/SceneFlowManager.cs`: Chuyển scene trực tiếp hoặc qua màn hình `Lab02_Loading`.
- `Managers/AudioManager.cs`: Singleton `DontDestroyOnLoad` phát nhạc nền xuyên suốt scene và phát SFX bấm nút.
- `Managers/ThemeManager.cs`: Singleton `DontDestroyOnLoad` quản lý bảng màu và phát `onThemeChanged`.
- `UI/Common/ThemeElement.cs`: Tự động cập nhật màu của `Image`/`TMP_Text` theo `ThemeManager`.
- `UI/Common/ButtonFeedback.cs`: Hiệu ứng nhún khi nhấn/thả nút bằng DOTween và phát tiếng bấm.
- `UI/Common/PopupBase.cs`: Lớp cha hiệu ứng mở/đóng popup bằng DOTween (`SetUpdate(true)`).
- `UI/Popups/SettingPopup.cs`: Cửa sổ chọn theme và bật/tắt nhạc nền.
- `UI/Popups/PausePopup.cs`: Cửa sổ tạm dừng với các nút Resume, Replay, Home.
- `UI/Popups/ResultPopup.cs`: Cửa sổ Game Over hiển thị điểm, kỷ lục và hiệu ứng New Record.
- `UI/Screens/StartScreen.cs`: Màn hình chính hiển thị tên game, kỷ lục, nút Play và Settings.
- `UI/Screens/LoadingScreen.cs`: Màn hình tải game bất đồng bộ với thanh tiến trình và icon xoay.
- `UI/Screens/GameHudScreen.cs`: HUD nghe event điểm/mạng/Game Over từ `Lab01.GameManager`.

### Nguồn Asset & Giấy phép
- Sprite, font và âm thanh giao diện lấy từ gói `Lab02_starter.unitypackage` 
- Thư viện hiệu ứng: DOTween (HOTween v2) 