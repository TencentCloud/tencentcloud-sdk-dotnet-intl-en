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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ModelUsageSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of calls (top-level count of API calls)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallCount")]
        public float? CallCount{ get; set; }

        /// <summary>
        /// <p>Total model PU consumption (sum of PU consumption within the aggregate dimension)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionPU")]
        public float? ConsumptionPU{ get; set; }

        /// <summary>
        /// <p>Whether it is the default knowledge base</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultKB")]
        public bool? IsDefaultKB{ get; set; }

        /// <summary>
        /// <p>Model name, flag indicating the AI model used</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>MODEL domain consumption measurement list (authoritative field): lists each measurement category by unit + label. When unit=TOKEN, label is case-sensitive for Token subcategories (input, output, avg, cache), with an empty label indicating total_tokens; unit=PAGE_COUNT refers to the model's consumed page count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConsumptionList")]
        public ResourceConsumption[] ResourceConsumptionList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CallCount", this.CallCount);
            this.SetParamSimple(map, prefix + "ConsumptionPU", this.ConsumptionPU);
            this.SetParamSimple(map, prefix + "IsDefaultKB", this.IsDefaultKB);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamArrayObj(map, prefix + "ResourceConsumptionList.", this.ResourceConsumptionList);
        }
    }
}

