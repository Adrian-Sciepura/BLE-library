using System.Runtime.InteropServices;
using System.Text;

namespace CppBLE.Core
{
    public class Impl
    {
        // -------- STRUCT DECLARATIONS --------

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



        // -------- DELEGATE DECLARATIONS --------

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public unsafe delegate void OnDeviceFoundCallback(BLE_Device* device);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public unsafe delegate void OnCharacteristicNotify(BLE_Characteristic* sender);



        // -------- FUNCTION DECLARATIONS --------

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

    public delegate void OnDeviceFound(BLE_Device device);
    public delegate void OnCharacteristicNotify(BLE_DataBuffer buffer);

    public class BLE_ShortUUID
    {
        private UInt16 _value;
        public UInt16 Value => _value;

        public BLE_ShortUUID(UInt16 value)
        {
            _value = value;
        }

        public string GetCharacteristicName()
        {
            return null;
        }

        public string GetServiceName()
        {
            return null;
        }

        public override string ToString()
        {
            return _value.ToString("X4");
        }
    }

    public class BLE_DataBuffer
    {
        private unsafe readonly Impl.BLE_DataBuffer* _buffer;

        public unsafe Impl.BLE_DataBuffer* RawBuffer => _buffer;
        public int Length
        {
            get
            {
                unsafe
                {
                    return (int)_buffer->length;
                }
            }
        }
        public byte[] Data
        {
            get
            {
                unsafe
                {
                    var arr = new byte[_buffer->length];
                    for (int i = 0; i < _buffer->length; i++)
                        arr[i] = _buffer->data[i];

                    return arr;
                }
            }
        }
        public string DataHex
        {
            get
            {
                unsafe
                {
                    StringBuilder hex = new StringBuilder();
                    for (int i = 0; i < _buffer->length; i++)
                        hex.Append(_buffer->data[i].ToString("X2"));

                    return hex.ToString();
                }
            }
        }
        public string DataBinary
        {
            get
            {
                unsafe
                {
                    StringBuilder binary = new StringBuilder();
                    for (int i = 0; i < _buffer->length; i++)
                        binary.Append(Convert.ToString(_buffer->data[i], 2).PadLeft(8, '0'));

                    return binary.ToString();
                }
            }
        }

        public unsafe BLE_DataBuffer(Impl.BLE_DataBuffer* buffer)
        {
            _buffer = buffer;
        }
    }

    public class BLE_Characteristic
    {
        private unsafe readonly Impl.BLE_Characteristic* _characteristic_impl;
        private Impl.OnCharacteristicNotify _notifyCallback_impl;
        private event OnCharacteristicNotify _notifyEvent;
        private BLE_DataBuffer _buffer;
        private BLE_ShortUUID _uuid;


        public bool IsReadable
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsReadable;
                }
            }
        }
        public bool IsWritable
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsWritable;
                }
            }
        }
        public bool IsNotifiable
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsNotifiable;
                }
            }
        }
        public bool IsNotifying
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsNotifying;
                }
            }
        }
        public BLE_DataBuffer Buffer => _buffer;
        public BLE_ShortUUID UUID => _uuid;
        public string Name => _uuid.GetCharacteristicName();


        private unsafe void CharacteristicNotify(Impl.BLE_Characteristic* sender) => _notifyEvent?.Invoke(_buffer);

        public unsafe BLE_Characteristic(Impl.BLE_Characteristic* characteristic)
        {
            _characteristic_impl = characteristic;
            _buffer = new BLE_DataBuffer(&characteristic->Buffer);
            _notifyCallback_impl = new Impl.OnCharacteristicNotify(CharacteristicNotify);
            Impl.CharacteristicSubscribe(_characteristic_impl, _notifyCallback_impl);
        }
        public BLE_DataBuffer Read()
        {
            unsafe
            {
                Impl.CharacteristicRead(_characteristic_impl);
            }

            return _buffer;
        }
        public void Write()
        {
            throw new NotImplementedException();
        }
    }

    public class BLE_Service
    {
        private unsafe readonly Impl.BLE_Service* _service_impl;
        private BLE_ShortUUID _uuid;


        public BLE_Characteristic[] Characteristics;
        public BLE_ShortUUID UUID => _uuid;
        public string Name => _uuid.GetServiceName();


        public unsafe BLE_Service(Impl.BLE_Service* service)
        {
            _service_impl = service;
            Characteristics = new BLE_Characteristic[service->Characteristic.length];
            _uuid = new BLE_ShortUUID((UInt16)service->UUID);

            for (int i = 0; i < service->Characteristic.length; i++)
                Characteristics[i] = new BLE_Characteristic(service->Characteristic.data[i].value);
        }
    }

    public class BLE_Device
    {
        private unsafe readonly Impl.BLE_Device* _device_impl;
        public BLE_Service[] Services;

        public string Name
        {
            get
            {
                unsafe
                {
                    return _device_impl->Name.ToString();
                }
            }
        }
        public UInt64 Address
        {
            get
            {
                unsafe
                {
                    return _device_impl->Address;
                }
            }
        }

        private void SetupServiceArray()
        {
            unsafe
            {
                if (_device_impl->Services.length == 0)
                    return;

                Services = new BLE_Service[_device_impl->Services.length];
                for (int i = 0; i < _device_impl->Services.length; i++)
                    Services[i] = new BLE_Service(_device_impl->Services.data[i].value);
            }
        }
        public unsafe BLE_Device(Impl.BLE_Device* device)
        {
            _device_impl = device;
            SetupServiceArray();
        }

        public void GetServiceInfo()
        {
            unsafe
            {
                Impl.GetServiceInfo(_device_impl);
                SetupServiceArray();
            }
        }
        public async void GetServiceInfoAsync() => await Task.Run(() => GetServiceInfo());
    }

    public class BLE_Manager
    {
        private Impl.OnDeviceFoundCallback _onDeviceFound_impl;
        public event OnDeviceFound DeviceFound;
        public readonly List<BLE_Device> FoundDevices;

        public BLE_Manager()
        {
            unsafe
            {
                _onDeviceFound_impl = new Impl.OnDeviceFoundCallback(OnDeviceFoundCallback);
                Impl.AddOnDeviceFoundCallback(_onDeviceFound_impl);
            }

            FoundDevices = new List<BLE_Device>();
        }

        public void Setup() => Impl.Setup();
        public void Cleanup() => Impl.Cleanup();
        public void StartSearching() => Impl.StartSearching();
        public void StopSearching() => Impl.StopSearching();

        private unsafe void OnDeviceFoundCallback(Impl.BLE_Device* device)
        {
            var wrappedDevice = new BLE_Device(device);
            FoundDevices.Add(wrappedDevice);
            DeviceFound?.Invoke(wrappedDevice);
        }
    }
}