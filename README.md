## Lab 01: Space Ship Shooter

### Điều khiển
- **WASD / Phím mũi tên**: Di chuyển phi thuyền trong khung màn hình.
- **Chuột**: Xoay mũi phi thuyền hướng về con trỏ chuột.
- **Giữ chuột trái**: Bắn đạn liên tục theo tốc độ bắn cố định.
- **Phím R** (khi Game Over): Chơi lại từ đầu.

### Tính năng đã hoàn thành
- Phi thuyền di chuyển mượt trong giới hạn màn hình và luôn xoay mũi theo con trỏ chuột.
- Bắn đạn liên tục từ `Muzzle` theo `fireRate`; đạn tự hủy khi ra khỏi màn hình.
- Sinh ngẫu nhiên thiên thạch 2 kích cỡ (`Asteroid_S`, `Asteroid_L` khác nhau về máu, tốc độ, điểm) và tàu địch (`EnemyShip`) ở mép trên bằng `Coroutine`.
- Tàu địch định kỳ bắn đạn nhắm về phía vị trí người chơi.
- Xét va chạm hoàn toàn bằng khoảng cách `Vector3.Distance` (đạn–vật cản, vật cản–tàu, đạn địch–tàu).
- Hiệu ứng nổ từ Prefab, phát âm thanh khi bắn/nổ/trúng đòn, tính điểm và quản lý 3 mạng.
- Game Over khi hết mạng (dừng sinh vật cản, tàu phát nổ), nhấn `R` để chơi lại; hiển thị điểm & mạng trên màn hình và Console.
- **Tính năng mở rộng**: Tàu bất tử và nhấp nháy trong 2 giây sau khi trúng đòn; nhịp sinh vật cản nhanh dần theo thời gian.

### Mô tả từng Script (`Assets/Lab01_SpaceShooter/Scripting/`)
- `Core/GameState.cs`: Enum định nghĩa trạng thái `Playing` và `GameOver`.
- `Core/IDamageable.cs`: Interface chuẩn hóa hành vi nhận sát thương `TakeDamage(int)`.
- `Core/ScreenBounds.cs`: Tính ranh giới màn hình trên mặt phẳng XZ bằng `Camera.ScreenToWorldPoint`, hỗ trợ kẹp vị trí và kiểm tra ra ngoài biên.
- `Core/GameManager.cs`: Singleton quản lý điểm, mạng, kiểm tra va chạm bằng `Vector3.Distance`, xử lý Game Over, restart bằng phím `R` và hiển thị HUD/Console.
- `Player/PlayerShip.cs`: Điều khiển di chuyển (Input System), xoay theo chuột, giữ chuột trái bắn đạn, xử lý nhận sát thương và Coroutine bất tử/nhấp nháy 2 giây.
- `Combat/Bullet.cs`: Di chuyển đạn theo trục tiến và tự hủy khi vượt khỏi biên màn hình.
- `Hazards/Hazard.cs`: Lớp trừu tượng quản lý máu, di chuyển xuống dưới, hiệu ứng nổ, âm thanh và cộng điểm cho vật cản.
- `Hazards/Asteroid.cs`: Kế thừa `Hazard`, bổ sung hiệu ứng tự xoay ngẫu nhiên cho thiên thạch.
- `Hazards/EnemyShip.cs`: Kế thừa `Hazard`, dùng `InvokeRepeating` để bắn đạn về phía người chơi.
- `Hazards/HazardSpawner.cs`: Dùng `Coroutine` sinh ngẫu nhiên thiên thạch và tàu địch ở mép trên, rút ngắn chu kỳ sinh dần theo thời gian.
- `Effects/AutoDestroy.cs`: Dùng `Invoke` và `Coroutine` để thu nhỏ rồi tự hủy hiệu ứng nổ.

### Nguồn Asset & Giấy phép
- Toàn bộ model 3D, material, Prefab cơ sở và âm thanh sử dụng từ gói `Lab01_starter.unitypackage` do giảng viên môn 3D Game Engine cung cấp 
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
