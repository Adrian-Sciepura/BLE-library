#include "pch.h"
#include "BLEManager.h"

BLEManager::BLEManager()
{
	SetupWatcher();
}

BLEManager::~BLEManager()
{
}

void BLEManager::StartSearching()
{
	m_Watcher.Start();
}

void BLEManager::StopSearching()
{
	m_Watcher.Stop();
}

void BLEManager::AddOnDeviceFoundCallback(OnDeviceFoundCallback callback)
{
	m_OnDeviceFoundCallback = callback;

}

void BLEManager::SetupWatcher()
{
	m_Watcher.ScanningMode(BluetoothLEScanningMode::Active);
	m_Watcher.Received({this, &BLEManager::WatcherReceivedEvent });
}

IAsyncAction BLEManager::WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
{
	auto btDevice = co_await BluetoothLEDevice::FromBluetoothAddressAsync(args.BluetoothAddress());

	if (btDevice == nullptr)
		co_return;

	uint64_t adress = btDevice.BluetoothAddress();

	if (m_FoundDevices.contains(adress))
		co_return;
	
	m_FoundDevices.insert({ adress, btDevice });
	m_OnDeviceFoundCallback({ adress });
}