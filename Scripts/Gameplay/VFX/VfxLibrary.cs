// VfxLibrary.cs - tra VFX theo tên
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    [CreateAssetMenu(menuName = "VFX/Library")]
    public class VfxLibrary : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string name;
            public GameObject prefab;
            public float referenceSize = 1f;
            public float duration = 1f;
        }

        public List<Entry> entries = new List<Entry>();

        /// <summary>Tạo request đã điền sẵn prefab, kích thước, thời gian và theme.</summary>
        public T Create<T>(string vfxName, VfxTheme theme = null) where T : VfxRequest, new()
        {
            Entry e = entries.Find(x => x.name == vfxName);
            if (e == null) throw new ArgumentException($"Không có VFX tên '{vfxName}'");

            GameObject prefab = e.prefab;
            if (theme != null)
                foreach (var o in theme.overrides)
                    if (o.vfxName == vfxName && o.prefab != null) prefab = o.prefab;

            return new T { prefab = prefab, referenceSize = e.referenceSize,
                           duration = e.duration, theme = theme };
        }
    }
}
