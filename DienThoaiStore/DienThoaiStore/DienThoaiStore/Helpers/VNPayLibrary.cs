using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace DienThoaiStore.Helpers
{
    public class VNPayLibrary
    {
        private readonly SortedList<string, string> _requestData = new SortedList<string, string>(new VnPayCompare());
        private readonly SortedList<string, string> _responseData = new SortedList<string, string>(new VnPayCompare());

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData.Add(key, value);
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData.Add(key, value);
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.TryGetValue(key, out var retValue) ? retValue : string.Empty;
        }

        // ================== THÊM LẠI PHƯƠNG THỨC NÀY ==================
        // Phương thức này giúp Controller có thể lấy dữ liệu để ghi log một cách an toàn.
        public IReadOnlyDictionary<string, string> GetRequestDataForSigning()
        {
            // Trả về một bản sao chỉ đọc của các tham số sẽ được dùng để ký
            return _requestData
                .Where(kv => !string.IsNullOrEmpty(kv.Value) && (kv.Key.StartsWith("vnp_") || kv.Key.StartsWith("user_")))
                .Where(kv => kv.Key != "vnp_SecureHashType" && kv.Key != "vnp_SecureHash")
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
        // =============================================================

        public string CreateRequestUrl(string baseUrl, string vnp_HashSecret)
        {
            var querystringBuilder = new StringBuilder();
            var signDataBuilder = new StringBuilder();

            // Lặp qua SortedList để đảm bảo thứ tự chính xác
            foreach (var kvp in _requestData)
            {
                // Thêm tất cả tham số vào querystring để hiển thị trên URL
                if (!string.IsNullOrEmpty(kvp.Value))
                {
                    querystringBuilder.Append(WebUtility.UrlEncode(kvp.Key) + "=" + WebUtility.UrlEncode(kvp.Value) + "&");
                }

                // CHỈ THÊM CÁC THAM SỐ VNP VÀO CHUỖI ĐỂ KÝ (bỏ các tham số user_)
                if (!string.IsNullOrEmpty(kvp.Value) && kvp.Key.StartsWith("vnp_"))
                {
                    // LỌC BỎ vnp_SecureHashType VÀ vnp_SecureHash
                    if (kvp.Key != "vnp_SecureHashType" && kvp.Key != "vnp_SecureHash")
                    {
                        signDataBuilder.Append(WebUtility.UrlEncode(kvp.Key) + "=" + WebUtility.UrlEncode(kvp.Value) + "&");
                    }
                }
            }

            // Xóa dấu '&' cuối cùng
            if (signDataBuilder.Length > 0)
            {
                signDataBuilder.Remove(signDataBuilder.Length - 1, 1);
            }

            var signData = signDataBuilder.ToString();
            var vnp_SecureHash = HmacSHA512(vnp_HashSecret, signData);

            // Thêm secure hash vào query string
            querystringBuilder.Append("vnp_SecureHash=" + vnp_SecureHash);

            return baseUrl + "?" + querystringBuilder.ToString();
        }

        public bool ValidateSignature(string inputHash, string secretKey)
        {
            var rspRaw = string.Join("&", _responseData
                .Where(kv => kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                .Where(kv => !string.IsNullOrEmpty(kv.Value))
                .Select(kv => WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value)));

            var myChecksum = HmacSHA512(secretKey, rspRaw);
            return myChecksum.Equals(inputHash, StringComparison.InvariantCultureIgnoreCase);
        }

        private static string HmacSHA512(string key, string inputData)
        {
            var hash = new StringBuilder();
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);

            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hashValue = hmac.ComputeHash(inputBytes);
                foreach (var theByte in hashValue)
                {
                    hash.Append(theByte.ToString("x2"));
                }
            }
            return hash.ToString();
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }
}