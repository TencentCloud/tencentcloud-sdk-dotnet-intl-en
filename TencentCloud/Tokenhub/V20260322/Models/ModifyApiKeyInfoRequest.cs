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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModifyApiKeyInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API Key ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>Platform type. Value: maas.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// <p>API key name. Maximum 128 characters. Not passing it means no modification.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyName")]
        public string ApiKeyName{ get; set; }

        /// <summary>
        /// <p>Remarks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>IP allowlist. Supports IPv4 (for example, 1.2.3.4) and CIDR (for example, 10.0.0.0/24) formats. IPv6 is not currently supported. Up to 50 entries, duplicates not supported. Pass an empty array to clear the allowlist (no IP limit). If not passed, no modification is made.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhitelist")]
        public string[] IpWhitelist{ get; set; }

        /// <summary>
        /// <p>[To modify the quota, the QuotaDesired parameter is recommended] Desired state of Token quota. Optional. If not passed, no modification is made. Passing an empty array means clearing. It is mutually exclusive with the Quotas (Token quota configuration) field and cannot be passed at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotasDesired")]
        public QuotasDesired[] QuotasDesired{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "ApiKeyName", this.ApiKeyName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamArraySimple(map, prefix + "IpWhitelist.", this.IpWhitelist);
            this.SetParamArrayObj(map, prefix + "QuotasDesired.", this.QuotasDesired);
        }
    }
}

