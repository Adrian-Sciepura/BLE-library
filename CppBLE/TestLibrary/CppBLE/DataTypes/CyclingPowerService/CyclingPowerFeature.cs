using CppBLE.Core;
using CppBLE.DataTypes.Abstraction;

namespace CppBLE.DataTypes.CyclingPowerService
{
    public class CyclingPowerFeature : CharacteristicWrapper, ICharacteristicRead<CyclingPowerFeature.Read.Result>
    {
        public CyclingPowerFeature(BLE_Characteristic characteristic) : base(characteristic) { }

        public Read.Result GetReadResult() => new Read.Result(_characteristic.Buffer);


        public class Read
        {
            public class Result
            {
                private UInt32 _value;

                public Result(BLE_DataBuffer dataBuffer)
                {
                    _value = dataBuffer.GetUInt32_LE(0);
                }

                public bool PedalPowerBalanceSupported()
                    => (_value & 0b00000000000000000000000000000001) != 0;

                public bool AccumulatedTorqueSupported()
                    => (_value & 0b00000000000000000000000000000010) != 0;

                public bool WheelRevolutionDataSupported()
                    => (_value & 0b00000000000000000000000000000100) != 0;

                public bool CrankRevolutionDataSupported()
                    => (_value & 0b00000000000000000000000000001000) != 0;

                public bool ExtremeMagnitudesSupported()
                    => (_value & 0b00000000000000000000000000010000) != 0;

                public bool ExtremeAnglesSupported()
                    => (_value & 0b00000000000000000000000000100000) != 0;

                public bool TopAndBottomDeadSpotAnglesSupported()
                    => (_value & 0b00000000000000000000000001000000) != 0;

                public bool AccumulatedEnergySupported()
                    => (_value & 0b00000000000000000000000010000000) != 0;

                public bool OffsetCompensationIndicatorSupported()
                    => (_value & 0b00000000000000000000000100000000) != 0;

                public bool OffsetCompensationSupported()
                    => (_value & 0b00000000000000000000001000000000) != 0;

                public bool CyclingPowerMeasurementCharacteristicContentMaskingSupported()
                    => (_value & 0b00000000000000000000010000000000) != 0;

                public bool MultipleSensorLocationsSupported()
                    => (_value & 0b00000000000000000000100000000000) != 0;

                public bool CrankLengthAdjustmentSupported()
                    => (_value & 0b00000000000000000001000000000000) != 0;

                public bool ChainLengthAdjustmentSupported()
                    => (_value & 0b00000000000000000010000000000000) != 0;

                public bool ChainWeightAdjustmentSupported()
                    => (_value & 0b00000000000000000100000000000000) != 0;

                public bool SpanLengthAdjustmentSupported()
                    => (_value & 0b00000000000000001000000000000000) != 0;

                public bool SensorMeasurementContext()
                    => (_value & 0b00000000000000010000000000000000) != 0;

                public bool InstantaneousMeasurementDirectionSupported()
                    => (_value & 0b00000000000000100000000000000000) != 0;

                public bool FactoryCalibrationDateSupported()
                    => (_value & 0b00000000000001000000000000000000) != 0;

                public bool EnhancedOffsetCompensationProcedureSupported()
                    => (_value & 0b00000000000010000000000000000000) != 0;

                public bool DistributedSystemSupport()
                    => (_value & 0b00000000000100000000000000000000) != 0;
            }

            private BLE_Characteristic _characteristic;

            public Read(BLE_Characteristic characteristic)
            {
                _characteristic = characteristic;
            }
        }
    }
}
