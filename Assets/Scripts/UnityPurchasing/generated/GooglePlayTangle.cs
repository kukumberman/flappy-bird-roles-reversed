// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("tzsLvD1kIviJJRfligTPfnKL0NaE4Fy32LBS65TMYQwdBOUu1MScRqcVlrWnmpGevRHfEWCalpaWkpeUXTlCoz1XL4G0OrShQGK50jLpTHzG8g3qRJuEpEK9JxH0pkd9h6nMTfwQ5EzLK2vzYRXh7OkymU1lqKd5axEi6/7/+BzT86qwNDVB2N8Cje4BcxR2YPWbSE9WyaAQHSmjEsmPcgkYe9vsFnvLPJ2pTQPpKYWWWN7VPx3oaSF3YyzyTVYPwmoVa3odD1yf0OKJqppcMikVcLhM+o8QSmg78hWWmJenFZadlRWWlpcULEmOupPFx4vomRUvkMDWLzj82OZQ7WprhQHVMHdm9o9pIpB14z4jLdzOhqN6XadZpNoFKY+7lpWUlpeW");
        private static int[] order = new int[] { 12,6,12,13,11,9,9,12,8,10,13,13,13,13,14 };
        private static int key = 151;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
