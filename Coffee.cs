using System;
using System.Collections.Generic;
using System.Text;

namespace WantABevvyWinform
{
    public enum BeanType
    {
        Arabica = 1,
        Robusta,
        Liberica,
        Excelsa
    }
    public enum Roasttype
    {
        Light = 1,
        Medium,
        Dark,
    }

    internal class Coffee:Bevvy
    {
       
        public BeanType BeanType {  get; set; }

        public Roasttype Roasttype { get; set; }

       
    }

    
}
