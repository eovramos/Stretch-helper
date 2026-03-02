using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StretchHelper
{
    internal class MuslceGroup
    {
        //data members
        public required string m_name { get; init; };
        public int m_daily_points { get; set; }
        public int m_weekly_points { get; set; }
        public int m_monthly_points { get; set; }


        //constructors
        public MuslceGroup(string name) => 
            (m_name) = (name);
    }
}
