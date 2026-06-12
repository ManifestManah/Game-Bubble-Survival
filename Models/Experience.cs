using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RetakesWeaponRounds.Models;


internal class Experience
{
    private int _CurrentLevel { get; set; } = 1;

    public int MinimumExperience { get; set; } = 0;
    public int MaximumExperience { get; set; } = 100;

    public int CurrentExperience { get; set; }
    public int GainedExperience { get; set; } = 25;

    public double ExperienceModifier { get; set; } = 1.00;


    public Experience()
    {

    }




    public void GainExperience(int gainedExperience)
    {
        int  = CalculateExperience(gainedExperience);

        if(MaximumExperience <= CurrentExperience + gainedExperience)
    }


    public void LevelUp()
    {

    }


    // Calculates the experience accounting for the potential modifier
    public int CalculateExperience(int calculatedExperience)
    {
        calculatedExperience = (GainedExperience * ExperienceModifier);

        return calculatedExperience;
    }
}