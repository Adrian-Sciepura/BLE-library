#ifndef CPP_BLE_H
#define CPP_BLE_H

#define CPP_BLE_API __declspec(dllexport)
#define CPP_BLE_CALL __cdecl

#include "DebugLogger.h"
#include "BLEManager.h"
inline BLEManager bleManager;

extern "C" CPP_BLE_API void CPP_BLE_CALL Setup();
extern "C" CPP_BLE_API void CPP_BLE_CALL Cleanup();

extern "C" CPP_BLE_API void CPP_BLE_CALL StartSearching();
extern "C" CPP_BLE_API void CPP_BLE_CALL StopSearching();

extern "C" CPP_BLE_API void CPP_BLE_CALL AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback);

extern "C" CPP_BLE_API void CPP_BLE_CALL GetServiceInfo(BLE_Device_EXP* device_exp);
extern "C" CPP_BLE_API void CPP_BLE_CALL DisposeDevice(BLE_Device_EXP* device_exp);

extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicRead(BLE_Characteristic_EXP* characteristic_exp);			
extern "C" CPP_BLE_API BLE_OneByteBool_EXP CPP_BLE_CALL CharacteristicWriteWithResponse(BLE_Characteristic_EXP* characteristic_exp, uint32_t newBufferSize);
extern "C" CPP_BLE_API BLE_OneByteBool_EXP CPP_BLE_CALL CharacteristicWriteWithoutResponse(BLE_Characteristic_EXP* characteristic_exp, uint32_t newBufferSize);

extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicNotify(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state);
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicIndicate(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state);
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicSubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback);
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicUnsubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback);
extern "C" CPP_BLE_API void CPP_BLE_CALL CharacteristicUnsubscribeAll(BLE_Characteristic_EXP* characteristic_exp);

#endif