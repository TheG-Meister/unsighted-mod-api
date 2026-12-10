using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dev.gmeister.unsighted.modloader.code.console;

public class ConsoleCommand
{

    public readonly string name;
    public readonly Action Run;

    public ConsoleCommand(string name, Action run)
    {
        if (name.Any(c => Char.IsWhiteSpace(c))) throw new ArgumentException("console command name contains whitespace characters");
        this.name = name;
        this.Run = run;
    }

}
