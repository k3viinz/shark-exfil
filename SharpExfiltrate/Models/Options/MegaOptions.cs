using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpExfiltrate.Models
{
        [Verb("Mega", HelpText = "Upload information using the Mega module")]
        public class MegaOptions : FileOptions
        {
            [Option('u', "username", Required = true, HelpText = "Mega email/username")]
            public string Email { get; set; }

            [Option('p', "password", Required = true, HelpText = "Mega password")]
            public string Password { get; set; }

            [Option('f', "folder", Required = false, HelpText = "Mega folder name")]
            public string FolderName { get; set; }
        }
    }

