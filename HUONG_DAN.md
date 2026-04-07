# Hướng dẫn xây dựng Gun Viewer 3D

Ứng dụng xem mô hình 3D súng trên PC/Windows.  
Người dùng có thể xoay/zoom model, click tách rời từng bộ phận và xem tên bộ phận qua tooltip.

---

## Mục lục

1. [Yêu cầu hệ thống](#1-yêu-cầu-hệ-thống)
2. [Cài đặt Unity & tạo project](#2-cài-đặt-unity--tạo-project)
3. [Cấu trúc folder](#3-cấu-trúc-folder)
4. [Chuẩn bị model 3D súng](#4-chuẩn-bị-model-3d-súng)
5. [Import scripts vào Unity](#5-import-scripts-vào-unity)
6. [Setup Scene trong Unity Editor](#6-setup-scene-trong-unity-editor)
   - [6.1 Hierarchy súng](#61-hierarchy-súng)
   - [6.2 Gắn GunPart lên từng bộ phận](#62-gắn-gunpart-lên-từng-bộ-phận)
   - [6.3 Gắn GunPartManager lên Gun root](#63-gắn-gunpartmanager-lên-gun-root)
   - [6.4 Setup Orbit Camera](#64-setup-orbit-camera)
   - [6.5 Setup UI Canvas](#65-setup-ui-canvas)
   - [6.6 Ánh sáng & hậu kỳ](#66-ánh-sáng--hậu-kỳ)
7. [Mô tả từng Script](#7-mô-tả-từng-script)
8. [Build ra file .exe](#8-build-ra-file-exe)
9. [Hướng dẫn sử dụng app](#9-hướng-dẫn-sử-dụng-app)
10. [Xử lý lỗi thường gặp](#10-xử-lý-lỗi-thường-gặp)

---

## 1. Yêu cầu hệ thống

| Thành phần | Yêu cầu tối thiểu |
|---|---|
| OS | Windows 10 64-bit trở lên |
| Unity | 2022.3 LTS (khuyến nghị) |
| Unity Template | 3D (URP) |
| Package | TextMeshPro, Input System |
| RAM | 8 GB trở lên |
| GPU | DirectX 11 compatible |

---

## 2. Cài đặt Unity & tạo project

### Cài Unity Hub

1. Tải [Unity Hub](https://unity.com/download) về và cài đặt.
2. Đăng nhập bằng Unity account (miễn phí với Personal license).
3. Trong Unity Hub → **Installs** → **Install Editor** → chọn **Unity 2022.3.x LTS**.
   - Tick thêm module: **Windows Build Support (IL2CPP)** hoặc **Mono** (để build .exe).

### Tạo project mới

1. Unity Hub → **New project**.
2. Chọn template **3D (URP)**.
3. Đặt tên `GunViewer3D`, chọn location lưu.
4. Nhấn **Create project** và chờ Unity khởi tạo.

### Cài packages cần thiết

Trong Unity Editor: **Window → Package Manager**

| Package | Cách cài |
|---|---|
| **TextMeshPro** | Packages: Unity Registry → tìm "TextMeshPro" → Install |
| **Input System** | Packages: Unity Registry → tìm "Input System" → Install |

> Khi cài Input System, Unity sẽ hỏi restart → chọn **Yes**.

---

## 3. Cấu trúc folder

Tạo các folder sau trong `Assets/` (Right-click → Create → Folder):

```
Assets/
├── Models/          ← Chứa file .fbx / .obj
├── Materials/       ← Materials của model
├── Scripts/         ← Các file .cs đã cung cấp
├── UI/              ← Sprites, icons cho UI (tuỳ chọn)
├── Textures/        ← Texture của model
└── Scenes/
    └── MainScene    ← Scene chính
```

---

## 4. Chuẩn bị model 3D súng

### Yêu cầu đối với model

Model phải có **4 mesh tách biệt** tương ứng 4 bộ phận:

| Bộ phận (VN) | Tên kỹ thuật thường gặp |
|---|---|
| Loa che lửa | Flash Hider / Muzzle |
| Nòng súng | Barrel |
| Hộp khoá nòng | Receiver / Bolt Carrier Group |
| Khoá nòng | Bolt / Charging Handle |

### Nguồn model miễn phí

- **Unity Asset Store**: [assetstore.unity.com](https://assetstore.unity.com) → tìm "rifle" hoặc "gun", filter **Free**
- **Sketchfab**: [sketchfab.com](https://sketchfab.com) → filter **Free** + format **FBX**
- **Kenney.nl**: [kenney.nl/assets](https://kenney.nl/assets) → mục Weapons

### Tách bộ phận trong Blender (nếu cần)

Nếu model chỉ có 1 mesh duy nhất, cần tách ra bằng **Blender** (miễn phí):

1. Mở Blender, import file FBX: **File → Import → FBX**.
2. Vào **Edit Mode** (`Tab`).
3. Chọn vertices/faces của một bộ phận (ví dụ: loa che lửa).
4. Nhấn `P` → **Selection** → bộ phận đó trở thành mesh riêng.
5. Lặp lại cho 3 bộ phận còn lại.
6. Export: **File → Export → FBX**, tick **Selected Objects** nếu cần.

### Import vào Unity

1. Kéo file `.fbx` vào `Assets/Models/`.
2. Chọn file trong Project window → Inspector:
   - **Scale Factor**: `1` (hoặc `0.01` nếu model quá lớn)
   - **Import Materials**: On
   - **Generate Colliders**: **Off** (sẽ tự thêm thủ công)
3. Nhấn **Apply**.

---

## 6. Setup Scene trong Unity Editor

### 6.1 Hierarchy súng

Kéo model từ `Assets/Models/` vào Scene Hierarchy.  
Tạo cấu trúc cây như sau:

```
Gun                          ← Empty GameObject (root)
├── FlashHider               ← Loa che lửa
├── Barrel                   ← Nòng súng
├── Receiver                 ← Hộp khoá nòng
└── Bolt                     ← Khoá nòng
```

**Tạo Empty GameObject làm root:**
- Hierarchy → Right-click → **Create Empty** → đặt tên `Gun`
- Đặt `Gun` ở vị trí `(0, 0, 0)`
- Kéo 4 mesh bộ phận vào làm con của `Gun`

**Thêm Collider cho từng bộ phận:**
- Chọn từng bộ phận (ví dụ `FlashHider`) → **Add Component → Mesh Collider**
- Tick **Convex** nếu mesh phức tạp gây lỗi

### 6.2 Gắn GunPart lên từng bộ phận

Chọn từng bộ phận → **Add Component → Gun Part**, điền thông tin:

| GameObject | partNameVN | explodedOffset (gợi ý) |
|---|---|---|
| FlashHider | `Loa che lửa` | `(0, 0, 0.4)` |
| Barrel | `Nòng súng` | `(0, 0, 0.25)` |
| Receiver | `Hộp khoá nòng` | `(0, -0.2, 0)` |
| Bolt | `Khoá nòng` | `(0, 0.2, 0)` |

> **Lưu ý:** `explodedOffset` là vector theo **local space** của Gun root.  
> Căn chỉnh lại khi đã có model thực tế bằng cách Play → quan sát trong Scene view.

### 6.3 Gắn GunPartManager lên Gun root

1. Chọn GameObject `Gun`.
2. **Add Component → Gun Part Manager**.
3. Assign `Main Camera` = kéo `Main Camera` từ Hierarchy vào trường `Main Camera`.
4. `Parts` list: để trống — script sẽ tự động tìm tất cả `GunPart` trong children khi Start.

### 6.4 Setup Orbit Camera

1. Chọn `Main Camera` trong Hierarchy.
2. **Add Component → Orbit Camera**.
3. Assign `Target` = kéo GameObject `Gun` vào trường `Target`.
4. Tinh chỉnh các thông số:

| Thuộc tính | Giá trị mặc định | Mô tả |
|---|---|---|
| Orbit Speed | 300 | Tốc độ xoay khi drag chuột |
| Min Vertical Angle | -80 | Giới hạn góc nhìn dưới |
| Max Vertical Angle | 80 | Giới hạn góc nhìn trên |
| Zoom Speed | 5 | Tốc độ zoom scroll |
| Min Distance | 0.3 | Khoảng cách tối thiểu tới model |
| Max Distance | 10 | Khoảng cách tối đa tới model |
| Pan Speed | 0.3 | Tốc độ pan chuột giữa |

### 6.5 Setup UI Canvas

**Tạo Canvas:**  
Hierarchy → Right-click → **UI → Canvas**
- `Canvas` Inspector:
  - Render Mode: **Screen Space - Overlay**
- `Canvas Scaler`:
  - UI Scale Mode: **Scale With Screen Size**
  - Reference Resolution: `1920 x 1080`

**Tạo Tooltip Panel:**
```
Canvas
└── TooltipPanel  (UI → Image)
      ├── Anchor: Bottom Left
      ├── Size: khoảng 200 x 40
      └── TooltipText  (UI → Text - TextMeshPro)
            └── Text: "Tên bộ phận"
                Font Size: 18
                Color: White
```

**Tạo Buttons:**
```
Canvas
├── Button_ExplodeAll  (UI → Button - TextMeshPro)
│     Text: "Tách tất cả"
│     Anchor: Top Right, vị trí (−120, −40)
└── Button_ResetAll    (UI → Button - TextMeshPro)
      Text: "Ghép lại"
      Anchor: Top Right, vị trí (−120, −90)
```

**Gắn TooltipController lên Canvas:**
1. Chọn `Canvas` → **Add Component → Tooltip Controller**
2. Assign:
   - `Gun Part Manager` = GameObject `Gun`
   - `Tooltip Panel` = `TooltipPanel`
   - `Tooltip Text` = `TooltipText`

**Gắn UIController lên Canvas:**
1. Chọn `Canvas` → **Add Component → UI Controller**
2. Assign:
   - `Gun Part Manager` = GameObject `Gun`
   - `Explode All Button` = `Button_ExplodeAll`
   - `Reset All Button` = `Button_ResetAll`

### 6.6 Ánh sáng & hậu kỳ

**Lighting cơ bản (đã có sẵn trong URP):**
- `Directional Light`: Rotation `(50, -30, 0)`, Intensity `1.5`
- Window → Rendering → Lighting → Environment: chọn HDRI skybox (tuỳ chọn)

**Post Processing (URP):**
1. Chọn `Main Camera` → **Add Component → Volume**
2. Tạo file Profile mới: nút **New** bên cạnh Profile
3. Add Override: **Bloom** (Intensity: 0.3), **Color Adjustments** (Contrast: 10)

---

## 7. Mô tả từng Script

### `OrbitCamera.cs` — Gắn lên Main Camera

```
Controls:
  Chuột trái drag   → Xoay camera orbit quanh Gun
  Scroll wheel      → Zoom in / out
  Chuột giữa drag   → Pan (di chuyển điểm nhìn)

Public Methods:
  ResetPan()        → Đặt lại pan về trung tâm
```

### `GunPart.cs` — Gắn lên từng bộ phận

```
Inspector Fields:
  partNameVN        → Tên tiếng Việt hiển thị trong tooltip
  explodedOffset    → Vector3 khoảng cách tách rời (local space)
  animationSpeed    → Tốc độ Lerp animation (mặc định: 4)

Public Methods:
  ToggleExplode()   → Đổi qua lại giữa tách và ghép
  Explode()         → Tách rời (nếu đang ghép)
  ResetPart()       → Ghép lại (nếu đang tách)
```

### `GunPartManager.cs` — Gắn lên Gun root

```
Inspector Fields:
  parts             → List các GunPart (tự động tìm nếu để trống)
  mainCamera        → Camera dùng cho Raycast (tự dùng Camera.main nếu trống)

Public Methods:
  ExplodeAll()      → Tách rời tất cả bộ phận
  ResetAll()        → Ghép lại tất cả bộ phận

Events:
  OnPartHovered     → Fire khi chuột hover vào bộ phận (GunPart)
  OnPartUnhovered   → Fire khi chuột rời khỏi bộ phận
```

### `TooltipController.cs` — Gắn lên Canvas

```
Inspector Fields:
  gunPartManager    → Reference tới GunPartManager
  tooltipPanel      → RectTransform của panel tooltip
  tooltipText       → TextMeshProUGUI hiển thị tên
  tooltipOffset     → Khoảng cách offset so với con trỏ (pixels)

Tự động:
  - Subscribe event OnPartHovered / OnPartUnhovered
  - Clamp tooltip không vượt ra ngoài màn hình
```

### `UIController.cs` — Gắn lên Canvas

```
Inspector Fields:
  gunPartManager    → Reference tới GunPartManager
  explodeAllButton  → Button "Tách tất cả"
  resetAllButton    → Button "Ghép lại"
```

---

## 8. Build ra file .exe

1. **File → Build Settings**
2. Chọn Platform: **PC, Mac & Linux Standalone**
3. Target Platform: **Windows**
4. Architecture: **x86_64**
5. Nhấn **Add Open Scenes** (đảm bảo `MainScene` được thêm vào)
6. Nhấn **Player Settings**:
   - Company Name, Product Name: đặt tuỳ ý
   - Default Screen Width/Height: `1920 x 1080`
   - Fullscreen Mode: **Windowed** hoặc **Fullscreen Window**
7. Quay lại Build Settings → nhấn **Build**
8. Chọn folder output → Unity sẽ tạo ra file `GunViewer3D.exe`

---

## 9. Hướng dẫn sử dụng app

| Thao tác | Kết quả |
|---|---|
| Giữ chuột trái + kéo | Xoay model súng |
| Cuộn scroll | Zoom in / out |
| Giữ chuột giữa + kéo | Pan (dịch chuyển góc nhìn) |
| Click chuột trái vào bộ phận | Tách rời / ghép lại bộ phận đó |
| Hover chuột lên bộ phận | Hiển thị tên bộ phận (tiếng Việt) |
| Nút **"Tách tất cả"** | Tách rời cả 4 bộ phận cùng lúc |
| Nút **"Ghép lại"** | Ghép lại tất cả bộ phận về vị trí ban đầu |

---

## 10. Xử lý lỗi thường gặp

**Click vào bộ phận không có phản hồi**  
→ Kiểm tra bộ phận có `Collider` chưa (MeshCollider / BoxCollider).  
→ Đảm bảo bộ phận có script `GunPart` được gắn.

**Tooltip không hiện**  
→ Kiểm tra `TooltipController` đã assign đủ `GunPartManager`, `TooltipPanel`, `TooltipText`.  
→ Kiểm tra package `TextMeshPro` đã import TMP Essentials (popup xuất hiện khi dùng TMP lần đầu).

**Camera không xoay được**  
→ Kiểm tra `OrbitCamera.cs` đã assign `Target`.  
→ Nếu dùng Input System mới, đảm bảo trong **Project Settings → Player → Active Input Handling** chọn **Both** hoặc **Old Input Manager**.

**Model quá lớn / quá nhỏ**  
→ Điều chỉnh `Scale Factor` trong FBX Import Settings (chọn model trong Project → Inspector).

**Build lỗi thiếu module**  
→ Mở Unity Hub → Installs → chọn version đang dùng → biểu tượng cài module → thêm **Windows Build Support**.
