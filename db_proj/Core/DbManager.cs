using db_proj.Entity.Data;
using db_proj.Entity.Models;
using db_proj.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace db_proj.Core
{
    public class DbManager
    {
        private readonly UsIpContext _db;

        public DbManager()
        {
            _db = new UsIpContext();
        }

        public async Task UpdateDataAsync()
        {
            var ipList = await _db.IpInfos.ToListAsync();

            foreach (var ipInfo in ipList)
            {
                try
                {
                    var (start, end, version) = IpUtils.GetIpRange(ipInfo.Network);
                    ipInfo.IpStart = start;
                    ipInfo.IpEnd = end;
                    ipInfo.IpVersion = version;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка для {ipInfo.Network}: {ex.Message}");
                }
            }

            await _db.SaveChangesAsync();
            Console.WriteLine("Диапазоны IP обновлены");
        }

        public async Task<CustomIpInfo?> GetInfoByIpAsync(string ip)
        {
            int version = IpUtils.GetIpVersion(ip);
            decimal ipValue = IpUtils.IpToDecimal(ip);

            var info = await _db.IpInfos
                .Where(x => x.IpVersion == version &&
                            x.IpStart <= ipValue && ipValue <= x.IpEnd)
                .FirstOrDefaultAsync();

            if (info != null)
            {
                return new CustomIpInfo
                {
                    Country = info.Country,
                    CountryCode = info.CountryCode,
                    State = info.State,
                    StateCode = info.StateCode
                };
            }

            return null;
        }
    }
}
