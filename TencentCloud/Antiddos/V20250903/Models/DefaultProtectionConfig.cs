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

namespace TencentCloud.Antiddos.V20250903.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class DefaultProtectionConfig : AbstractModel
    {
        
        /// <summary>
        /// <p>DDoS protection sensitivity level configuration, which determines the sensitivity of the cleansing policy.</p><p>Valid values:</p><ul><li>high: High sensitivity. The cleansing policy is relatively strict. It is recommended when attack traffic passes through in normal mode.</li><li>medium: Medium sensitivity (default). The cleansing policy is suitable for most services and can effectively protect against common attacks.</li><li>low: Low sensitivity. The cleansing policy is relatively loose and only protects against attack packets with clear attack characteristics.</li></ul><p>For details, see <a href="https://www.tencentcloud.com/document/product/297/139103?from_cn_redirect=1">Protection Policies for Each Protection Sensitivity Level</a>.</p>
        /// </summary>
        [JsonProperty("SensitivityLevel")]
        public string SensitivityLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SensitivityLevel", this.SensitivityLevel);
        }
    }
}

