using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPReeks1Oef1
{
    internal class Auto
    {
        //TEST

        //velden of fields of instance variabelen
        string _type;
        int _topsnelheid;
        int _kmstand;
        //eigenschappen of property
        public string Type
        {
            get { return _type; }
            set { _type = value; }

        } 
        public int Topsnelheid
        {
            get { return _topsnelheid; }
            set { _topsnelheid = value; }
        }
        public int Kmstand //read-only property => enkel waarde opvragen
        {
            get { return _kmstand; }
        }
        //methode of method

        //constructor
    }
}
