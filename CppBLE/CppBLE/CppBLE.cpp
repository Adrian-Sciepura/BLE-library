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

void GetServiceInfo(BLE_Device_EXP* exp_device)
{
	bleManager.GatherServiceInfo(exp_device);
}

void DisposeDevice(BLE_Device_EXP* exp_device)
{
	bleManager.DisposeDevice(exp_device);
}

void CharacteristicRead(BLE_Characteristic_EXP* exp_characteristic)
{

}