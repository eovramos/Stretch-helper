using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StretchHelper.Data;

namespace StretchHelper.Classes
{
    public enum PointPeriod { Daily, Weekly, Monthly }

    public class Body
    {
        //Body is the singleton containing all the muscle groups
        //that are used by the app.
        private readonly Dictionary<string, MuscleGroup> m_muscle_groups = [];

        private readonly PointsDatabase m_db;

        //Maxes to be determined by user settings and professional input.
        private const int DailyMax   = 1;
        private const int WeeklyMax  = 7;
        private const int MonthlyMax = 30;

        //Constructor injection of database
        public Body(PointsDatabase db)
        {
            m_db = db;
            m_muscle_groups["Neck"] = new MuscleGroup("Neck");
            m_muscle_groups["Torso"] = new MuscleGroup("Torso");
            m_muscle_groups["Back"] = new MuscleGroup("Back");
            m_muscle_groups["Arms"] = new MuscleGroup("Arms");
            m_muscle_groups["Upper Leg F"] = new MuscleGroup("Upper Leg F");
            m_muscle_groups["Upper Leg R"] = new MuscleGroup("Upper Leg R");
            m_muscle_groups["Lower Leg"] = new MuscleGroup("Lower Leg");
        }

        //Task to get db records of values.
        public async Task LoadAsync()
        {
            var records = await m_db.LoadAllAsync();
            foreach (var r in records)
            {
                if (m_muscle_groups.TryGetValue(r.Name, out var group))
                {
                    group.m_daily_points   = r.DailyPoints;
                    group.m_weekly_points  = r.WeeklyPoints;
                    group.m_monthly_points = r.MonthlyPoints;
                }
            }
        }

        //Upon adding points, points are also stored to db
        public void AddPoints(string name, int points)
        {
            m_muscle_groups[name].AddPoints(points, DailyMax);
            var g = m_muscle_groups[name];
            _ = m_db.SaveAsync(name, g.m_daily_points, g.m_weekly_points, g.m_monthly_points);
        }

        // Returns a hex color interpolated from red (0 points) to green (max points).
        public string GetColor(string name, PointPeriod period)
        {
            int points;
            int max;

            if (period == PointPeriod.Daily)
            {
                points = m_muscle_groups[name].m_daily_points;
                max = DailyMax;
            }
            else if (period == PointPeriod.Weekly)
            {
                points = m_muscle_groups[name].m_weekly_points;
                max = WeeklyMax;
            }
            else
            {
                points = m_muscle_groups[name].m_monthly_points;
                max = MonthlyMax;
            }

            double t = Math.Clamp((double)points / max, 0, 1);
            int r, g;
            if (t <= 0.5)
            {
                // Red -> Yellow: R stays 255, G rises 0->255
                r = 255;
                g = (int)(255 * (t / 0.5));
            }
            else
            {
                // Yellow -> Green: G stays 255, R drops 255->0
                r = (int)(255 * (1.0 - (t - 0.5) / 0.5));
                g = 255;
            }
            return $"#{r:X2}{g:X2}00";
        }

        // Returns 0-100 representing how much of the period's goal has been completed
        // across all muscle groups.
        public int GetProgressPercent(PointPeriod period)
        {
            int totalPoints = 0;
            int periodMax;

            //Get the appropriate max of the period
            if (period == PointPeriod.Daily)
                periodMax = DailyMax;
            else if (period == PointPeriod.Weekly)
                periodMax = WeeklyMax;
            else
                periodMax = MonthlyMax;

            //Cycle through the muslce groups, accumulating their points
            foreach (var group in m_muscle_groups.Values)
            {
                if (period == PointPeriod.Daily)
                    totalPoints += group.m_daily_points;
                else if (period == PointPeriod.Weekly)
                    totalPoints += group.m_weekly_points;
                else
                    totalPoints += group.m_monthly_points;
            }

            //Total max for percentage of progress.
            int totalMax = periodMax * m_muscle_groups.Count;
            return (int)(100.0 * totalPoints / totalMax);
        }

        // Returns 0-100 for a single muscle group's progress toward the period max.
        public int GetMusclePercent(string name, PointPeriod period)
        {
            int points;
            int max;

            if (period == PointPeriod.Daily)
            {
                points = m_muscle_groups[name].m_daily_points;
                max = DailyMax;
            }
            else if (period == PointPeriod.Weekly)
            {
                points = m_muscle_groups[name].m_weekly_points;
                max = WeeklyMax;
            }
            else
            {
                points = m_muscle_groups[name].m_monthly_points;
                max = MonthlyMax;
            }

            return (int)(100.0 * Math.Clamp((double)points / max, 0, 1));
        }

        //Later: Additions for restoring points from a save state.
    }
}
