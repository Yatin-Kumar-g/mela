using System;

namespace Mela
{
    [Serializable]
    public class Fair
    {
        public static readonly string[] Names = { "Balloon Pop", "Ring Toss", "Chaat Corner", "Giant Wheel" };
        static readonly int[] Prices = { 0, 5000, 14000, 40000 };
        static readonly int[] Sales = { 40, 100, 240, 500 };
        public long cash = 3000, savedAt;
        public int[] levels = { 1, 0, 0, 0 };
        public bool[] managed = new bool[4];
        public long[] till = new long[4];
        public int Open => Array.FindLastIndex(levels, n => n > 0) + 1;
        public int Rate(int i) => Sales[i] * levels[i];
        public int Cost(int i) => levels[i] == 0 ? Prices[i] : Sales[i] * 8 * levels[i] * levels[i];
        public int Salary(int i) => Sales[i] * 25;
        public bool Improve(int i)
        {
            int cost = Cost(i);
            if (i > Open || levels[i] >= 10 || cash < cost) return false;
            cash -= cost;
            levels[i]++;
            return true;
        }
        public void Collect(int i)
        {
            cash += till[i];
            till[i] = 0;
        }
        public bool Hire(int i)
        {
            if (levels[i] == 0 || managed[i] || cash < Salary(i)) return false;
            cash -= Salary(i);
            managed[i] = true;
            Collect(i);
            return true;
        }
        public void Tick(long seconds, bool offline = false)
        {
            if (seconds <= 0) return;
            for (int i = 0; i < Open; i++)
            {
                if (managed[i]) cash += seconds * Rate(i);
                else if (!offline) till[i] += seconds * Rate(i);
            }
        }
        public long Resume(long now)
        {
            long before = cash;
            if (savedAt > 0) Tick(Math.Min(7200L, now - savedAt), true);
            savedAt = now;
            return cash - before;
        }
    }
}
