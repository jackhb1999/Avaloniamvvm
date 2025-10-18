using System;
using System.IO;

namespace Avaloniamvvm.Helpers;

public static class PathHelper
{
    private static string _localFolder = string.Empty;

    public static string loaclFolder
    {
        get
        {
            if (string.IsNullOrEmpty(_localFolder))
            {
                _localFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    nameof(Avaloniamvvm));
            }

            if (Directory.Exists(_localFolder))
            {
            }
            else
            {
                Directory.CreateDirectory(_localFolder);
            }

            return _localFolder;
        }
    }

    public static string GetLocalFilePath(string filename)
    {
        return Path.Combine(loaclFolder, filename);
    }
}