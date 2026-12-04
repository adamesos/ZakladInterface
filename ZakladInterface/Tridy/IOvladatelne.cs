using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public interface IOvladatelne
    {
        bool JeZapnuto { get; }

        void Zapni();
        void Vypni();
    }
}
