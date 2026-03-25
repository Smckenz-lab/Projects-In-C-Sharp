
































using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace S.McKenzie_Finalexam
{
    internal class Movement
    {

        public int up;
        public int down;
        public int left;
        public int right;

        public Movement(int u, int d, int l, int r) 
        { 
        
            up = u; down = d; left = l; right = r;

        }
    }
}
