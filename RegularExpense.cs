using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public class RegularExpense
    {
        public string Name { get; set; }

        public int StartYear { get; set; }
        public int StartMonth { get; set; }

        public int EndYear { get; set; }
        public int EndMonth { get; set; }

        // 입력 금액
        public decimal Amount { get; set; }

        // true: 기간 전체 금액
        // false: 월별 금액
        public bool IsTotalAmount { get; set; }
    }
}
