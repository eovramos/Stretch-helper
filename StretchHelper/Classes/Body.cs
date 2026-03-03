using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StretchHelper.Classes
{
    public class Body
    {
        //Body is the singleton containing all the muscle groups
        //that are used by the app.
        private readonly Dictionary<string, MuslceGroup> m_muscle_groups = [];
        
        public Body()
        {
            m_muscle_groups["Neck"] = new MuslceGroup("Neck");
            m_muscle_groups["Torso"] = new MuslceGroup("Torso");
            m_muscle_groups["Back"] = new MuslceGroup("Back");
            m_muscle_groups["Arms"] = new MuslceGroup("Arms");
            m_muscle_groups["Upper Leg F"] = new MuslceGroup("Upper Leg F");
            m_muscle_groups["Upper Leg B"] = new MuslceGroup("Upper Leg B");
            m_muscle_groups["Lower Leg"] = new MuslceGroup("Lower Leg");
        }

        public void AddPoints(string name, int points)
        {
            m_muscle_groups[name].AddPoints(points);
        }

        //Later: Additions for restoring points from a save state.
    }
}
