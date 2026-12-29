// VfxStatus.cs - lớp nền cho hiệu ứng trạng thái: bám mục tiêu, thời gian, mở/đóng.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public abstract class VfxStatus : GridVfx
    {
        public float Duration { get; set; } = 4f;   // <= 0: đến khi gọi Close()
        public Transform Target { get; set; }       // bám theo đơn vị
        private bool closeRequested;
        public void Close() => closeRequested = true;

        protected virtual float OpenTime => 0.45f;
        protected virtual float CloseTime => 0.45f;
        protected abstract string ShaderName { get; }
        protected abstract void Setup();
        protected virtual void OnClosing() { }

        protected float Age { get; private set; }
        protected float Open { get; private set; }     // 0..1
        protected float Closing { get; private set; }  // 0..1
        protected float Cell => Ctx.CellSize;
        protected float Radius => Ctx.Span * 0.5f;
        protected Vector3 Base => Target != null
            ? VfxLocation.On(Target, VfxAnchor.Bottom).Resolve() : Ctx.Center;
        protected Quaternion Face => Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;

        private class Node { public Transform tf; public Material mat; public Action<Transform> update; }
        private readonly List<Node> nodes = new List<Node>();
        private Shader shader;

        private static Mesh flat, card, tube, ball, shard;
        protected static Mesh Flat => flat ? flat : flat = Surface(1, 1, (u, v) => new Vector3(u * 2 - 1, 0, v * 2 - 1));
        protected static Mesh Card => card ? card : card = Surface(1, 1, (u, v) => new Vector3(u - 0.5f, v - 0.5f, 0));
        protected static Mesh Tube => tube ? tube : tube = Surface(48, 8, (u, v) => Around(u, 1, v));
        protected static Mesh Ball => ball ? ball : ball = Surface(48, 24, (u, v) =>
            Around(u, Mathf.Sin(v * Mathf.PI), -Mathf.Cos(v * Mathf.PI)));
        protected static Mesh Shard => shard ? shard : shard = Surface(5, 3, (u, v) =>
            Around(u, v < 0.1f ? 0.01f : v < 0.5f ? 1f : v < 0.8f ? 0.75f : 0.001f, v));

        protected override void Build()
        {
            shader = Shader.Find(ShaderName);
            if (shader == null) { Debug.LogError($"Không tìm thấy shader {ShaderName}"); return; }
            transform.rotation = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);
            Setup();
            KeepAlive(OpenTime + CloseTime);
            StartCoroutine(Run());
        }

        /// <summary>Thêm một lớp mesh. update chạy mỗi frame, toạ độ local tính từ chân mục tiêu.</summary>
        protected Material Add(Mesh mesh, int mode, int order, Action<Transform> update, float seed = 0f)
        {
            var go = new GameObject("Layer" + mode);
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.zero;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Dark", theme.dark);
            m.SetFloat("_Intensity", theme.intensity);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_Seed", seed);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            nodes.Add(new Node { tf = go.transform, mat = m, update = update });
            return m;
        }

        private IEnumerator Run()
        {
            float closeAt = -1;
            while (closeAt < 0 || Age < closeAt + CloseTime)
            {
                if (closeAt < 0 && Age >= OpenTime && (closeRequested || (Duration > 0 && Age >= Duration)))
                {
                    closeAt = Age;
                    OnClosing();
                }
                KeepAlive(Age + CloseTime + 1.5f);
                Open = Mathf.Clamp01(Age / OpenTime);
                Closing = closeAt < 0 ? 0f : Mathf.Clamp01((Age - closeAt) / CloseTime);
                transform.position = Base;
                foreach (var n in nodes)
                {
                    n.update(n.tf);
                    n.mat.SetFloat("_Progress", Open);
                    n.mat.SetFloat("_Fade", 1f - Closing);
                }
                yield return null;
                Age += Time.deltaTime;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        protected override void Cleanup()
        {
            foreach (var n in nodes) Destroy(n.mat);
        }

        protected static void Place(Transform tf, Vector3 pos, Vector3 scale, float yaw = 0f)
        {
            tf.localPosition = pos;
            tf.localScale = scale;
            tf.localRotation = Quaternion.Euler(0, yaw, 0);
        }

        protected void Sprite(Transform tf, Vector3 pos, float w, float h, float roll = 0f)
        {
            tf.localPosition = pos;
            tf.localScale = new Vector3(w, h, 1f);
            tf.rotation = Face * Quaternion.Euler(0, 0, roll);
        }

        private static Vector3 Around(float turn, float r, float y)
        {
            float a = turn * Mathf.PI * 2f;
            return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        }

        private static Mesh Surface(int cols, int rows, Func<float, float, Vector3> point)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                v.Add(point((float)x / cols, (float)y / rows));
                uv.Add(new Vector2((float)x / cols, (float)y / rows));
            }
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                int i = y * (cols + 1) + x, up = i + cols + 1;
                tri.AddRange(new[] { i, up, i + 1, i + 1, up, up + 1 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
