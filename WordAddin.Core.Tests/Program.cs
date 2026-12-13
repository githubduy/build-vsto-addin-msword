using System;
using System.Collections.Generic;

namespace WordAddin.Core.Tests
{
    /// <summary>
    /// Điểm vào của bộ kiểm thử. Chạy tất cả test và trả về mã 0 nếu tất cả đều đạt, 1 nếu có lỗi.
    /// Dùng console thay cho framework test để không phải tải NuGet trên CI.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Chạy từng test, in kết quả, rồi trả về mã thoát.
        /// </summary>
        /// <param name="args">Không dùng.</param>
        /// <returns>0 nếu tất cả test đạt, 1 nếu có test lỗi.</returns>
        private static int Main(string[] args)
        {
            var tests = new List<Action>(FormatCheckerTests.All());
            int failed = 0;
            foreach (var test in tests)
            {
                try
                {
                    test();
                    Console.WriteLine("PASS " + test.Method.Name);
                }
                catch (Exception ex)
                {
                    failed++;
                    Console.WriteLine("FAIL " + test.Method.Name + ": " + ex.Message);
                }
            }
            Console.WriteLine(string.Format("{0} test, {1} lỗi", tests.Count, failed));
            return failed == 0 ? 0 : 1;
        }
    }
}
