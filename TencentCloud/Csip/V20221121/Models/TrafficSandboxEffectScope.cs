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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class TrafficSandboxEffectScope : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Effective mode
        /// Enumeration values:
        /// INCLUDE: specified asset takes effect
        /// EXCLUDE: Remove the specified asset (all take effect by default)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectType")]
        public string EffectType{ get; set; }

        /// <summary>
        /// List of effective assets
        /// Input parameter limits: required and non-empty when EffectType=INCLUDE; an empty array can be passed when EffectType=EXCLUDE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectAssets")]
        public TrafficSandboxAssetScope[] EffectAssets{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EffectType", this.EffectType);
            this.SetParamArrayObj(map, prefix + "EffectAssets.", this.EffectAssets);
        }
    }
}

