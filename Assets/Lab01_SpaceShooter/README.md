# 3D Game Engine - Labs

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

### Mô tả từng Script (`Assets/Lab01_SpaceShooter/Scripts/`)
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