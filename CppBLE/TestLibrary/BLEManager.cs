using System.Runtime.InteropServices;

namespace TestLibrary
{
    public class BLEManager
    {
        public class Impl
        {
            // STRUCT DECLARATIONS

            [StructLayout(LayoutKind.Sequential)]
            public struct BLEDevice
            {
                [MarshalAs(UnmanagedType.U8)]
                public UInt64 address;
            }

            // DELEGATE DECLARATIONS

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public delegate void OnDeviceFoundCallback(BLEDevice device);

            // FUNCTION DECLARATIONS

            [DllImport("CppBLE.dll", EntryPoint = "Initialize", CallingConvention = CallingConvention.Cdecl)]
            public static extern void Initialize();

            [DllImport("CppBLE.dll", EntryPoint = "Destroy", CallingConvention = CallingConvention.Cdecl)]
            public static extern void Destroy();

            [DllImport("CppBLE.dll", EntryPoint = "StartSearching", CallingConvention = CallingConvention.Cdecl)]
            public static extern void StartSearching();

            [DllImport("CppBLE.dll", EntryPoint = "StopSearching", CallingConvention = CallingConvention.Cdecl)]
            public static extern void StopSearching();

            [DllImport("CppBLE.dll", EntryPoint = "AddOnDeviceFoundCallback", CallingConvention = CallingConvention.Cdecl)]
            public static extern void AddOnDeviceFoundCallback([MarshalAs(UnmanagedType.FunctionPtr)] OnDeviceFoundCallback callback);
        }


        public BLEManager()
        {
            Impl.Initialize();
        }

        ~BLEManager()
        {
            Impl.Destroy();
        }

        public void Test()
        {
            Impl.OnDeviceFoundCallback callback = new Impl.OnDeviceFoundCallback(OnDeviceFound);

            Impl.AddOnDeviceFoundCallback(callback);
            Impl.StartSearching();

            Console.WriteLine("Press any key to stop searching...");
            Console.ReadKey();

            Impl.StopSearching();
        }

        public static void OnDeviceFound(Impl.BLEDevice device)
        {
            Console.WriteLine($"Found device: {device.address}");
        }
    }
}
