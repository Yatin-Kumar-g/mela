using UnityEngine;
using System.Collections.Generic;

namespace Mela
{
    public class Ground
    {
        public readonly Vector3[] plots = {
            new Vector3(-4,0,2), new Vector3(3,0,-3),
            new Vector3(-4,0,-4), new Vector3(3,0,4)
        };
        readonly string[] colors = {"EB5056","169DA6","F39426","8251B5"};
        readonly Dictionary<string, Material> paints = new Dictionary<string, Material>();
        readonly Transform[] shops = new Transform[4], guests = new Transform[24];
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
            for(int i=0;i<guests.Length;i++)
            {
                var g = guests[i] = new GameObject("Visitor").transform;
                Piece(g,Vector3.up*.34f,new Vector3(.32f,.48f,.3f),colors[i%4]);
                Ball(g,Vector3.up*.72f,.42f,i%2==0?"BB7046":"F1AC78");
                Ball(g,Vector3.up*.83f,.4f,"492B36");
            }
        }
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
            if(i==3)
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
                    Ball(arm,Vector3.up*2,.65f,colors[j%4]);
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
        public void Animate(int count,float time)
        {
            if(wheel) wheel.Rotate(0,0,Time.deltaTime*16);
            for(int i=0;i<guests.Length;i++)
            {
                var g=guests[i];
                g.gameObject.SetActive(i<count*6);
                if(!g.gameObject.activeSelf) continue;
                Vector3 dest=plots[i%count];
                dest.x += dest.x<0?2.4f:-2.4f;
                Vector3 lane = new Vector3((i%3-1)*.32f,.06f,-10);
                Vector3 bend = new Vector3(lane.x,.06f,dest.z);
                float t = Mathf.PingPong(time*.13f+i*.37f,1.4f);
                g.position=(t<1?Vector3.Lerp(lane,bend,t):Vector3.Lerp(bend,dest,(t-1)*3))
                    +Vector3.up*(.06f*Mathf.Abs(Mathf.Sin(time*6+i)));
            }
        }
    }
}
