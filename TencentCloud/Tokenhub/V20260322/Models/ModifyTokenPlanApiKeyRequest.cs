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

    public class ModifyTokenPlanApiKeyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API Key ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>List of available models. If not provided, no modification is made.</p><ul><li><p>If the package type is the enterprise edition professional package:<br>1) Pass in "all": use all models supported by the package.<br>2) Pass in a Model ID: specify a specific model. "all" and specific Model IDs cannot be specified at the same time.</p></li><li><p>If the package type is the enterprise edition lite package, this parameter is not allowed.</p></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public string[] AllowedModels{ get; set; }

        /// <summary>
        /// <p>Exclusive limit. If not passed, no modification will be made. Measurement units:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is enterprise-auto, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveQuota")]
        public long? ExclusiveQuota{ get; set; }

        /// <summary>
        /// <p>Total credit limit. -1 means unlimited. It must be -1 or greater than or equal to the current ExclusiveQuota of the API Key. If not passed, no modification is made. Measurement units are as follows:</p><ul><li>If the package type is professional, the measurement unit is point;</li><li>If the package type is enterprise-auto, the measurement unit is token.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalQuota")]
        public long? TotalQuota{ get; set; }

        /// <summary>
        /// <p>Whether to enable the API Key. Values: enable (enable), disable (disable). If not passed, no modification is made.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseStatus")]
        public string UseStatus{ get; set; }

        /// <summary>
        /// <p>TPM (Tokens Per Minute) limit. If not passed, no modification will be made. Must be >= 0 and <= the package TPM.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPM")]
        public long? TPM{ get; set; }

        /// <summary>
        /// <p>IP allowlist. If not passed, no modification is made. An empty array means clearing (no IP restriction). A non-empty array means overwriting. IPv4 single addresses (for example, 1.2.3.4) and IPv4 CIDR (for example, 10.0.0.0/24) formats are supported, with up to 50 entries. The name must be unique. IPv6 and IP ranges are not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhitelist")]
        public string[] IpWhitelist{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamArraySimple(map, prefix + "AllowedModels.", this.AllowedModels);
            this.SetParamSimple(map, prefix + "ExclusiveQuota", this.ExclusiveQuota);
            this.SetParamSimple(map, prefix + "TotalQuota", this.TotalQuota);
            this.SetParamSimple(map, prefix + "UseStatus", this.UseStatus);
            this.SetParamSimple(map, prefix + "TPM", this.TPM);
            this.SetParamArraySimple(map, prefix + "IpWhitelist.", this.IpWhitelist);
        }
    }
}

