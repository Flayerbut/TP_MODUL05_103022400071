using System;
using System.Collections.Generic;
using System.Text;

class HaloGeneric
{
    public void SapaUser<X>(X user)
    {
        Console.WriteLine("Halo user " + user);
    }
}