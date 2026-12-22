using UnityEngine;
using System.Collections.Generic;

namespace Mela
{
    public class Ground
    {
        public readonly Vector3[] plots = {
            new Vector3(-6,0,3), new Vector3(5,0,-2),
            new Vector3(-6,0,-4), new Vector3(5,0,5)
        };
        readonly string[] colors = {"EB5056","169DA6","F39426","8251B5"};
        readonly Dictionary<string, Material> paints = new Dictionary<string, Material>();
        readonly Transform[] shops = new Transform[4], guests = new Transform[24], riders = new Transform[Fair.Seats], cabins = new Transform[Fair.Seats];
        Transform wheel;
        const string Cream="FFF1CA", Wood="995534", Gold="FFBC38";

        Transform Piece(Transform parent, Vector3 position, Vector3 size, string hex,
                        PrimitiveType shape=PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            Object.Destroy(go.GetComponent<Collider>());
            if (!paints.TryGetValue(hex, out var paint))
            {
                ColorUtility.TryParseHtmlString("#"+hex, out var color);
                paint = new Material(Shader.Find("Standard")) { color = color };
                paint.SetFloat("_Glossiness", .08f);
                paints.Add(hex, paint);
            }
            go.GetComponent<Renderer>().sharedMaterial = paint;
            return go.transform;
        }
        Transform Ball(Transform p, Vector3 v, float d, string c) =>
            Piece(p,v,Vector3.one*d,c,PrimitiveType.Sphere);
        public Ground()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(50,-35,0);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.69f,.69f,.74f);
            Piece(null,new Vector3(0,-.18f,0),new Vector3(80,.32f,80),"90C864");
            Piece(null,Vector3.zero,new Vector3(2,.03f,30),"F3CD90");
            Piece(null,Vector3.zero,new Vector3(24,.04f,1.7f),"F3CD90");
            for(int i=0;i<36;i++)
            {
                float a = i*Mathf.PI/18;
                if(i%9==0) continue;
                Vector3 v = new Vector3(Mathf.Cos(a)*11,0,Mathf.Sin(a)*9);
                Piece(null,v+Vector3.up*.7f,new Vector3(.32f,1.4f,.32f),Wood);
                Ball(null,v+Vector3.up*1.8f,1.4f+i%3*.3f,i%2==0?"449655":"58AE61");
            }
            for(int i=0;i<guests.Length;i++) guests[i]=Person(i);
            for(int i=0;i<riders.Length;i++) riders[i]=Person(i);
        }
        Transform Person(int i)
        {
            var g=new GameObject("Visitor").transform;
            Piece(g,Vector3.up*.34f,new Vector3(.32f,.48f,.3f),colors[i%4]);
            Ball(g,Vector3.up*.72f,.42f,i%2==0?"BB7046":"F1AC78");
            Ball(g,Vector3.up*.83f,.4f,"492B36");
            return g;
        }
        public Vector3 Counter(int i) => plots[i]+new Vector3(i==Fair.Wheel?-2.5f:-1.1f,0,-1.55f);
        public void Build(int i,int level)
        {
            if(shops[i]) Object.Destroy(shops[i].gameObject);
            var p = shops[i] = new GameObject(Fair.Names[i]).transform;
            p.position = plots[i];
            Piece(p,Vector3.up*.06f,new Vector3(4.4f,.12f,3.8f),level==0?"B2D78A":"EEC187");
            if(level==0)
            {
                Piece(p,Vector3.up*.16f,new Vector3(1,.1f,.25f),Cream);
                Piece(p,Vector3.up*.16f,new Vector3(.25f,.1f,1),Cream);
                return;
            }
            string color=colors[i];
            Vector3 desk=Counter(i)-plots[i];
            Piece(p,desk+Vector3.up*.46f,new Vector3(1.45f,.92f,.7f),color);
            Piece(p,desk+Vector3.up*.96f,new Vector3(1.6f,.12f,.85f),Gold);
            Piece(p,desk+Vector3.up*1.16f,new Vector3(.55f,.32f,.33f),"392942");
            Piece(p,desk+new Vector3(0,1.16f,-.2f),new Vector3(.35f,.13f,.1f),Cream);
            if(i==Fair.Wheel)
            {
                wheel = new GameObject("Rotor").transform;
                wheel.SetParent(p,false);
                wheel.localPosition=Vector3.up*2.65f;
                Piece(p,Vector3.up*1.35f,new Vector3(.4f,2.7f,.4f),Wood);
                for(int j=0;j<10;j++)
                {
                    var arm=new GameObject("Spoke").transform;
                    arm.SetParent(wheel,false);
                    arm.localRotation=Quaternion.Euler(0,0,j*36);
                    Piece(arm,Vector3.up,new Vector3(.1f,2,.1f),Cream);
                    Piece(arm,Vector3.up*1.9f,new Vector3(1.3f,.1f,.1f),Gold);
                    var cabin=cabins[j]=new GameObject("Seat").transform;
                    cabin.SetParent(arm,false);
                    cabin.localPosition=new Vector3(0,2,-.35f);
                    Piece(cabin,Vector3.zero,new Vector3(.8f,.35f,.62f),colors[j%4]);
                    Piece(cabin,new Vector3(0,.22f,-.3f),new Vector3(.8f,.07f,.08f),Cream);
                }
                Ball(wheel,Vector3.zero,.7f,Gold);
                return;
            }
            Piece(p,Vector3.up*.65f,new Vector3(3.3f,1,1.7f),color);
            foreach(int side in new[]{-1,1})
                Piece(p,new Vector3(side*1.5f,1.6f,0),new Vector3(.12f,2,.12f),Wood);
            Piece(p,Vector3.up*1.2f,new Vector3(3.6f,.15f,2),Cream);
            for(int j=-3;j<=3;j++)
            {
                Piece(p,new Vector3(j*.52f,2.65f,0),new Vector3(.52f,.28f,2.4f),j%2==0?color:Cream);
                Ball(p,new Vector3(j*.52f,2.49f,-1.12f),.49f,j%2==0?color:Cream);
                if(i==0) Ball(p,new Vector3(j*.41f,1.82f,0),.4f,colors[(j+3)%4]);
                if(i==1) Piece(p,new Vector3(j*.4f,1.48f,0),new Vector3(.15f,.42f,.15f),Gold);
                if(i==2) Ball(p,new Vector3(j*.42f,1.34f,0),.4f,j%2==0?Gold:"80BC42");
            }
            for(int j=0;j<level;j++) Ball(p,new Vector3(-1.35f+j*.3f,2.95f,0),.22f,Gold);
        }
        public void Animate(Fair fair,float time)
        {
            for(int i=0;i<4;i++)
            {
                float phase=(float)(fair.clock[i]%1);
                bool service=i!=Fair.Wheel || fair.Phase<Fair.Seats;
                float step=fair.sold[i]==0 ? 1 : service ? Mathf.SmoothStep(0,1,Mathf.Min(1,phase*3)) : 1;
                Vector3 front=Counter(i)+Vector3.back*.78f;
                for(int j=0;j<6;j++)
                {
                    var g=guests[i*6+(int)((fair.sold[i]+j)%6)];
                    g.gameObject.SetActive(i<fair.Open && (j<5 || (i!=Fair.Wheel && fair.sold[i]>0)));
                    if(!g.gameObject.activeSelf) continue;
                    float offset=(j+1-step)*.63f;
                    Vector3 pos=front+Vector3.right*offset;
                    if(j==5) pos=front+new Vector3(-phase*2,0,-phase*.7f);
                    g.position=pos+Vector3.up*(.06f+.05f*Mathf.Abs(Mathf.Sin(time*9+j)));
                }
            }
            if(!wheel)
            {
                foreach(var rider in riders) rider.gameObject.SetActive(false);
                return;
            }
            wheel.localRotation=Quaternion.Euler(0,0,(float)fair.Revolutions*360);
            float t=(float)fair.Phase;
            Vector3 gate=Counter(Fair.Wheel)+Vector3.back*.78f;
            Vector3 landing=plots[Fair.Wheel]+new Vector3(0,.1f,-1.5f);
            for(int j=0;j<Fair.Seats;j++)
            {
                cabins[j].rotation=Quaternion.identity;
                Transform rider=riders[j];
                float boarding=t-j-1, exit=t-Fair.Stop-j*.4f;
                rider.gameObject.SetActive(boarding>=0 && exit<1.4f);
                if(!rider.gameObject.activeSelf) continue;
                Vector3 seat=cabins[j].position+Vector3.up*.12f;
                rider.localScale=Vector3.one*.78f;
                if(exit<0)
                    rider.position=Vector3.Lerp(gate,seat,Mathf.SmoothStep(0,1,boarding));
                else if(exit<.5f)
                    rider.position=Vector3.Lerp(seat,landing,Mathf.SmoothStep(0,1,exit*2));
                else
                    rider.position=landing+new Vector3((exit-.5f)*4,.07f*Mathf.Abs(Mathf.Sin(exit*12)),0);
            }
        }
    }
}
