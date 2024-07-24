#ifndef CPP_BLE_H
#define CPP_BLE_H

#define CPP_BLE_API __declspec(dllexport)
#define CPP_BLE_CALL __cdecl

#include "BLEManager.h"
BLEManager bleManager;

extern "C" CPP_BLE_API void CPP_BLE_CALL Setup();
extern "C" CPP_BLE_API void CPP_BLE_CALL ResetData();

extern "C" CPP_BLE_API void CPP_BLE_CALL StartSearching();
extern "C" CPP_BLE_API void CPP_BLE_CALL StopSearching();

extern "C" CPP_BLE_API void CPP_BLE_CALL AddOnDeviceFoundCallback(BLEManager::OnDeviceFoundCallback callback);


extern "C" CPP_BLE_API void CPP_BLE_CALL ConnectToDevice(BLE_Device* device);
extern "C" CPP_BLE_API void CPP_BLE_CALL DisconnectDevice(BLE_Device* device);

// READ_FROM_CHARACTERISTIC
// WRITE_TO_CHARACTERISTIC
// SUBSCRIBE_TO_CHARACTERISTIC


#endif