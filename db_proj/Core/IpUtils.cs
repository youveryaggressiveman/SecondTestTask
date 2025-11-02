using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace db_proj.Core
{
    public static class IpUtils
    {
        public static (decimal start, decimal end, int version) GetIpRange(string cidr)
        {
            var parts = cidr.Split('/');
            var baseIp = IPAddress.Parse(parts[0]);
            int prefixLength = int.Parse(parts[1]);
            int version = baseIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 4 : 6;

            var bytes = baseIp.GetAddressBytes();
            if (bytes.Length == 4)
            {
                var full = new byte[16];
                Array.Copy(bytes, 0, full, 12, 4);
                bytes = full;
            }

            BigInteger ipInt = new BigInteger(bytes.Reverse().ToArray());
            if (ipInt < 0) ipInt = BigInteger.Negate(ipInt);

            int totalBits = version == 4 ? 32 : 128;
            BigInteger mask = (BigInteger.One << (totalBits - prefixLength)) - 1;
            BigInteger startInt = ipInt & ~mask;
            BigInteger endInt = ipInt | mask;

            decimal startDec = decimal.Parse(startInt.ToString());
            decimal endDec = decimal.Parse(endInt.ToString());

            return (startDec, endDec, version);
        }

        public static decimal IpToDecimal(string ip)
        {
            var address = IPAddress.Parse(ip);
            var bytes = address.GetAddressBytes();

            if (bytes.Length == 4)
            {
                var full = new byte[16];
                Array.Copy(bytes, 0, full, 12, 4);
                bytes = full;
            }

            Array.Reverse(bytes);
            var bigInt = new BigInteger(bytes);

            if (bigInt < 0)
                bigInt = BigInteger.Negate(bigInt);

            return Decimal.Parse(bigInt.ToString());
        }

        public static int GetIpVersion(string ip) =>
            IPAddress.Parse(ip).AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 4 : 6;
    }
}
