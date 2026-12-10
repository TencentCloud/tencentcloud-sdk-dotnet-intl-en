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

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class CostAnalyzeDimensionData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total number of entries by dimension statistics</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>Sum value</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SumCost")]
        public string SumCost{ get; set; }

        /// <summary>
        /// <p>Total amount by date dimension</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodItemDetail")]
        public PeriodItemDetail[] PeriodItemDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "SumCost", this.SumCost);
            this.SetParamArrayObj(map, prefix + "PeriodItemDetail.", this.PeriodItemDetail);
        }
    }
}

