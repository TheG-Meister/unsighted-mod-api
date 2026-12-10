using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dev.gmeister.unsighted.modloader.code.console;

public class CommandTokeniser
{

    public enum State
    {
        Start,
        End,
        ReadWhitespace,
        ReadWord,
        ReadSingleQuotes,
        ReadDoubleQuotes,
        ReadBackslash,
        ReadShortOption,
        ReadLongOption,
    }

    

}
