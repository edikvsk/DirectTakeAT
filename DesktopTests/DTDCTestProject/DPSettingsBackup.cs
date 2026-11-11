namespace DTDCTests
{
    /// <summary>One run owns one backup. Orphaned backups are preserved and never applied to a later run.</summary>
    /// <remarks>
    /// Covers every user file Direct Play writes (settings.json, layout.xml, the shared archive-roots.json); each is copied to
    /// "&lt;name&gt;-original&lt;ext&gt;" in the artifact folder, or marked "&lt;name&gt;-original.absent".
    /// </remarks>
    public sealed class DPSettingsBackup
    {
        readonly List<(string File, string Backup, bool Existed)> files = new();
        bool restored;

        public DPSettingsBackup(string artifactDirectory, params string[] userFiles)
        {
            Directory.CreateDirectory(artifactDirectory);
            foreach (string file in userFiles)
            {
                string name = Path.GetFileNameWithoutExtension(file) + "-original";
                string backup = Path.Combine(artifactDirectory, name + Path.GetExtension(file));
                bool existed = File.Exists(file);
                if (existed)
                {
                    File.Copy(file, backup, false);
                    // File.Copy keeps the old modification time; temp cleaners (Microsoft PC Manager deletes %TEMP%
                    // files older than 7 days) then removed the backup of a rarely changed file during the run.
                    File.SetLastWriteTimeUtc(backup, DateTime.UtcNow);
                }
                else
                    File.WriteAllText(Path.Combine(artifactDirectory, name + ".absent"), "");
                files.Add((file, backup, existed));
            }
        }

        public void Restore()
        {
            if (restored) return;
            foreach (var (file, backup, existed) in files)
            {
                if (existed)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                    File.Copy(backup, file, true);
                }
                else if (File.Exists(file))
                    File.Delete(file);
            }
            restored = true;
        }
    }
}
