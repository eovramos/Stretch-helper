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
        private readonly Dictionary<string, MuscleGroup> m_muscle_groups = [];
        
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
            //NOTE: Listener would be here to update UI upon points being added
            m_muscle_groups[name].AddPoints(points);
        }

        //Later: Additions for restoring points from a save state.
    }
}
