using UnityEngine;

namespace Tractor
{
    [RequireComponent(typeof(MeshRenderer))]
    public class PlowFieldPainter : MonoBehaviour
    {
        [Header("Текстура и шейдер")]
        [Tooltip("Имя свойства текстуры в шейдере")]
        public string shaderTextureProperty = "_MaskTex";
        public int textureSize = 1024;

        [Header("Производительность")]
        public float updateInterval = 0.05f;

        [Header("Ориентация")]
        public bool invertU = false;
        public bool invertV = false;
        public bool swapUV = false;

        [Header("Размер поля")]
        public bool useManualSize = false;
        public Vector2 manualSize = new Vector2(200f, 100f); // X, Z в метрах
        public Vector3 manualCenter = Vector3.zero;

        [Header("Цвет краски")]
        [Tooltip("Цвет, которым красим маску")]
        public Color32 paintColor = new Color32(0, 0, 0, 255); // чёрный

        Texture2D mask;
        Color32[] pixels;
        bool dirty = false;
        float updateTimer = 0f;

        Vector3 worldMin;
        Vector3 worldMax;

        void Start()
        {
            MeshRenderer mr = GetComponent<MeshRenderer>();
            MeshFilter mf = GetComponent<MeshFilter>();

            if (mf == null || mf.sharedMesh == null)
            {
                Debug.LogError("PlowFieldPainter: нужен MeshFilter с Mesh!");
                return;
            }

            if (useManualSize)
            {
                worldMin = manualCenter - new Vector3(manualSize.x / 2f, 0, manualSize.y / 2f);
                worldMax = manualCenter + new Vector3(manualSize.x / 2f, 0, manualSize.y / 2f);
            }
            else
            {
                Bounds localBounds = mf.sharedMesh.bounds;
                Vector3 scale = transform.lossyScale;
                Vector3 center = transform.position;
                Vector3 halfSize = new Vector3(
                    localBounds.size.x * scale.x / 2f,
                    0f,
                    localBounds.size.z * scale.z / 2f
                );
                worldMin = center - halfSize;
                worldMax = center + halfSize;
            }

            Debug.Log($"Field world bounds: min={worldMin}, max={worldMax}");

            // Создаём текстуру — по умолчанию БЕЛАЯ
            mask = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
            mask.wrapMode = TextureWrapMode.Clamp;
            pixels = new Color32[textureSize * textureSize];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255); // белая
            mask.SetPixels32(pixels);
            mask.Apply();

            // Назначаем текстуру в указанное свойство шейдера
            if (mr != null && mr.material != null)
            {
                if (mr.material.HasProperty(shaderTextureProperty))
                {
                    mr.material.SetTexture(shaderTextureProperty, mask);
                }
                else
                {
                    Debug.LogError($"PlowFieldPainter: в материале нет свойства '{shaderTextureProperty}'!");
                }
            }
        }

        void Update()
        {
            if (dirty)
            {
                updateTimer += Time.deltaTime;
                if (updateTimer >= updateInterval)
                {
                    mask.SetPixels32(pixels);
                    mask.Apply();
                    updateTimer = 0f;
                    dirty = false;
                }
            }
        }

        public void PaintAt(Vector3 worldPos, float radius)
        {
            float u = (worldPos.x - worldMin.x) / (worldMax.x - worldMin.x);
            float v = (worldPos.z - worldMin.z) / (worldMax.z - worldMin.z);

            if (swapUV)
            {
                float temp = u;
                u = v;
                v = temp;
            }
            if (invertU) u = 1f - u;
            if (invertV) v = 1f - v;

            int centerX = Mathf.RoundToInt(u * (mask.width - 1));
            int centerY = Mathf.RoundToInt(v * (mask.height - 1));

            float pixelPerMeterX = (mask.width - 1) / (worldMax.x - worldMin.x);
            float pixelPerMeterZ = (mask.height - 1) / (worldMax.z - worldMin.z);
            int radiusX = Mathf.CeilToInt(radius * pixelPerMeterX);
            int radiusY = Mathf.CeilToInt(radius * pixelPerMeterZ);

            bool changed = false;

            for (int dy = -radiusY; dy <= radiusY; dy++)
            {
                for (int dx = -radiusX; dx <= radiusX; dx++)
                {
                    float nx = (float)dx / Mathf.Max(1, radiusX);
                    float ny = (float)dy / Mathf.Max(1, radiusY);
                    if (nx * nx + ny * ny > 1f) continue;

                    int x = centerX + dx;
                    int y = centerY + dy;
                    if (x < 0 || x >= mask.width || y < 0 || y >= mask.height) continue;

                    int index = y * mask.width + x;
                    // Красим только если ещё не этого цвета (сравниваем по R)
                    if (pixels[index].r != paintColor.r)
                    {
                        pixels[index] = paintColor;
                        changed = true;
                    }
                }
            }

            if (changed) dirty = true;
        }

        void OnDrawGizmosSelected()
        {
            MeshFilter mf = GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;

            Gizmos.color = Color.yellow;
            Vector3 scale = transform.lossyScale;
            Bounds localBounds = mf.sharedMesh.bounds;
            Vector3 worldCenter = transform.position;
            Vector3 worldSize = new Vector3(
                localBounds.size.x * scale.x,
                0.01f,
                localBounds.size.z * scale.z
            );
            Gizmos.DrawWireCube(worldCenter, worldSize);
        }
    }
}
