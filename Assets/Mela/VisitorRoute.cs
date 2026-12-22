using System;

namespace Mela
{
    public enum Visit { OffMap, Arriving, Advancing, Waiting, Paying, Leaving, Boarding, Riding, Unloading }

    // A ticket number identifies one guest across the path, queue and ride.
    // Derive their pose from counter time so a save doesn't need a list of transforms.
    public struct VisitorRoute
    {
        public const int Line = 4;
        public const double WalkIn = 2.8, Step = .42, WalkOut = 2.6;
        public Visit state;
        public float slot, progress;
        public int seat;
        public static double SaleAt(int shop, long id)
        {
            return shop == Fair.Wheel ? id / Fair.Seats * Fair.Cycle + id % Fair.Seats + 1 : id + 1;
        }
        public static VisitorRoute At(int shop, long id, long paid, double now)
        {
            VisitorRoute route = default;
            if (id < 0) return route;
            double sale = SaleAt(shop,id);
            long rank = id - paid;
            if (rank >= 0)
            {
                double join = id < Line ? -1 : SaleAt(shop,id-Line) + Step;
                if (now < join)
                {
                    if (now < join-WalkIn) return route;
                    route.state=Visit.Arriving;
                    route.progress=(float)(1-(join-now)/WalkIn);
                    return route;
                }
                double since = paid == 0 ? Step : now-SaleAt(shop,paid-1);
                route.slot = rank;
                if (since < Step)
                {
                    double k = since/Step;
                    route.slot += (float)(1-k*k*(3-2*k));
                    route.state = Visit.Advancing;
                }
                else route.state = rank == 0 && sale-now <= 1 ? Visit.Paying : Visit.Waiting;
                return route;
            }

            double age = now-sale;
            if (shop == Fair.Wheel)
            {
                route.seat = (int)(id%Fair.Seats);
                double exit = now - (id/Fair.Seats*Fair.Cycle+Fair.Stop+route.seat*.4);
                if (age < 1) { route.state=Visit.Boarding; route.progress=(float)age; return route; }
                if (exit < 0) { route.state=Visit.Riding; return route; }
                if (exit < .5) { route.state=Visit.Unloading; route.progress=(float)(exit*2); return route; }
                age = exit-.5;
            }
            if (age < WalkOut)
            {
                route.state=Visit.Leaving;
                route.progress=(float)(age/WalkOut);
            }
            return route;
        }
    }
}
