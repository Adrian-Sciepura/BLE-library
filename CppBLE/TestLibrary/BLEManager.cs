using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TestLibrary
{
    public class BLEManager
    {
        public class Impl
        {
            // STRUCT DECLARATIONS

            public enum BLE_DeviceStatus : byte
            {
                UNKNOWN = 0,
                BASIC_INFO = 1,
                EXTENDED_INFO = 2
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_String
            {
                public byte* value;
                public UInt32 length;
                public UInt32 maxLength;

                public static explicit operator string(BLE_String str)
                {
                    return Encoding.Unicode.GetString(str.value, (int)str.length);
                }
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_LongUUID
            {
                public fixed byte value[16];

                public static explicit operator BLE_ShortUUID(BLE_LongUUID longUUID)
                {
                    BLE_ShortUUID shortUUID = new BLE_ShortUUID();
                    shortUUID.value = (UInt16)(longUUID.value[3] << 8 | longUUID.value[2]);
                    return shortUUID;
                }

                public static explicit operator UInt32(BLE_LongUUID longUUID)
                {
                    return (UInt32)(longUUID.value[3] << 24 | longUUID.value[2] << 16 | longUUID.value[1] << 8 | longUUID.value[0]);
                }
            }


            [StructLayout(LayoutKind.Sequential)]
            public struct BLE_ShortUUID
            {
                public UInt16 value;
            }


            [StructLayout(LayoutKind.Sequential)]
            public struct BLE_Characteristic
            {
                public BLE_LongUUID UUID;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Service
            {
                public BLE_LongUUID UUID;
                
                public BLE_Characteristic* Characteristics;
                public int NumberOfCharacteristics;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Device
            {
                public UInt64 Address;
                public BLE_String Name;
                public BLE_DeviceStatus Status;

                public BLE_Service* Services;
                public int NumberOfServices;
            }


            // DELEGATE DECLARATIONS

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public unsafe delegate void OnDeviceFoundCallback(BLE_Device* device);


            // FUNCTION DECLARATIONS

            [DllImport("CppBLE.dll", EntryPoint = "Setup", CallingConvention = CallingConvention.Cdecl)]
            public static extern void Setup();


            [DllImport("CppBLE.dll", EntryPoint = "ResetData", CallingConvention = CallingConvention.Cdecl)]
            public static extern void ResetData();


            [DllImport("CppBLE.dll", EntryPoint = "StartSearching", CallingConvention = CallingConvention.Cdecl)]
            public static extern void StartSearching();


            [DllImport("CppBLE.dll", EntryPoint = "StopSearching", CallingConvention = CallingConvention.Cdecl)]
            public static extern void StopSearching();


            [DllImport("CppBLE.dll", EntryPoint = "AddOnDeviceFoundCallback", CallingConvention = CallingConvention.Cdecl)]
            public static extern void AddOnDeviceFoundCallback([MarshalAs(UnmanagedType.FunctionPtr)] OnDeviceFoundCallback callback);


            [DllImport("CppBLE.dll", EntryPoint = "GetServiceInfo", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void GetServiceInfo(BLE_Device* device);


            [DllImport("CppBLE.dll", EntryPoint = "DisposeDevice", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void DisposeDevice(BLE_Device* device);
        }

        private List<Impl.BLE_Device> devices;

        public BLEManager()
        {
            
        }

        ~BLEManager()
        {
            
        }

        public unsafe void Test()
        {
            Impl.Setup();
            Impl.OnDeviceFoundCallback callback = new Impl.OnDeviceFoundCallback(OnDeviceFound);
            Impl.AddOnDeviceFoundCallback(callback);
            Impl.StartSearching();

            Console.WriteLine("Press any key to stop searching...");
            Console.ReadKey();
            Impl.StopSearching();
            Impl.ResetData();
        }

        public static unsafe void OnDeviceFound(Impl.BLE_Device* device)
        {
            Impl.GetServiceInfo(device);
            Console.WriteLine($"- Device - Address: {device->Address} | Name: {(string)device->Name}");
            if (device->Status == Impl.BLE_DeviceStatus.BASIC_INFO || device->Status == Impl.BLE_DeviceStatus.UNKNOWN)
            {
                //Console.WriteLine("ERROR: Device is disconnected");
                return;
            }

            

            for (int j = 0; j < device->NumberOfServices; j++)
            {
                var currentService = device->Services[j];
                Console.WriteLine($"- - Service {j} - UUID: {((UInt32)currentService.UUID).ToString("X")}");

                for (int k = 0; k < currentService.NumberOfCharacteristics; k++)
                {
                    var currentCharacteristic = currentService.Characteristics[k];
                    Console.WriteLine($"- - - Characteristic {k} - UUID: {((UInt32)currentCharacteristic.UUID).ToString("X")}");
                }
            }

        }
    }
}
