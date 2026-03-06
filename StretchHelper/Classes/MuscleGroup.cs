using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StretchHelper.Classes
{
    internal class MuscleGroup
    {
        //data members
        public string m_name { get; }
        public int m_daily_points { get; set; }
        public int m_weekly_points { get; set; }
        public int m_monthly_points { get; set; }


        //constructors
        public MuscleGroup(string name)
        {
            m_name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public void AddPoints(int points, int dailyMax)
        {
            //Only add as many points as the daily cap allows.
            //Complicated logic is for stretches providing variable number of points.
            int actualAdd = Math.Min(points, dailyMax - m_daily_points);
            if (actualAdd <= 0) return;
            
            //Restricts weekly/monthly from ever increasing beyond a daily cap.
            m_daily_points   += actualAdd;
            m_weekly_points  += actualAdd;
            m_monthly_points += actualAdd;
        }
    }
}
