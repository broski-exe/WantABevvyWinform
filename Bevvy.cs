using System;
using System.Collections.Generic;
using System.Text;

namespace WantABevvyWinform
{
    public enum BevType
    {
        SodaPop = 0,
        Coffee,
        Tea,
        Alcoholic,
        Water,
        Dairy,
        Juice,
        EnergyDrink,
        Smoothies,

    }

    abstract class Bevvy
    {
        //public BevType BeverageType { get; set; }
        public string Brand { get; set; }
        public string Name { get; set; }

        private double weight;
        public double WeightInOZ
        {
            get
            {
                
                return weight;
            }
            set
            {
                weight = value;
            }

        }
        public double Amount { get; set; }
        public double Price {  get; set; }

        
     
       

        

        


    }
}
