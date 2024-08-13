#define INCLUDE_NAME_DECODERS

using System.Runtime.InteropServices;
using System.Text;
using CppBLE.DataTypes.Numeric;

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
            public bool IsWritableWithoutResponse;

            public bool IsNotifiable;
            public bool IsNotifying;

            public bool IsIndicatable;
            public bool IsIndicating;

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
        
        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicWriteWithResponse", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe bool CharacteristicWriteWithResponse(BLE_Characteristic* characteristic, UInt32 newBufferSize);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicWriteWithoutResponse", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe bool CharacteristicWriteWithoutResponse(BLE_Characteristic* characteristic, UInt32 newBufferSize);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicNotify", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe void CharacteristicNotify(BLE_Characteristic* characteristic, bool state);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicIndicate", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe void CharacteristicIndicate(BLE_Characteristic* characteristic, bool state);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicSubscribe", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe void CharacteristicSubscribe(BLE_Characteristic* characteristic, [MarshalAs(UnmanagedType.FunctionPtr)] OnCharacteristicNotify callback);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicUnsubscribe", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe void CharacteristicUnsubscribe(BLE_Characteristic* characteristic, [MarshalAs(UnmanagedType.FunctionPtr)] OnCharacteristicNotify callback);

        [DllImport("CppBLE.dll", EntryPoint = "CharacteristicUnsubscribeAll", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe void CharacteristicUnsubscribeAll(BLE_Characteristic* characteristic);
    }

    public delegate void OnDeviceFound(BLE_Device device);
    public delegate void OnCharacteristicBufferUpdate(BLE_Characteristic sender, BLE_DataBuffer buffer);

    public class BLE_ShortUUID
    {
        private UInt16 _value;
        public UInt16 Value => _value;

        private string GetNameFromDecoder(Dictionary<UInt16, BLE_Constants.ItemInfo> decoder, string defaultValue)
            => decoder.TryGetValue(_value, out BLE_Constants.ItemInfo result) ? result.Name : defaultValue;

        public string GetCharacteristicName()
            => GetNameFromDecoder(BLE_Constants.CharacteristicDecode, "Unknown Characteristic");

        public string GetServiceName()
            => GetNameFromDecoder(BLE_Constants.ServiceDecode, "Unknown Service");

        public override string ToString()
            => _value.ToString("X4");

        public BLE_ShortUUID(UInt16 value)
        {
            _value = value;
        }
    }

    public class BLE_DataBuffer
    {
        private unsafe readonly Impl.BLE_DataBuffer* _buffer;

        public static readonly int MaxLength = 128;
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


        public byte GetByte(int offset)
        {
            unsafe
            {
                return _buffer->data[offset];
            }
        }

        // ----- Little Endian -----
        public UInt16 GetUInt16_LE(int offset)
        {
            unsafe
            {
                return (UInt16)(
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public UInt24 GetUInt24_LE(int offset)
        {
            unsafe
            {
                UInt24 value;
                value.Byte0 = _buffer->data[offset + 2];
                value.Byte1 = _buffer->data[offset + 1];
                value.Byte2 = _buffer->data[offset];
                return value;
            }
        }
        public UInt32 GetUInt32_LE(int offset)
        {
            unsafe
            {
                return (UInt32)(
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public UInt48 GetUInt48_LE(int offset)
        {
            unsafe
            {
                return new UInt48()
                {
                    UInt16_0 = (UInt16)(_buffer->data[offset + 5] << 8 | _buffer->data[offset + 4]),
                    UInt16_1 = (UInt16)(_buffer->data[offset + 3] << 8 | _buffer->data[offset + 2]),
                    UInt16_2 = (UInt16)(_buffer->data[offset + 1] << 8 | _buffer->data[offset])
                };
            }
        }
        public UInt64 GetUInt64_LE(int offset)
        {
            unsafe
            {
                return (UInt64)(
                    _buffer->data[offset + 7] << 56 |
                    _buffer->data[offset + 6] << 48 |
                    _buffer->data[offset + 5] << 40 |
                    _buffer->data[offset + 4] << 32 |
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public UInt128 GetUInt128_LE(int offset)
        {
            unsafe
            {
                ulong upper = (ulong)(
                    _buffer->data[offset + 15] << 56 |
                    _buffer->data[offset + 14] << 48 |
                    _buffer->data[offset + 13] << 40 |
                    _buffer->data[offset + 12] << 32 |
                    _buffer->data[offset + 11] << 24 |
                    _buffer->data[offset + 10] << 16 |
                    _buffer->data[offset + 9] << 8 |
                    _buffer->data[offset + 8]);

                ulong lower = (ulong)(
                    _buffer->data[offset + 7] << 56 |
                    _buffer->data[offset + 6] << 48 |
                    _buffer->data[offset + 5] << 40 |
                    _buffer->data[offset + 4] << 32 |
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);

                return new UInt128(upper, lower);
            }
        }

        public Int16 GetInt16_LE(int offset)
        {
            unsafe
            {
                return (Int16)(
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public Int24 GetInt24_LE(int offset)
        {
            unsafe
            {
                return new Int24()
                {
                    Byte0 = _buffer->data[offset + 2],
                    Byte1 = _buffer->data[offset + 1],
                    Byte2 = _buffer->data[offset]
                };
            }
        }
        public Int32 GetInt32_LE(int offset)
        {
            unsafe
            {
                return (Int32)(
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public Int48 GetInt48_LE(int offset)
        {
            unsafe
            {
                return new Int48()
                {
                    UInt16_0 = (UInt16)(_buffer->data[offset + 5] << 8 | _buffer->data[offset + 4]),
                    UInt16_1 = (UInt16)(_buffer->data[offset + 3] << 8 | _buffer->data[offset + 2]),
                    UInt16_2 = (UInt16)(_buffer->data[offset + 1] << 8 | _buffer->data[offset])
                };
            }
        }
        public Int64 GetInt64_LE(int offset)
        {
            unsafe
            {
                return (Int64)(
                    _buffer->data[offset + 7] << 56 |
                    _buffer->data[offset + 6] << 48 |
                    _buffer->data[offset + 5] << 40 |
                    _buffer->data[offset + 4] << 32 |
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);
            }
        }
        public Int128 GetInt128_LE(int offset)
        {
            unsafe
            {
                ulong upper = (ulong)(
                    _buffer->data[offset + 15] << 56 |
                    _buffer->data[offset + 14] << 48 |
                    _buffer->data[offset + 13] << 40 |
                    _buffer->data[offset + 12] << 32 |
                    _buffer->data[offset + 11] << 24 |
                    _buffer->data[offset + 10] << 16 |
                    _buffer->data[offset + 9] << 8 |
                    _buffer->data[offset + 8]);

                ulong lower = (ulong)(
                    _buffer->data[offset + 7] << 56 |
                    _buffer->data[offset + 6] << 48 |
                    _buffer->data[offset + 5] << 40 |
                    _buffer->data[offset + 4] << 32 |
                    _buffer->data[offset + 3] << 24 |
                    _buffer->data[offset + 2] << 16 |
                    _buffer->data[offset + 1] << 8 |
                    _buffer->data[offset]);

                return new Int128(upper, lower);
            }
        }

        // ----- Big Endian -----
        public UInt16 GetUInt16_BE(int offset)
        {
            unsafe
            {
                return *(UInt16*)(_buffer->data + offset);
            }
        }
        public UInt24 GetUInt24_BE(int offset)
        {
            unsafe
            {
                return *(UInt24*)(_buffer->data + offset);
            }
        }
        public UInt32 GetUInt32_BE(int offset)
        {
            unsafe
            {
                return *(UInt32*)(_buffer->data + offset);
            }
        }
        public UInt48 GetUInt48_BE(int offset)
        {
            unsafe
            {
                return *(UInt48*)(_buffer->data + offset);
            }
        }
        public UInt64 GetUInt64_BE(int offset)
        {
            unsafe
            {
                return *(UInt64*)(_buffer->data + offset);
            }
        }
        public UInt128 GetUInt128_BE(int offset)
        {
            unsafe
            {
                return *(UInt128*)(_buffer->data + offset);
            }
        }

        public Int16 GetInt16_BE(int offset)
        {
            unsafe
            {
                return *(Int16*)(_buffer->data + offset);
            }
        }
        public Int24 GetInt24_BE(int offset)
        {
            unsafe
            {
                return *(Int24*)(_buffer->data + offset);
            }
        }
        public Int32 GetInt32_BE(int offset)
        {
            unsafe
            {
                return *(Int32*)(_buffer->data + offset);
            }
        }
        public Int48 GetInt48_BE(int offset)
        {
            unsafe
            {
                return *(Int48*)(_buffer->data + offset);
            }
        }
        public Int64 GetInt64_BE(int offset)
        {
            unsafe
            {
                return *(Int64*)(_buffer->data + offset);
            }
        }
        public Int128 GetInt128_BE(int offset)
        {
            unsafe
            {
                return *(Int128*)(_buffer->data + offset);
            }
        }

        
        // ----- Writing -----
        public bool WriteByteToBuffer(byte value, int offset)
        {
            if (offset >= 128)
                return false;

            unsafe
            {
                _buffer->data[offset] = value;
            }

            return true;
        }
        public bool WriteStructToBuffer<T>(T obj, int offset) where T : struct
        {
            int size = Marshal.SizeOf<T>();

            if (size + offset > 128)
                return false;

            unsafe
            {
                void* objPtr = &obj;
                Buffer.MemoryCopy(objPtr, _buffer->data + offset, 128 - offset, size);
            }

            return true;
        }
        public bool WriteArrayToBuffer(byte[] bytes, int offset)
        {
            if(bytes.Length + offset > 128)
                return false;

            unsafe
            {
                fixed (void* bytesPtr = bytes)
                {
                    Buffer.MemoryCopy(bytesPtr, _buffer->data + offset, 128 - offset, bytes.Length);
                }
            }

            return true;
        }
        public bool WriteOperationToBuffer<T>(byte opCode, T? param) where T: struct
        {
            int sizeOfParam = Marshal.SizeOf<T>();
            if (sizeOfParam + 1 > 128)
                return false;

            unsafe
            {
                _buffer->data[0] = opCode;
                if (param.HasValue)
                {
                    void* paramPtr = &param;
                    Buffer.MemoryCopy(paramPtr, _buffer->data + 1, 128 - 1, sizeOfParam);
                }
            }

            return true;
        }
    }

    public class BLE_Characteristic
    {
        private unsafe readonly Impl.BLE_Characteristic* _characteristic_impl;
        private Impl.OnCharacteristicNotify _notifyCallback_impl;
        private BLE_DataBuffer _buffer;
        private BLE_ShortUUID _uuid;

        public event OnCharacteristicBufferUpdate BufferUpdate;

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
        public bool IsWritableWithoutResponse
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsWritableWithoutResponse;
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
        public bool IsIndicatable
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsIndicatable;
                }
            }
        }
        public bool IsIndicating
        {
            get
            {
                unsafe
                {
                    return _characteristic_impl->IsIndicating;
                }
            }
        }
        public BLE_DataBuffer Buffer => _buffer;
        public BLE_ShortUUID UUID => _uuid;
        public string Name => _uuid.GetCharacteristicName();

        private unsafe void CharacteristicBufferUpdate(Impl.BLE_Characteristic* sender) => BufferUpdate?.Invoke(this, _buffer);

        public unsafe BLE_Characteristic(Impl.BLE_Characteristic* characteristic)
        {
            _characteristic_impl = characteristic;
            _buffer = new BLE_DataBuffer(&characteristic->Buffer);
            _notifyCallback_impl = new Impl.OnCharacteristicNotify(CharacteristicBufferUpdate);
            _uuid = new BLE_ShortUUID((UInt16)characteristic->UUID);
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
        public bool WriteWithResponse(int bytesToWrite)
        {
            unsafe
            {
                return Impl.CharacteristicWriteWithResponse(_characteristic_impl, (UInt32)(bytesToWrite > BLE_DataBuffer.MaxLength ? BLE_DataBuffer.MaxLength : bytesToWrite));
            }
        }
        public bool WriteWithoutResponse(int bytesToWrite)
        {
            unsafe
            {
                return Impl.CharacteristicWriteWithoutResponse(_characteristic_impl, (UInt32)(bytesToWrite > BLE_DataBuffer.MaxLength ? BLE_DataBuffer.MaxLength : bytesToWrite));
            }
        }
        public void Notify(bool state)
        {
            unsafe
            {
                Impl.CharacteristicNotify(_characteristic_impl, state);
            }
        }
        public void Indicate(bool state)
        {
            unsafe
            {
                Impl.CharacteristicIndicate(_characteristic_impl, state);
            }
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

    public static class BLE_Constants
    {
        public struct ItemInfo
        {
            public string Name;
            public string id;
        }

        public static readonly Dictionary<UInt16, ItemInfo> ServiceDecode = new Dictionary<UInt16, ItemInfo>()
        {
            #if INCLUDE_NAME_DECODERS
            { 0x1800, new ItemInfo() { Name = "GAP",                            id = "org.bluetooth.service.gap" } },
            { 0x1801, new ItemInfo() { Name = "GATT",                           id = "org.bluetooth.service.gatt" } },
            { 0x1802, new ItemInfo() { Name = "Immediate Alert",                id = "org.bluetooth.service.immediate_alert" } },
            { 0x1803, new ItemInfo() { Name = "Link Loss",                      id = "org.bluetooth.service.link_loss" } },
            { 0x1804, new ItemInfo() { Name = "Tx Power",                       id = "org.bluetooth.service.tx_power" } },
            { 0x1805, new ItemInfo() { Name = "Current Time",                   id = "org.bluetooth.service.current_time" } },
            { 0x1806, new ItemInfo() { Name = "Reference Time Update",          id = "org.bluetooth.service.reference_time_update" } },
            { 0x1807, new ItemInfo() { Name = "Next DST Change",                id = "org.bluetooth.service.next_dst_change" } },
            { 0x1808, new ItemInfo() { Name = "Glucose",                        id = "org.bluetooth.service.glucose" } },
            { 0x1809, new ItemInfo() { Name = "Health Thermometer",             id = "org.bluetooth.service.health_thermometer" } },
            { 0x180A, new ItemInfo() { Name = "Device Information",             id = "org.bluetooth.service.device_information" } },
            { 0x180D, new ItemInfo() { Name = "Heart Rate",                     id = "org.bluetooth.service.heart_rate" } },
            { 0x180E, new ItemInfo() { Name = "Phone Alert Status",             id = "org.bluetooth.service.phone_alert_status" } },
            { 0x180F, new ItemInfo() { Name = "Battery",                        id = "org.bluetooth.service.battery_service" } },
            { 0x1810, new ItemInfo() { Name = "Blood Pressure",                 id = "org.bluetooth.service.blood_pressure" } },
            { 0x1811, new ItemInfo() { Name = "Alert Notification",             id = "org.bluetooth.service.alert_notification" } },
            { 0x1812, new ItemInfo() { Name = "Human Interface Device",         id = "org.bluetooth.service.human_interface_device" } },
            { 0x1813, new ItemInfo() { Name = "Scan Parameters",                id = "org.bluetooth.service.scan_parameters" } },
            { 0x1814, new ItemInfo() { Name = "Running Speed and Cadence",      id = "org.bluetooth.service.running_speed_and_cadence" } },
            { 0x1815, new ItemInfo() { Name = "Automation IO",                  id = "org.bluetooth.service.automation_io" } },
            { 0x1816, new ItemInfo() { Name = "Cycling Speed and Cadence",      id = "org.bluetooth.service.cycling_speed_and_cadence" } },
            { 0x1818, new ItemInfo() { Name = "Cycling Power",                  id = "org.bluetooth.service.cycling_power" } },
            { 0x1819, new ItemInfo() { Name = "Location and Navigation",        id = "org.bluetooth.service.location_and_navigation" } },
            { 0x181A, new ItemInfo() { Name = "Environmental Sensing",          id = "org.bluetooth.service.environmental_sensing" } },
            { 0x181B, new ItemInfo() { Name = "Body Composition",               id = "org.bluetooth.service.body_composition" } },
            { 0x181C, new ItemInfo() { Name = "User Data",                      id = "org.bluetooth.service.user_data" } },
            { 0x181D, new ItemInfo() { Name = "Weight Scale",                   id = "org.bluetooth.service.weight_scale" } },
            { 0x181E, new ItemInfo() { Name = "Bond Management",                id = "org.bluetooth.service.bond_management" } },
            { 0x181F, new ItemInfo() { Name = "Continuous Glucose Monitoring",  id = "org.bluetooth.service.continuous_glucose_monitoring" } },
            { 0x1820, new ItemInfo() { Name = "Internet Protocol Support",      id = "org.bluetooth.service.internet_protocol_support" } },
            { 0x1821, new ItemInfo() { Name = "Indoor Positioning",             id = "org.bluetooth.service.indoor_positioning" } },
            { 0x1822, new ItemInfo() { Name = "Pulse Oximeter",                 id = "org.bluetooth.service.pulse_oximeter" } },
            { 0x1823, new ItemInfo() { Name = "HTTP Proxy",                     id = "org.bluetooth.service.http_proxy" } },
            { 0x1824, new ItemInfo() { Name = "Transport Discovery",            id = "org.bluetooth.service.transport_discovery" } },
            { 0x1825, new ItemInfo() { Name = "Object Transfer",                id = "org.bluetooth.service.object_transfer" } },
            { 0x1826, new ItemInfo() { Name = "Fitness Machine",                id = "org.bluetooth.service.fitness_machine" } },
            { 0x1827, new ItemInfo() { Name = "Mesh Provisioning",              id = "org.bluetooth.service.mesh_provisioning" } },
            { 0x1828, new ItemInfo() { Name = "Mesh Proxy",                     id = "org.bluetooth.service.mesh_proxy" } },
            { 0x1829, new ItemInfo() { Name = "Reconnection Configuration",     id = "org.bluetooth.service.reconnection_configuration" } },
            { 0x183A, new ItemInfo() { Name = "Insulin Delivery",               id = "org.bluetooth.service.insulin_delivery" } },
            { 0x183B, new ItemInfo() { Name = "Binary Sensor",                  id = "org.bluetooth.service.binary_sensor" } },
            { 0x183C, new ItemInfo() { Name = "Emergency Configuration",        id = "org.bluetooth.service.emergency_configuration" } },
            { 0x183D, new ItemInfo() { Name = "Authorization Control",          id = "org.bluetooth.service.authorization_control" } },
            { 0x183E, new ItemInfo() { Name = "Physical Activity Monitor",      id = "org.bluetooth.service.physical_activity_monitor" } },
            { 0x183F, new ItemInfo() { Name = "Elapsed Time",                   id = "org.bluetooth.service.elapsed_time" } },
            { 0x1840, new ItemInfo() { Name = "Generic Health Sensor",          id = "org.bluetooth.service.generic_health_sensor" } },
            { 0x1843, new ItemInfo() { Name = "Audio Input Control",            id = "org.bluetooth.service.audio_input_control" } },
            { 0x1844, new ItemInfo() { Name = "Volume Control",                 id = "org.bluetooth.service.volume_control" } },
            { 0x1845, new ItemInfo() { Name = "Volume Offset Control",          id = "org.bluetooth.service.volume_offset" } },
            { 0x1846, new ItemInfo() { Name = "Coordinated Set Identification", id = "org.bluetooth.service.coordinated_set_identification" } },
            { 0x1847, new ItemInfo() { Name = "Device Time",                    id = "org.bluetooth.service.device_time" } },
            { 0x1848, new ItemInfo() { Name = "Media Control",                  id = "org.bluetooth.service.media_control" } },
            { 0x1849, new ItemInfo() { Name = "Generic Media Control",          id = "org.bluetooth.service.generic_media_control" } },
            { 0x184A, new ItemInfo() { Name = "Constant Tone Extension",        id = "org.bluetooth.service.constant_tone_extension" } },
            { 0x184B, new ItemInfo() { Name = "Telephone Bearer",               id = "org.bluetooth.service.telephone_bearer" } },
            { 0x184C, new ItemInfo() { Name = "Generic Telephone Bearer",       id = "org.bluetooth.service.generic_telephone_bearer" } },
            { 0x184D, new ItemInfo() { Name = "Microphone Control",             id = "org.bluetooth.service.microphone_control" } },
            { 0x184E, new ItemInfo() { Name = "Audio Stream Control",           id = "org.bluetooth.service.audio_stream_control" } },
            { 0x184F, new ItemInfo() { Name = "Broadcast Audio Scan",           id = "org.bluetooth.service.broadcast_audio_scan" } },
            { 0x1850, new ItemInfo() { Name = "Published Audio Capabilities",   id = "org.bluetooth.service.published_audio_capabilities" } },
            { 0x1851, new ItemInfo() { Name = "Basic Audio Announcement",       id = "org.bluetooth.service.basic_audio_announcement" } },
            { 0x1852, new ItemInfo() { Name = "Broadcast Audio Announcement",   id = "org.bluetooth.service.broadcast_audio_announcement" } },
            { 0x1853, new ItemInfo() { Name = "Common Audio",                   id = "org.bluetooth.service.common_audio" } },
            { 0x1854, new ItemInfo() { Name = "Hearing Access",                 id = "org.bluetooth.service.hearing_access" } },
            { 0x1855, new ItemInfo() { Name = "Telephony and Media Audio",      id = "org.bluetooth.service.telephony_and_media_audio" } },
            { 0x1856, new ItemInfo() { Name = "Public Broadcast Announcement",  id = "org.bluetooth.service.public_broadcast_announcement" } },
            { 0x1857, new ItemInfo() { Name = "Electronic Shelf Label",         id = "org.bluetooth.service.electronic_shelf_label" } },
            { 0x1858, new ItemInfo() { Name = "Gaming Audio",                   id = "org.bluetooth.service.gaming_audio" } },
            { 0x1859, new ItemInfo() { Name = "Mesh Proxy Solicitation",        id = "org.bluetooth.service.mesh_proxy_solicitation" } },
            #endif
        };

        public static readonly Dictionary<UInt16, ItemInfo> CharacteristicDecode = new Dictionary<UInt16, ItemInfo>()
        {
            #if INCLUDE_NAME_DECODERS
            { 0x2A00, new ItemInfo() { Name = "Device Name",                                                id = "org.bluetooth.characteristic.gap.device_name" } },
            { 0x2A01, new ItemInfo() { Name = "Appearance",                                                 id = "org.bluetooth.characteristic.gap.appearance" } },
            { 0x2A02, new ItemInfo() { Name = "Peripheral Privacy Flag",                                    id = "org.bluetooth.characteristic.gap.peripheral_privacy_flag" } },
            { 0x2A03, new ItemInfo() { Name = "Reconnection Address",                                       id = "org.bluetooth.characteristic.gap.reconnection_address" } },
            { 0x2A04, new ItemInfo() { Name = "Peripheral Preferred Connection Parameters",                 id = "org.bluetooth.characteristic.gap.peripheral_preferred_connection_parameters" } },
            { 0x2A05, new ItemInfo() { Name = "Service Changed",                                            id = "org.bluetooth.characteristic.gatt.service_changed" } },
            { 0x2A06, new ItemInfo() { Name = "Alert Level",                                                id = "org.bluetooth.characteristic.alert_level" } },
            { 0x2A07, new ItemInfo() { Name = "Tx Power Level",                                             id = "org.bluetooth.characteristic.tx_power_level" } },
            { 0x2A08, new ItemInfo() { Name = "Date Time",                                                  id = "org.bluetooth.characteristic.date_time" } },
            { 0x2A09, new ItemInfo() { Name = "Day of Week",                                                id = "org.bluetooth.characteristic.day_of_week" } },
            { 0x2A0A, new ItemInfo() { Name = "Day Date Time",                                              id = "org.bluetooth.characteristic.day_date_time" } },
            { 0x2A0C, new ItemInfo() { Name = "Exact Time 256",                                             id = "org.bluetooth.characteristic.exact_time_256" } },
            { 0x2A0D, new ItemInfo() { Name = "DST Offset",                                                 id = "org.bluetooth.characteristic.dst_offset" } },
            { 0x2A0E, new ItemInfo() { Name = "Time Zone",                                                  id = "org.bluetooth.characteristic.time_zone" } },
            { 0x2A0F, new ItemInfo() { Name = "Local Time Information",                                     id = "org.bluetooth.characteristic.local_time_information" } },
            { 0x2A11, new ItemInfo() { Name = "Time with DST",                                              id = "org.bluetooth.characteristic.time_with_dst" } },
            { 0x2A12, new ItemInfo() { Name = "Time Accuracy",                                              id = "org.bluetooth.characteristic.time_accuracy" } },
            { 0x2A13, new ItemInfo() { Name = "Time Source",                                                id = "org.bluetooth.characteristic.time_source" } },
            { 0x2A14, new ItemInfo() { Name = "Reference Time Information",                                 id = "org.bluetooth.characteristic.reference_time_information" } },
            { 0x2A16, new ItemInfo() { Name = "Time Update Control Point",                                  id = "org.bluetooth.characteristic.time_update_control_point" } },
            { 0x2A17, new ItemInfo() { Name = "Time Update State",                                          id = "org.bluetooth.characteristic.time_update_state" } },
            { 0x2A18, new ItemInfo() { Name = "Glucose Measurement",                                        id = "org.bluetooth.characteristic.glucose_measurement" } },
            { 0x2A19, new ItemInfo() { Name = "Battery Level",                                              id = "org.bluetooth.characteristic.battery_level" } },
            { 0x2A1C, new ItemInfo() { Name = "Temperature Measurement",                                    id = "org.bluetooth.characteristic.temperature_measurement" } },
            { 0x2A1D, new ItemInfo() { Name = "Temperature Type",                                           id = "org.bluetooth.characteristic.temperature_type" } },
            { 0x2A1E, new ItemInfo() { Name = "Intermediate Temperature",                                   id = "org.bluetooth.characteristic.intermediate_temperature" } },
            { 0x2A21, new ItemInfo() { Name = "Measurement Interval",                                       id = "org.bluetooth.characteristic.measurement_interval" } },
            { 0x2A22, new ItemInfo() { Name = "Boot Keyboard Input Report",                                 id = "org.bluetooth.characteristic.boot_keyboard_input_report" } },
            { 0x2A23, new ItemInfo() { Name = "System ID",                                                  id = "org.bluetooth.characteristic.system_id" } },
            { 0x2A24, new ItemInfo() { Name = "Model Number String",                                        id = "org.bluetooth.characteristic.model_number_string" } },
            { 0x2A25, new ItemInfo() { Name = "Serial Number String",                                       id = "org.bluetooth.characteristic.serial_number_string" } },
            { 0x2A26, new ItemInfo() { Name = "Firmware Revision String",                                   id = "org.bluetooth.characteristic.firmware_revision_string" } },
            { 0x2A27, new ItemInfo() { Name = "Hardware Revision String",                                   id = "org.bluetooth.characteristic.hardware_revision_string" } },
            { 0x2A28, new ItemInfo() { Name = "Software Revision String",                                   id = "org.bluetooth.characteristic.software_revision_string" } },
            { 0x2A29, new ItemInfo() { Name = "Manufacturer Name String",                                   id = "org.bluetooth.characteristic.manufacturer_name_string" } },
            { 0x2A2A, new ItemInfo() { Name = "IEEE 11073-20601 Regulatory Certification Data List",        id = "org.bluetooth.characteristic.ieee_11073-20601_regulatory_certification_data_list" } },
            { 0x2A2B, new ItemInfo() { Name = "Current Time",                                               id = "org.bluetooth.characteristic.current_time" } },
            { 0x2A2C, new ItemInfo() { Name = "Magnetic Declination",                                       id = "org.bluetooth.characteristic.magnetic_declination" } },
            { 0x2A31, new ItemInfo() { Name = "Scan Refresh",                                               id = "org.bluetooth.characteristic.scan_refresh" } },
            { 0x2A32, new ItemInfo() { Name = "Boot Keyboard Output Report",                                id = "org.bluetooth.characteristic.boot_keyboard_output_report" } },
            { 0x2A33, new ItemInfo() { Name = "Boot Mouse Input Report",                                    id = "org.bluetooth.characteristic.boot_mouse_input_report" } },
            { 0x2A34, new ItemInfo() { Name = "Glucose Measurement Context",                                id = "org.bluetooth.characteristic.glucose_measurement_context" } },
            { 0x2A35, new ItemInfo() { Name = "Blood Pressure Measurement",                                 id = "org.bluetooth.characteristic.blood_pressure_measurement" } },
            { 0x2A36, new ItemInfo() { Name = "Intermediate Cuff Pressure",                                 id = "org.bluetooth.characteristic.intermediate_cuff_pressure" } },
            { 0x2A37, new ItemInfo() { Name = "Heart Rate Measurement",                                     id = "org.bluetooth.characteristic.heart_rate_measurement" } },
            { 0x2A38, new ItemInfo() { Name = "Body Sensor Location",                                       id = "org.bluetooth.characteristic.body_sensor_location" } },
            { 0x2A39, new ItemInfo() { Name = "Heart Rate Control Point",                                   id = "org.bluetooth.characteristic.heart_rate_control_point" } },
            { 0x2A3F, new ItemInfo() { Name = "Alert Status",                                               id = "org.bluetooth.characteristic.alert_status" } },
            { 0x2A40, new ItemInfo() { Name = "Ringer Control Point",                                       id = "org.bluetooth.characteristic.ringer_control_point" } },
            { 0x2A41, new ItemInfo() { Name = "Ringer Setting",                                             id = "org.bluetooth.characteristic.ringer_setting" } },
            { 0x2A42, new ItemInfo() { Name = "Alert Category ID Bit Mask",                                 id = "org.bluetooth.characteristic.alert_category_id_bit_mask" } },
            { 0x2A43, new ItemInfo() { Name = "Alert Category ID",                                          id = "org.bluetooth.characteristic.alert_category_id" } },
            { 0x2A44, new ItemInfo() { Name = "Alert Notification Control Point",                           id = "org.bluetooth.characteristic.alert_notification_control_point" } },
            { 0x2A45, new ItemInfo() { Name = "Unread Alert Status",                                        id = "org.bluetooth.characteristic.unread_alert_status" } },
            { 0x2A46, new ItemInfo() { Name = "New Alert",                                                  id = "org.bluetooth.characteristic.new_alert" } },
            { 0x2A47, new ItemInfo() { Name = "Supported New Alert Category",                               id = "org.bluetooth.characteristic.supported_new_alert_category" } },
            { 0x2A48, new ItemInfo() { Name = "Supported Unread Alert Category",                            id = "org.bluetooth.characteristic.supported_unread_alert_category" } },
            { 0x2A49, new ItemInfo() { Name = "Blood Pressure Feature",                                     id = "org.bluetooth.characteristic.blood_pressure_feature" } },
            { 0x2A4A, new ItemInfo() { Name = "HID Information",                                            id = "org.bluetooth.characteristic.hid_information" } },
            { 0x2A4B, new ItemInfo() { Name = "Report Map",                                                 id = "org.bluetooth.characteristic.report_map" } },
            { 0x2A4C, new ItemInfo() { Name = "HID Control Point",                                          id = "org.bluetooth.characteristic.hid_control_point" } },
            { 0x2A4D, new ItemInfo() { Name = "Report",                                                     id = "org.bluetooth.characteristic.report" } },
            { 0x2A4E, new ItemInfo() { Name = "Protocol Mode",                                              id = "org.bluetooth.characteristic.protocol_mode" } },
            { 0x2A4F, new ItemInfo() { Name = "Scan Interval Window",                                       id = "org.bluetooth.characteristic.scan_interval_window" } },
            { 0x2A50, new ItemInfo() { Name = "PnP ID",                                                     id = "org.bluetooth.characteristic.pnp_id" } },
            { 0x2A51, new ItemInfo() { Name = "Glucose Feature",                                            id = "org.bluetooth.characteristic.glucose_feature" } },
            { 0x2A52, new ItemInfo() { Name = "Record Access Control Point",                                id = "org.bluetooth.characteristic.record_access_control_point" } },
            { 0x2A53, new ItemInfo() { Name = "RSC Measurement",                                            id = "org.bluetooth.characteristic.rsc_measurement" } },
            { 0x2A54, new ItemInfo() { Name = "RSC Feature",                                                id = "org.bluetooth.characteristic.rsc_feature" } },
            { 0x2A55, new ItemInfo() { Name = "SC Control Point",                                           id = "org.bluetooth.characteristic.sc_control_point" } },
            { 0x2A5A, new ItemInfo() { Name = "Aggregate",                                                  id = "org.bluetooth.characteristic.aggregate" } },
            { 0x2A5B, new ItemInfo() { Name = "CSC Measurement",                                            id = "org.bluetooth.characteristic.csc_measurement" } },
            { 0x2A5C, new ItemInfo() { Name = "CSC Feature",                                                id = "org.bluetooth.characteristic.csc_feature" } },
            { 0x2A5D, new ItemInfo() { Name = "Sensor Location",                                            id = "org.bluetooth.characteristic.sensor_location" } },
            { 0x2A5E, new ItemInfo() { Name = "PLX Spot-Check Measurement",                                 id = "org.bluetooth.characteristic.plx_spot_check_measurement" } },
            { 0x2A5F, new ItemInfo() { Name = "PLX Continuous Measurement",                                 id = "org.bluetooth.characteristic.plx_continuous_measurement" } },
            { 0x2A60, new ItemInfo() { Name = "PLX Features",                                               id = "org.bluetooth.characteristic.plx_features" } },
            { 0x2A63, new ItemInfo() { Name = "Cycling Power Measurement",                                  id = "org.bluetooth.characteristic.cycling_power_measurement" } },
            { 0x2A64, new ItemInfo() { Name = "Cycling Power Vector",                                       id = "org.bluetooth.characteristic.cycling_power_vector" } },
            { 0x2A65, new ItemInfo() { Name = "Cycling Power Feature",                                      id = "org.bluetooth.characteristic.cycling_power_feature" } },
            { 0x2A66, new ItemInfo() { Name = "Cycling Power Control Point",                                id = "org.bluetooth.characteristic.cycling_power_control_point" } },
            { 0x2A67, new ItemInfo() { Name = "Location and Speed",                                         id = "org.bluetooth.characteristic.location_and_speed" } },
            { 0x2A68, new ItemInfo() { Name = "Navigation",                                                 id = "org.bluetooth.characteristic.navigation" } },
            { 0x2A69, new ItemInfo() { Name = "Position Quality",                                           id = "org.bluetooth.characteristic.position_quality" } },
            { 0x2A6A, new ItemInfo() { Name = "LN Feature",                                                 id = "org.bluetooth.characteristic.ln_feature" } },
            { 0x2A6B, new ItemInfo() { Name = "LN Control Point",                                           id = "org.bluetooth.characteristic.ln_control_point" } },
            { 0x2A6C, new ItemInfo() { Name = "Elevation",                                                  id = "org.bluetooth.characteristic.elevation" } },
            { 0x2A6D, new ItemInfo() { Name = "Pressure",                                                   id = "org.bluetooth.characteristic.pressure" } },
            { 0x2A6E, new ItemInfo() { Name = "Temperature",                                                id = "org.bluetooth.characteristic.temperature" } },
            { 0x2A6F, new ItemInfo() { Name = "Humidity",                                                   id = "org.bluetooth.characteristic.humidity" } },
            { 0x2A70, new ItemInfo() { Name = "True Wind Speed",                                            id = "org.bluetooth.characteristic.true_wind_speed" } },
            { 0x2A71, new ItemInfo() { Name = "True Wind Direction",                                        id = "org.bluetooth.characteristic.true_wind_direction" } },
            { 0x2A72, new ItemInfo() { Name = "Apparent Wind Speed",                                        id = "org.bluetooth.characteristic.apparent_wind_speed" } },
            { 0x2A73, new ItemInfo() { Name = "Apparent Wind Direction",                                    id = "org.bluetooth.characteristic.apparent_wind_direction" } },
            { 0x2A74, new ItemInfo() { Name = "Gust Factor",                                                id = "org.bluetooth.characteristic.gust_factor" } },
            { 0x2A75, new ItemInfo() { Name = "Pollen Concentration",                                       id = "org.bluetooth.characteristic.pollen_concentration" } },
            { 0x2A76, new ItemInfo() { Name = "UV Index",                                                   id = "org.bluetooth.characteristic.uv_index" } },
            { 0x2A77, new ItemInfo() { Name = "Irradiance",                                                 id = "org.bluetooth.characteristic.irradiance" } },
            { 0x2A78, new ItemInfo() { Name = "Rainfall",                                                   id = "org.bluetooth.characteristic.rainfall" } },
            { 0x2A79, new ItemInfo() { Name = "Wind Chill",                                                 id = "org.bluetooth.characteristic.wind_chill" } },
            { 0x2A7A, new ItemInfo() { Name = "Heat Index",                                                 id = "org.bluetooth.characteristic.heat_index" } },
            { 0x2A7B, new ItemInfo() { Name = "Dew Point",                                                  id = "org.bluetooth.characteristic.dew_point" } },
            { 0x2A7D, new ItemInfo() { Name = "Descriptor Value Changed",                                   id = "org.bluetooth.characteristic.descriptor_value_changed" } },
            { 0x2A7E, new ItemInfo() { Name = "Aerobic Heart Rate Lower Limit",                             id = "org.bluetooth.characteristic.aerobic_heart_rate_lower_limit" } },
            { 0x2A7F, new ItemInfo() { Name = "Aerobic Threshold",                                          id = "org.bluetooth.characteristic.aerobic_threshold" } },
            { 0x2A80, new ItemInfo() { Name = "Age",                                                        id = "org.bluetooth.characteristic.age" } },
            { 0x2A81, new ItemInfo() { Name = "Anaerobic Heart Rate Lower Limit",                           id = "org.bluetooth.characteristic.anaerobic_heart_rate_lower_limit" } },
            { 0x2A82, new ItemInfo() { Name = "Anaerobic Heart Rate Upper Limit",                           id = "org.bluetooth.characteristic.anaerobic_heart_rate_upper_limit" } },
            { 0x2A83, new ItemInfo() { Name = "Anaerobic Threshold",                                        id = "org.bluetooth.characteristic.anaerobic_threshold" } },
            { 0x2A84, new ItemInfo() { Name = "Aerobic Heart Rate Upper Limit",                             id = "org.bluetooth.characteristic.aerobic_heart_rate_upper_limit" } },
            { 0x2A85, new ItemInfo() { Name = "Date of Birth",                                              id = "org.bluetooth.characteristic.date_of_birth" } },
            { 0x2A86, new ItemInfo() { Name = "Date of Threshold Assessment",                               id = "org.bluetooth.characteristic.date_of_threshold_assessment" } },
            { 0x2A87, new ItemInfo() { Name = "Email Address",                                              id = "org.bluetooth.characteristic.email_address" } },
            { 0x2A88, new ItemInfo() { Name = "Fat Burn Heart Rate Lower Limit",                            id = "org.bluetooth.characteristic.fat_burn_heart_rate_lower_limit" } },
            { 0x2A89, new ItemInfo() { Name = "Fat Burn Heart Rate Upper Limit",                            id = "org.bluetooth.characteristic.fat_burn_heart_rate_upper_limit" } },
            { 0x2A8A, new ItemInfo() { Name = "First Name",                                                 id = "org.bluetooth.characteristic.first_name" } },
            { 0x2A8B, new ItemInfo() { Name = "Five Zone Heart Rate Limits",                                id = "org.bluetooth.characteristic.five_zone_heart_rate_limits" } },
            { 0x2A8C, new ItemInfo() { Name = "Gender",                                                     id = "org.bluetooth.characteristic.gender" } },
            { 0x2A8D, new ItemInfo() { Name = "Heart Rate Max",                                             id = "org.bluetooth.characteristic.heart_rate_max" } },
            { 0x2A8E, new ItemInfo() { Name = "Height",                                                     id = "org.bluetooth.characteristic.height" } },
            { 0x2A8F, new ItemInfo() { Name = "Hip Circumference",                                          id = "org.bluetooth.characteristic.hip_circumference" } },
            { 0x2A90, new ItemInfo() { Name = "Last Name",                                                  id = "org.bluetooth.characteristic.last_name" } },
            { 0x2A91, new ItemInfo() { Name = "Maximum Recommended Heart Rate",                             id = "org.bluetooth.characteristic.maximum_recommended_heart_rate" } },
            { 0x2A92, new ItemInfo() { Name = "Resting Heart Rate",                                         id = "org.bluetooth.characteristic.resting_heart_rate" } },
            { 0x2A93, new ItemInfo() { Name = "Sport Type for Aerobic and Anaerobic Thresholds",            id = "org.bluetooth.characteristic.sport_type_for_aerobic_and_anaerobic_thresholds" } },
            { 0x2A94, new ItemInfo() { Name = "Three Zone Heart Rate Limits",                               id = "org.bluetooth.characteristic.three_zone_heart_rate_limits" } },
            { 0x2A95, new ItemInfo() { Name = "Two Zone Heart Rate Limits",                                 id = "org.bluetooth.characteristic.two_zone_heart_rate_limits" } },
            { 0x2A96, new ItemInfo() { Name = "VO2 Max",                                                    id = "org.bluetooth.characteristic.vo2_max" } },
            { 0x2A97, new ItemInfo() { Name = "Waist Circumference",                                        id = "org.bluetooth.characteristic.waist_circumference" } },
            { 0x2A98, new ItemInfo() { Name = "Weight",                                                     id = "org.bluetooth.characteristic.weight" } },
            { 0x2A99, new ItemInfo() { Name = "Database Change Increment",                                  id = "org.bluetooth.characteristic.database_change_increment" } },
            { 0x2A9A, new ItemInfo() { Name = "User Index",                                                 id = "org.bluetooth.characteristic.user_index" } },
            { 0x2A9B, new ItemInfo() { Name = "Body Composition Feature",                                   id = "org.bluetooth.characteristic.body_composition_feature" } },
            { 0x2A9C, new ItemInfo() { Name = "Body Composition Measurement",                               id = "org.bluetooth.characteristic.body_composition_measurement" } },
            { 0x2A9D, new ItemInfo() { Name = "Weight Measurement",                                         id = "org.bluetooth.characteristic.weight_measurement" } },
            { 0x2A9E, new ItemInfo() { Name = "Weight Scale Feature",                                       id = "org.bluetooth.characteristic.weight_scale_feature" } },
            { 0x2A9F, new ItemInfo() { Name = "User Control Point",                                         id = "org.bluetooth.characteristic.user_control_point" } },
            { 0x2AA0, new ItemInfo() { Name = "Magnetic Flux Density - 2D",                                 id = "org.bluetooth.characteristic.magnetic_flux_density_2d" } },
            { 0x2AA1, new ItemInfo() { Name = "Magnetic Flux Density - 3D",                                 id = "org.bluetooth.characteristic.magnetic_flux_density_3d" } },
            { 0x2AA2, new ItemInfo() { Name = "Language",                                                   id = "org.bluetooth.characteristic.language" } },
            { 0x2AA3, new ItemInfo() { Name = "Barometric Pressure Trend",                                  id = "org.bluetooth.characteristic.barometric_pressure_trend" } },
            { 0x2AA4, new ItemInfo() { Name = "Bond Management Control Point",                              id = "org.bluetooth.characteristic.bond_management_control_point" } },
            { 0x2AA5, new ItemInfo() { Name = "Bond Management Feature",                                    id = "org.bluetooth.characteristic.bond_management_feature" } },
            { 0x2AA6, new ItemInfo() { Name = "Central Address Resolution",                                 id = "org.bluetooth.characteristic.gap.central_address_resolution" } },
            { 0x2AA7, new ItemInfo() { Name = "CGM Measurement",                                            id = "org.bluetooth.characteristic.cgm_measurement" } },
            { 0x2AA8, new ItemInfo() { Name = "CGM Feature",                                                id = "org.bluetooth.characteristic.cgm_feature" } },
            { 0x2AA9, new ItemInfo() { Name = "CGM Status",                                                 id = "org.bluetooth.characteristic.cgm_status" } },
            { 0x2AAA, new ItemInfo() { Name = "CGM Session Start Time",                                     id = "org.bluetooth.characteristic.cgm_session_start_time" } },
            { 0x2AAB, new ItemInfo() { Name = "CGM Session Run Time",                                       id = "org.bluetooth.characteristic.cgm_session_run_time" } },
            { 0x2AAC, new ItemInfo() { Name = "CGM Specific Ops Control Point",                             id = "org.bluetooth.characteristic.cgm_specific_ops_control_point" } },
            { 0x2AAD, new ItemInfo() { Name = "Indoor Positioning Configuration",                           id = "org.bluetooth.characteristic.indoor_positioning_configuration" } },
            { 0x2AAE, new ItemInfo() { Name = "Latitude",                                                   id = "org.bluetooth.characteristic.latitude" } },
            { 0x2AAF, new ItemInfo() { Name = "Longitude",                                                  id = "org.bluetooth.characteristic.longitude" } },
            { 0x2AB0, new ItemInfo() { Name = "Local North Coordinate",                                     id = "org.bluetooth.characteristic.local_north_coordinate" } },
            { 0x2AB1, new ItemInfo() { Name = "Local East Coordinate",                                      id = "org.bluetooth.characteristic.local_east_coordinate" } },
            { 0x2AB2, new ItemInfo() { Name = "Floor Number",                                               id = "org.bluetooth.characteristic.floor_number" } },
            { 0x2AB3, new ItemInfo() { Name = "Altitude",                                                   id = "org.bluetooth.characteristic.altitude" } },
            { 0x2AB4, new ItemInfo() { Name = "Uncertainty",                                                id = "org.bluetooth.characteristic.uncertainty" } },
            { 0x2AB5, new ItemInfo() { Name = "Location Name",                                              id = "org.bluetooth.characteristic.location_name" } },
            { 0x2AB6, new ItemInfo() { Name = "URI",                                                        id = "org.bluetooth.characteristic.uri" } },
            { 0x2AB7, new ItemInfo() { Name = "HTTP Headers",                                               id = "org.bluetooth.characteristic.http_headers" } },
            { 0x2AB8, new ItemInfo() { Name = "HTTP Status Code",                                           id = "org.bluetooth.characteristic.http_status_code" } },
            { 0x2AB9, new ItemInfo() { Name = "HTTP Entity Body",                                           id = "org.bluetooth.characteristic.http_entity_body" } },
            { 0x2ABA, new ItemInfo() { Name = "HTTP Control Point",                                         id = "org.bluetooth.characteristic.http_control_point" } },
            { 0x2ABB, new ItemInfo() { Name = "HTTPS Security",                                             id = "org.bluetooth.characteristic.https_security" } },
            { 0x2ABC, new ItemInfo() { Name = "TDS Control Point",                                          id = "org.bluetooth.characteristic.tds_control_point" } },
            { 0x2ABD, new ItemInfo() { Name = "OTS Feature",                                                id = "org.bluetooth.characteristic.ots_feature" } },
            { 0x2ABE, new ItemInfo() { Name = "Object Name",                                                id = "org.bluetooth.characteristic.object_name" } },
            { 0x2ABF, new ItemInfo() { Name = "Object Type",                                                id = "org.bluetooth.characteristic.object_type" } },
            { 0x2AC0, new ItemInfo() { Name = "Object Size",                                                id = "org.bluetooth.characteristic.object_size" } },
            { 0x2AC1, new ItemInfo() { Name = "Object First-Created",                                       id = "org.bluetooth.characteristic.object_first_created" } },
            { 0x2AC2, new ItemInfo() { Name = "Object Last-Modified",                                       id = "org.bluetooth.characteristic.object_last_modified" } },
            { 0x2AC3, new ItemInfo() { Name = "Object ID",                                                  id = "org.bluetooth.characteristic.object_id" } },
            { 0x2AC4, new ItemInfo() { Name = "Object Properties",                                          id = "org.bluetooth.characteristic.object_properties" } },
            { 0x2AC5, new ItemInfo() { Name = "Object Action Control Point",                                id = "org.bluetooth.characteristic.object_action_control_point" } },
            { 0x2AC6, new ItemInfo() { Name = "Object List Control Point",                                  id = "org.bluetooth.characteristic.object_list_control_point" } },
            { 0x2AC7, new ItemInfo() { Name = "Object List Filter",                                         id = "org.bluetooth.characteristic.object_list_filter" } },
            { 0x2AC8, new ItemInfo() { Name = "Object Changed",                                             id = "org.bluetooth.characteristic.object_changed" } },
            { 0x2AC9, new ItemInfo() { Name = "Resolvable Private Address Only",                            id = "org.bluetooth.characteristic.resolvable_private_address_only" } },
            { 0x2ACC, new ItemInfo() { Name = "Fitness Machine Feature",                                    id = "org.bluetooth.characteristic.fitness_machine_feature" } },
            { 0x2ACD, new ItemInfo() { Name = "Treadmill Data",                                             id = "org.bluetooth.characteristic.treadmill_data" } },
            { 0x2ACE, new ItemInfo() { Name = "Cross Trainer Data",                                         id = "org.bluetooth.characteristic.cross_trainer_data" } },
            { 0x2ACF, new ItemInfo() { Name = "Step Climber Data",                                          id = "org.bluetooth.characteristic.step_climber_data" } },
            { 0x2AD0, new ItemInfo() { Name = "Stair Climber Data",                                         id = "org.bluetooth.characteristic.stair_climber_data" } },
            { 0x2AD1, new ItemInfo() { Name = "Rower Data",                                                 id = "org.bluetooth.characteristic.rower_data" } },
            { 0x2AD2, new ItemInfo() { Name = "Indoor Bike Data",                                           id = "org.bluetooth.characteristic.indoor_bike_data" } },
            { 0x2AD3, new ItemInfo() { Name = "Training Status",                                            id = "org.bluetooth.characteristic.training_status" } },
            { 0x2AD4, new ItemInfo() { Name = "Supported Speed Range",                                      id = "org.bluetooth.characteristic.supported_speed_range" } },
            { 0x2AD5, new ItemInfo() { Name = "Supported Inclination Range",                                id = "org.bluetooth.characteristic.supported_inclination_range" } },
            { 0x2AD6, new ItemInfo() { Name = "Supported Resistance Level Range",                           id = "org.bluetooth.characteristic.supported_resistance_level_range" } },
            { 0x2AD7, new ItemInfo() { Name = "Supported Heart Rate Range",                                 id = "org.bluetooth.characteristic.supported_heart_rate_range" } },
            { 0x2AD8, new ItemInfo() { Name = "Supported Power Range",                                      id = "org.bluetooth.characteristic.supported_power_range" } },
            { 0x2AD9, new ItemInfo() { Name = "Fitness Machine Control Point",                              id = "org.bluetooth.characteristic.fitness_machine_control_point" } },
            { 0x2ADA, new ItemInfo() { Name = "Fitness Machine Status",                                     id = "org.bluetooth.characteristic.fitness_machine_status" } },
            { 0x2ADB, new ItemInfo() { Name = "Mesh Provisioning Data In",                                  id = "org.bluetooth.characteristic.mesh_provisioning_data_in" } },
            { 0x2ADC, new ItemInfo() { Name = "Mesh Provisioning Data Out",                                 id = "org.bluetooth.characteristic.mesh_provisioning_data_out" } },
            { 0x2ADD, new ItemInfo() { Name = "Mesh Proxy Data In",                                         id = "org.bluetooth.characteristic.mesh_proxy_data_in" } },
            { 0x2ADE, new ItemInfo() { Name = "Mesh Proxy Data Out",                                        id = "org.bluetooth.characteristic.mesh_proxy_data_out" } },
            { 0x2AE0, new ItemInfo() { Name = "Average Current",                                            id = "org.bluetooth.characteristic.average_current" } },
            { 0x2AE1, new ItemInfo() { Name = "Average Voltage",                                            id = "org.bluetooth.characteristic.average_voltage" } },
            { 0x2AE2, new ItemInfo() { Name = "Boolean",                                                    id = "org.bluetooth.characteristic.boolean" } },
            { 0x2AE3, new ItemInfo() { Name = "Chromatic Distance from Planckian",                          id = "org.bluetooth.characteristic.chromatic_distance_from_planckian" } },
            { 0x2AE4, new ItemInfo() { Name = "Chromaticity Coordinates",                                   id = "org.bluetooth.characteristic.chromaticity_coordinates" } },
            { 0x2AE5, new ItemInfo() { Name = "Chromaticity in CCT and Duv Values",                         id = "org.bluetooth.characteristic.chromaticity_in_cct_and_duv_values" } },
            { 0x2AE6, new ItemInfo() { Name = "Chromaticity Tolerance",                                     id = "org.bluetooth.characteristic.chromaticity_tolerance" } },
            { 0x2AE7, new ItemInfo() { Name = "CIE 13.3-1995 Color Rendering Index",                        id = "org.bluetooth.characteristic.cie_13_3_1995_color_rendering_index" } },
            { 0x2AE8, new ItemInfo() { Name = "Coefficient",                                                id = "org.bluetooth.characteristic.coefficient" } },
            { 0x2AE9, new ItemInfo() { Name = "Correlated Color Temperature",                               id = "org.bluetooth.characteristic.correlated_color_temperature" } },
            { 0x2AEA, new ItemInfo() { Name = "Count 16",                                                   id = "org.bluetooth.characteristic.count_16" } },
            { 0x2AEB, new ItemInfo() { Name = "Count 24",                                                   id = "org.bluetooth.characteristic.count_24" } },
            { 0x2AEC, new ItemInfo() { Name = "Country Code",                                               id = "org.bluetooth.characteristic.country_code" } },
            { 0x2AED, new ItemInfo() { Name = "Date UTC",                                                   id = "org.bluetooth.characteristic.date_utc" } },
            { 0x2AEE, new ItemInfo() { Name = "Electric Current",                                           id = "org.bluetooth.characteristic.electric_current" } },
            { 0x2AEF, new ItemInfo() { Name = "Electric Current Range",                                     id = "org.bluetooth.characteristic.electric_current_range" } },
            { 0x2AF0, new ItemInfo() { Name = "Electric Current Specification",                             id = "org.bluetooth.characteristic.electric_current_specification" } },
            { 0x2AF1, new ItemInfo() { Name = "Electric Current Statistics",                                id = "org.bluetooth.characteristic.electric_current_statistics" } },
            { 0x2AF2, new ItemInfo() { Name = "Energy",                                                     id = "org.bluetooth.characteristic.energy" } },
            { 0x2AF3, new ItemInfo() { Name = "Energy in a Period of Day",                                  id = "org.bluetooth.characteristic.energy_in_a_period_of_day" } },
            { 0x2AF4, new ItemInfo() { Name = "Event Statistics",                                           id = "org.bluetooth.characteristic.event_statistics" } },
            { 0x2AF5, new ItemInfo() { Name = "Fixed String 16",                                            id = "org.bluetooth.characteristic.fixed_string_16" } },
            { 0x2AF6, new ItemInfo() { Name = "Fixed String 24",                                            id = "org.bluetooth.characteristic.fixed_string_24" } },
            { 0x2AF7, new ItemInfo() { Name = "Fixed String 36",                                            id = "org.bluetooth.characteristic.fixed_string_36" } },
            { 0x2AF8, new ItemInfo() { Name = "Fixed String 8",                                             id = "org.bluetooth.characteristic.fixed_string_8" } },
            { 0x2AF9, new ItemInfo() { Name = "Generic Level",                                              id = "org.bluetooth.characteristic.generic_level" } },
            { 0x2AFA, new ItemInfo() { Name = "Global Trade Item Number",                                   id = "org.bluetooth.characteristic.global_trade_item_number" } },
            { 0x2AFB, new ItemInfo() { Name = "Illuminance",                                                id = "org.bluetooth.characteristic.illuminance" } },
            { 0x2AFC, new ItemInfo() { Name = "Luminous Efficacy",                                          id = "org.bluetooth.characteristic.luminous_efficacy" } },
            { 0x2AFD, new ItemInfo() { Name = "Luminous Energy",                                            id = "org.bluetooth.characteristic.luminous_energy" } },
            { 0x2AFE, new ItemInfo() { Name = "Luminous Exposure",                                          id = "org.bluetooth.characteristic.luminous_exposure" } },
            { 0x2AFF, new ItemInfo() { Name = "Luminous Flux",                                              id = "org.bluetooth.characteristic.luminous_flux" } },
            { 0x2B00, new ItemInfo() { Name = "Luminous Flux Range",                                        id = "org.bluetooth.characteristic.luminous_flux_range" } },
            { 0x2B01, new ItemInfo() { Name = "Luminous Intensity",                                         id = "org.bluetooth.characteristic.luminous_intensity" } },
            { 0x2B02, new ItemInfo() { Name = "Mass Flow",                                                  id = "org.bluetooth.characteristic.mass_flow" } },
            { 0x2B03, new ItemInfo() { Name = "Perceived Lightness",                                        id = "org.bluetooth.characteristic.perceived_lightness" } },
            { 0x2B04, new ItemInfo() { Name = "Percentage 8",                                               id = "org.bluetooth.characteristic.percentage_8" } },
            { 0x2B05, new ItemInfo() { Name = "Power",                                                      id = "org.bluetooth.characteristic.power" } },
            { 0x2B06, new ItemInfo() { Name = "Power Specification",                                        id = "org.bluetooth.characteristic.power_specification" } },
            { 0x2B07, new ItemInfo() { Name = "Relative Runtime in a Current Range",                        id = "org.bluetooth.characteristic.relative_runtime_in_a_current_range" } },
            { 0x2B08, new ItemInfo() { Name = "Relative Runtime in a Generic Level Range",                  id = "org.bluetooth.characteristic.relative_runtime_in_a_generic_level_range" } },
            { 0x2B09, new ItemInfo() { Name = "Relative Value in a Voltage Range",                          id = "org.bluetooth.characteristic.relative_value_in_a_voltage_range" } },
            { 0x2B0A, new ItemInfo() { Name = "Relative Value in an Illuminance Range",                     id = "org.bluetooth.characteristic.relative_value_in_an_illuminance_range" } },
            { 0x2B0B, new ItemInfo() { Name = "Relative Value in a Period of Day",                          id = "org.bluetooth.characteristic.relative_value_in_a_period_of_day" } },
            { 0x2B0C, new ItemInfo() { Name = "Relative Value in a Temperature Range",                      id = "org.bluetooth.characteristic.relative_value_in_a_temperature_range" } },
            { 0x2B0D, new ItemInfo() { Name = "Temperature 8",                                              id = "org.bluetooth.characteristic.temperature_8" } },
            { 0x2B0E, new ItemInfo() { Name = "Temperature 8 in a Period of Day",                           id = "org.bluetooth.characteristic.temperature_8_in_a_period_of_day" } },
            { 0x2B0F, new ItemInfo() { Name = "Temperature 8 Statistics",                                   id = "org.bluetooth.characteristic.temperature_8_statistics" } },
            { 0x2B10, new ItemInfo() { Name = "Temperature Range",                                          id = "org.bluetooth.characteristic.temperature_range" } },
            { 0x2B11, new ItemInfo() { Name = "Temperature Statistics",                                     id = "org.bluetooth.characteristic.temperature_statistics" } },
            { 0x2B12, new ItemInfo() { Name = "Time Decihour 8",                                            id = "org.bluetooth.characteristic.time_decihour_8" } },
            { 0x2B13, new ItemInfo() { Name = "Time Exponential 8",                                         id = "org.bluetooth.characteristic.time_exponential_8" } },
            { 0x2B14, new ItemInfo() { Name = "Time Hour 24",                                               id = "org.bluetooth.characteristic.time_hour_24" } },
            { 0x2B15, new ItemInfo() { Name = "Time Millisecond 24",                                        id = "org.bluetooth.characteristic.time_millisecond_24" } },
            { 0x2B16, new ItemInfo() { Name = "Time Second 16",                                             id = "org.bluetooth.characteristic.time_second_16" } },
            { 0x2B17, new ItemInfo() { Name = "Time Second 8",                                              id = "org.bluetooth.characteristic.time_second_8" } },
            { 0x2B18, new ItemInfo() { Name = "Voltage",                                                    id = "org.bluetooth.characteristic.voltage" } },
            { 0x2B19, new ItemInfo() { Name = "Voltage Specification",                                      id = "org.bluetooth.characteristic.voltage_specification" } },
            { 0x2B1A, new ItemInfo() { Name = "Voltage Statistics",                                         id = "org.bluetooth.characteristic.voltage_statistics" } },
            { 0x2B1B, new ItemInfo() { Name = "Volume Flow",                                                id = "org.bluetooth.characteristic.volume_flow" } },
            { 0x2B1C, new ItemInfo() { Name = "Chromaticity Coordinate",                                    id = "org.bluetooth.characteristic.chromaticity_coordinate" } },
            { 0x2B1D, new ItemInfo() { Name = "RC Feature",                                                 id = "org.bluetooth.characteristic.rc_feature" } },
            { 0x2B1E, new ItemInfo() { Name = "RC Settings",                                                id = "org.bluetooth.characteristic.rc_settings" } },
            { 0x2B1F, new ItemInfo() { Name = "Reconnection Configuration Control Point",                   id = "org.bluetooth.characteristic.reconnection_configuration_control_point" } },
            { 0x2B20, new ItemInfo() { Name = "IDD Status Changed",                                         id = "org.bluetooth.characteristic.idd_status_changed" } },
            { 0x2B21, new ItemInfo() { Name = "IDD Status",                                                 id = "org.bluetooth.characteristic.idd_status" } },
            { 0x2B22, new ItemInfo() { Name = "IDD Annunciation Status",                                    id = "org.bluetooth.characteristic.idd_annunciation_status" } },
            { 0x2B23, new ItemInfo() { Name = "IDD Features",                                               id = "org.bluetooth.characteristic.idd_features" } },
            { 0x2B24, new ItemInfo() { Name = "IDD Status Reader Control Point",                            id = "org.bluetooth.characteristic.idd_status_reader_control_point" } },
            { 0x2B25, new ItemInfo() { Name = "IDD Command Control Point",                                  id = "org.bluetooth.characteristic.idd_command_control_point" } },
            { 0x2B26, new ItemInfo() { Name = "IDD Command Data",                                           id = "org.bluetooth.characteristic.idd_command_data" } },
            { 0x2B27, new ItemInfo() { Name = "IDD Record Access Control Point",                            id = "org.bluetooth.characteristic.idd_record_access_control_point" } },
            { 0x2B28, new ItemInfo() { Name = "IDD History Data",                                           id = "org.bluetooth.characteristic.idd_history_data" } },
            { 0x2B29, new ItemInfo() { Name = "Client Supported Features",                                  id = "org.bluetooth.characteristic.client_supported_features" } },
            { 0x2B2A, new ItemInfo() { Name = "Database Hash",                                              id = "org.bluetooth.characteristic.database_hash" } },
            { 0x2B2B, new ItemInfo() { Name = "BSS Control Point",                                          id = "org.bluetooth.characteristic.bss_control_point" } },
            { 0x2B2C, new ItemInfo() { Name = "BSS Response",                                               id = "org.bluetooth.characteristic.bss_response" } },
            { 0x2B2D, new ItemInfo() { Name = "Emergency ID",                                               id = "org.bluetooth.characteristic.emergency_id" } },
            { 0x2B2E, new ItemInfo() { Name = "Emergency Text",                                             id = "org.bluetooth.characteristic.emergency_text" } },
            { 0x2B2F, new ItemInfo() { Name = "ACS Status",                                                 id = "org.bluetooth.characteristic.acs_status" } },
            { 0x2B30, new ItemInfo() { Name = "ACS Data In",                                                id = "org.bluetooth.characteristic.acs_data_in" } },
            { 0x2B31, new ItemInfo() { Name = "ACS Data Out Notify",                                        id = "org.bluetooth.characteristic.acs_data_out_notify" } },
            { 0x2B32, new ItemInfo() { Name = "ACS Data Out Indicate",                                      id = "org.bluetooth.characteristic.acs_data_out_indicate" } },
            { 0x2B33, new ItemInfo() { Name = "ACS Control Point",                                          id = "org.bluetooth.characteristic.acs_control_point" } },
            { 0x2B34, new ItemInfo() { Name = "Enhanced Blood Pressure Measurement",                        id = "org.bluetooth.characteristic.enhanced_blood_pressure_measurement" } },
            { 0x2B35, new ItemInfo() { Name = "Enhanced Intermediate Cuff Pressure",                        id = "org.bluetooth.characteristic.enhanced_intermediate_cuff_pressure" } },
            { 0x2B36, new ItemInfo() { Name = "Blood Pressure Record",                                      id = "org.bluetooth.characteristic.blood_pressure_record" } },
            { 0x2B37, new ItemInfo() { Name = "Registered User",                                            id = "org.bluetooth.characteristic.registered_user" } },
            { 0x2B38, new ItemInfo() { Name = "BR-EDR Handover Data",                                       id = "org.bluetooth.characteristic.br_edr_handover_data" } },
            { 0x2B39, new ItemInfo() { Name = "Bluetooth SIG Data",                                         id = "org.bluetooth.characteristic.bluetooth_sig_data" } },
            { 0x2B3A, new ItemInfo() { Name = "Server Supported Features",                                  id = "org.bluetooth.characteristic.server_supported_features" } },
            { 0x2B3B, new ItemInfo() { Name = "Physical Activity Monitor Features",                         id = "org.bluetooth.characteristic.physical_activity_monitor_features" } },
            { 0x2B3C, new ItemInfo() { Name = "General Activity Instantaneous Data",                        id = "org.bluetooth.characteristic.general_activity_instantaneous_data" } },
            { 0x2B3D, new ItemInfo() { Name = "General Activity Summary Data",                              id = "org.bluetooth.characteristic.general_activity_summary_data" } },
            { 0x2B3E, new ItemInfo() { Name = "CardioRespiratory Activity Instantaneous Data",              id = "org.bluetooth.characteristic.cardiorespiratory_activity_instantaneous_data" } },
            { 0x2B3F, new ItemInfo() { Name = "CardioRespiratory Activity Summary Data",                    id = "org.bluetooth.characteristic.cardiorespiratory_activity_summary_data" } },
            { 0x2B40, new ItemInfo() { Name = "Step Counter Activity Summary Data",                         id = "org.bluetooth.characteristic.step_counter_activity_summary_data" } },
            { 0x2B41, new ItemInfo() { Name = "Sleep Activity Instantaneous Data",                          id = "org.bluetooth.characteristic.sleep_activity_instantaneous_data" } },
            { 0x2B42, new ItemInfo() { Name = "Sleep Activity Summary Data",                                id = "org.bluetooth.characteristic.sleep_activity_summary_data" } },
            { 0x2B43, new ItemInfo() { Name = "Physical Activity Monitor Control Point",                    id = "org.bluetooth.characteristic.physical_activity_monitor_control_point" } },
            { 0x2B44, new ItemInfo() { Name = "Physical Activity Current Session",                          id = "org.bluetooth.characteristic.physical_activity_current_session" } },
            { 0x2B45, new ItemInfo() { Name = "Physical Activity Session Descriptor",                       id = "org.bluetooth.characteristic.physical_activity_session_descriptor" } },
            { 0x2B46, new ItemInfo() { Name = "Preferred Units",                                            id = "org.bluetooth.characteristic.preferred_units" } },
            { 0x2B47, new ItemInfo() { Name = "High Resolution Height",                                     id = "org.bluetooth.characteristic.high_resolution_height" } },
            { 0x2B48, new ItemInfo() { Name = "Middle Name",                                                id = "org.bluetooth.characteristic.middle_name" } },
            { 0x2B49, new ItemInfo() { Name = "Stride Length",                                              id = "org.bluetooth.characteristic.stride_length" } },
            { 0x2B4A, new ItemInfo() { Name = "Handedness",                                                 id = "org.bluetooth.characteristic.handedness" } },
            { 0x2B4B, new ItemInfo() { Name = "Device Wearing Position",                                    id = "org.bluetooth.characteristic.device_wearing_position" } },
            { 0x2B4C, new ItemInfo() { Name = "Four Zone Heart Rate Limits",                                id = "org.bluetooth.characteristic.four_zone_heart_rate_limits" } },
            { 0x2B4D, new ItemInfo() { Name = "High Intensity Exercise Threshold",                          id = "org.bluetooth.characteristic.high_intensity_exercise_threshold" } },
            { 0x2B4E, new ItemInfo() { Name = "Activity Goal",                                              id = "org.bluetooth.characteristic.activity_goal" } },
            { 0x2B4F, new ItemInfo() { Name = "Sedentary Interval Notification",                            id = "org.bluetooth.characteristic.sedentary_interval_notification" } },
            { 0x2B50, new ItemInfo() { Name = "Caloric Intake",                                             id = "org.bluetooth.characteristic.caloric_intake" } },
            { 0x2B51, new ItemInfo() { Name = "TMAP Role",                                                  id = "org.bluetooth.characteristic.tmap_role" } },
            { 0x2B77, new ItemInfo() { Name = "Audio Input State",                                          id = "org.bluetooth.characteristic.audio_input_state" } },
            { 0x2B78, new ItemInfo() { Name = "Gain Settings Attribute",                                    id = "org.bluetooth.characteristic.gain_settings_attribute" } },
            { 0x2B79, new ItemInfo() { Name = "Audio Input Type",                                           id = "org.bluetooth.characteristic.audio_input_type" } },
            { 0x2B7A, new ItemInfo() { Name = "Audio Input Status",                                         id = "org.bluetooth.characteristic.audio_input_status" } },
            { 0x2B7B, new ItemInfo() { Name = "Audio Input Control Point",                                  id = "org.bluetooth.characteristic.audio_input_control_point" } },
            { 0x2B7C, new ItemInfo() { Name = "Audio Input Description",                                    id = "org.bluetooth.characteristic.audio_input_description" } },
            { 0x2B7D, new ItemInfo() { Name = "Volume State",                                               id = "org.bluetooth.characteristic.volume_state" } },
            { 0x2B7E, new ItemInfo() { Name = "Volume Control Point",                                       id = "org.bluetooth.characteristic.volume_control_point" } },
            { 0x2B7F, new ItemInfo() { Name = "Volume Flags",                                               id = "org.bluetooth.characteristic.volume_flags" } },
            { 0x2B80, new ItemInfo() { Name = "Volume Offset State",                                        id = "org.bluetooth.characteristic.volume_offset_state" } },
            { 0x2B81, new ItemInfo() { Name = "Audio Location",                                             id = "org.bluetooth.characteristic.audio_location" } },
            { 0x2B82, new ItemInfo() { Name = "Volume Offset Control Point",                                id = "org.bluetooth.characteristic.volume_offset_control_point" } },
            { 0x2B83, new ItemInfo() { Name = "Audio Output Description",                                   id = "org.bluetooth.characteristic.audio_output_description" } },
            { 0x2B84, new ItemInfo() { Name = "Set Identity Resolving Key",                                 id = "org.bluetooth.characteristic.set_identity_resolving_key" } },
            { 0x2B85, new ItemInfo() { Name = "Coordinated Set Size",                                       id = "org.bluetooth.characteristic.size_characteristic" } },
            { 0x2B86, new ItemInfo() { Name = "Set Member Lock",                                            id = "org.bluetooth.characteristic.lock_characteristic" } },
            { 0x2B87, new ItemInfo() { Name = "Set Member Rank",                                            id = "org.bluetooth.characteristic.rank_characteristic" } },
            { 0x2B88, new ItemInfo() { Name = "Encrypted Data Key Material",                                id = "org.bluetooth.characteristic.encrypted_data_key_material" } },
            { 0x2B89, new ItemInfo() { Name = "Apparent Energy 32",                                         id = "org.bluetooth.characteristic.apparent_energy_32" } },
            { 0x2B8A, new ItemInfo() { Name = "Apparent Power",                                             id = "org.bluetooth.characteristic.apparent_power" } },
            { 0x2B8B, new ItemInfo() { Name = "Live Health Observations",                                   id = "org.bluetooth.characteristic.live_health_observations" } },
            { 0x2B8C, new ItemInfo() { Name = "COtextsubscript{2} Concentration",                           id = "org.bluetooth.characteristic.co2_concentration" } },
            { 0x2B8D, new ItemInfo() { Name = "Cosine of the Angle",                                        id = "org.bluetooth.characteristic.cosine_of_the_angle" } },
            { 0x2B8E, new ItemInfo() { Name = "Device Time Feature",                                        id = "org.bluetooth.characteristic.device_time_feature" } },
            { 0x2B8F, new ItemInfo() { Name = "Device Time Parameters",                                     id = "org.bluetooth.characteristic.device_time_parameters" } },
            { 0x2B90, new ItemInfo() { Name = "Device Time",                                                id = "org.bluetooth.characteristic.device_time" } },
            { 0x2B91, new ItemInfo() { Name = "Device Time Control Point",                                  id = "org.bluetooth.characteristic.device_time_control_point" } },
            { 0x2B92, new ItemInfo() { Name = "Time Change Log Data",                                       id = "org.bluetooth.characteristic.time_change_log_data" } },
            { 0x2B93, new ItemInfo() { Name = "Media Player Name",                                          id = "org.bluetooth.characteristic.media_player_name" } },
            { 0x2B94, new ItemInfo() { Name = "Media Player Icon Object ID",                                id = "org.bluetooth.characteristic.media_player_icon_object_id" } },
            { 0x2B95, new ItemInfo() { Name = "Media Player Icon URL",                                      id = "org.bluetooth.characteristic.media_player_icon_url" } },
            { 0x2B96, new ItemInfo() { Name = "Track Changed",                                              id = "org.bluetooth.characteristic.track_changed" } },
            { 0x2B97, new ItemInfo() { Name = "Track Title",                                                id = "org.bluetooth.characteristic.track_title" } },
            { 0x2B98, new ItemInfo() { Name = "Track Duration",                                             id = "org.bluetooth.characteristic.track_duration" } },
            { 0x2B99, new ItemInfo() { Name = "Track Position",                                             id = "org.bluetooth.characteristic.track_position" } },
            { 0x2B9A, new ItemInfo() { Name = "Playback Speed",                                             id = "org.bluetooth.characteristic.playback_speed" } },
            { 0x2B9B, new ItemInfo() { Name = "Seeking Speed",                                              id = "org.bluetooth.characteristic.seeking_speed" } },
            { 0x2B9C, new ItemInfo() { Name = "Current Track Segments Object ID",                           id = "org.bluetooth.characteristic.current_track_segments_object_id" } },
            { 0x2B9D, new ItemInfo() { Name = "Current Track Object ID",                                    id = "org.bluetooth.characteristic.current_track_object_id" } },
            { 0x2B9E, new ItemInfo() { Name = "Next Track Object ID",                                       id = "org.bluetooth.characteristic.next_track_object_id" } },
            { 0x2B9F, new ItemInfo() { Name = "Parent Group Object ID",                                     id = "org.bluetooth.characteristic.parent_group_object_id" } },
            { 0x2BA0, new ItemInfo() { Name = "Current Group Object ID",                                    id = "org.bluetooth.characteristic.current_group_object_id" } },
            { 0x2BA1, new ItemInfo() { Name = "Playing Order",                                              id = "org.bluetooth.characteristic.playing_order" } },
            { 0x2BA2, new ItemInfo() { Name = "Playing Orders Supported",                                   id = "org.bluetooth.characteristic.playing_orders_supported" } },
            { 0x2BA3, new ItemInfo() { Name = "Media State",                                                id = "org.bluetooth.characteristic.media_state" } },
            { 0x2BA4, new ItemInfo() { Name = "Media Control Point",                                        id = "org.bluetooth.characteristic.media_control_point" } },
            { 0x2BA5, new ItemInfo() { Name = "Media Control Point Opcodes Supported",                      id = "org.bluetooth.characteristic.media_control_point_opcodes_supported" } },
            { 0x2BA6, new ItemInfo() { Name = "Search Results Object ID",                                   id = "org.bluetooth.characteristic.search_results_object_id" } },
            { 0x2BA7, new ItemInfo() { Name = "Search Control Point",                                       id = "org.bluetooth.characteristic.search_control_point" } },
            { 0x2BA8, new ItemInfo() { Name = "Energy 32",                                                  id = "org.bluetooth.characteristic.energy_32" } },
            { 0x2BAD, new ItemInfo() { Name = "Constant Tone Extension Enable",                             id = "org.bluetooth.characteristic.constant_tone_extension_enable" } },
            { 0x2BAE, new ItemInfo() { Name = "Advertising Constant Tone Extension Minimum Length",         id = "org.bluetooth.characteristic.advertising_constant_tone_extension_minimum_length" } },
            { 0x2BAF, new ItemInfo() { Name = "Advertising Constant Tone Extension Minimum Transmit Count", id = "org.bluetooth.characteristic.advertising_constant_tone_extension_minimum_transmit_count" } },
            { 0x2BB0, new ItemInfo() { Name = "Advertising Constant Tone Extension Transmit Duration",      id = "org.bluetooth.characteristic.advertising_constant_tone_extension_transmit_duration" } },
            { 0x2BB1, new ItemInfo() { Name = "Advertising Constant Tone Extension Interval",               id = "org.bluetooth.characteristic.advertising_constant_tone_extension_interval" } },
            { 0x2BB2, new ItemInfo() { Name = "Advertising Constant Tone Extension PHY",                    id = "org.bluetooth.characteristic.advertising_constant_tone_extension_phy" } },
            { 0x2BB3, new ItemInfo() { Name = "Bearer Provider Name",                                       id = "org.bluetooth.characteristic.bearer_provider_name" } },
            { 0x2BB4, new ItemInfo() { Name = "Bearer UCI",                                                 id = "org.bluetooth.characteristic.bearer_uci" } },
            { 0x2BB5, new ItemInfo() { Name = "Bearer Technology",                                          id = "org.bluetooth.characteristic.bearer_technology" } },
            { 0x2BB6, new ItemInfo() { Name = "Bearer URI Schemes Supported List",                          id = "org.bluetooth.characteristic.bearer_uri_schemes_supported_list" } },
            { 0x2BB7, new ItemInfo() { Name = "Bearer Signal Strength",                                     id = "org.bluetooth.characteristic.bearer_signal_strength" } },
            { 0x2BB8, new ItemInfo() { Name = "Bearer Signal Strength Reporting Interval",                  id = "org.bluetooth.characteristic.bearer_signal_strength_reporting_interval" } },
            { 0x2BB9, new ItemInfo() { Name = "Bearer List Current Calls",                                  id = "org.bluetooth.characteristic.bearer_list_current_calls" } },
            { 0x2BBA, new ItemInfo() { Name = "Content Control ID",                                         id = "org.bluetooth.characteristic.content_control_id" } },
            { 0x2BBB, new ItemInfo() { Name = "Status Flags",                                               id = "org.bluetooth.characteristic.status_flags" } },
            { 0x2BBC, new ItemInfo() { Name = "Incoming Call Target Bearer URI",                            id = "org.bluetooth.characteristic.incoming_call_target_bearer_uri" } },
            { 0x2BBD, new ItemInfo() { Name = "Call State",                                                 id = "org.bluetooth.characteristic.call_state" } },
            { 0x2BBE, new ItemInfo() { Name = "Call Control Point",                                         id = "org.bluetooth.characteristic.call_control_point" } },
            { 0x2BBF, new ItemInfo() { Name = "Call Control Point Optional Opcodes",                        id = "org.bluetooth.characteristic.call_control_point_optional_opcodes" } },
            { 0x2BC0, new ItemInfo() { Name = "Termination Reason",                                         id = "org.bluetooth.characteristic.termination_reason" } },
            { 0x2BC1, new ItemInfo() { Name = "Incoming Call",                                              id = "org.bluetooth.characteristic.incoming_call" } },
            { 0x2BC2, new ItemInfo() { Name = "Call Friendly Name",                                         id = "org.bluetooth.characteristic.call_friendly_name" } },
            { 0x2BC3, new ItemInfo() { Name = "Mute",                                                       id = "org.bluetooth.characteristic.mute" } },
            { 0x2BC4, new ItemInfo() { Name = "Sink ASE",                                                   id = "org.bluetooth.characteristic.sink_ase" } },
            { 0x2BC5, new ItemInfo() { Name = "Source ASE",                                                 id = "org.bluetooth.characteristic.source_ase" } },
            { 0x2BC6, new ItemInfo() { Name = "ASE Control Point",                                          id = "org.bluetooth.characteristic.ase_control_point" } },
            { 0x2BC7, new ItemInfo() { Name = "Broadcast Audio Scan Control Point",                         id = "org.bluetooth.characteristic.broadcast_audio_scan_control_point" } },
            { 0x2BC8, new ItemInfo() { Name = "Broadcast Receive State",                                    id = "org.bluetooth.characteristic.broadcast_receive_state" } },
            { 0x2BC9, new ItemInfo() { Name = "Sink PAC",                                                   id = "org.bluetooth.characteristic.sink_pac" } },
            { 0x2BCA, new ItemInfo() { Name = "Sink Audio Locations",                                       id = "org.bluetooth.characteristic.sink_audio_locations" } },
            { 0x2BCB, new ItemInfo() { Name = "Source PAC",                                                 id = "org.bluetooth.characteristic.source_pac" } },
            { 0x2BCC, new ItemInfo() { Name = "Source Audio Locations",                                     id = "org.bluetooth.characteristic.source_audio_locations" } },
            { 0x2BCD, new ItemInfo() { Name = "Available Audio Contexts",                                   id = "org.bluetooth.characteristic.available_audio_contexts" } },
            { 0x2BCE, new ItemInfo() { Name = "Supported Audio Contexts",                                   id = "org.bluetooth.characteristic.supported_audio_contexts" } },
            { 0x2BCF, new ItemInfo() { Name = "Ammonia Concentration",                                      id = "org.bluetooth.characteristic.ammonia_concentration" } },
            { 0x2BD0, new ItemInfo() { Name = "Carbon Monoxide Concentration",                              id = "org.bluetooth.characteristic.carbon_monoxide_concentration" } },
            { 0x2BD1, new ItemInfo() { Name = "Methane Concentration",                                      id = "org.bluetooth.characteristic.methane_concentration" } },
            { 0x2BD2, new ItemInfo() { Name = "Nitrogen Dioxide Concentration",                             id = "org.bluetooth.characteristic.nitrogen_dioxide_concentration" } },
            { 0x2BD3, new ItemInfo() { Name = "Non-Methane Volatile Organic Compounds Concentration",       id = "org.bluetooth.characteristic.non-methane_volatile_organic_compounds_concentration" } },
            { 0x2BD4, new ItemInfo() { Name = "Ozone Concentration",                                        id = "org.bluetooth.characteristic.ozone_concentration" } },
            { 0x2BD5, new ItemInfo() { Name = "Particulate Matter - PM1 Concentration",                     id = "org.bluetooth.characteristic.particulate_matter_pm1_concentration" } },
            { 0x2BD6, new ItemInfo() { Name = "Particulate Matter - PM2.5 Concentration",                   id = "org.bluetooth.characteristic.particulate_matter_pm2_5_concentration" } },
            { 0x2BD7, new ItemInfo() { Name = "Particulate Matter - PM10 Concentration",                    id = "org.bluetooth.characteristic.particulate_matter_pm10_concentration" } },
            { 0x2BD8, new ItemInfo() { Name = "Sulfur Dioxide Concentration",                               id = "org.bluetooth.characteristic.sulfur_dioxide_concentration" } },
            { 0x2BD9, new ItemInfo() { Name = "Sulfur Hexafluoride Concentration",                          id = "org.bluetooth.characteristic.sulfur_hexafluoride_concentration" } },
            { 0x2BDA, new ItemInfo() { Name = "Hearing Aid Features",                                       id = "org.bluetooth.characteristic.hearing_aid_features" } },
            { 0x2BDB, new ItemInfo() { Name = "Hearing Aid Preset Control Point",                           id = "org.bluetooth.characteristic.hearing_aid_preset_control_point" } },
            { 0x2BDC, new ItemInfo() { Name = "Active Preset Index",                                        id = "org.bluetooth.characteristic.active_preset_index" } },
            { 0x2BDD, new ItemInfo() { Name = "Stored Health Observations",                                 id = "org.bluetooth.characteristic.stored_health_observations" } },
            { 0x2BDE, new ItemInfo() { Name = "Fixed String 64",                                            id = "org.bluetooth.characteristic.fixed_string_64" } },
            { 0x2BDF, new ItemInfo() { Name = "High Temperature",                                           id = "org.bluetooth.characteristic.high_temperature" } },
            { 0x2BE0, new ItemInfo() { Name = "High Voltage",                                               id = "org.bluetooth.characteristic.high_voltage" } },
            { 0x2BE1, new ItemInfo() { Name = "Light Distribution",                                         id = "org.bluetooth.characteristic.light_distribution" } },
            { 0x2BE2, new ItemInfo() { Name = "Light Output",                                               id = "org.bluetooth.characteristic.light_output" } },
            { 0x2BE3, new ItemInfo() { Name = "Light Source Type",                                          id = "org.bluetooth.characteristic.light_source_type" } },
            { 0x2BE4, new ItemInfo() { Name = "Noise",                                                      id = "org.bluetooth.characteristic.noise" } },
            { 0x2BE5, new ItemInfo() { Name = "Relative Runtime in a Correlated Color Temperature Range",   id = "org.bluetooth.characteristic.relative_runtime_in_a_correlated_color_temperature_range" } },
            { 0x2BE6, new ItemInfo() { Name = "Time Second 32",                                             id = "org.bluetooth.characteristic.time_second_32" } },
            { 0x2BE7, new ItemInfo() { Name = "VOC Concentration",                                          id = "org.bluetooth.characteristic.voc_concentration" } },
            { 0x2BE8, new ItemInfo() { Name = "Voltage Frequency",                                          id = "org.bluetooth.characteristic.voltage_frequency" } },
            { 0x2BE9, new ItemInfo() { Name = "Battery Critical Status",                                    id = "org.bluetooth.characteristic.battery_critical_status" } },
            { 0x2BEA, new ItemInfo() { Name = "Battery Health Status",                                      id = "org.bluetooth.characteristic.battery_health_status" } },
            { 0x2BEB, new ItemInfo() { Name = "Battery Health Information",                                 id = "org.bluetooth.characteristic.battery_health_information" } },
            { 0x2BEC, new ItemInfo() { Name = "Battery Information",                                        id = "org.bluetooth.characteristic.battery_information" } },
            { 0x2BED, new ItemInfo() { Name = "Battery Level Status",                                       id = "org.bluetooth.characteristic.battery_level_status" } },
            { 0x2BEE, new ItemInfo() { Name = "Battery Time Status",                                        id = "org.bluetooth.characteristic.battery_time_status" } },
            { 0x2BEF, new ItemInfo() { Name = "Estimated Service Date",                                     id = "org.bluetooth.characteristic.estimated_service_date" } },
            { 0x2BF0, new ItemInfo() { Name = "Battery Energy Status",                                      id = "org.bluetooth.characteristic.battery_energy_status" } },
            { 0x2BF1, new ItemInfo() { Name = "Observation Schedule Changed",                               id = "org.bluetooth.characteristic.observation_schedule_changed" } },
            { 0x2BF2, new ItemInfo() { Name = "Current Elapsed Time",                                       id = "org.bluetooth.characteristic.current_elapsed_time" } },
            { 0x2BF3, new ItemInfo() { Name = "Health Sensor Features",                                     id = "org.bluetooth.characteristic.health_sensor_features" } },
            { 0x2BF4, new ItemInfo() { Name = "GHS Control Point",                                          id = "org.bluetooth.characteristic.ghs_control_point" } },
            { 0x2BF5, new ItemInfo() { Name = "LE GATT Security Levels",                                    id = "org.bluetooth.characteristic.le_gatt_security_levels" } },
            { 0x2BF6, new ItemInfo() { Name = "ESL Address",                                                id = "org.bluetooth.characteristic.esl_address" } },
            { 0x2BF7, new ItemInfo() { Name = "AP Sync Key Material",                                       id = "org.bluetooth.characteristic.ap_sync_key_material" } },
            { 0x2BF8, new ItemInfo() { Name = "ESL Response Key Material",                                  id = "org.bluetooth.characteristic.esl_response_key_material" } },
            { 0x2BF9, new ItemInfo() { Name = "ESL Current Absolute Time",                                  id = "org.bluetooth.characteristic.esl_current_absolute_time" } },
            { 0x2BFA, new ItemInfo() { Name = "ESL Display Information",                                    id = "org.bluetooth.characteristic.esl_display_information" } },
            { 0x2BFB, new ItemInfo() { Name = "ESL Image Information",                                      id = "org.bluetooth.characteristic.esl_image_information" } },
            { 0x2BFC, new ItemInfo() { Name = "ESL Sensor Information",                                     id = "org.bluetooth.characteristic.esl_sensor_information" } },
            { 0x2BFD, new ItemInfo() { Name = "ESL LED Information",                                        id = "org.bluetooth.characteristic.esl_led_information" } },
            { 0x2BFE, new ItemInfo() { Name = "ESL Control Point",                                          id = "org.bluetooth.characteristic.esl_control_point" } },
            { 0x2BFF, new ItemInfo() { Name = "UDI for Medical Devices",                                    id = "org.bluetooth.characteristic.medical_devices" } },
            { 0x2C00, new ItemInfo() { Name = "GMAP Role",                                                  id = "org.bluetooth.characteristic.gmap_role" } },
            { 0x2C01, new ItemInfo() { Name = "UGG Features",                                               id = "org.bluetooth.characteristic.ugg_features" } },
            { 0x2C02, new ItemInfo() { Name = "UGT Features",                                               id = "org.bluetooth.characteristic.ugt_features" } },
            { 0x2C03, new ItemInfo() { Name = "BGS Features",                                               id = "org.bluetooth.characteristic.bgs_features" } },
            { 0x2C04, new ItemInfo() { Name = "BGR Features",                                               id = "org.bluetooth.characteristic.bgr_features" } },
            { 0x2C05, new ItemInfo() { Name = "Percentage 8 Steps",                                         id = "org.bluetooth.characteristic.percentage_8_steps" } },
            #endif
        };
    }
}