using CppBLE.Core;
using CppBLE.DataTypes.Abstraction;

namespace CppBLE.DataTypes.CyclingPowerService
{
    public class CyclingPowerControlPoint : CharacteristicWrapper, ICharacteristicWriteWithResponse<CyclingPowerControlPoint.Write.Operations, CyclingPowerControlPoint.Write.Response>
    {
        private Write.Operations _writeOperations;
        public ICharacteristicWriteWithResponse<Write.Operations, Write.Response>.OnResponseReceived ResponseReceived { get; set; }

        public CyclingPowerControlPoint(BLE_Characteristic characteristic) : base(characteristic)
        {
            RegisterWriteResponseHandler<Write.Operations, Write.Response>();
            _writeOperations = new Write.Operations(_characteristic);
        }

        public Write.Operations GetWriteOperations() => _writeOperations;
        public Write.Response GetWriteResponse() => new Write.Response(_characteristic.Buffer);

        public class Write
        {
            public enum OpCodes : byte
            {
                SetCumulativeValue = 0x01,
                UpdateSensorLocation = 0x02,
                RequestSupportedSensorLocations = 0x03,
                SetCrankLength = 0x04,
                RequestCrankLength = 0x05,
                SetChainLength = 0x06,
                RequestChainLength = 0x07,
                SetChainWeight = 0x08,
                RequestChainWeight = 0x09,
                SetSpanLength = 0x0A,
                RequestSpanLength = 0x0B,
                StartOffsetCompensation = 0x0C,
                MaskCyclingPowerMeasurementCharacteristicContent = 0x0D,
                RequestSamplingRate = 0x0E,
                RequestFactoryCalibrationDate = 0x0F,
                StartEnhancedOffsetCompensation = 0x10,
                ResponseCode = 0x20
            }

            public enum ResponseCodes : byte
            {
                Success = 0x01,
                OpCodeNotSupported = 0x02,
                InvalidOperand = 0x03,
                OperationFailed = 0x04
            }

            public class Operations
            {
                private BLE_Characteristic _characteristic;
                public Operations(BLE_Characteristic characteristic)
                {
                    _characteristic = characteristic;
                }

                public bool SetCumulativeValue(UInt32 cumulativeValue)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt32>(OpCodes.SetCumulativeValue, cumulativeValue);

                public bool UpdateSensorLocation(byte sensorLocation)
                    => _characteristic.WriteOperationWithResponse<OpCodes, byte>(OpCodes.UpdateSensorLocation, sensorLocation);

                public bool RequestSupportedSensorLocations()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestSupportedSensorLocations);

                public bool SetCrankLength(UInt16 crankLength)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt16>(OpCodes.SetCrankLength, crankLength);

                public bool RequestCrankLength()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestCrankLength);

                public bool SetChainLength(UInt16 newValue)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt16>(OpCodes.SetChainLength, newValue);

                public bool RequestChainLength()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestChainLength);

                public bool SetChainWeight(UInt16 newValue)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt16>(OpCodes.SetChainWeight, newValue);

                public bool RequestChainWeight()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestChainWeight);

                public bool SetSpanLength(UInt16 newValue)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt16>(OpCodes.SetSpanLength, newValue);

                public bool RequestSpanLength()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestSpanLength);

                public bool StartOffsetCompensation()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.StartOffsetCompensation);

                public bool MaskCyclingPowerMeasurementCharacteristicContent(UInt16 newValue)
                    => _characteristic.WriteOperationWithResponse<OpCodes, UInt16>(OpCodes.MaskCyclingPowerMeasurementCharacteristicContent, newValue);

                public bool RequestSamplingRate()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestSamplingRate);

                public bool RequestFactoryCalibrationDate()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.RequestFactoryCalibrationDate);

                public bool StartEnhancedOffsetCompensation()
                    => _characteristic.WriteOperationWithResponse<OpCodes>(OpCodes.StartEnhancedOffsetCompensation);
            }

            public class Response
            {
                private Write.ResponseCodes _responseCode;
                public ResponseCodes ResponseCode => _responseCode;

                public Response(BLE_DataBuffer dataBuffer)
                {
                    _responseCode = (ResponseCodes)dataBuffer.GetByte(1);
                }
            }
        }
    }
}
