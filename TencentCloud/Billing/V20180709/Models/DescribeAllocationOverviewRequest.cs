/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeAllocationOverviewRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Quantity, with the maximum value of 1,000
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Pagination offset. If offset is 0, it indicates the first page. If limit is 100, then offset is 100, it indicates the second page; if offset is 200, it indicates the third page, and so on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Bill month, in the format of 2024-02, which is the current month by default if not provided
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Month")]
        public string Month{ get; set; }

        /// <summary>
        /// Statistical period, with the enumerated values as follows:
        /// month - Month
        /// day - Day
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodType")]
        public string PeriodType{ get; set; }

        /// <summary>
        /// Unique identifier of a billing unit, used for filtering
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreeNodeUniqKeys")]
        public string[] TreeNodeUniqKeys{ get; set; }

        /// <summary>
        /// Sorting field, with the enumerated values as follows: 
        /// GatherCashPayAmount - Collected fees (cash)
        /// GatherVoucherPayAmount - Collected fees (voucher)
        /// GatherIncentivePayAmount - Collected fees (free credit)
        /// GatherTransferPayAmount - Collected fees (royalty amount)
        /// AllocateCashPayAmount - Allocated fees (cash)
        /// AllocateVoucherPayAmount - Allocated fees (voucher)
        /// AllocateIncentivePayAmount - Allocated fees (free credit)
        /// AllocateTransferPayAmount - Allocated fees (royalty amount)
        /// TotalCashPayAmount - Total fees (cash)
        /// TotalVoucherPayAmount - Total fees (voucher)
        /// TotalIncentivePayAmount - Total fees (free credit)
        /// TotalTransferPayAmount - Total fees (royalty amount)
        /// GatherRealCost - Collected fees (discounted total)
        /// AllocateRealCost - Allocated fees (discounted total)
        /// RealTotalCost - Total fees (discounted total)
        /// Ratio - Proportion (discounted total)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// Sorting type, with the enumerated values as follows:
        /// asc - Ascending
        /// desc - Descending
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortType")]
        public string SortType{ get; set; }

        /// <summary>
        /// Date, used for filtering
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDates")]
        public string[] BillDates{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Month", this.Month);
            this.SetParamSimple(map, prefix + "PeriodType", this.PeriodType);
            this.SetParamArraySimple(map, prefix + "TreeNodeUniqKeys.", this.TreeNodeUniqKeys);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "SortType", this.SortType);
            this.SetParamArraySimple(map, prefix + "BillDates.", this.BillDates);
        }
    }
}

