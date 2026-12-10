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

    public class ModelUsageDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API Key alias or masked value; returning the plaintext key is prohibited</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyDisplay")]
        public string ApiKeyDisplay{ get; set; }

        /// <summary>
        /// <p>Billing mode; Can be unspecified for non-model APIs or historical data; Postpaid billing does not generate PU</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingType")]
        public long? BillingType{ get; set; }

        /// <summary>
        /// <p>Call type, sourced from billing scene_billing (corresponding to filter.call_type)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallType")]
        public string CallType{ get; set; }

        /// <summary>
        /// <p>PU consumed by this call</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionPU")]
        public float? ConsumptionPU{ get; set; }

        /// <summary>
        /// <p>Whether it is the default knowledge base. This is meaningful only when ResourceType=5 (knowledge base capacity)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultKB")]
        public bool? IsDefaultKB{ get; set; }

        /// <summary>
        /// <p>Model name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Consumption metering list for a single call in the MODEL domain (authoritative field): Lists each metering category by unit + label. When unit=TOKEN, label distinguishes token subcategories (input, output, avg, cache), and an empty label indicates total_tokens; unit=PAGE_COUNT indicates the number of pages consumed by the model</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConsumptionList")]
        public ResourceConsumption[] ResourceConsumptionList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKeyDisplay", this.ApiKeyDisplay);
            this.SetParamSimple(map, prefix + "BillingType", this.BillingType);
            this.SetParamSimple(map, prefix + "CallType", this.CallType);
            this.SetParamSimple(map, prefix + "ConsumptionPU", this.ConsumptionPU);
            this.SetParamSimple(map, prefix + "IsDefaultKB", this.IsDefaultKB);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamArrayObj(map, prefix + "ResourceConsumptionList.", this.ResourceConsumptionList);
        }
    }
}

