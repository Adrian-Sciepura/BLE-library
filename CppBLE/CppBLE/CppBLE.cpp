#include "pch.h"
#include "CppBLE.h"

void Setup()
{
	bleManager.Setup();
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

void AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback)
{
	bleManager.AddOnDeviceFoundCallback(callback);
}

void GetServiceInfo(BLE_Device_EXP* device_exp)
{
	bleManager.GatherServiceInfo(device_exp);
}

void DisposeDevice(BLE_Device_EXP* device_exp)
{
	bleManager.DisposeDevice(device_exp);
}

void CharacteristicRead(BLE_Characteristic_EXP* characteristic_exp)
{
	bleManager.CharacteristicRead(characteristic_exp);
}