
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running(
            new DateTime(2026, 12, 10), 30, 5.0));

        activities.Add(new Cycling(
            new DateTime(2026, 12, 11), 45, 20.0));

        activities.Add(new Swimming(
            new DateTime(2026, 12, 12), 40, 30));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
