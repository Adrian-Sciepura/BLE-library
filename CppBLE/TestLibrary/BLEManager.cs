using System.Runtime.InteropServices;

namespace TestLibrary
{
    public class BLEManager
    {
        private class Impl
        {
            [DllImport("CppBLE.dll", EntryPoint = "TestFunction", CallingConvention = CallingConvention.Cdecl)]
            public static extern int TestFunction();
        }


        public BLEManager()
        {

        }

        public void Test()
        {
            Console.WriteLine(Impl.TestFunction());
        }
    }
}
