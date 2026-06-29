// class program to run code 

using Ipmac_dotNET.Action;
using Ipmac_dotNET.Controller;
using System.Diagnostics;
using System.Runtime.InteropServices;

try
{
    [DllImport("kernel32.dll")]
    static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);


    const int SW_HIDE = 0;
    const int SW_SHOW = 5;


    // Usage:
    var handle = GetConsoleWindow();

    // Hide
    ShowWindow(handle, SW_HIDE);

    // Show
    //ShowWindow(handle, SW_SHOW);

    // file watcher: near-real-time per-channel processing on .dat change
    FileWatcherController fileWatcher = new FileWatcherController();
    fileWatcher.Start();

    // thread
    MainController main = new MainController();
    main.main();

    //// thread pool
    //MainThreadPoolController main = new MainThreadPoolController();
    //main.main();
}
catch (Exception ex)
{
    WriteLogAction writeLogAction = new WriteLogAction();

    writeLogAction.WriteErrorLog(ex.Message).Wait();
}

