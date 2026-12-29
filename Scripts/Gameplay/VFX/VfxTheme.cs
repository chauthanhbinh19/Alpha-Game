// VfxTheme.cs - bộ màu (và prefab thay thế) của một hệ: Lửa, Băng, Độc...
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    [CreateAssetMenu(menuName = "VFX/Theme")]
    public class VfxTheme : ScriptableObject
    {
        [System.Serializable]
        public struct Override { public string vfxName; public GameObject prefab; }

        public Color core = Color.white;       // lõi sáng nhất
        public Color primary = Color.red;      // màu nhận diện
        public Color secondary = Color.yellow; // viền, tia lửa
        public Color glow = Color.yellow;      // chuyển tiếp giữa lõi và màu chính
        public Color dark = Color.black;       // mảng tối để tạo tương phản
        public Color smoke = Color.gray;       // khói, tàn dư
        [Tooltip("Độ sáng HDR để Bloom bắt được")] public float intensity = 3f;
        [Tooltip("Dùng khi hệ này cần hình dạng khác hẳn")] public List<Override> overrides = new List<Override>();
    }
}
