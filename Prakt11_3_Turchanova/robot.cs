using System;
using System.Collections.Generic;
using System.Text;

namespace Prakt11_3_Turchanova
{
    internal class robot
    {
        public int kollife;
        public int Getlife()
        {
            return kollife;
        }
        public void Min(int a)
        {
            kollife = a;
            kollife = (int)kollife / 2;

        }
        public void Kol(int a, int b)
        {
            if (a > 0)
            {
                int l = 100 - b * 100 / a;
                if (l >= 50)
                {
                    kollife += 30;
                }
                else if (l >= 30)
                {
                    kollife += 20;
                }
            }
        }
    }
}
