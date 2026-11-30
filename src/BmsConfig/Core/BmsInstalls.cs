using System;
using System.Collections.Generic;
using System.IO;

namespace BmsConfig.Core
{
    public sealed class BmsInstall
    {
        public string Name { get; private set; }
        public string BaseDir { get; private set; }
        public string ConfigFolder { get { return Path.Combine(BaseDir, "User", "Config"); } }

        public BmsInstall(string name, string baseDir)
        {
            Name = name;
            BaseDir = baseDir;
        }

        public override string ToString() { return Name + "  -  " + BaseDir; }
    }

    /// <summary>
    /// Finds the side-by-side BMS installs: falcon_bms_locations.json, then HKLM\SOFTWARE\WOW6432Node\Benchmark Sims.
    /// </summary>
    public static class BmsInstalls
    {
        public static List<BmsInstall> Discover()
        {
            List<BmsInstall> installs = new List<BmsInstall>();
            foreach (Benchmarksims.Falcon.BmsInstall found in Benchmarksims.Falcon.BmsLocations.FindInstalls())
                installs.Add(new BmsInstall(found.Name, found.Path));
            return installs;
        }

        /// <summary>
        /// Where the User and VR cfg files of an install's config folder are: the user folder for an install listed
        /// in a locations file, else that same folder.
        /// </summary>
        public static string UserConfigFolder(string configFolder)
        {
            string dir = NormalizeDir(configFolder);
            foreach (Benchmarksims.Falcon.BmsInstall found in Benchmarksims.Falcon.BmsLocations.FindInstalls())
            {
                if (found.Listed && string.Equals(NormalizeDir(found.InstallConfigDir), dir, StringComparison.OrdinalIgnoreCase))
                    return found.ConfigDir;
            }
            return configFolder;
        }

        /// <summary>The install whose baseDir contains the given exe directory, if any.</summary>
        public static BmsInstall FindContaining(IEnumerable<BmsInstall> installs, string exeDir)
        {
            string dir = NormalizeDir(exeDir);
            if (dir == null)
                return null;

            BmsInstall best = null;
            foreach (BmsInstall install in installs)
            {
                string baseDir = NormalizeDir(install.BaseDir);
                if (baseDir == null)
                    continue;

                if (string.Equals(dir, baseDir, StringComparison.OrdinalIgnoreCase)
                    || dir.StartsWith(baseDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    if (best == null || baseDir.Length > NormalizeDir(best.BaseDir).Length)
                        best = install;
                }
            }
            return best;
        }

        static string NormalizeDir(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir))
                return null;
            try
            {
                return Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
