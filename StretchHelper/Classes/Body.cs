using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StretchHelper.Classes
{
    public enum PointPeriod { Daily, Weekly, Monthly }

    public class Body
    {
        //Body is the singleton containing all the muscle groups
        //that are used by the app.
        private readonly Dictionary<string, MuscleGroup> m_muscle_groups = [];

        //Maxes to be determined by user settings and professional input.
        private const int DailyMax   = 1;
        private const int WeeklyMax  = 7;
        private const int MonthlyMax = 30;

        public Body()
        {
            m_muscle_groups["Neck"] = new MuscleGroup("Neck");
            m_muscle_groups["Torso"] = new MuscleGroup("Torso");
            m_muscle_groups["Back"] = new MuscleGroup("Back");
            m_muscle_groups["Arms"] = new MuscleGroup("Arms");
            m_muscle_groups["Upper Leg F"] = new MuscleGroup("Upper Leg F");
            m_muscle_groups["Upper Leg R"] = new MuscleGroup("Upper Leg R");
            m_muscle_groups["Lower Leg"] = new MuscleGroup("Lower Leg");
        }

        public void AddPoints(string name, int points)
        {
            m_muscle_groups[name].AddPoints(points, DailyMax);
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
            int r = (int)(255 * (1 - t));
            int g = (int)(200 * t);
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
