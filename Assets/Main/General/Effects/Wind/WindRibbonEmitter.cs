using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Hackathon.Effects
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class WindRibbonEmitter : MonoBehaviour
    {
        const float Tau = 2f * Mathf.PI;

        [Header("Emission")]
        [SerializeField] Material ribbonMaterial;
        [SerializeField] bool autoEmit = true;
        [SerializeField] bool previewInEditor;
        [SerializeField] int seed = 134;
        [SerializeField, Range(1, 64)] int maxActive = 18;
        [SerializeField] Vector2 emissionInterval = new Vector2(.42f, 1.10f);
        [SerializeField] Vector3 spawnOffset = new Vector3(0f, 1.8f, 0f);
        [SerializeField] Vector3 spawnBox = new Vector3(0f, 2.4f, 7f);

        [Header("Flight")]
        [Tooltip("Travel direction relative to this GameObject.")]
        [SerializeField] Vector3 direction = Vector3.right;
        [SerializeField, Range(0f, 60f)] float directionSpread = 7f;
        [SerializeField] Vector2 speed = new Vector2(6.5f, 10.5f);
        [SerializeField] Vector2 travelDistance = new Vector2(19f, 27f);
        [SerializeField] Vector2 trailLength = new Vector2(6.5f, 11f);
        [SerializeField] Vector2 waveAmplitude = new Vector2(.28f, .66f);
        [SerializeField] Vector2 waveLength = new Vector2(5.8f, 9.2f);
        [SerializeField, Range(-180f, 180f)] float waveRoll = 39f;
        [SerializeField, Range(0f, 90f)] float rollVariation = 14f;

        [Header("Curl")]
        [SerializeField, Range(0f, 1f)] float curlChance = .35f;
        [Tooltip("Fraction of total travel when the curl begins.")]
        [SerializeField] Vector2 curlStart = new Vector2(.30f, .58f);
        [Tooltip("Forward distance covered while the ribbon makes a loop.")]
        [SerializeField, Min(.15f)] float curlSpan = 2.8f;
        [SerializeField] Vector2 curlRadius = new Vector2(.52f, .86f);
        [Tooltip("Choose one or two turns at random for each curl.")]
        [SerializeField] bool randomizeCurlTurns = true;
        [Tooltip("Fixed turn count when randomizing is off.")]
        [SerializeField, Range(1, 3)] int curlTurns = 1;
        [SerializeField, Range(-180f, 180f)] float curlRoll = 42f;

        [Header("Ribbon")]
        [SerializeField, Range(8, 96)] int segments = 48;
        [SerializeField] Vector2 width = new Vector2(.025f, .046f);
        [SerializeField] Gradient colorAlongTrail = DefaultGradient();
        [SerializeField] AnimationCurve widthAlongTrail = new AnimationCurve(
            new Keyframe(0f,0f), new Keyframe(.23f,.58f), new Keyframe(.75f,1f), new Keyframe(1f,0f));
        [SerializeField] AnimationCurve opacityOverLife = new AnimationCurve(
            new Keyframe(0f,0f), new Keyframe(.13f,1f), new Keyframe(.76f,1f), new Keyframe(1f,0f));

        struct Streak
        {
            public Vector3 origin, forward, waveAxis, curlAxis;
            public float age, speed, distance, tail, amplitude, waveNumber, phase, phaseSin, width;
            public float curlAt, curlSpan, curlRadius;
            public int turns;
        }

        struct TrailSample
        {
            public float t, width;
            public Color color;
        }

        readonly List<Streak> active = new List<Streak>();
        TrailSample[] profile;
        Vector3[] vertices, tangents;
        Vector2[] ribbon;
        Color32[] colors;
        int[] indices;
        bool geometryDirty = true;
        int uploadedVertices;
        System.Random random;
        int currentSeed;
        float nextEmission;
        GameObject renderObject;
        MeshRenderer meshRenderer;
        Mesh mesh;

        public bool PreviewInEditor
        {
            get => previewInEditor;
            set => previewInEditor = value;
        }

        public Material RibbonMaterial
        {
            get => ribbonMaterial;
            set => ribbonMaterial = value;
        }

        void OnEnable()
        {
            PrepareGeometry();
            Restart();
#if UNITY_EDITOR
            previewClock = EditorApplication.timeSinceStartup;
            EditorApplication.update -= EditorTick;
            EditorApplication.update += EditorTick;
#endif
        }

        void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.update -= EditorTick;
#endif
            active.Clear();
            if (meshRenderer) meshRenderer.enabled = false;
            if (renderObject) Release(renderObject);
            if (mesh) Release(mesh);
            renderObject = null;
            meshRenderer = null;
            mesh = null;
        }

        void LateUpdate()
        {
            if (Application.IsPlaying(gameObject))
                Step(Time.deltaTime);
        }

        /// <summary>Clear the current ribbons and reset the emission sequence.</summary>
        public void Restart()
        {
            currentSeed = seed;
            random = new System.Random(seed);
            nextEmission = .025f;
            active.Clear();
            if (mesh) mesh.Clear(false);
            uploadedVertices = 0;
        }

        /// <summary>Emit one ribbon. Returns false if the pool is full.</summary>
        public bool Emit()
        {
            if (!isActiveAndEnabled || !ribbonMaterial || active.Count >= maxActive)
                return false;
            if (random == null || currentSeed != seed) Restart();

            if (geometryDirty) PrepareGeometry();

            Vector3 localDirection = direction.sqrMagnitude > .0001f ? direction.normalized : Vector3.right;
            Vector3 up = transform.up;
            Vector3 forward = Quaternion.AngleAxis(Between(-directionSpread,directionSpread),up) *
                              transform.TransformDirection(localDirection).normalized;
            Vector3 across = Vector3.Cross(up,forward);
            if (across.sqrMagnitude < .0001f)
                across = Vector3.Cross(transform.right,forward);
            across.Normalize();
            float roll = Between(-rollVariation,rollVariation);

            var position = new Vector3(Between(-.5f,.5f) * spawnBox.x,
                                       Between(-.5f,.5f) * spawnBox.y,
                                       Between(-.5f,.5f) * spawnBox.z);
            float travel = Between(travelDistance);
            var streak = new Streak
            {
                origin = transform.TransformPoint(spawnOffset + position),
                forward = forward,
                waveAxis = Quaternion.AngleAxis(waveRoll + roll,forward)*across,
                curlAxis = Quaternion.AngleAxis(curlRoll + roll,forward)*across * (random.Next(2) == 0 ? 1f : -1f),
                speed = Between(speed),
                distance = travel,
                tail = Between(trailLength),
                amplitude = Between(waveAmplitude),
                waveNumber = Tau / Between(waveLength),
                phase = Between(0f,Tau),
                width = Between(width),
                curlAt = travel * Between(curlStart),
                curlSpan = Mathf.Min(curlSpan,travel * .33f),
                curlRadius = Between(curlRadius)
            };
            streak.phaseSin = Mathf.Sin(streak.phase);
            if (random.NextDouble() < curlChance)
                streak.turns = randomizeCurlTurns ? random.Next(1, 3) : curlTurns;
            streak.curlAt = Mathf.Min(streak.curlAt,travel-streak.curlSpan);
            active.Add(streak);
            return true;
        }

        void Step(float dt)
        {
            if (!ribbonMaterial || dt <= 0f)
            {
                if (meshRenderer) meshRenderer.enabled = false;
                return;
            }
            if (random == null || currentSeed != seed) Restart();

            for (int i = active.Count - 1; i >= 0; i--)
            {
                var streak = active[i];
                streak.age += dt;
                if (streak.age * streak.speed >= streak.distance)
                    active.RemoveAt(i);
                else
                    active[i] = streak;
            }

            if (autoEmit)
            {
                nextEmission -= dt;
                if (nextEmission <= 0f)
                {
                    Emit();
                    nextEmission = Between(emissionInterval);
                }
            }

            if (active.Count > 0)
                Draw();
            else if (meshRenderer)
                meshRenderer.enabled = false;
        }

        void PrepareGeometry()
        {
            // A smaller limit in the Inspector doesn't retire ribbons already in flight.
            int capacity = Mathf.Max(maxActive, active.Count);
            if (active.Capacity < capacity) active.Capacity = capacity;
            int samples = segments + 1;
            int vertexCount = capacity * samples * 2;
            if (vertices == null || vertices.Length < vertexCount)
            {
                vertices = new Vector3[vertexCount];
                tangents = new Vector3[vertexCount];
                ribbon = new Vector2[vertexCount];
                colors = new Color32[vertexCount];
            }

            // All streaks use the same normalized positions, width curve and gradient.
            if (profile == null || profile.Length != samples) profile = new TrailSample[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / segments;
                profile[i] = new TrailSample
                {
                    t = t,
                    width = Mathf.Max(0f, widthAlongTrail.Evaluate(t)),
                    color = colorAlongTrail.Evaluate(t)
                };
            }

            // Each ribbon is a separate strip. Draw uploads only the visible prefix.
            int indexCount = capacity * segments * 6;
            if (indices == null || indices.Length < indexCount) indices = new int[indexCount];
            int index = 0;
            for (int strip = 0; strip < capacity; strip++)
            {
                int first = strip * samples * 2;
                for (int i = 0; i < segments; i++)
                {
                    int v = first + i * 2;
                    indices[index++] = v;
                    indices[index++] = v + 2;
                    indices[index++] = v + 1;
                    indices[index++] = v + 1;
                    indices[index++] = v + 2;
                    indices[index++] = v + 3;
                }
            }
            uploadedVertices = 0;
            geometryDirty = false;
        }

        void Draw()
        {
            if (geometryDirty) PrepareGeometry();
            EnsureRenderer();
            Vector3 renderOrigin = transform.position;
            renderObject.transform.position = renderOrigin;
            int count = 0;
            foreach (var streak in active)
            {
                float head = streak.age * streak.speed;
                float tail = Mathf.Max(0f, head - streak.tail);
                float lifeAlpha = Mathf.Clamp01(opacityOverLife.Evaluate(head / streak.distance));
                if (head - tail < .002f || lifeAlpha < .001f)
                    continue;

                foreach (var sample in profile)
                {
                    float distance = Mathf.Lerp(tail, head, sample.t);
                    Vector3 center = PathAt(streak, distance) - renderOrigin;
                    float before = Mathf.Max(0f, distance - .035f);
                    Vector3 tangent = (PathAt(streak, distance + .035f) - PathAt(streak, before)).normalized;
                    if (tangent.sqrMagnitude < .01f) tangent = streak.forward;
                    float halfWidth = sample.width * streak.width * .5f;
                    Color color = sample.color;
                    color.a *= lifeAlpha;

                    vertices[count] = vertices[count + 1] = center;
                    tangents[count] = tangents[count + 1] = tangent;
                    ribbon[count] = new Vector2(-1, halfWidth);
                    ribbon[count + 1] = new Vector2(1, halfWidth);
                    colors[count] = colors[count + 1] = (Color32)color;
                    count += 2;
                }
            }

            if (count == 0)
            {
                meshRenderer.enabled = false;
                return;
            }

            bool topologyChanged = count != uploadedVertices;
            if (topologyChanged) mesh.Clear();
            mesh.SetVertices(vertices, 0, count);
            mesh.SetUVs(0, ribbon, 0, count);
            mesh.SetUVs(1, tangents, 0, count);
            mesh.SetColors(colors, 0, count);
            if (topologyChanged)
            {
                int strips = count / (profile.Length * 2);
                mesh.SetTriangles(indices, 0, strips * segments * 6, 0, false);
                uploadedVertices = count;
            }
            mesh.RecalculateBounds();
            var bounds=mesh.bounds;
            float needed=width.y * 1.25f + .30f;
            bounds.Expand(needed);
            mesh.bounds=bounds;
            if (meshRenderer.sharedMaterial != ribbonMaterial)
                meshRenderer.sharedMaterial = ribbonMaterial;
            meshRenderer.enabled = true;
        }

        static Vector3 PathAt(in Streak s, float d)
        {
            float wave = (Mathf.Sin(d*s.waveNumber+s.phase)-s.phaseSin) * s.amplitude;
            Vector3 point = s.origin + s.forward*d + s.waveAxis*wave;
            if (s.turns == 0) return point;
            float p = (d-s.curlAt)/s.curlSpan;
            if (p <= 0f || p >= 1f)
                return point;
            float angle = Tau*s.turns * p*p*(3f-2f*p);
            return point + s.forward*(Mathf.Sin(angle)*s.curlRadius) +
                           s.curlAxis*((1f-Mathf.Cos(angle))*s.curlRadius);
        }

        void EnsureRenderer()
        {
            if (meshRenderer)
            {
                if (renderObject.scene != gameObject.scene)
                    SceneManager.MoveGameObjectToScene(renderObject, gameObject.scene);
                if (renderObject.layer != gameObject.layer)
                    renderObject.layer = gameObject.layer;
                return;
            }

            // A child Renderer would pull the editor's Center handle toward each moving gust.
            if (mesh) Release(mesh);
            renderObject = new GameObject("Wind ribbon geometry") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
            if (renderObject.scene != gameObject.scene)
                SceneManager.MoveGameObjectToScene(renderObject, gameObject.scene);
            var filter=renderObject.AddComponent<MeshFilter>();
            meshRenderer=renderObject.AddComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode=ShadowCastingMode.Off;
            meshRenderer.receiveShadows=false;
            meshRenderer.lightProbeUsage=LightProbeUsage.Off;
            meshRenderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            meshRenderer.allowOcclusionWhenDynamic=false;
            mesh=new Mesh {name="Wind Ribbon (generated)",hideFlags=HideFlags.HideAndDontSave};
            mesh.MarkDynamic();
            filter.sharedMesh=mesh;
            uploadedVertices = 0;
        }

        void Release(UnityEngine.Object item)
        {
            if (Application.IsPlaying(gameObject))
                Destroy(item);
            else
                DestroyImmediate(item);
        }

        float Between(Vector2 range) => Between(range.x,range.y);
        float Between(float minimum,float maximum) => Mathf.Lerp(minimum,maximum,(float)random.NextDouble());

        void OnValidate()
        {
            geometryDirty = true;
            emissionInterval=Ordered(emissionInterval,.04f,120f);
            speed=Ordered(speed,.05f,200f);
            travelDistance=Ordered(travelDistance,.5f,500f);
            trailLength=Ordered(trailLength,.05f,500f);
            waveAmplitude=Ordered(waveAmplitude,0f,30f);
            waveLength=Ordered(waveLength,.2f,300f);
            curlStart=Ordered(curlStart,0f,.97f);
            curlRadius=Ordered(curlRadius,0f,30f);
            width=Ordered(width,.001f,3f);
            spawnBox=new Vector3(Mathf.Abs(spawnBox.x),Mathf.Abs(spawnBox.y),Mathf.Abs(spawnBox.z));
            curlSpan=Mathf.Max(.15f,curlSpan);
        }

        static Vector2 Ordered(Vector2 value,float min,float max)
        {
            return new Vector2(Mathf.Clamp(Mathf.Min(value.x,value.y),min,max),
                               Mathf.Clamp(Mathf.Max(value.x,value.y),min,max));
        }

        static Gradient DefaultGradient()
        {
            var gradient=new Gradient();
            gradient.SetKeys(
                new[]{new GradientColorKey(new Color(.72f,.89f,1f),0f),
                      new GradientColorKey(new Color(.94f,.99f,1f),.65f),
                      new GradientColorKey(new Color(.86f,.96f,1f),1f)},
                new[]{new GradientAlphaKey(0f,0f),new GradientAlphaKey(.57f,.23f),
                      new GradientAlphaKey(.88f,.76f),new GradientAlphaKey(0f,1f)});
            return gradient;
        }

#if UNITY_EDITOR
        double previewClock;
        bool previewWasActive;

        void EditorTick()
        {
            if (!this || Application.isPlaying || EditorApplication.isCompiling ||
                EditorUtility.IsPersistent(this) || PrefabStageUtility.GetPrefabStage(gameObject) != null)
                return;
            double now=EditorApplication.timeSinceStartup;
            if (!previewInEditor)
            {
                if (previewWasActive)
                {
                    Restart();
                    if (meshRenderer) meshRenderer.enabled=false;
                    previewWasActive=false;
                }
                previewClock=now;
                return;
            }

            double elapsed=now-previewClock;
            if (elapsed < 1d/30d)
                return;
            previewClock=now;
            previewWasActive=true;
            Step((float)Math.Min(.10d,elapsed));
            SceneView.RepaintAll();
            EditorApplication.QueuePlayerLoopUpdate();
        }

        void OnDrawGizmosSelected()
        {
            Matrix4x4 old=Gizmos.matrix;
            Color color=Gizmos.color;
            Gizmos.matrix=transform.localToWorldMatrix;
            Gizmos.color=new Color(.37f,.87f,1f,.68f);
            Gizmos.DrawWireCube(spawnOffset,spawnBox);
            Vector3 heading=direction.sqrMagnitude>.0001f ? direction.normalized : Vector3.right;
            Vector3 tip=spawnOffset+heading*Mathf.Max(1f,travelDistance.x);
            Vector3 across=Vector3.Cross(Vector3.up,heading);
            if (across.sqrMagnitude < .0001f) across=Vector3.right;
            across.Normalize();
            Gizmos.DrawLine(spawnOffset,tip);
            Gizmos.DrawLine(tip,tip-heading*.65f+across*.25f);
            Gizmos.DrawLine(tip,tip-heading*.65f-across*.25f);
            Gizmos.color=color;
            Gizmos.matrix=old;
        }
#endif
    }
}



