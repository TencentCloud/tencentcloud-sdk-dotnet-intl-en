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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class PodChargeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Pod billing start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// UID of the pod.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public string Uid{ get; set; }

        /// <summary>
        /// Pod CPU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public float? Cpu{ get; set; }

        /// <summary>
        /// Pod Memory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public float? Memory{ get; set; }

        /// <summary>
        /// Pod Type: intel, amd, v100, t4, a10\*gnv4, a10\*gnv4v, and so on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// If the Pod is a GPU, then it indicates the number of GPU cards
        /// Note: This field may return "null", indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gpu")]
        public string Gpu{ get; set; }

        /// <summary>
        /// Billing type
        /// 
        /// PREPAID: Pod scheduled to monthly subscription super node
        /// POSTPAID_BY_HOUR: Pay-as-you-go
        /// RESERVED_INSTANCE: Deducted by reserved coupon in the previous period
        /// SPOT: Bidding instance
        /// TPOD: Preference instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// Namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// Pod name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Gpu", this.Gpu);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

