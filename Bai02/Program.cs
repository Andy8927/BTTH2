using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Nhap thu muc: ");
        string path = Console.ReadLine() ?? "";

        if (!Directory.Exists(path))
        {
            Console.WriteLine("Thu muc khong ton tai.");
            return;
        }

        DirectoryInfo dir = new DirectoryInfo(path);
        FileInfo[] files;
        DirectoryInfo[] dirs;
        bool isEmpty = (Directory.GetFiles(path).Length == 0 && Directory.GetDirectories(path).Length == 0);

        try
        {
            files = dir.GetFiles();
            dirs = dir.GetDirectories();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return;
        }

        Console.WriteLine();
        Console.WriteLine($" Thu muc {dir.FullName}");
        Console.WriteLine();

        long totalBytes = 0;
        int dirCount = 0, fileCount = 0;

        if (isEmpty)
        {
            Console.WriteLine("Thu muc trong.");
            return;
        }

        // In danh sach cac thu muc trong thu muc
        foreach (var d in dirs.OrderBy(d => d.Name))
        {
            Console.WriteLine($"{d.LastWriteTime:dd/MM/yyyy  hh:mm tt}    <DIR>          {d.Name}");
            dirCount++;
        }

        // In danh sach cac tap tin
        foreach (var f in files.OrderBy(f => f.Name))
        {
            Console.WriteLine($"{f.LastWriteTime:dd/MM/yyyy  hh:mm tt}   {f.Length,12:N0}        {f.Name}");
            totalBytes += f.Length;
            fileCount++;
        }

        Console.WriteLine($"               {fileCount,4} File(s)   {totalBytes,15:N0} bytes");
        Console.WriteLine($"               {dirCount,4} Dir(s)   {GetFreeSpace(path),15:N0} bytes free");
    }

    // Lay dung luong trong cua o dia ma thu muc dang o trong
    static long GetFreeSpace(string path)
    {
        string root = Path.GetPathRoot(path);
        foreach (var drive in DriveInfo.GetDrives())
        {
            if (string.Equals(drive.Name, root, StringComparison.OrdinalIgnoreCase))
                return drive.AvailableFreeSpace;
        }
        return 0;
    }
}