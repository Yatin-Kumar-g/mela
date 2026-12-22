using System;
using UnityEngine;

namespace Mela
{
    public class MelaGame : MonoBehaviour
    {
        const string Key = "mela.v1";
        Fair fair;
        Ground ground;
        Camera view;
        int selected;
        float saveTimer, noticeUntil;
        string notice;
        Vector3 focus, last;
        bool suspended;
        static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch() => new GameObject("Mela Empire").AddComponent<MelaGame>();

        void Start()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = 60;
            view = Camera.main;
            if(!view) view = new GameObject("Fair camera").AddComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 10;
            view.transform.rotation = Quaternion.Euler(38,-34,0);
            fair = PlayerPrefs.HasKey(Key) ? JsonUtility.FromJson<Fair>(PlayerPrefs.GetString(Key)) : new Fair();
            fair.RestoreCounters();
            ground = new Ground();
            for(int i=0;i<4;i++) ground.Build(i,fair.levels[i]);
            Resume();
        }
        void Save()
        {
            if(fair==null || suspended) return;
            fair.savedAt = Now;
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(fair));
            PlayerPrefs.Save();
            saveTimer = 0;
        }
        void Resume()
        {
            suspended = false;
            long gain = fair.Resume(Now);
            if(gain>0) Notify("While away  +Rs " + gain);
            Save();
        }
        void OnApplicationPause(bool pause)
        {
            if(fair==null) return;
            if(pause) { Save(); suspended=true; }
            else if(suspended) Resume();
        }
        void OnApplicationQuit() => Save();
        void Notify(string s)
        {
            notice = s;
            noticeUntil = Time.time + 3;
        }
        void Update()
        {
            if(suspended) return;
            fair.Tick(Time.deltaTime);
            saveTimer += Time.deltaTime;
            if(saveTimer>=10) Save();
            ground.Animate(fair,Time.time);

            Vector3 mouse = Input.mousePosition;
            float zoom = Input.mouseScrollDelta.y;
            if(Input.touchCount==2)
            {
                Touch a=Input.GetTouch(0), b=Input.GetTouch(1);
                Vector2 d=a.position-b.position;
                zoom=(d.magnitude-(d-a.deltaPosition+b.deltaPosition).magnitude)*15/Screen.height;
            }
            else if(Input.GetMouseButton(0) && !Input.GetMouseButtonDown(0)
                && mouse.y>Screen.height*.23f && mouse.y<Screen.height*.86f)
            {
                Vector3 delta=view.ScreenToWorldPoint(last)-view.ScreenToWorldPoint(mouse);
                delta -= view.transform.forward*delta.y/view.transform.forward.y;
                focus = Vector3.ClampMagnitude(focus+delta,7);
            }
            last=mouse;
            view.orthographicSize=Mathf.Clamp(view.orthographicSize-zoom,5,14);
            view.transform.position=focus+Vector3.up*.8f-view.transform.forward*35;
        }
        void OnGUI()
        {
            if(fair==null) return;
            Rect safe=Screen.safeArea;
            float scale=Mathf.Min(safe.width/960f,safe.height/480f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax,0),
                Quaternion.identity,Vector3.one*scale);
            float w=safe.width/scale,h=safe.height/scale;
            GUI.skin.button.fontSize=18;
            GUI.skin.box.fontSize=20;
            GUI.skin.button.fontStyle=FontStyle.Bold;
            long total=0;
            for(int i=0;i<fair.Open;i++) total+=fair.sold[i];
            GUI.Box(new Rect(8,8,340,43),"Rs "+fair.cash+"     Bills "+total);
            GUI.Box(new Rect(w-300,8,292,43),"MELA EMPIRE    "+fair.Open+" / 4");
            if(GUI.Button(new Rect(w-100,57,92,46),"Centre"))
            {
                focus=Vector3.zero;
                view.orthographicSize=10;
            }
            for(int j=0;j<4;j++)
            {
                if(j>fair.Open) continue;
                Vector3 pt=view.WorldToScreenPoint(ground.Counter(j));
                float x=(pt.x-safe.x)/scale, y=(safe.yMax-pt.y)/scale;
                if(y<0 || y>h-96) continue;
                y=Mathf.Clamp(y+20,52,h-148);
                GUI.backgroundColor=j==selected?Color.yellow:Color.white;
                string label=j==fair.Open ? "+ "+Fair.Names[j] :
                    Fair.Names[j]+"\nRs "+fair.receipts[j].ToString("N0");
                if(GUI.Button(new Rect(x-74,y,148,50),label)) selected=j;
            }
            GUI.backgroundColor=Color.white;
            if(Time.time<noticeUntil) GUI.Box(new Rect(w/2-155,57,310,40),notice);
            else if(fair.Open>Fair.Wheel)
                GUI.Box(new Rect(w/2-140,8,280,43),"Wheel   "+fair.RideStatus);
            int iShop=selected;
            bool built=fair.levels[iShop]>0;
            GUI.Box(new Rect(0,h-96,w,96),"");
            if(GUI.Button(new Rect(8,h-83,212,70),Fair.Names[iShop]+"  >\n"+
                (built?"Lv "+fair.levels[iShop]+"   Rs "+fair.Rate(iShop)+"/bill":"New plot")))
                selected=(selected+1)%Math.Min(4,fair.Open+1);
            float width=(w-236)/3;
            GUI.enabled=built && !fair.managed[iShop] && fair.till[iShop]>0;
            if(GUI.Button(new Rect(226,h-83,width-5,70),fair.managed[iShop]?"Auto collect":"Collect\nRs "+fair.till[iShop]))
            {
                fair.Collect(iShop);
                Save();
            }
            int cost=fair.Cost(iShop);
            bool max=fair.levels[iShop]>=10;
            GUI.enabled=!max && fair.cash>=cost;
            if(GUI.Button(new Rect(226+width,h-83,width-5,70),max?"Max level":(built?"Upgrade":"Build")+"\nRs "+cost)
                && fair.Improve(iShop))
            {
                ground.Build(iShop,fair.levels[iShop]);
                if(!built && fair.Open==4) Notify("All attractions open!");
                Save();
            }
            GUI.enabled=built && !fair.managed[iShop] && fair.cash>=fair.Salary(iShop);
            if(GUI.Button(new Rect(226+2*width,h-83,width-5,70),fair.managed[iShop]?"Managed":"Hire manager\nRs "+fair.Salary(iShop))
                && fair.Hire(iShop)) Save();
            GUI.enabled=true;
        }
    }
}
