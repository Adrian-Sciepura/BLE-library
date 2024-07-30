using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text;
using static TestLibrary.BLEManager.Impl;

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
            public unsafe struct BLE_DataBuffer
            {
                public fixed byte data[128];
                public UInt32 length;
            }


            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct BLE_Characteristic
            {
                public BLE_LongUUID UUID;
                public BLE_Service* Service;
                public BLE_Device* Device;

                public bool IsReadable;
                public bool IsWritable;
                public bool IsNotifiable;
                public bool IsNotifying;

                public BLE_DataBuffer Buffer;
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
            }


            // DELEGATE DECLARATIONS

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public unsafe delegate void OnDeviceFoundCallback(BLE_Device* device);

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            public unsafe delegate void OnCharacteristicNotify(BLE_Characteristic* sender);



            // FUNCTION DECLARATIONS

            [DllImport("CppBLE.dll", EntryPoint = "Setup", CallingConvention = CallingConvention.Cdecl)]
            public static extern void Setup();


            [DllImport("CppBLE.dll", EntryPoint = "Cleanup", CallingConvention = CallingConvention.Cdecl)]
            public static extern void Cleanup();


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

            
            [DllImport("CppBLE.dll", EntryPoint = "CharacteristicRead", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void CharacteristicRead(BLE_Characteristic* characteristic);


            [DllImport("CppBLE.dll", EntryPoint = "CharacteristicNotify", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void CharacteristicNotify(BLE_Characteristic* characteristic, bool state);


            [DllImport("CppBLE.dll", EntryPoint = "CharacteristicSubscribe", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void CharacteristicSubscribe(BLE_Characteristic* characteristic, [MarshalAs(UnmanagedType.FunctionPtr)] OnCharacteristicNotify callback);


            [DllImport("CppBLE.dll", EntryPoint = "CharacteristicUnsubscribe", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void CharacteristicUnsubscribe(BLE_Characteristic* characteristic, [MarshalAs(UnmanagedType.FunctionPtr)] OnCharacteristicNotify callback);


            [DllImport("CppBLE.dll", EntryPoint = "CharacteristicUnsubscribeAll", CallingConvention = CallingConvention.Cdecl)]
            public static extern unsafe void CharacteristicUnsubscribeAll(BLE_Characteristic* characteristic);
        }

        private List<BLE_Ptr<BLE_Device>> devices = new List<BLE_Ptr<BLE_Device>>();
        private BLE_UUID_Interpreter interpreter;
        
        public BLEManager()
        {
            
            interpreter = new BLE_UUID_Interpreter();
        }

        ~BLEManager()
        {
            
        }

        int menuStage = 0;
        int selectedDevice = -1;
        int selectedService = -1;
        int selectedCharacteristic = -1;

        public unsafe void Test()
        {
            Setup();
            OnDeviceFoundCallback callback = new OnDeviceFoundCallback(OnDeviceFound);
            OnCharacteristicNotify notifyCallback = new OnCharacteristicNotify(OnCharacteristicNotify);
            AddOnDeviceFoundCallback(callback);
            StartSearching();

            Console.WriteLine("Press any key to stop searching...");
            Console.ReadKey();
            StopSearching();
            
            bool running = true;
            while(running)
            {
                Console.Clear();
                DrawMenu();
                int input = 0;
                try
                {
                    input = int.Parse(Console.ReadLine());
                }
                catch(Exception)
                {
                    
                }

                switch(menuStage)
                {
                    case 0:
                        
                        if (input == 1)
                            menuStage = 1;
                        else if (input == 2)
                            menuStage = 2;
                        else if(input == 3)
                            running = false;

                        break;
                    case 1:
                        menuStage = 0;
                        continue;
                    case 2:

                        if (input < devices.Count)
                        {
                            selectedDevice = input;
                            menuStage = 3;
                        }

                        break;
                    case 3:

                        if (input == -1)
                            menuStage = 0;
                        else
                            if(input < devices[selectedDevice].value->Services.length)
                        {
                            selectedService = input;
                            menuStage = 4;
                        }

                        break;
                    case 4:

                        if(input == -1)
                            menuStage = 3;
                        else
                            if(input < devices[selectedDevice].value->Services.data[selectedService].value->Characteristic.length)
                        {
                            selectedCharacteristic = input;
                            menuStage = 5;
                        }

                        break;
                    case 5:

                        if(input == -1)
                            menuStage = 4;
                        else
                        {
                            BLE_Characteristic* characteristic = devices[selectedDevice].value->Services.data[selectedService].value->Characteristic.data[selectedCharacteristic].value;
                            if(input == 1)
                            {
                                if(characteristic->IsReadable)
                                {
                                    CharacteristicRead(characteristic);

                                    StringBuilder value = new StringBuilder();

                                    for(int i = 0; i < characteristic->Buffer.length; i++)
                                        value.Append(characteristic->Buffer.data[i].ToString("X2"));

                                    Console.WriteLine($"Read Value: {value.ToString()}");
                                }
                                else
                                {
                                    Console.WriteLine("[ERROR] Characteristic is not readable");
                                }
                            }
                            else if(input == 2)
                            {
                                if(characteristic->IsWritable)
                                {
                                    Console.WriteLine("[W.I.P] Write Value: 0x0000000");
                                }
                                else
                                {
                                    Console.WriteLine("[ERROR] Characteristic is not writable");
                                }
                            }
                            else if(input == 3)
                            {
                               if(characteristic->IsNotifiable)
                               {
                                   CharacteristicSubscribe(characteristic, notifyCallback);
                                   CharacteristicNotify(characteristic, true);
                                   Console.WriteLine("[INFO] Notify started - Press any key to stop");
                                   Console.ReadKey();
                                   CharacteristicNotify(characteristic, false);
                                   CharacteristicUnsubscribe(characteristic, notifyCallback);
                                   Console.WriteLine("[INFO] Notify stopped - Press any key to continue");
                                }
                               else
                               {
                                   Console.WriteLine("[ERROR] Characteristic is not notifiable");
                               }
                            }

                            Console.ReadKey();
                        }

                        break;
                    default:
                        continue;
                }
            }
            Cleanup();
        }

        
        private unsafe void DrawMenu()
        {
            if(menuStage == 0)
            {
                Console.WriteLine("----------------------");
                Console.WriteLine("Main Menu");
                Console.WriteLine("----------------------");
                Console.WriteLine("1. Print available devices");
                Console.WriteLine("2. Select device");
                Console.WriteLine("3. Exit");
                Console.WriteLine("----------------------");
                Console.WriteLine("Enter your choice: ");
            }
            else if(menuStage == 1)
            {
                Console.WriteLine("----------------------");
                Console.WriteLine("Available Devices");
                Console.WriteLine("----------------------");

                foreach (var item in devices)
                    Console.WriteLine($"=> {item.value->Name.ToString()}");

                Console.WriteLine("----------------------");
                Console.WriteLine("Press any key to return to main menu");
            }
            else if(menuStage == 2)
            {
                Console.WriteLine("----------------------");
                Console.WriteLine("Select Device");
                Console.WriteLine("----------------------");
                Console.WriteLine("Enter device numer: ");
            }
            else if(menuStage == 3)
            {
                BLE_Device* device = devices[selectedDevice].value;
                Console.WriteLine("----------------------");
                Console.WriteLine("Device Info");
                Console.WriteLine("----------------------");
                Console.WriteLine($"Device name: {device->Name.ToString()}");
                Console.WriteLine($"Device address: {device->Address.ToString("X")}");
                Console.WriteLine("----------------------");
                Console.WriteLine("Available Services:");

                
                for(int i = 0; i < device->Services.length; i++)
                {
                    BLE_Service* service = device->Services.data[i].value;
                    interpreter.decodeServiceUUID.TryGetValue((UInt16)service->UUID, out string serviceName);
                    Console.WriteLine($"=> {i}. Name: {serviceName}, UUID: {((UInt16)service->UUID).ToString("X")}");
                    
                    BLE_Characteristic* characteristic;
                    for(int j = 0; j < service->Characteristic.length; j++)
                    {
                        characteristic = service->Characteristic.data[j].value;
                        interpreter.decodeCharacteristicUUID.TryGetValue((UInt16)characteristic->UUID, out string characteristicName);
                        Console.WriteLine($"===> {j}. Name: {characteristicName}, UUID: {((UInt16)characteristic->UUID).ToString("X")}");
                    }

                }

                Console.WriteLine("----------------------");
                Console.WriteLine("Enter -1 to return or service number to select: ");
            }
            else if(menuStage == 4)
            {
                BLE_Service* service = devices[selectedDevice].value->Services.data[selectedService].value;

                Console.WriteLine("----------------------");
                Console.WriteLine("Service Info");
                Console.WriteLine("----------------------");
                interpreter.decodeServiceUUID.TryGetValue((UInt16)service->UUID, out string serviceName);
                Console.WriteLine($"Service Name: {serviceName}");
                Console.WriteLine($"Service Short UUID: {((UInt16)service->UUID).ToString("X")}");
                Console.WriteLine("----------------------");
                Console.WriteLine("Available Characteristics:");

                for(int i = 0; i < service->Characteristic.length; i++)
                {
                    BLE_Characteristic* characteristic = service->Characteristic.data[i].value;
                    interpreter.decodeCharacteristicUUID.TryGetValue((UInt16)characteristic->UUID, out string characteristicName);
                    Console.WriteLine($"=> {i}. Name: {characteristicName}, UUID: {((UInt16)characteristic->UUID).ToString("X")}");
                }

                Console.WriteLine("----------------------");
                Console.WriteLine("Enter -1 to return or characteristic number to select: ");
            }
            else if(menuStage == 5)
            {
                BLE_Characteristic* characteristic = devices[selectedDevice].value->Services.data[selectedService].value->Characteristic.data[selectedCharacteristic].value;
                Console.WriteLine("----------------------");
                Console.WriteLine("Characteristic Info");
                Console.WriteLine("----------------------");
                interpreter.decodeCharacteristicUUID.TryGetValue((UInt16)characteristic->UUID, out string characteristicName);
                Console.WriteLine($"Characteristic Name: {characteristicName}");
                Console.WriteLine($"Characteristic Short UUID: {((UInt16)characteristic->UUID).ToString("X")}");
                Console.WriteLine("----------------------");
                Console.WriteLine($"IsReadable: {characteristic->IsReadable}");
                Console.WriteLine($"IsWritable: {characteristic->IsWritable}");
                Console.WriteLine($"IsNotifiable: {characteristic->IsNotifiable}");
                Console.WriteLine("----------------------");
                Console.WriteLine("Select action");
                Console.WriteLine("-1. Return");
                Console.WriteLine("1. Read");
                Console.WriteLine("2. Write");
                Console.WriteLine("3. Notify");
                Console.WriteLine("Enter your choice: ");
            }
        }

        public unsafe void OnDeviceFound(Impl.BLE_Device* device)
        {
            devices.Add(new Impl.BLE_Ptr<Impl.BLE_Device> { value = device });
            Console.WriteLine($"[INFO] Found new device: {device->Name}");
            GetServiceInfo(device);
        }

        public unsafe void OnCharacteristicNotify(BLE_Characteristic* sender)
        {
            StringBuilder value = new StringBuilder();

            for (int i = 0; i < sender->Buffer.length; i++)
                value.Append(sender->Buffer.data[i].ToString("X2"));

            Console.WriteLine($"\rNotify value: {value}");
        }
    }
}
