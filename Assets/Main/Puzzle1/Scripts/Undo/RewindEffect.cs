using Hackathon;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Puzzle1
{
    // Only the active board camera participates, and only for the duration of a rewind.
    internal sealed class RewindEffect
    {
        readonly Material tape;
        readonly TapePass pass;
        readonly AudioSource source;
        readonly AudioClip sound;
        readonly TurnPresentation settings;
        Camera camera;

        public RewindEffect(GameObject owner, TurnPresentation settings)
        {
            this.settings = settings;
            tape = new Material(settings.rewind);
            pass = new TapePass(tape);
            source = GameSettings.CreateSource(owner);
            sound = CreateSound();
            source.clip = sound;
        }

        public void Begin(Camera target, float seconds)
        {
            camera = target;
            tape.SetVector("_Controls", new Vector4(settings.interference, settings.distortion,
                settings.noise, settings.chromatic));
            RenderPipelineManager.beginCameraRendering += Enqueue;
            source.pitch = sound.length / seconds;
            source.volume = settings.volume;
            source.Play();
        }

        public void Sample(float position) => tape.SetFloat("_Progress", position);

        void Enqueue(ScriptableRenderContext context, Camera current)
        {
            if (current == camera)
                current.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
        }

        public void End()
        {
            RenderPipelineManager.beginCameraRendering -= Enqueue;
            if (source) source.Stop();
            camera = null;
        }

        public void Dispose()
        {
            End();
            Object.Destroy(tape);
            Object.Destroy(sound);
        }

        static AudioClip CreateSound()
        {
            // Swept motor, two tape-head harmonics, flutter and band-limited hiss.
            const int rate = 44100;
            float[] data = new float[(int)(rate * .42f)];
            var random = new System.Random(251);
            float phase = 0, hiss = 0, slow = 0;
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / (data.Length - 1);
                float envelope = Mathf.SmoothStep(0, 1, t * 18) * Mathf.SmoothStep(0, 1, (1-t) * 9);
                float reel = Mathf.Sin(81*t + 19*t*t);
                float hz = 175 + 475 * Mathf.Sin(Mathf.PI * Mathf.Pow(t, .7f)) + 27 * reel;
                phase += 2 * Mathf.PI * hz / rate;
                hiss += ((float)random.NextDouble() * 2 - 1 - hiss) * .52f;
                slow += (hiss - slow) * .11f;
                float motor = .24f * Mathf.Sin(phase) + .1f * Mathf.Sin(phase * 2.03f)
                    + .08f * Mathf.Sin(phase * 3.97f);
                data[i] = envelope * (.84f + .16f * reel) * (motor + (hiss-slow) * .55f);
            }
            var clip = AudioClip.Create("Tape rewind", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        sealed class TapePass : ScriptableRenderPass
        {
            readonly Material material;
            public TapePass(Material material)
            {
                this.material = material;
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture = true;
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var resources = frame.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer) return;
                var source = resources.activeColorTexture;
                var desc = graph.GetTextureDesc(source);
                desc.name = "Rewind color";
                desc.clearBuffer = false;
                var destination = graph.CreateTexture(desc);
                graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0),
                    passName: "VHS rewind");
                resources.cameraColor = destination;
            }
        }
    }
}
