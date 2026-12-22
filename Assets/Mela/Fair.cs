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
        // A single clock per counter. Wheel seconds 1..10 sell tickets,
        // 10..11 finish boarding, 11..31 ride, 31..36 unload.
        public const int Wheel=3, Seats=10, Turns=5, SecondsPerTurn=4;
        public const int Start=Seats+1, Stop=Start+Turns*SecondsPerTurn, Cycle=Stop+5;
        public long[] receipts = new long[4], sold = new long[4];
        public double[] clock = new double[4];
        public double Phase => clock[Wheel] % Cycle;
        public double Revolutions => Math.Max(0, Math.Min(Turns, (Phase-Start)/SecondsPerTurn));
        public string RideStatus => Phase < Start ? "Boarding " + Math.Min(Seats,(int)Phase) + "/" + Seats :
            Phase < Stop ? "Turn " + ((int)Revolutions+1) + "/" + Turns : "Unloading";
        static long Tickets(int i, double t)
        {
            long seconds=(long)t;
            return i==Wheel ? seconds/Cycle*Seats+Math.Min(Seats,seconds%Cycle) : seconds;
        }
        public void RestoreCounters()
        {
            if(receipts==null) receipts=(long[])till.Clone();
            if(sold==null) sold=new long[4];
            if(clock==null) clock=new double[4];
        }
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
        public void Tick(double seconds, bool offline = false)
        {
            if (seconds <= 0) return;
            for (int i = 0; i < Open; i++)
            {
                if (offline && !managed[i]) continue;
                long before = Tickets(i,clock[i]);
                clock[i] += seconds;
                long count = Tickets(i,clock[i]) - before;
                long payment = count * Rate(i);
                sold[i] += count;
                receipts[i] += payment;
                if (managed[i]) cash += payment;
                else till[i] += payment;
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
