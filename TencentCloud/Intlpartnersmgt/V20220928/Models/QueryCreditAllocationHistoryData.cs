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

    public class QueryCreditAllocationHistoryData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Allocation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocatedTime")]
        public string AllocatedTime{ get; set; }

        /// <summary>
        /// Operator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// Allocated credit value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Credit")]
        public float? Credit{ get; set; }

        /// <summary>
        /// The allocated total credit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocatedCredit")]
        public float? AllocatedCredit{ get; set; }

        /// <summary>
        /// Available credits after allocation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientCreditAfter")]
        public float? ClientCreditAfter{ get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllocatedTime", this.AllocatedTime);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "Credit", this.Credit);
            this.SetParamSimple(map, prefix + "AllocatedCredit", this.AllocatedCredit);
            this.SetParamSimple(map, prefix + "ClientCreditAfter", this.ClientCreditAfter);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

