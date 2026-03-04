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

        public void AddPoints(int points)
        {
            //TODO: Add maximum's for weekly/monthly per day
            m_daily_points += points;
            m_weekly_points += points;
            m_monthly_points += points;
        }
    }
}
