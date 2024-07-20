#pragma once

using namespace std;
using namespace winrt;
using namespace Windows::Devices::Bluetooth;
using namespace Windows::Devices::Bluetooth::Advertisement;
using namespace Windows::Foundation;
using namespace Windows::Foundation::Collections;

struct BLEDevice
{
	uint64_t Address;
};


class BLEManager
{
public:
	typedef void (*OnDeviceFoundCallback)(BLEDevice device);

	BLEManager();
	~BLEManager();

	void StartSearching();
	void StopSearching();

	void AddOnDeviceFoundCallback(OnDeviceFoundCallback callback);

private:
	BluetoothLEAdvertisementWatcher m_Watcher;
	std::unordered_map<uint64_t, BluetoothLEDevice> m_FoundDevices;

	OnDeviceFoundCallback m_OnDeviceFoundCallback;


	// Setup
	void SetupWatcher();


	// Callbacks
	IAsyncAction WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args);
};

