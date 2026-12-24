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

    public class AIGWConsumerModelScope : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Effective model scope type of the consumer.</p><p>Enumeration values:</p><ul><li>INHERIT: Inherits the effective model scope of the consumer group.</li><li>ALLOWLIST: Custom allowlist, which must be a subset of the effective model set of the group for this resource.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeType")]
        public string ScopeType{ get; set; }

        /// <summary>
        /// <p>Model authorization allowlist.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowList")]
        public string[] AllowList{ get; set; }

        /// <summary>
        /// <p>Model and provider details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public AIGWAllowedModel[] AllowedModels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScopeType", this.ScopeType);
            this.SetParamArraySimple(map, prefix + "AllowList.", this.AllowList);
            this.SetParamArrayObj(map, prefix + "AllowedModels.", this.AllowedModels);
        }
    }
}

