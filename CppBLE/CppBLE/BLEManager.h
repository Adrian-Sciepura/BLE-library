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

	void CharacteristicRead(BLE_Characteristic_EXP* exp_characteristic);

	void CharacteristicNotify(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state);
	void CharacteristicSubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback);
	void CharacteristicUnsubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback);
	void CharacteristicUnsubscribeAll(BLE_Characteristic_EXP* characteristic_exp);
private:
	// ------- VARIABLES -------
	BluetoothLEAdvertisementWatcher m_Watcher;
	OnDeviceFoundCallback_EXP m_OnDeviceFoundCallback;
	std::vector<BLE_DevicePair_INT*> m_Devices;

	// ------- Setup -------
	void SetupWatcher();

	// ------- Callbacks -------
	IAsyncAction WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args);
	
	// ------- Utils -------
	bool CheckIfDeviceExist(BLE_DeviceAddress_EXP address);
};

#endif