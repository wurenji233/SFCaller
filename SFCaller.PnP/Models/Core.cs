using System.Runtime.InteropServices;

namespace SFCaller.PnP.Models
{
    public static class Core
    {
        // Import the functions from the DLL
        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern int RandomImport([MarshalAs(UnmanagedType.LPWStr)] string filename);

        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern int RandomInit([MarshalAs(UnmanagedType.LPWStr)] string filename);

        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern IntPtr SimpleRandom(int number, int random_type, int credit_rate_percent,int is_writeback);
        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern void SaveList();
        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern IntPtr GetFilePath();

        [DllImport(".\\Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern int GetIsInitializedInt();
        public static bool GetIsInitialized()
        {
            return GetIsInitializedInt() != 0;
        }
    }
}
