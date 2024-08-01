#include "pch.h"
#include "CppBLE.h"

void Setup()
{
	bleManager.Setup();
}

void Cleanup()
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

BLE_OneByteBool_EXP CharacteristicWrite(BLE_Characteristic_EXP* characteristic_exp)
{
	return bleManager.CharacteristicWrite(characteristic_exp);
}

void CharacteristicNotify(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	bleManager.CharacteristicNotify(characteristic_exp, state);
}

void CharacteristicIndicate(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	bleManager.CharacteristicIndicate(characteristic_exp, state);
}

void CharacteristicSubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	bleManager.CharacteristicSubscribe(characteristic_exp, callback);
}

void CharacteristicUnsubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	bleManager.CharacteristicUnsubscribe(characteristic_exp, callback);
}

void CharacteristicUnsubscribeAll(BLE_Characteristic_EXP* characteristic_exp)
{
	bleManager.CharacteristicUnsubscribeAll(characteristic_exp);
}