using UnityEditor;
using UnityEngine;
namespace Mela
{
    public static class Checks
    {
        [MenuItem("Mela/Run economy checks")]
        public static void Run()
        {
            var f = new Fair();
            Require(!f.Improve(1) && !f.Hire(2));
            f.Tick(50);
            Require(f.till[0] == 2000 && f.cash == 3000);
            f.Collect(0);
            Require(f.Improve(1) && f.cash == 0);
            f.Tick(25);
            f.Collect(0);
            Require(f.Hire(0) && !f.Hire(0));
            f.Resume(1000);
            f = JsonUtility.FromJson<Fair>(JsonUtility.ToJson(f));
            Require(f.Resume(10000) == 288000 && f.till[1] == 2500);
            Require(f.Resume(10000) == 0 && f.Resume(9000) == 0);
            Require(!f.Improve(3) && f.Improve(2) && f.Improve(3));
            f.Tick(.75);
            Require(f.sold[3]==0);
            f.Tick(.25);
            Require(f.sold[3]==1 && f.till[3]==500);
            f.Tick(10);
            Require(f.sold[3]==10 && f.Revolutions==0);
            f.Tick(20);
            Require(f.Revolutions==5 && f.receipts[3]==5000);
            f.Tick(5);
            Require(f.Phase==0 && f.sold[3]==10);
            f.Collect(3);
            Require(f.receipts[3]==5000 && f.till[3]==0);
            Require(f.Hire(3));
            f.Tick(7200,true);
            Require(f.sold[3]==2010 && f.receipts[3]==1005000);
            Debug.Log("Mela economy checks passed");
        }
        static void Require(bool result)
        {
            if (!result) throw new System.Exception("Mela check failed");
        }
    }
}
