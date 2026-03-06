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
            m_muscle_groups[name].AddPoints(points);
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

        //Later: Additions for restoring points from a save state.
    }
}
