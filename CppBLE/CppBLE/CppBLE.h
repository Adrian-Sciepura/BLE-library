#ifndef CPP_BLE_H
#define CPP_BLE_H

#define CPP_BLE_API __declspec(dllexport)
#define CPP_BLE_CALL __cdecl

#include "BLEManager.h"
inline BLEManager bleManager;

extern "C" CPP_BLE_API void CPP_BLE_CALL Setup();
extern "C" CPP_BLE_API void CPP_BLE_CALL ResetData();

extern "C" CPP_BLE_API void CPP_BLE_CALL StartSearching();
extern "C" CPP_BLE_API void CPP_BLE_CALL StopSearching();

extern "C" CPP_BLE_API void CPP_BLE_CALL AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback);

extern "C" CPP_BLE_API void CPP_BLE_CALL GetServiceInfo(BLE_Device_EXP* exp_device);
extern "C" CPP_BLE_API void CPP_BLE_CALL DisposeDevice(BLE_Device_EXP* exp_device);

extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicRead(BLE_Characteristic_EXP* exp_characteristic);			// W.I.P.
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicWrite(BLE_Characteristic_EXP* exp_characteristic);			// W.I.P.
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicSubscribe(BLE_Characteristic_EXP* exp_characteristic);		// W.I.P.
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicUnsubscribe(BLE_Characteristic_EXP* exp_characteristic);		// W.I.P.

#endif