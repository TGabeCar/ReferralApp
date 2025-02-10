using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp123
{
    public class CouponCodeGenerator
    {
        private readonly Random _random = new Random();
        private const string AllowedChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private const int CodeLength = 6;

        public async Task<string> GenerateAndCreateCouponAsync(int referrerUserId, int businessUserId, int dealId, int maxAttempts = 5)
        {
            for (int i = 0; i < maxAttempts; i++)
            {
                string code = GenerateCode();
                if (!await IsCodeActiveAsync(code))
                {
                    await CreateCouponUsageAsync(code, referrerUserId, businessUserId, dealId);
                    return code;
                }
            }

            throw new InvalidOperationException($"Failed to generate available code after {maxAttempts} attempts");
        }

        private string GenerateCode()
        {
            var chars = new char[CodeLength];
            for (int i = 0; i < CodeLength; i++)
            {
                chars[i] = AllowedChars[_random.Next(AllowedChars.Length)];
            }
            return new string(chars);
        }

        private async Task<bool> IsCodeActiveAsync(string code)
        {
            const string sql = @"
            SELECT COUNT(1) as ActiveCount
            FROM CouponUsage 
            WHERE UniqueCode = @UniqueCode 
            AND IsActive = 1";

            var parameters = new Dictionary<string, object>
        {
            { "@UniqueCode", code }
        };

            var result = await SQLHelper.ExecuteQueryAsync(sql, parameters);
            return result.First()["ActiveCount"].ToString() != "0";
        }

        private async Task CreateCouponUsageAsync(string code, int referrerUserId, int businessUserId, int dealId)
        {
            const string sql = @"
            INSERT INTO CouponUsage (
                DealID,
                ReferrerID,
                ReferrantID,
                UniqueCode,
                Status,
                CreatedTimestamp,
                ExpiryTimestamp,
                IsVerified,
                LinkedToAccount,
                IsActive
            )
            VALUES (
                @DealID,
                @ReferrerID,
                @ReferrantID,
                @UniqueCode,
                'SENT',
                GETDATE(),
                DATEADD(MONTH, 1, GETDATE()),
                0,
                0,
                1
            )";

            var parameters = new Dictionary<string, object>
        {
            { "@DealID", dealId },
            { "@ReferrerID", referrerUserId },
            { "@ReferrantID", businessUserId },
            { "@UniqueCode", code }
        };

            await SQLHelper.ExecuteNonQueryAsync(sql, parameters);
        }
    }
}
