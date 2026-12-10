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

    public class DescribeBudgetRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Page number, int
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNo")]
        public long? PageNo{ get; set; }

        /// <summary>
        /// Number of items per page, integer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// Budget project id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetId")]
        public string BudgetId{ get; set; }

        /// <summary>
        /// Budget Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetName")]
        public string BudgetName{ get; set; }

        /// <summary>
        /// EXPIRED, ACTIVE, ACTIVATED pending activation
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetStatus")]
        public string BudgetStatus{ get; set; }

        /// <summary>
        /// DAY day MONTH monthly QUARTER quarter YEAR annual
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleTypes")]
        public string[] CycleTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PageNo", this.PageNo);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "BudgetId", this.BudgetId);
            this.SetParamSimple(map, prefix + "BudgetName", this.BudgetName);
            this.SetParamSimple(map, prefix + "BudgetStatus", this.BudgetStatus);
            this.SetParamArraySimple(map, prefix + "CycleTypes.", this.CycleTypes);
        }
    }
}

