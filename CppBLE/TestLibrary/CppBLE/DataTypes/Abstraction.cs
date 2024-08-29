using CppBLE.Core;

namespace CppBLE.DataTypes.Abstraction
{
    public abstract class CharacteristicWrapper
    {
        protected BLE_Characteristic _characteristic;
        public BLE_Characteristic Characteristic => _characteristic;

        public CharacteristicWrapper(BLE_Characteristic characteristic)
        {
            _characteristic = characteristic;
        }

        public void ReadData() => _characteristic.Read();
        public void ToggleNotify(bool state) => _characteristic.Notify(state);

        protected void RegisterNotifyHandler<T>()
        {
            var thisAsNotifyInterface = this as ICharacteristicNotify<T>;
            _characteristic.BufferUpdate += (sender, buffer) => thisAsNotifyInterface!.NotifyReceived?.Invoke(sender, thisAsNotifyInterface.GetNotificationResult());
        }

        protected void RegisterWriteResponseHandler<T1, T2>()
        {
            var thisAsWriteWithResponseInterface = this as ICharacteristicWriteWithResponse<T1, T2>;
            _characteristic.BufferUpdate += (sender, buffer) => thisAsWriteWithResponseInterface!.ResponseReceived?.Invoke(sender, thisAsWriteWithResponseInterface.GetWriteResponse());
        }
    }

    public interface ICharacteristicRead<T>
    {
        public T GetReadResult();
    }

    public interface ICharacteristicWrite<T>
    {
        public T GetWriteOperations();
    }

    public interface ICharacteristicWriteWithResponse<T1, T2> : ICharacteristicWrite<T1>
    {
        public delegate void OnResponseReceived(BLE_Characteristic sender, T2 response);
        public OnResponseReceived ResponseReceived { get; set; }

        public T2 GetWriteResponse();
    }

    public interface ICharacteristicNotify<T>
    {
        public delegate void OnNotificationReceived(BLE_Characteristic sender, T newData);
        public OnNotificationReceived NotifyReceived { get; set; }

        public T GetNotificationResult();
    }
}
