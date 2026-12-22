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
            Debug.Log("Mela economy checks passed");
        }
        static void Require(bool result)
        {
            if (!result) throw new System.Exception("Mela check failed");
        }
    }
}
