using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using static TestLibrary.BLEManager.Impl;
using System.Xml.Linq;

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
            public unsafe struct BLE_Ptr<T> where T : unmanaged
            {
                public T* value;
            }

            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Array<T>
            {
                public T* data;
                public UInt32 length;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_String
            {
                public byte* value;
                public UInt32 length;
                public UInt32 maxLength;

                public override string ToString()
                {
                    return Encoding.Unicode.GetString(this.value, (int)this.length);
                }
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_LongUUID
            {
                public fixed byte value[16];

                public static explicit operator UInt16(BLE_LongUUID longUUID)
                {
                    return (UInt16)(longUUID.value[1] << 8 | longUUID.value[0]);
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
            public unsafe struct BLE_Characteristic
            {
                public BLE_LongUUID UUID;
                public BLE_Service* Service;
                public BLE_Device* Device;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Service
            {
                public BLE_LongUUID UUID;
                public BLE_Device* Device;

                public BLE_Array<BLE_Ptr<BLE_Characteristic>> Characteristic;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Device
            {
                public UInt64 Address;
                public BLE_String Name;
                public BLE_DeviceStatus Status;

                public BLE_Array<BLE_Ptr<BLE_Service>> Services;

                public override string ToString()
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.AppendLine($"Device - Address: {Address} | Name: {Name}");

                    var x = Services.length;
                    for (int i = 0; i < x; i++)
                    {
                        BLE_Service* service = Services.data[i].value;
                        stringBuilder.AppendLine($"--- Service {i} - UUID: {((UInt32)service->UUID).ToString("X")}");

                        var y = service->Characteristic.length;
                        for(int j = 0; j < y; j++)
                        {
                            BLE_Characteristic* characteristic = service->Characteristic.data[j].value;
                            stringBuilder.AppendLine($"------ Characteristic {j} - UUID: {((UInt32)characteristic->UUID).ToString("X")}");
                        }
                    }
                    return stringBuilder.ToString();

                }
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
        private BLE_UUID_Interpreter interpreter;

        public BLEManager()
        {
            interpreter = new BLE_UUID_Interpreter();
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

        public unsafe void OnDeviceFound(Impl.BLE_Device* device)
        {
            Impl.GetServiceInfo(device);
            if (device->Status == Impl.BLE_DeviceStatus.BASIC_INFO || device->Status == Impl.BLE_DeviceStatus.UNKNOWN)
            {
                return;
            }

            

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Device - Address: {device->Address.ToString("X")} | Name: {device->Name}");

            var x = device->Services.length;
            for (int i = 0; i < x; i++)
            {
                BLE_Service* service = device->Services.data[i].value;
                interpreter.decodeServiceUUID.TryGetValue((UInt16)service->UUID, out string serviceName);

                stringBuilder.AppendLine($"--- Service {i} - Name: {serviceName}");

                var y = service->Characteristic.length;
                for (int j = 0; j < y; j++)
                {
                    BLE_Characteristic* characteristic = service->Characteristic.data[j].value;
                    interpreter.decodeCharacteristicUUID.TryGetValue((UInt16)characteristic->UUID, out string characteristicName);
                    stringBuilder.AppendLine($"------ Characteristic {j} - Name: {characteristicName}");
                }
            }
            
            Console.WriteLine(stringBuilder.ToString());
        }
    }
}
