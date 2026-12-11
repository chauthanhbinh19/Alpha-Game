# TFT Humanoid Animation + Weapon/Character Blueprint System

Gói này gồm **1.395 file animation `.anim` (Humanoid)**, 1 Animator Controller gốc, 27 Override Controller (mỗi vũ khí một bộ),
hệ thống **Blueprint / Skin** cho vũ khí và nhân vật, và script C# điều khiển. Import vào Unity là dùng được.

## 1. Cài đặt (1 phút)
1. Unity 2021.3 trở lên (đã viết theo định dạng Unity 2021+).
2. Mở project → `Assets > Import Package > Custom Package…` → chọn `TFT_Humanoid_System.unitypackage`
   (hoặc copy thư mục `Assets/TFT` vào project của bạn).
3. Model nhân vật phải có **Rig = Humanoid** (Inspector của file FBX → Rig → Animation Type: Humanoid → Apply).

## 2. Chạy thử nhanh
1. Tạo Empty GameObject, gắn component **TFTCharacter**.
2. Tạo `Create > TFT > Character Skin` (hoặc dùng `CharacterSkin_Humanoid_Default`), kéo **model Humanoid** vào ô *Model Prefab*.
3. Kéo `CharacterSkin_Humanoid_Default` vào ô *Character Skin* của TFTCharacter.
4. Chọn vũ khí: kéo `Blueprints/Skins/WeaponSkin_Sword_Default` vào ô *Starting Weapon* (kéo prefab kiếm của bạn vào *Main Model* của skin đó).
5. Play, rồi trong code:
```csharp
var c = GetComponent<TFTCharacter>();
c.SetMoveSpeed(3f);          // Walk/Run/Sprint tự chuyển (0.1 / 2.5 / 5.5)
c.Attack(3);                 // Sword_Attack_03_RisingSlash
c.Skill("Ultimate");         // Sword_Skill_Ultimate
c.React("Block");            // Sword_React_Block
c.Play("Move_Jump");         // bất kỳ slot nào
c.Die("Front");              // End_Death_Front
c.Equip(otherWeaponSkin);    // đổi vũ khí → tự đổi cả bộ animation
```

## 3. Cấu trúc & quy ước đặt tên
```
Assets/TFT
├─ Animations/Humanoid/<Vũ khí>/<Idle|Move|Attack|Skill|Defense|End>/<Vũ khí>_<Nhóm>_<Tên>.anim
├─ Animations/Humanoid/_Base/Base_<Slot>.anim      (clip mẫu của controller gốc)
├─ Controllers/TFT_Humanoid_Base.controller        (state machine dùng chung)
├─ Controllers/Weapons/<Vũ khí>_Override.overrideController
├─ Blueprints/Weapons/WeaponBlueprint_<Vũ khí>.asset
├─ Blueprints/Characters/CharacterBlueprint_*.asset, CharacterSkin_*.asset
├─ Blueprints/Skins/WeaponSkin_<Vũ khí>_Default.asset
├─ Scripts/Runtime, Scripts/Editor
└─ Docs/AnimationManifest.csv   (danh sách toàn bộ clip + mô tả từ file thiết kế)
```
- **Mỗi clip là một file riêng, tên có tiền tố vũ khí** — kể cả động tác giống nhau giữa các vũ khí (ví dụ `Sword_Move_Walk`, `Katana_Move_Walk`, `Axe_Move_Walk`…).
- **Slot** = phần tên sau tên vũ khí (Attack chỉ lấy `Attack_NN`). Controller gốc chứa 55 slot; Override Controller của từng vũ khí thay clip theo slot.

| Nhóm | Số clip | Ghi chú |
|---|---|---|
| Idle & Stance | 82 | 27 vũ khí × 3 + `Unarmed_Idle_Neutral` |
| Movement | 324 | 27 × 12 (Strafe/Turn tách Left & Right) |
| Attack | 216 | 27 × 8 đòn, giữ nguyên tên đòn trong file thiết kế |
| Skill | 206 | 7 skill chuẩn; súng/cung/nỏ/năng lượng +ProjectileCast; Pháp trượng/Sách/Pháp cầu +Summon, Teleport |
| Defense & Reaction | 324 | 27 × 12 (Hit_Left/Right tách riêng) |
| Death & Victory | 243 | 27 × 9 (Death_Left/Right tách riêng) |
| **Tổng** | **1.395** | file thiết kế ghi 1.287 vì gộp các cặp Left_Right; Unity cần mỗi hướng một clip |

## 4. Parameters của Animator (controller gốc)
- Float: `Speed` (m/s), `Strafe` (−1…1) · Bool: `Grounded` (mặc định true), `Breathing`, `Neutral`
- Trigger: tên đúng bằng slot, ví dụ `Attack_01`…`Attack_08`, `Skill_Cast`, `React_Block`, `End_Death_Front`, `Move_Jump`, `Move_Dash`…
  cộng `Revive` (đứng dậy từ trạng thái chết/victory) và `Skill_Channeling_Stop`.
- Nhảy: `SetGrounded(false)` + `Play("Move_Jump")`, khi chạm đất `SetGrounded(true)` → tự chạy `Move_Landing`.
- Clip tấn công/skill có **AnimationEvent `OnImpact`** tại thời điểm chạm/bắn. Nghe bằng `character.ImpactEvent += (slot, clip) => {...}`.
  VFX theo slot cấu hình trong `WeaponSkin > Vfx` (hai skin dùng chung animation nhưng VFX khác nhau).

## 5. Thêm skin / nhân vật / vũ khí mới (không phải làm lại animation)
- **Skin vũ khí mới**: chuột phải `WeaponBlueprint_X` → `TFT > Create Weapon Skin From This Blueprint`, kéo prefab vào *Main Model*
  (và *Off Model* nếu là song kiếm/vuốt…). Cách cầm lấy từ blueprint; chỉnh `Main Grip` trong blueprint **một lần** là mọi skin ăn theo.
  Prefab có child tên `Muzzle` để làm đầu nòng/mũi (VFX, đạn).
- **Skin nhân vật mới**: chuột phải `CharacterBlueprint_*` → `TFT > Create Character Skin…`, kéo model Humanoid vào. Animation Humanoid dùng chung cho mọi model.
- **Loại vũ khí mới**: tạo thư mục `Animations/Humanoid/<TênMới>/`, đặt clip theo quy ước `<TênMới>_<Slot>…` →
  menu `TFT > Animation > Build or Update All Override Controllers` → tạo `WeaponBlueprint` mới, rồi `Link Override Controllers To Blueprints`.
  `Validate Weapon Clip Sets` báo slot còn thiếu.

## 6. LƯU Ý QUAN TRỌNG VỀ CHẤT LƯỢNG ANIMATION
- Clip được **sinh tự động ở dạng muscle Humanoid** (keyframe tư thế theo từng đòn/vũ khí), không phải mocap hay animator vẽ tay,
  và **chưa được kiểm tra trực tiếp trong Unity** khi tạo. Cấu trúc, tên, controller, blueprint là hoàn chỉnh; còn tư thế cụ thể là bản nền
  để bạn xem và tinh chỉnh (Animation window → mở clip → sửa keyframe), hoặc thay bằng clip mocap cùng tên (giữ đúng tên là controller vẫn chạy).
- Hãy thử 1 clip trước (ví dụ `Sword_Idle_Combat`, `Sword_Attack_01_HorizontalSlash`, `Sword_End_Death_Front`) để xem hướng tay/chân và hướng ngã có đúng không.
- Các clip ngã/nằm (Knockdown, Death, GetUp) dùng xoay thân (RootQ) và hạ độ cao (RootT.y); chiều ngã có thể phải đảo nếu sai.
- Chuyển động tịnh tiến (dash, lunge, knockback) **không** có root motion: code di chuyển transform theo gameplay.
  Clip `Move_Turn_Left/Right` có xoay root 90° (không bake) → bật Apply Root Motion hoặc tự xoay bằng code.
- Chưa có IK tay cầm vũ khí; cách cầm dựa vào pose tay + `Grip Offset` trong blueprint.
