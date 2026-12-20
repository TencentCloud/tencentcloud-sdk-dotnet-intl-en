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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class QuotaCreateItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Quota cycle. Value: d (by day), m (by month), lifetime (total quota, no reset).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleUnit")]
        public string CycleUnit{ get; set; }

        /// <summary>
        /// <p>Dimensional current quota total amount (number of tokens) cannot be greater than 10 trillion. Use a string to avoid precision loss for large numbers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleCredits")]
        public string CycleCredits{ get; set; }

        /// <summary>
        /// <p>Monthly quota start date. Selectable when CycleUnit is m. Value range: 1-31. Default: 1. For shorter months (for example, February), the downstream automatically uses the last day of the month.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthStartDay")]
        public long? MonthStartDay{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CycleUnit", this.CycleUnit);
            this.SetParamSimple(map, prefix + "CycleCredits", this.CycleCredits);
            this.SetParamSimple(map, prefix + "MonthStartDay", this.MonthStartDay);
        }
    }
}

