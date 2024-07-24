#include "pch.h"
#include "CppBLE.h"

void Setup()
{
	bleManager.SetupWatcher();
}

void ResetData()
{
	bleManager.Cleanup();
}

void StartSearching()
{
	bleManager.StartSearching();
}

void StopSearching()
{
	bleManager.StopSearching();
}

void AddOnDeviceFoundCallback(BLEManager::OnDeviceFoundCallback callback)
{
	bleManager.AddOnDeviceFoundCallback(callback);
}

void ConnectToDevice(BLE_Device* device)
{
	if (device->Status == CONNECTED)
		return;

	bleManager.GatherServices(device).get();//Concurrency::create_task().wait();
	device->Status = CONNECTED;
}

void DisconnectDevice(BLE_Device* device)
{
	if (device->Status == DISCONNECTED)
		return;
}