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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWQuotaSubItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Sub-resource ID (for example, model service ID).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceId")]
        public string SubResourceId{ get; set; }

        /// <summary>
        /// <p>Independent quota limit for this sub-resource. The value must be greater than 0. The unit is aligned with QuotaType (Cost: CNY, TotalToken: tokens, RequestCount: times).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public ulong? QuotaLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubResourceId", this.SubResourceId);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
        }
    }
}

