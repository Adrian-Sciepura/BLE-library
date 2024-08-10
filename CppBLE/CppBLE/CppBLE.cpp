#include "pch.h"
#include "CppBLE.h"

void Setup()
{
	LOG_MESSAGE("=== SETUP INVOKED ===");
	bleManager.Setup();
	LOG_MESSAGE("=== SETUP COMPLETED ===");
}

void Cleanup()
{
	LOG_MESSAGE("=== CLEANUP INVOKED ===");
	bleManager.Cleanup();
	LOG_MESSAGE("=== CLEANUP COMPLETED ===");
}

void StartSearching()
{
	LOG_MESSAGE("=== SEARCHING START INVOKED ===");
	bleManager.StartSearching();
	LOG_MESSAGE("=== SEARCHING START COMPLETED ===");
}

void StopSearching()
{
	LOG_MESSAGE("=== SEARCHING STOP INVOKED ===");
	bleManager.StopSearching();
	LOG_MESSAGE("=== SEARCHING STOP COMPLETED ===");
}

void AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback)
{
	LOG_MESSAGE("=== ADD DEVICE FOUND CALLBACK INVOKED ===");
	bleManager.AddOnDeviceFoundCallback(callback);
	LOG_MESSAGE("=== ADD DEVICE FOUND CALLBACK COMPLETED ===");
}

void GetServiceInfo(BLE_Device_EXP* device_exp)
{
	LOG_MESSAGE("=== GET SERVICE INFO INVOKED ===");
	bleManager.GatherServiceInfo(device_exp);
	LOG_MESSAGE("=== GET SERVICE INFO COMPLETED ===");
}

void DisposeDevice(BLE_Device_EXP* device_exp)
{
	LOG_MESSAGE("=== DISPOSE DEVICE INVOKED ===");
	bleManager.DisposeDevice(device_exp);
	LOG_MESSAGE("=== DISPOSE DEVICE COMPLETED ===");
}

void CharacteristicRead(BLE_Characteristic_EXP* characteristic_exp)
{
	LOG_MESSAGE("=== CHARACTERISTIC READ INVOKED ===");
	bleManager.CharacteristicRead(characteristic_exp);
	LOG_MESSAGE("=== CHARACTERISTIC READ COMPLETED ===");
}

BLE_OneByteBool_EXP CharacteristicWriteWithResponse(BLE_Characteristic_EXP* characteristic_exp, uint32_t newBufferSize)
{
	LOG_MESSAGE("=== CHARACTERISTIC WRITE WITH RESPONSE INVOKED ===");
	auto result = bleManager.CharacteristicWrite(characteristic_exp, newBufferSize, true);
	LOG_MESSAGE("=== CHARACTERISTIC WRITE WITH RESPONSE COMPLETED ===");
	return result;
}

BLE_OneByteBool_EXP CharacteristicWriteWithoutResponse(BLE_Characteristic_EXP* characteristic_exp, uint32_t newBufferSize)
{
	LOG_MESSAGE("=== CHARACTERISTIC WRITE WITHOUT RESPONSE INVOKED ===");
	auto result = bleManager.CharacteristicWrite(characteristic_exp, newBufferSize, false);
	LOG_MESSAGE("=== CHARACTERISTIC WRITE WITHOUT RESPONSE COMPLETED ===");
	return result;
}

void CharacteristicNotify(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	LOG_MESSAGE("=== CHARACTERISTIC NOTIFY INVOKED ===");
	bleManager.CharacteristicNotify(characteristic_exp, state);
	LOG_MESSAGE("=== CHARACTERISTIC NOTIFY COMPLETED ===");
}

void CharacteristicIndicate(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	LOG_MESSAGE("=== CHARACTERISTIC INDICATE INVOKED ===");
	bleManager.CharacteristicIndicate(characteristic_exp, state);
	LOG_MESSAGE("=== CHARACTERISTIC INDICATE COMPLETED ===");
}

void CharacteristicSubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	LOG_MESSAGE("=== CHARACTERISTIC SUBSCRIBE INVOKED ===");
	bleManager.CharacteristicSubscribe(characteristic_exp, callback);
	LOG_MESSAGE("=== CHARACTERISTIC SUBSCRIBE COMPLETED ===");
}

void CharacteristicUnsubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	LOG_MESSAGE("=== CHARACTERISTIC UNSUBSCRIBE INVOKED ===");
	bleManager.CharacteristicUnsubscribe(characteristic_exp, callback);
	LOG_MESSAGE("=== CHARACTERISTIC UNSUBSCRIBE COMPLETED ===");
}

void CharacteristicUnsubscribeAll(BLE_Characteristic_EXP* characteristic_exp)
{
	LOG_MESSAGE("=== CHARACTERISTIC UNSUBSCRIBE ALL INVOKED ===");
	bleManager.CharacteristicUnsubscribeAll(characteristic_exp);
	LOG_MESSAGE("=== CHARACTERISTIC UNSUBSCRIBE ALL COMPLETED ===");
}