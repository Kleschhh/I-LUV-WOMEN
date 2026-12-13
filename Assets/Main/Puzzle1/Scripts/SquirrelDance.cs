using UnityEngine;
using System.Collections.Generic;

namespace Puzzle1
{
    // Additive motion expressed in the neutral, forward-facing bind axes of this rig.
    public sealed class SquirrelDance : MonoBehaviour
    {
        public bool dancing;
        public float beatSeconds=.32f;
        readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
        Vector3 hips;
        float blend, clock, laughEnd;
        float spinStart=-4, turn;
        public void Flourish(int sign){ spinStart=Time.time;turn=sign; }
        public void Giggle(float duration) => laughEnd=Time.time+duration;
        void Awake()
        {
            foreach(var t in GetComponentsInChildren<Transform>()) joints[t.name]=t;
            hips=joints["hips"].localPosition;
        }

        void Pose(string key,float x,float y,float z) =>
            joints[key].localRotation=Quaternion.Euler(x,y,z);

        void LateUpdate()
        {
            float t=Time.time;
            blend=Mathf.MoveTowards(blend,dancing?1:0,Time.deltaTime*3.4f);
            float w=Mathf.SmoothStep(0,1,blend);
            if(blend>0) clock+=Time.deltaTime; else clock=0;
            float b=clock*Mathf.PI/beatSeconds;
            float sway=Mathf.Sin(b/3),bounce=Mathf.Pow(Mathf.Max(0,Mathf.Sin(b)),2);
            float step=Mathf.Sin(b), lift=Mathf.Sin(b*2);
            float breath=Mathf.Sin(3.5f*t);
            float sweep=turn*Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-spinStart)/.52f));
            float chuckle=Mathf.Clamp01((laughEnd-t)*11)*(.53f+.47f*Mathf.Sin(41*t));
            float sniff=(.5f+.5f*Mathf.Sin(3.08f*t))*Mathf.Sin(17*t);
            float look=Mathf.Sin(t*1.83f)*23+Mathf.Sin(t*.84f)*11;
            joints["hips"].localPosition=hips+new Vector3(.057f*sway*w,.009f*breath+w*.06f*bounce,.016f*sniff*(1-w));
            Pose("hips",0,6*sway*w,3*w*step);
            Pose("spine2",Mathf.Lerp(-8+2*breath,-38+7*lift,w),4*w*step+14*sweep,-9*w*sway+8*sweep);
            Pose("spine_03",-7*w,6*w*sway,0);
            Pose("neck1",Mathf.Lerp(-4+4*sniff,10+4*step,w),look*.32f*(1-w),0);
            Pose("neck2",Mathf.Lerp(5*sniff,7,w),0,0);
            Pose("head",Mathf.Lerp(-11+9*sniff+4*breath,1+7*lift-7*chuckle,w),Mathf.Lerp(look*.67f,13*sway,w),-8*w*step+3*breath);
            Pose("jaw_01",2+2*sniff+4*w*bounce+15*chuckle,0,0);
            for(int j=0;j<2;j++)
            {
                float side=j==0?-1:1;
                float tap=Mathf.Max(0,step*side);
                string lr=j==0?".L":".R";
                Pose("clavicle"+lr,Mathf.Lerp(10,-16-22*side*step,w),0,side*(3+w*(24+14*sway+side*sweep*25)));
                Pose("frontLwr"+lr,-10-w*(22+11*side*step),0,-side*10*w);
                Pose("frontLeg"+lr+"_03",14+w*(26+14*side*step),0,side*7*w);
                Pose("rearUpr"+lr,-23*w*tap,-6*w*sway,side*4*w);
                Pose("rearLwr"+lr,34*w*tap,0,0);
                Pose("rearFoot"+lr,-11*w*tap,0,0);
                Pose("ear"+lr+"_01",4*sniff+w*10*lift,0,-side*(4+5*breath+w*4*step));
                Pose("ear"+lr+"_02",3*breath,0,side*5*sniff);
            }
            Pose("tail_01",9+w*11,Mathf.Lerp(29*Mathf.Sin(t*2.5f),36*sway,w)+15,11*w*step+9*sweep);
            Pose("tail1",6*breath+6*w*lift,8*breath,12*Mathf.Sin(2*t-.5f)+w*21*step);
            Pose("tail2",4*Mathf.Sin(t*3-.8f),0,12*Mathf.Sin(2*t-1.1f)+w*9*sway);
            Pose("tail3",8*Mathf.Sin(t*3-1.4f),11*Mathf.Sin(t*2-1.7f),0);
        }
    }
}




