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
    using System.Collections.Generic;

    public class ModifyProtectionResourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the protection instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectionId")]
        public string ProtectionId{ get; set; }

        /// <summary>
        /// <p>Operation type.</p><p>Valid values:</p><ul><li>APPEND: Adds new protected resources to the protection instance.</li><li>UPDATE: Replaces all protected resources in the protection instance.</li><li>REMOVE: Removes specified protected resources from the protection instance.</li></ul><p>Default value: APPEND</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>Protected resources, which must be in the six-segment resource format. The specific formats are as follows:<ul><li>CVM: <code>qcs::cvm:${region}:uin/${uin}:instance/${InstanceId}</code></li><li>Lighthouse: <code>qcs::lighthouse:${region}:uin/${uin}:instance/${InstanceId}</code></li><li>CLB: <code>qcs::clb:${region}:uin/${uin}:clb/${LoadBalancerId}</code></li><li>EIP: <code>qcs::cvm:${region}:uin/${uin}:eip/${AddressId}</code></li><li>WAF: <code>qcs::waf:${region}:uin/${uin}:waf/${InstanceId}</code></li><li>EdgeOne domain: <code>qcs::teo::uin/${uin}:zone/${ZoneId}/Domain/${Domain}</code></li><li>EdgeOne L4 proxy: <code>qcs::teo::uin/${uin}:zone/${ZoneId}/L4Proxy/${InstanceId}</code></li></ul></p><p>For valid values, see <a href="https://www.tencentcloud.com/document/product/598/67350?from_cn_redirect=1">CAM-supported APIs</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public string[] Resources{ get; set; }

        /// <summary>
        /// <p>Conflict policy.</p><p>Valid values:</p><ul><li>REJECT: Rejects the operation if any protected resource already exists in another protection instance.</li><li>FORCE: Forcibly adds the protected resource to the current instance if it already exists in another protection instance.</li></ul><p>Default value: REJECT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConflictStrategy")]
        public string ConflictStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProtectionId", this.ProtectionId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArraySimple(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "ConflictStrategy", this.ConflictStrategy);
        }
    }
}

