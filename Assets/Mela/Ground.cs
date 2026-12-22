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
        readonly Transform[] shops = new Transform[4], cabins = new Transform[Fair.Seats];
        readonly Guest[][] visitors = new Guest[4][];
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
            for(int i=0;i<4;i++)
            {
                var front = Front(i);
                front.y=0;
                // Each shop connects to a paved promenade via separate entry and exit lanes.
                Piece(null,front+new Vector3(1,.022f,-2.9f),new Vector3(9,.018f,1.4f),"F3CD90");
                Piece(null,front+new Vector3(1,.025f,0),new Vector3(i==Fair.Wheel?7:6,.021f,1),"F3CD90");
                foreach(float x in new[]{2.7f, i==Fair.Wheel?4.2f:-1.3f})
                    Piece(null,front+new Vector3(x,.021f,-1.5f),new Vector3(1,.018f,3.3f),"F3CD90");
                visitors[i]=new Guest[i==Fair.Wheel?20:10];
                for(int j=0;j<visitors[i].Length;j++) visitors[i][j]=Person(j+i*3);
            }
        }
        sealed class Guest
        {
            public Transform root,body;
            public Transform[] arms=new Transform[2],legs=new Transform[2];
        }
        Transform Part(Transform parent,string name,Vector3 position)
        {
            var part=new GameObject(name).transform;
            part.SetParent(parent,false);
            part.localPosition=position;
            return part;
        }
        Guest Person(int id)
        {
            var guest=new Guest();
            var root=guest.root=Part(null,"Guest "+id,Vector3.zero);
            var body=guest.body=Part(root,"Body",Vector3.zero);
            string skin=new[]{"B86D43","E9A572","86482E","FFC38B"}[id%4];
            string hair=id%3==0?"57302C":"302337",shirt=colors[id%4];
            const string dark="23203E";
            Ball(body,Vector3.up*.48f,.49f,shirt).localScale=new Vector3(.48f,.59f,.36f);
            Ball(body,Vector3.up*.9f,.62f,skin);
            Ball(body,new Vector3(0,1.05f,-.07f),.65f,hair).localScale=new Vector3(.66f,.45f,.58f);
            Ball(body,new Vector3(-.15f,1.11f,.17f),.26f,hair);
            if(id%3==0)
            {
                Ball(body,Vector3.up*1.21f,.56f,Gold).localScale=new Vector3(.66f,.26f,.64f);
                Piece(body,new Vector3(0,1.18f,.28f),new Vector3(.49f,.06f,.37f),Gold);
            }
            if(id%3==1) Ball(body,new Vector3(0,1.27f,-.09f),.32f,hair);
            for(int side=0;side<2;side++)
            {
                int sign=side*2-1;
                Ball(body,new Vector3(sign*.11f,.91f,.283f),.073f,dark);
                Ball(body,new Vector3(sign*.165f,.84f,.25f),.067f,"EC826B");
                var arm=guest.arms[side]=Part(body,"Arm",new Vector3(sign*.234f,.62f,0));
                Piece(arm,Vector3.down*.105f,new Vector3(.115f,.22f,.14f),shirt);
                Ball(arm,Vector3.down*.25f,.14f,skin);
                var leg=guest.legs[side]=Part(root,"Leg",new Vector3(sign*.103f,.32f,0));
                Piece(leg,Vector3.down*.12f,new Vector3(.15f,.25f,.17f),dark);
                Piece(leg,new Vector3(0,-.25f,.04f),new Vector3(.17f,.13f,.26f),Cream);
            }
            Ball(body,new Vector3(0,.79f,.28f),.065f,hair).localScale=new Vector3(.093f,.042f,.038f);
            return guest;
        }
        Vector3 Front(int i) => Counter(i)+new Vector3(0,.05f,-.86f);
        public Vector3 Counter(int i) => plots[i]+new Vector3(i==Fair.Wheel?-2.5f:-1.1f,0,-1.55f);
        public void Build(int i,int level)
        {
            if(shops[i]) Object.Destroy(shops[i].gameObject);
            var p = shops[i] = new GameObject(Fair.Names[i]).transform;
            p.position = plots[i];
            Piece(p,Vector3.up*.06f,new Vector3(4.4f,.12f,3.8f),level==0?"B2D78A":"EEC187");
            if(level==0 && i!=Fair.Wheel)
            {
                Piece(p,Vector3.up*.16f,new Vector3(1,.1f,.25f),Cream);
                Piece(p,Vector3.up*.16f,new Vector3(.25f,.1f,1),Cream);
                return;
            }
            string color=level==0?"857C91":colors[i];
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
                    Piece(cabin,Vector3.zero,new Vector3(.8f,.35f,.62f),level==0?"9589A2":colors[j%4]);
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
        void Pose(Guest g,VisitorRoute r,int i,long id,float time)
        {
            bool visible=r.state!=Visit.OffMap;
            if(g.root.gameObject.activeSelf!=visible) g.root.gameObject.SetActive(visible);
            if(!visible) return;
            Vector3 front=Front(i), pos=front, direction=new Vector3(-1,0,-.85f);
            float k=r.progress, size=1;
            bool walking=false;
            var landing=front+new Vector3(2.55f,0,.85f);
            switch(r.state)
            {
                case Visit.Arriving:
                    // Keep the tail clear until the previous visitor steps forward.
                    float gap=k<.85f?Mathf.Lerp(2.9f,.9f,k/.85f):.9f*(1-k)/.15f;
                    pos=front+new Vector3(2.7f,0,-gap);
                    direction=Vector3.forward;
                    size=Mathf.Clamp01(k*6);
                    walking=true;
                    break;
                case Visit.Waiting:
                case Visit.Advancing:
                case Visit.Paying:
                    pos=front+Vector3.right*r.slot*.9f;
                    walking=r.state==Visit.Advancing;
                    if(r.slot<.2f) direction=Vector3.forward;
                    break;
                case Visit.Leaving:
                    var from=i==Fair.Wheel?landing:front;
                    var turn=front+Vector3.right*(i==Fair.Wheel?4.2f:-1.3f);
                    pos=k<.32f?Vector3.Lerp(from,turn,k/.32f):Vector3.Lerp(turn,turn+Vector3.back*2.9f,(k-.32f)/.68f);
                    direction=k<.32f?turn-from:Vector3.back;
                    size=Mathf.Clamp01((1-k)*7);
                    walking=true;
                    break;
                case Visit.Boarding:
                case Visit.Riding:
                case Visit.Unloading:
                    Vector3 seat=cabins[r.seat].position+Vector3.up*.11f;
                    direction=Vector3.back;
                    pos=seat;
                    size=.65f;
                    if(r.state==Visit.Boarding)
                    {
                        pos=k<.55f?Vector3.Lerp(front,landing,k/.55f):Vector3.Lerp(landing,seat,(k-.55f)/.45f);
                        size=Mathf.Lerp(1,.65f,k);
                        walking=k<.55f;
                        direction=walking?Vector3.right:Vector3.back;
                    }
                    if(r.state==Visit.Unloading)
                    {
                        pos=Vector3.Lerp(seat,landing,k);
                        size=Mathf.Lerp(.65f,1,k);
                    }
                    break;
            }
            float phase=time*11+id%77;
            float stride=walking?Mathf.Sin(phase):0;
            g.root.position=pos;
            g.root.rotation=Quaternion.LookRotation(direction);
            g.root.localScale=Vector3.one*size;
            g.body.localPosition=Vector3.up*(.06f*Mathf.Abs(stride)+.013f*Mathf.Sin(phase*.22f));
            for(int j=0;j<2;j++)
            {
                float swing=(j==0?1:-1)*stride*32;
                g.legs[j].localRotation=Quaternion.Euler(swing,0,0);
                bool pay=r.state==Visit.Paying && j==1;
                g.arms[j].localRotation=Quaternion.Euler(pay?-72:-swing,0,0);
            }
        }

        public void Animate(Fair fair,float time)
        {
            wheel.localRotation=Quaternion.Euler(0,0,(float)fair.Revolutions*360);
            foreach(var cabin in cabins) cabin.rotation=Quaternion.identity;
            for(int i=0;i<4;i++)
            {
                // Modulo indexing keeps each visitor's clothes and features unchanged
                // as they move through the line, ride and exit.
                var pool=visitors[i];
                long first=fair.sold[i]-(pool.Length-7);
                for(int j=0;j<pool.Length;j++)
                {
                    long id=first+j;
                    var route=i<fair.Open?VisitorRoute.At(i,id,fair.sold[i],fair.clock[i]):default;
                    Pose(pool[(int)((id+pool.Length)%pool.Length)],route,i,id,time);
                }
            }
        }
    }
}
