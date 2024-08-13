using CppBLE.Core;
using CppBLE.DataTypes.Abstraction;

namespace CppBLE.DataTypes.CyclingPowerService
{
    public class CyclingPowerControlPoint : CharacteristicWrapper, ICharacteristicWriteWithResponse<CyclingPowerControlPoint.Write.Operations, CyclingPowerControlPoint.Write.Response>
    {
        public ICharacteristicWriteWithResponse<Write.Operations, Write.Response>.OnResponseReceived ResponseReceived { get; set; }

        public CyclingPowerControlPoint(BLE_Characteristic characteristic) : base(characteristic) => RegisterWriteResponseHandler<Write.Operations, Write.Response>();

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

                public void SetCumulativeValue(UInt32 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt32>((byte)OpCodes.SetCumulativeValue, newValue);

                public void UpdateSensorLocation(byte newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<byte>((byte)OpCodes.UpdateSensorLocation, newValue);

                public void RequestSupportedSensorLocations()
                    => _characteristic.Buffer.WriteOperationToBuffer<byte>((byte)OpCodes.RequestSupportedSensorLocations, null);

                public void SetCrankLength(UInt16 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.SetCrankLength, newValue);

                public void RequestCrankLength()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestCrankLength, null);

                public void SetChainLength(UInt16 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.SetChainLength, newValue);

                public void RequestChainLength()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestChainLength, null);

                public void SetChainWeight(UInt16 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.SetChainWeight, newValue);

                public void RequestChainWeight()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestChainWeight, null);

                public void SetSpanLength(UInt16 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.SetSpanLength, newValue);

                public void RequestSpanLength()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestSpanLength, null);

                public void StartOffsetCompensation()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.StartOffsetCompensation, null);

                public void MaskCyclingPowerMeasurementCharacteristicContent(UInt16 newValue)
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.MaskCyclingPowerMeasurementCharacteristicContent, newValue);

                public void RequestSamplingRate()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestSamplingRate, null);

                public void RequestFactoryCalibrationDate()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.RequestFactoryCalibrationDate, null);

                public void StartEnhancedOffsetCompensation()
                    => _characteristic.Buffer.WriteOperationToBuffer<UInt16>((byte)OpCodes.StartEnhancedOffsetCompensation, null);
            }

            public class Response
            {
                public Response(BLE_DataBuffer dataBuffer)
                {
                    throw new NotImplementedException();
                }
            }

        }
    }
}
