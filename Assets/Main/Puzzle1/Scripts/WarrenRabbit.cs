using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Puzzle1
{
    // Pose offsets are applied after sampling the supplied three-second sniff loop.
    public sealed class WarrenRabbit : MonoBehaviour
    {
        public AnimationClip sniff;
        public Transform body, rig, shadow, tiredMark;
        public ParticleSystem sparks;
        public Light aura;
        public float phase;
        public bool tired;
        float leap, extension, crouch, flop, pitch, clock;
        bool gone, jumping;
        static readonly string[] sides={".L",".R"};
        readonly Dictionary<string,Transform> bones = new Dictionary<string,Transform>();
        void Awake()
        {
            foreach(var b in rig.GetComponentsInChildren<Transform>()) bones[b.name]=b;
            clock=phase*sniff.length;
        }
        void Bend(string key,float x,float y=0,float z=0)
        {
            if(bones.TryGetValue(key,out var b)) b.localRotation*=Quaternion.Euler(x,y,z);
        }
        void LateUpdate()
        {
            if(gone || Puzzle1Manager.Rewinding) return;
            if(!jumping)
                body.parent.localRotation=Quaternion.Slerp(body.parent.localRotation,Quaternion.Euler(0,158+phase*66,0),1-Mathf.Exp(-5*Time.deltaTime));
            clock+=Time.deltaTime*(1-.83f*extension-.48f*flop);
            sniff.SampleAnimation(rig.gameObject,Mathf.Repeat(clock,sniff.length));
            flop=Mathf.Lerp(flop,tired?1:0,1-Mathf.Exp(-Time.deltaTime*(tired?9:18)));
            float sway=Mathf.Sin(3.1f*Time.time+phase*6);
            float tuck=crouch+.59f*flop;
            Bend("spine_02",7*tuck-6*extension);
            Bend("neck_01",-10*extension+9*flop);
            Bend("head",-18+10*extension+15*flop,2*sway,9*flop);
            foreach(string side in sides)
            {
                int sign=side==".L"?1:-1;
                Bend("ear"+side+"_01",-24*extension-32*flop,0,sign*(19*flop+3*sway));
                Bend("ear"+side+"_02",pitch*.68f-13*flop,0,sign*4*sway);
                Bend("frontUpr"+side,-28*extension+16*tuck);
                Bend("frontLwr"+side,12*extension-24*tuck);
                Bend("frontHorselink"+side,-9*extension+11*tuck);
                Bend("rearUpr"+side,22*extension-12*tuck);
                Bend("rearLwr"+side,-9*extension+22*tuck);
                Bend("rearFoot"+side,17*extension-14*tuck);
            }
            Bend("tail1",-23*extension+8*sway);
            body.localPosition=Vector3.up*leap;
            body.localRotation=Quaternion.Euler(pitch+3*flop,0,8*flop);
            body.localScale=new Vector3(1+.12f*tuck,1-.21f*crouch-.29f*flop+.05f*extension,1+.075f*extension);
            shadow.localScale=new Vector3(.82f,.62f,1)*(1-.29f*leap);
            tiredMark.localScale=Vector3.one*(flop*(1.15f+.09f*sway));
            aura.intensity=(.119f+.022f*sway)*(1+extension+.42f*flop);
        }
        internal void Capture(TurnSnapshot snapshot)
        {
            bool hidden = gone, sleepy = tired;
            float rest = flop;
            snapshot.Track(transform);
            snapshot.Track(body);
            snapshot.Track(body.parent);
            snapshot.Track(shadow);
            snapshot.Track(tiredMark);
            snapshot.OnRestore(() => {
                gone = hidden;
                tired = sleepy;
                flop = rest;
                sparks.Clear();
            });
        }

        public IEnumerator Hop(Vector3 dest)
        {
            tired=false;
            jumping=true;
            var from=transform.localPosition;
            var facing=body.parent.localRotation;
            var aim=Quaternion.LookRotation(dest-from);
            bool vault=(dest-from).sqrMagnitude>1.5f;
            float duration=vault?.54f:.365f;
            for(float t=0;t<1;t+=Time.deltaTime/duration)
            {
                float u=Mathf.Clamp01((t-.155f)/.694f);
                body.parent.localRotation=Quaternion.Slerp(facing,aim,Mathf.SmoothStep(0,1,t*3));
                transform.localPosition=Vector3.Lerp(from,dest,u);
                leap=4*u*(1-u)*(vault?1.26f:.398f);
                extension=Mathf.Sin(u*Mathf.PI);
                pitch=-16*Mathf.Sin(2*Mathf.PI*u);
                crouch=t<.21f?Mathf.Sin(t*Mathf.PI/.21f):t>.79f?.88f*Mathf.Sin((t-.79f)*Mathf.PI/.21f):0;
                yield return null;
            }
            transform.localPosition=dest;
            body.parent.localRotation=aim;
            leap=extension=crouch=pitch=0;
            jumping=false;
            sparks.Emit(4);
        }
        public IEnumerator Catch(Vector3 home)
        {
            gone=true;
            sparks.Emit(29);
            var pos=transform.localPosition;
            var scale=body.localScale;
            shadow.gameObject.SetActive(false);
            tiredMark.gameObject.SetActive(false);
            for(float t=0;t<1;t+=Time.deltaTime/.49f)
            {
                float u=Mathf.SmoothStep(0,1,t);
                transform.localPosition=Vector3.Lerp(pos,home,u)+Vector3.up*(.73f*Mathf.Sin(t*Mathf.PI));
                body.localScale=scale*(1-u);
                aura.intensity=1.2f*(1-u);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
