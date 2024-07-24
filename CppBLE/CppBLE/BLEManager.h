#pragma once

using namespace std;
using namespace winrt;
using namespace Windows::Devices::Bluetooth;
using namespace Windows::Devices::Bluetooth::Advertisement;
using namespace Windows::Foundation;
using namespace Windows::Foundation::Collections;

// Exported Types

typedef uint64_t BLE_Device_Address;

enum BLE_DeviceStatus : uint8_t
{
	DISCONNECTED = 0,
	CONNECTED = 1,
};

struct BLE_String
{
	uint8_t* data;
	uint32_t length;
	uint32_t maxLength;

	BLE_String()
	{
		data = nullptr;
		length = 0;
		maxLength = 0;
	}

	~BLE_String()
	{
		if(data != nullptr)
			delete[] data;
	}

	void SetData(const wchar_t* newData)
	{
		int noOfElements = wcslen(newData) + 1;
		size_t size = noOfElements * sizeof(wchar_t);

		if (size > maxLength)
		{
			if(data != nullptr)
				delete[] data;

			data = new uint8_t[size];
			maxLength = size;
			length = size;
		}

		wcscpy_s(reinterpret_cast<wchar_t*>(data), noOfElements, newData);
	}
};

struct BLE_LongUUID
{
	uint8_t value[16];
};

struct BLE_ShortUUID
{
	uint16_t value;
};

struct BLE_Characteristic
{
	BLE_LongUUID UUID;
};

struct BLE_Service
{
	BLE_LongUUID UUID;

	BLE_Characteristic* Characteristics;
	int NumberOfCharacteristics;

	BLE_Service()
	{
		Characteristics = nullptr;
	}

	~BLE_Service()
	{
		if(Characteristics != nullptr)
			delete[] Characteristics;
	}
};

struct BLE_Device
{
	BLE_Device_Address Address;
	BLE_String Name;
	BLE_DeviceStatus Status;

	BLE_Service* Services;
	int NumberOfServices;

	BLE_Device()
	{
		Address = 0;
		Services = nullptr;
	}

	~BLE_Device()
	{
		if(Services != nullptr)
			delete[] Services;
	}
};




// Internal Types

struct BLE_Characteristic_INTERNAL
{
	GenericAttributeProfile::GattCharacteristic Characteristic { nullptr };
};

struct BLE_Service_INTERNAL
{
	GenericAttributeProfile::GattDeviceService Service { nullptr };
	BLE_Characteristic_INTERNAL* Characteristics;
	int NumberOfCharacteristics;
};

struct BLE_Device_INTERNAL
{
	BluetoothLEDevice Device { nullptr };
	BLE_Service_INTERNAL* Services;
	int NumberOfServices;

	~BLE_Device_INTERNAL()
	{
		if (Device != nullptr)
			Device.Close();
	}
};

struct BLE_Device_Pair
{
	BLE_Device external;
	BLE_Device_INTERNAL internal;
};


enum class BLE_StructType
{
	BLE_Device,
	BLE_Service,
	BLE_Characteristic
};


class BLEManager
{
public:
	typedef void (*OnDeviceFoundCallback)(BLE_Device* device);

	void StartSearching();
	void StopSearching();

	void Cleanup();

	void AddOnDeviceFoundCallback(OnDeviceFoundCallback callback);
	

	// Variables
	BluetoothLEAdvertisementWatcher m_Watcher;
	OnDeviceFoundCallback m_OnDeviceFoundCallback;


	std::vector<BLE_Device_Pair*> m_Devices;
	std::unordered_map<void*, std::pair<void*, BLE_StructType>> m_ExternalToInternal;
	

	// Setup
	void SetupWatcher();
	IAsyncAction GatherServices(BLE_Device* ext_device);


	// Callbacks
	IAsyncAction WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args);


	template<typename T>
	T* GetInternalObject(void* externalAddress)
	{
		auto it = m_ExternalToInternal.find(externalAddress);
		
		if(it == m_ExternalToInternal.end())
			return nullptr;
	
		return static_cast<T*>(it->second.first);
	}

	bool CheckIfDeviceExist(BLE_Device_Address address)
	{
		auto it = std::find_if(m_Devices.begin(), m_Devices.end(), [address](BLE_Device_Pair* device){
			return device->external.Address == address;
		});

		return it != m_Devices.end();
	}

	void winrt_UUID_to_BLE_Long_UUID(winrt::guid* wUUID, BLE_LongUUID* bleUUID)
	{
		uint8_t* data = bleUUID->value;
		reinterpret_cast<uint32_t*>(data)[0] = wUUID->Data1;		// AA AA AA AA 00 00 00 00 00 00 00 00 00 00 00 00
		reinterpret_cast<uint16_t*>(data + 4)[0] = wUUID->Data2;	// AA AA AA AA BB BB 00 00 00 00 00 00 00 00 00 00
		reinterpret_cast<uint16_t*>(data + 6)[0] = wUUID->Data3;	// AA AA AA AA BB BB CC CC 00 00 00 00 00 00 00 00
		memcpy(data + 8, wUUID->Data4, 8);					// AA AA AA AA BB BB CC CC DD DD DD DD DD DD DD DD
	}
};