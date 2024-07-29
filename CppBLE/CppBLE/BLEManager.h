#ifndef CPP_BLE_MANAGER_H
#define CPP_BLE_MANAGER_H

#include "pch.h"
#include "ExportedTypes.h"
#include "InternalTypes.h"

using namespace std;
using namespace winrt;
using namespace Windows::Devices::Bluetooth;
using namespace Windows::Devices::Bluetooth::Advertisement;
using namespace Windows::Foundation;
using namespace Windows::Foundation::Collections;


class BLEManager
{
public:
	BLEManager();

	void StartSearching();
	void StopSearching();

	void Setup();
	void Cleanup();
	
	void AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback);
	void GatherServiceInfo(BLE_Device_EXP* exp_device);
	void DisposeDevice(BLE_Device_EXP* exp_device);


private:
	// ------- FAST CONVERSION -------
	constexpr static int EXPORTED_OFFSET = reinterpret_cast<int>(&static_cast<BLE_DevicePair_INT*>(nullptr)->exported);
	constexpr static int INTERNAL_OFFSET = reinterpret_cast<int>(&static_cast<BLE_DevicePair_INT*>(nullptr)->internal);

	#define EXPORTED_DEVICE_TO_PAIR(exp_device) reinterpret_cast<BLE_DevicePair_INT*>(reinterpret_cast<uintptr_t>(exp_device) - EXPORTED_OFFSET)
	#define INTERNAL_DEVICE_TO_PAIR(int_device) reinterpret_cast<BLE_DevicePair_INT*>(reinterpret_cast<uintptr_t>(int_device) - INTERNAL_OFFSET)
	#define EXPORTED_DEVICE_TO_INTERNAL(exp_device) reinterpret_cast<BLE_Device_INT*>(reinterpret_cast<uintptr_t>(exp_device) - EXPORTED_OFFSET + INTERNAL_OFFSET)
	#define INTERNAL_DEVICE_TO_EXPORTED(int_device) reinterpret_cast<BLE_Device_EXP*>(reinterpret_cast<uintptr_t>(int_device) - INTERNAL_OFFSET + EXPORTED_OFFSET)

	// ------- VARIABLES -------

	// VARIABLES - WATCHER
	BluetoothLEAdvertisementWatcher m_Watcher;
	OnDeviceFoundCallback_EXP m_OnDeviceFoundCallback;

	// VARIABLES - DEVICE
	std::vector<BLE_DevicePair_INT*> m_Devices;
	std::unordered_map<void*, std::pair<void*, BLE_StructType_INT>> m_ExternalToInternal;



	// ------- Setup -------
	
	void SetupWatcher();
	IAsyncAction GatherServices(BLE_DevicePair_INT* device);



	// ------- Callbacks -------
	
	IAsyncAction WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args);
	


	// ------- Utils -------

	bool CheckIfDeviceExist(BLE_DeviceAddress_EXP address);

	template<typename T>
	T* GetInternalObject(void* externalAddress)
	{
		auto it = m_ExternalToInternal.find(externalAddress);
		
		if(it == m_ExternalToInternal.end())
			return nullptr;
	
		return static_cast<T*>(it->second.first);
	}

	template<>
	BLE_Device_INT* GetInternalObject<BLE_Device_INT>(void* externalAddress)
	{
		return EXPORTED_DEVICE_TO_INTERNAL(externalAddress);
	}
};

#endif