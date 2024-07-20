#pragma once

#include "BLEManager.h"

#define CPP_BLE_API __declspec(dllexport)

BLEManager* bleManager = nullptr;

extern "C" CPP_BLE_API void Initialize();
extern "C" CPP_BLE_API void Destroy();

extern "C" CPP_BLE_API void StartSearching();
extern "C" CPP_BLE_API void StopSearching();

extern "C" CPP_BLE_API void AddOnDeviceFoundCallback(BLEManager::OnDeviceFoundCallback callback);
